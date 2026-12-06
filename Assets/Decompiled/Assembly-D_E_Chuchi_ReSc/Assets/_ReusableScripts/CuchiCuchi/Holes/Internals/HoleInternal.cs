using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Skins;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals
{
	public abstract class HoleInternal : CustomUpdatedMonobehaviourBase, IHoleInternals
	{
		[Serializable]
		public class ConfigLateral
		{
			public float maxAngle1;

			public float point1Retroceso;
		}

		[Serializable]
		public class ConfigPenetration
		{
			public float maxPuntaPenetrationV2 = 0.6666f;

			public float maxPuntaPenetrationInPower = 2f;

			public float defaultLocalRadiusV2 = 0.01f;

			public float localRadiusIncreaseByIndex;
		}

		[Serializable]
		public class Seccion
		{
			public ConfigPenetration config = new ConfigPenetration();

			public Transform root;

			public List<Transform> bones = new List<Transform>();

			public float rootSmoothTimeMod = 1f;

			public float previusSmoothTimeMod = 1f;

			public float nextSmoothTimeMod = 1f;
		}

		[Serializable]
		public class InternalPoint
		{
			protected HoleInternal m_owner;

			public int index;

			public int sectionIndex;

			public ConfigPenetration config;

			public bool debugDraw;

			public bool fixRotation = true;

			public bool canChangePositionToProyectedPenisPosition;

			public Transform punto;

			public Transform root;

			public Quaternion defaultRotationFromRoot;

			public Vector3 defaultPositionFromRoot;

			public float penetrationInfluenceW;

			public float penetrationWorldRadius;

			public HoleInternal owner => m_owner;

			public InternalPoint()
			{
			}

			public InternalPoint(int SectionIndex)
			{
				sectionIndex = SectionIndex;
			}

			public void Init(HoleInternal Owner, int Index)
			{
				m_owner = Owner;
				index = Index;
			}

			public virtual void UpdateDefaults(Transform holeInternalRoot)
			{
				penetrationInfluenceW = 0f;
				penetrationWorldRadius = config.defaultLocalRadiusV2 * m_owner.m_worldScale * (1f + (float)sectionIndex * config.localRadiusIncreaseByIndex);
				defaultRotationFromRoot = Quaternion.Inverse(root.rotation) * punto.rotation;
				defaultPositionFromRoot = root.InverseTransformPoint(punto.position);
			}

			public void ResetRotation()
			{
				punto.rotation = root.rotation * defaultRotationFromRoot;
			}

			public bool TryGetPenetrationData(BoneStretchedChain hole, IPene penetrator, Vector3 holeEntrataWPos, out Vector3 ProyectedToPenisPosition, out Vector3 penetratorTipWPos, out float penetrationW, out float penetrationRadius, bool debugDraw, float lengthBonusAPuntaMod = 1.333f)
			{
				penetratorTipWPos = (ProyectedToPenisPosition = Vector3.zero);
				penetrationW = 0f;
				penetrationRadius = 0f;
				penetrator.GetPuntaStartTipWorldPositions(lengthBonusAPuntaMod, out var _, out var tipWorldPosition, out var tipForward);
				Vector3 point = root.TransformPoint(defaultPositionFromRoot);
				Vector3 vector = Math3d.ProjectPointOnLine(tipWorldPosition, tipForward, point);
				Vector3 rhs = tipWorldPosition - vector;
				bool flag = Vector3.Dot(holeEntrataWPos - vector, rhs) < 0f;
				if (flag)
				{
					float num = penetrator.worldMaxWidth / 2f;
					Vector3 tipStartWorldPosition;
					Vector3 proyectedWorldPoint;
					float t;
					IPeneParte puntaParte;
					int num2 = penetrator.PuntaPenetration(vector, lengthBonusAPuntaMod, out penetratorTipWPos, out tipStartWorldPosition, out proyectedWorldPoint, out t, out puntaParte);
					if (num2 == 2)
					{
						penetrationW = 0f;
						penetrationRadius = ((puntaParte != null) ? Mathf.Lerp(puntaParte.maxWorldRadius, num, owner.maxWidthInfluenceW) : num);
						flag = false;
					}
					else if (num2 == 0 && t < config.maxPuntaPenetrationV2)
					{
						penetrationW = Mathf.InverseLerp(0f, config.maxPuntaPenetrationV2, t);
						penetrationRadius = ((puntaParte != null) ? Mathf.Lerp(puntaParte.maxWorldRadius, num, owner.maxWidthInfluenceW) : num);
						ProyectedToPenisPosition = proyectedWorldPoint;
					}
					else
					{
						ProyectedToPenisPosition = penetrator.ProyectTo(vector, out var proyectedToParte);
						penetrationW = 1f;
						penetrationRadius = ((proyectedToParte != null) ? Mathf.Lerp(proyectedToParte.maxWorldRadius, num, owner.maxWidthInfluenceW) : num);
					}
				}
				return flag;
			}

			public void UpdatePenetrationPosition(Vector3 ProyectedToPenisPosition)
			{
				punto.position = Vector3.Lerp(punto.position, ProyectedToPenisPosition, penetrationInfluenceW.InPow(config.maxPuntaPenetrationInPower));
			}

			public void ForzeUpdatePositionByPenetration(BoneStretchedChain hole)
			{
				Vector3 b = root.TransformPoint(defaultPositionFromRoot);
				punto.position = Vector3.Lerp(punto.position, b, Time.fixedDeltaTime * 10f);
				if (hole.isPenetrated)
				{
					IPene penetrator = hole.PenetradoPor();
					if (TryGetPenetrationData(hole, penetrator, hole.entrada.position, out var ProyectedToPenisPosition, out var _, out var _, out var _, debugDraw))
					{
						UpdatePenetrationPosition(ProyectedToPenisPosition);
					}
				}
			}

			public void ForzeUpdatePositionByPenetrationTip(BoneStretchedChain hole)
			{
				Vector3 b = root.TransformPoint(defaultPositionFromRoot);
				punto.position = Vector3.Lerp(punto.position, b, Time.fixedDeltaTime * 10f);
				if (hole.isPenetrated)
				{
					IPene penetrator = hole.PenetradoPor();
					if (TryGetPenetrationData(hole, penetrator, hole.entrada.position, out var _, out var penetratorTipWPos, out var _, out var _, debugDraw, 1f))
					{
						UpdatePenetrationPosition(penetratorTipWPos);
					}
				}
			}
		}

		[Serializable]
		public class ElasticInternalPoint : InternalPoint, SistemaLocalDePuntosElasticosDeInternal.IUser, IUserDeSystemaLocal<SistemaLocalDePuntosElasticosDeInternal>, IUserDeSystema<SistemaLocalDePuntosElasticosDeInternal>, IUserDeSystema, IUserDeSystemaLocal
		{
			public Transform previus;

			public bool usaPrev;

			public Vector3 defaultPositionFromPrevius;

			public Vector3 currentPositionFromPrevius;

			public Transform next;

			public bool usaNext;

			public Vector3 defaultPositionFromNext;

			public Vector3 currentPositionFromNext;

			public Vector3 currentPositionFromRoot;

			private Vector3 m_rootVel;

			private Vector3 m_previusVel;

			private Vector3 m_nextVel;

			public float rootSmoothTimeMod = 1f;

			public float previusSmoothTimeMod = 1f;

			public float nextSmoothTimeMod = 1f;

			private EntityId m_instanceID;

			private static ProfilerMarker SmoothDampMarker = new ProfilerMarker("ElasticInternalPoint.SmoothDamp");

			private static ProfilerMarker CurrentPosMarker = new ProfilerMarker("ElasticInternalPoint.CurrentPos");

			private static ProfilerMarker SelfPositionMarker = new ProfilerMarker("ElasticInternalPoint.SelfPosition");

			EntityId IUserDeSystema.instanceID => m_instanceID;

			float SistemaLocalDePuntosElasticosDeInternal.IUser.worldRadius => penetrationWorldRadius;

			public bool enabled
			{
				get
				{
					return true;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ElasticInternalPoint()
			{
			}

			public ElasticInternalPoint(int SectionIndex)
				: base(SectionIndex)
			{
			}

			public override void UpdateDefaults(Transform holeInternalRoot)
			{
				base.UpdateDefaults(holeInternalRoot);
				defaultPositionFromPrevius = (previus ? previus.InverseTransformPointUnscaled(holeInternalRoot, punto.position) : Vector3.zero);
				defaultPositionFromNext = (next ? next.InverseTransformPointUnscaled(holeInternalRoot, punto.position) : Vector3.zero);
				usaPrev = previus != null;
				usaNext = next != null;
				m_instanceID = punto.GetEntityId();
			}

			public void SolveElasticToPrevius(HoleInternalPointsSolver.ConfigElastic config, int loopsTotalCount)
			{
				if (usaPrev)
				{
					SolveElasticTo(punto, previus, m_owner.root, ref currentPositionFromPrevius, defaultPositionFromPrevius, ref m_previusVel, esRoot: false, config.previusSmoothTime * previusSmoothTimeMod, loopsTotalCount, debugDraw, Color.red);
				}
			}

			public void SolveElasticToNext(HoleInternalPointsSolver.ConfigElastic config, int loopsTotalCount)
			{
				if (usaNext)
				{
					SolveElasticTo(punto, next, m_owner.root, ref currentPositionFromNext, defaultPositionFromNext, ref m_nextVel, esRoot: false, config.nextSmoothTime * nextSmoothTimeMod, loopsTotalCount, debugDraw, Color.blue);
				}
			}

			public void SolveElasticToRoot(HoleInternalPointsSolver.ConfigElastic config, int loopsTotalCount)
			{
				SolveElasticTo(punto, root, m_owner.root, ref currentPositionFromRoot, defaultPositionFromRoot, ref m_rootVel, esRoot: true, config.rootSmoothTime * rootSmoothTimeMod, loopsTotalCount, debugDraw, Color.yellow);
			}

			private static void SolveElasticTo(Transform self, Transform other, Transform holeInternalRoot, ref Vector3 currentPos, Vector3 defaultPos, ref Vector3 currentVelocity, bool esRoot, float elasticSmoothTime, int loopsTotalCount, bool debugDraw, Color debugDrawColor)
			{
				if (elasticSmoothTime < 0f)
				{
					return;
				}
				currentPos = (esRoot ? other.InverseTransformPoint(self.position) : other.InverseTransformPointUnscaled(holeInternalRoot, self.position));
				currentPos = Vector3.SmoothDamp(currentPos, defaultPos, ref currentVelocity, elasticSmoothTime, float.PositiveInfinity, Time.fixedDeltaTime / (float)loopsTotalCount);
				self.position = (esRoot ? other.TransformPoint(currentPos) : other.TransformPointUnscaled(holeInternalRoot, currentPos));
				if (debugDraw)
				{
					if (!esRoot)
					{
						other.TransformPointUnscaled(holeInternalRoot, defaultPos);
					}
					else
					{
						other.TransformPoint(defaultPos);
					}
				}
			}

			void IUserDeSystema<SistemaLocalDePuntosElasticosDeInternal>.Scheduling(SistemaLocalDePuntosElasticosDeInternal system, bool firstSchedulingForUser)
			{
				if (firstSchedulingForUser)
				{
					system.UpdateInitialData(this, base.owner, root, previus, punto, next, defaultPositionFromRoot, defaultPositionFromPrevius, defaultPositionFromNext);
				}
				system.UpdateConfigData(this, previusSmoothTimeMod, nextSmoothTimeMod, rootSmoothTimeMod);
			}

			void IUserDeSystema<SistemaLocalDePuntosElasticosDeInternal>.Completed(SistemaLocalDePuntosElasticosDeInternal system)
			{
			}

			void IUserDeSystemaLocal.OnSystemaDisabled()
			{
			}

			void IUserDeSystemaLocal.OnSystemaReEnabled()
			{
			}

			void IUserDeSystemaLocal.OnSystemaDestroyed()
			{
			}
		}

		[Serializable]
		public class ConfigScale
		{
			public float defaultScaleX = 1f;

			public float defaultScaleY = 1f;

			public float escalaPorLocalPenisRadiusX = 1f;

			public float escalaPorLocalPenisRadiusY = 1f;

			public float penetrationInfluenceOutPower = 1f;

			public bool ignoreParentScale;
		}

		public const float restoreVelocitySlow = 2f;

		public const float restoreVelocityFast = 10f;

		[SerializeField]
		protected BoneStretchedChain m_hole;

		[SerializeField]
		protected Transform m_root;

		[SerializeField]
		protected SkinnedMeshRenderer m_SkinnedMeshRenderer;

		[SerializeField]
		protected ConstrainedSkeleton m_ConstrainedSkeleton;

		[SerializeField]
		private float m_targetScale = 1f;

		[SerializeField]
		[ReadOnlyUI]
		protected float m_worldScale = 1f;

		[SerializeField]
		[ReadOnlyUI]
		protected HoleInternalSkin m_skin;

		[SerializeField]
		private ModificableDeFloat m_scaleModificador = new ModificableDeFloat(1f);

		private List<(Vector3 start, Vector3 end, float radius)> m_overridingCastingTrayectos = new List<(Vector3, Vector3, float)>();

		private PenetrationJointCreator.GetConeTrayecotiaDataForDriverConfigHandler m_driverDataConfigHandler;

		[Header("Puntos")]
		public float maxWidthInfluenceW = 0.333f;

		[SerializeField]
		private List<InternalPoint> m_puntos;

		[SerializeField]
		private List<ElasticInternalPoint> m_ElasticPuntos;

		protected Dictionary<Transform, InternalPoint> m_AllPuntosDicc;

		private HoleInternalPointsSolver m_solver;

		protected float m_internalsWorldScale = 1f;

		public SkinnedMeshRenderer skinnedMeshRenderer => m_SkinnedMeshRenderer;

		public Transform root => m_root;

		public ConstrainedSkeleton skeleton => m_ConstrainedSkeleton;

		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.yieldFixedAfterUpdateEmulacionDeEventosDeColision;

		public sealed override GlobalUpdater.UpdateType? updateEvent6 => GlobalUpdater.UpdateType.update1;

		public float worldScale
		{
			get
			{
				if (!base.isAwaken)
				{
					return 1f;
				}
				return m_worldScale;
			}
		}

		public ModificableDeFloat scaleModificador => m_scaleModificador;

		public float internalsWorldScale => m_internalsWorldScale;

		public IReadOnlyList<ElasticInternalPoint> elasticPuntos => m_ElasticPuntos;

		public IReadOnlyDictionary<Transform, InternalPoint> allPuntosDicc => m_AllPuntosDicc;

		protected override void AwakeUnityEvent()
		{
			m_worldScale = ((m_root != null) ? m_root.lossyScale.Escala() : 1f);
			IFemaleSkins componentEnRoot = this.GetComponentEnRoot<IFemaleSkins>();
			if (componentEnRoot.isAwaken)
			{
				Skins_mainSkinsAdded(componentEnRoot);
			}
			else
			{
				componentEnRoot.mainSkinsAdded += Skins_mainSkinsAdded;
			}
			InitPuntos();
			base.AwakeUnityEvent();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			if (m_SkinnedMeshRenderer == null)
			{
				throw new ArgumentNullException("m_SkinnedMeshRenderer", "m_SkinnedMeshRenderer null reference.");
			}
			if (m_ConstrainedSkeleton == null)
			{
				throw new ArgumentNullException("m_ConstrainedSkeleton", "m_ConstrainedSkeleton null reference.");
			}
			m_ConstrainedSkeleton.Init(m_SkinnedMeshRenderer);
			SetYieldStart();
		}

		private void Skins_mainSkinsAdded(object sender)
		{
			m_skin = ((IFemaleSkins)sender).AddSkin<HoleInternalSkin>(typeof(HoleInternalSkin), m_SkinnedMeshRenderer, SkinConfig.nothing, changeTransform: false, skinEsRendererParent: false);
		}

		protected sealed override void StartUnityEvent()
		{
			throw new NotSupportedException("se esta usando el yield start");
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_worldScale = m_root.lossyScale.Escala();
			Starting();
			while (!m_hole.isStared)
			{
				yield return null;
			}
			OverrideInitialConfigToHole();
			Started();
		}

		private void OverrideInitialConfigToHole()
		{
			m_driverDataConfigHandler = GetRangesForWorldPoint;
			m_hole.penetrationJointCreator.configuracionConeTrayectorias.useToUpdateDrivers = true;
		}

		private void OverrideConstantConfigToHole()
		{
			m_overridingCastingTrayectos.Clear();
			if (MaxAngleLateral1PointsOfRanges(out var worldStartPoint, out var worldEndPoint, out var _, out var _, out var _, out var worldConeMaxRadius))
			{
				Vector3 vector = (worldStartPoint + worldEndPoint) / 2f;
				m_overridingCastingTrayectos.Add((worldEndPoint, vector, worldConeMaxRadius));
				m_overridingCastingTrayectos.Add((vector, worldStartPoint, worldConeMaxRadius / 1.5f));
			}
			m_hole.penetraciones.SetMultipleTrayectoCalculadorDePenetracion(m_overridingCastingTrayectos);
			m_hole.penetrationJointCreator.FlagUpdateDriversConConeTrayectorias(m_driverDataConfigHandler);
		}

		protected abstract void Starting();

		protected abstract void Started();

		private void InitPuntos()
		{
			m_solver = this.GetComponentEnRoot<HoleInternalPointsSolver>();
			if (m_solver == null)
			{
				throw new ArgumentNullException("m_solver", "m_solver null reference.");
			}
			if (!m_solver.isAwaken)
			{
				m_solver.ManualAwake();
			}
			m_AllPuntosDicc = new Dictionary<Transform, InternalPoint>();
			m_puntos = new List<InternalPoint>();
			m_ElasticPuntos = new List<ElasticInternalPoint>();
			ProducePoints(m_puntos);
			ProduceElasticPoints(m_ElasticPuntos);
			for (int i = 0; i < m_puntos.Count; i++)
			{
				InternalPoint internalPoint = m_puntos[i];
				m_AllPuntosDicc.Add(internalPoint.punto, internalPoint);
				internalPoint.Init(this, i);
				internalPoint.UpdateDefaults(m_root);
			}
			for (int j = 0; j < m_ElasticPuntos.Count; j++)
			{
				ElasticInternalPoint elasticInternalPoint = m_ElasticPuntos[j];
				m_AllPuntosDicc.Add(elasticInternalPoint.punto, elasticInternalPoint);
				elasticInternalPoint.Init(this, j);
				elasticInternalPoint.UpdateDefaults(m_root);
			}
		}

		protected abstract bool MaxAngleLateral1PointsOfRanges(out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius);

		protected abstract void MaxAngleLateralLastPointsOfRanges(out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius);

		public void GetRangesForWorldPoint(Vector3 worldPoint, out Vector3 worldPointProyectedToEndStart, out float worldConeRadiusAtPoint, out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius)
		{
			if (MaxAngleLateral1PointsOfRanges(out worldStartPoint, out worldEndPoint, out worldNormal, out worldConePoint, out coneAngle, out worldConeMaxRadius) && TryGetRangesForWorldPoint(worldPoint, worldStartPoint, worldEndPoint))
			{
				worldPointProyectedToEndStart = Math3d.ProjectPointOnLine(worldConePoint, worldEndPoint - worldConePoint, worldPoint);
				worldConeRadiusAtPoint = Vector3.Distance(worldConePoint, worldPointProyectedToEndStart) * Mathf.Tan(coneAngle * (MathF.PI / 180f));
			}
			else
			{
				MaxAngleLateralLastPointsOfRanges(out worldStartPoint, out worldEndPoint, out worldNormal, out worldConePoint, out coneAngle, out worldConeMaxRadius);
				worldPointProyectedToEndStart = Math3d.ProjectPointOnLine(worldConePoint, worldEndPoint - worldConePoint, worldPoint);
				worldConeRadiusAtPoint = Vector3.Distance(worldConePoint, worldPointProyectedToEndStart) * Mathf.Tan(coneAngle * (MathF.PI / 180f));
			}
		}

		private bool TryGetRangesForWorldPoint(Vector3 worldPoint, Vector3 worldStartPoint, Vector3 worldEndPoint)
		{
			Vector3 lhs = worldStartPoint - worldPoint;
			Vector3 rhs = worldEndPoint - worldPoint;
			if (Vector3.Dot(lhs, rhs) > 0f)
			{
				return false;
			}
			return true;
		}

		public sealed override void OnUpdateEvent1()
		{
			OverrideConstantConfigToHole();
		}

		public override void OnUpdateEvent6()
		{
			Vector3 vector = m_scaleModificador.ModificarValor(m_targetScale) * Vector3.one;
			if (!MathfExtension.AlmostEqual(vector, m_root.localScale))
			{
				m_root.localScale = vector;
			}
			m_worldScale = m_root.lossyScale.Escala();
		}

		protected virtual void OnDrawGizmosSelected()
		{
		}

		public static void ResetScaleToStretchTo(StretchToPhysicsUserForSkeleton stretchTo, float vel, float2 defaultScaleXY)
		{
			Vector3 localScale = stretchTo.constrained.localScale;
			float num = Mathf.Lerp(stretchTo.userScaleX, defaultScaleXY.x, Time.fixedDeltaTime * vel);
			float num2 = Mathf.Lerp(stretchTo.userScaleY, defaultScaleXY.y, Time.fixedDeltaTime * vel);
			stretchTo.userScaleX = num;
			stretchTo.userScaleY = num2;
			stretchTo.constrained.localScale = new Vector3(num, num2, localScale.z);
			stretchTo.flagUpdateConfig = true;
		}

		public static void ResetScaleToStretchTo(Transform bone, float vel, float defaultScaleX = 1f, float defaultScaleY = 1f)
		{
			Vector3 localScale = bone.localScale;
			float x = Mathf.Lerp(localScale.x, defaultScaleX, Time.fixedDeltaTime * vel);
			float y = Mathf.Lerp(localScale.y, defaultScaleY, Time.fixedDeltaTime * vel);
			bone.localScale = new Vector3(x, y, localScale.z);
		}

		public static void SetScaleToStretchTo(HoleInternal internals, StretchToPhysicsUserForSkeleton stretchTo, ConfigScale configScale, float2 defaultScaleXY)
		{
			if (internals.CalcularEscalaDeBone(out var scaleX, out var scaleY, out var _, stretchTo.constrained, configScale.escalaPorLocalPenisRadiusX, configScale.escalaPorLocalPenisRadiusY, configScale.penetrationInfluenceOutPower, defaultScaleXY.x, defaultScaleXY.y))
			{
				stretchTo.userScaleX = scaleX;
				stretchTo.userScaleY = scaleY;
				stretchTo.flagUpdateConfig = true;
			}
		}

		public static void SetScaleToStretchTo(HoleInternal internals, Transform bone, ConfigScale configScale)
		{
			if (internals.CalcularEscalaDeBone(out var scaleX, out var scaleY, out var penetrationInfluenceW, bone, configScale.escalaPorLocalPenisRadiusX, configScale.escalaPorLocalPenisRadiusY, configScale.penetrationInfluenceOutPower, configScale.defaultScaleX, configScale.defaultScaleY))
			{
				float num = 1f;
				if (configScale.ignoreParentScale)
				{
					num = 1f / bone.parent.localScale.Escala();
					num = Mathf.Lerp(1f, num, penetrationInfluenceW);
				}
				Vector3 localScale = bone.localScale;
				bone.localScale = new Vector3(scaleX * num, scaleY * num, localScale.z);
			}
		}

		public static void ProduceSetionPoints(List<InternalPoint> puntos, Seccion section)
		{
			for (int i = 0; i < section.bones.Count; i++)
			{
				Transform punto = section.bones[i];
				puntos.Add(new InternalPoint(i)
				{
					punto = punto,
					root = section.root,
					config = section.config
				});
			}
		}

		public static void ProduceSetionElasticPoints(List<ElasticInternalPoint> puntos, Seccion prevSection, Seccion section, Seccion nextSection, bool canChangePositionToProyectedPenisPosition)
		{
			for (int i = 0; i < section.bones.Count; i++)
			{
				Transform punto = section.bones[i];
				Transform previus = (section.bones.ContieneIndex(i - 1) ? section.bones[i - 1] : prevSection?.bones?.LastOrDefault());
				Transform next = (section.bones.ContieneIndex(i + 1) ? section.bones[i + 1] : nextSection?.bones?.FirstOrDefault());
				puntos.Add(new ElasticInternalPoint(i)
				{
					punto = punto,
					root = section.root,
					previus = previus,
					next = next,
					config = section.config,
					nextSmoothTimeMod = section.nextSmoothTimeMod,
					previusSmoothTimeMod = section.previusSmoothTimeMod,
					rootSmoothTimeMod = section.rootSmoothTimeMod,
					canChangePositionToProyectedPenisPosition = canChangePositionToProyectedPenisPosition
				});
			}
		}

		public Vector3 ProyectTo(Vector3 worldPosition)
		{
			for (int num = elasticPuntos.Count - 1 - 1; num >= 0; num--)
			{
				ElasticInternalPoint elasticInternalPoint = elasticPuntos[num];
				Transform transform = ((elasticInternalPoint.next != null) ? elasticInternalPoint.next : (elasticPuntos.ContieneIndexReadOnly(num + 1) ? elasticPuntos[num + 1].punto : null));
				if (!(transform == null))
				{
					Vector3 position = elasticInternalPoint.punto.position;
					Vector3 position2 = transform.position;
					Vector3 point = Math3d.ProjectPointOnLine(position, position2 - position, worldPosition);
					if (Math3d.PointOnWhichSideOfLineSegment(position, position2, point) == 0)
					{
						return Math3d.ProjectPointOnLine(position, (position2 - position).normalized, worldPosition);
					}
				}
			}
			return Math3d.ProjectPointOnLineSegment(elasticPuntos.First().punto.position, elasticPuntos.Last().punto.position, worldPosition);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_solver.Add(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_solver.Remove(this);
		}

		protected abstract void ProducePoints(List<InternalPoint> puntos);

		protected abstract void ProduceElasticPoints(List<ElasticInternalPoint> puntos);

		public void PreSolving()
		{
			m_internalsWorldScale = m_root.lossyScale.Escala();
			FixRotations();
		}

		public void PostSolve()
		{
			AfterElasticLoops();
		}

		protected virtual void FixRotations()
		{
			for (int i = 0; i < m_puntos.Count; i++)
			{
				InternalPoint internalPoint = m_puntos[i];
				if (internalPoint.fixRotation)
				{
					internalPoint.ResetRotation();
				}
			}
			for (int j = 0; j < m_ElasticPuntos.Count; j++)
			{
				ElasticInternalPoint elasticInternalPoint = m_ElasticPuntos[j];
				if (elasticInternalPoint.fixRotation)
				{
					elasticInternalPoint.ResetRotation();
				}
			}
		}

		protected abstract void AfterElasticLoops();

		public void SolvePuntoPenetration()
		{
			SolvePuntoPenetration(m_puntos, 10f, changePositionToProyectedPenisPosition: false, 1);
		}

		public void SolveElasticPuntoPenetration(int loopsTotalCount)
		{
			SolvePuntoPenetration(m_ElasticPuntos, 2f, changePositionToProyectedPenisPosition: true, loopsTotalCount);
		}

		private void SolvePuntoPenetration(IReadOnlyList<InternalPoint> puntos, float restoreVel, bool changePositionToProyectedPenisPosition, int loopsTotalCount)
		{
			for (int i = 0; i < puntos.Count; i++)
			{
				InternalPoint internalPoint = puntos[i];
				internalPoint.penetrationInfluenceW = Mathf.Lerp(internalPoint.penetrationInfluenceW, 0f, Time.fixedDeltaTime * restoreVel / (float)loopsTotalCount);
				internalPoint.penetrationWorldRadius = Mathf.Lerp(internalPoint.penetrationWorldRadius, internalPoint.config.defaultLocalRadiusV2 * internalPoint.owner.m_worldScale * (1f + (float)internalPoint.sectionIndex * internalPoint.config.localRadiusIncreaseByIndex), Time.fixedDeltaTime * restoreVel / (float)loopsTotalCount);
			}
			if (!m_hole.isPenetrated)
			{
				return;
			}
			IPene penetrator = m_hole.PenetradoPor();
			for (int j = 0; j < puntos.Count; j++)
			{
				InternalPoint internalPoint2 = puntos[j];
				if (internalPoint2.TryGetPenetrationData(m_hole, penetrator, m_hole.entrada.position, out var ProyectedToPenisPosition, out var _, out var penetrationW, out var penetrationRadius, internalPoint2.debugDraw))
				{
					internalPoint2.penetrationInfluenceW = penetrationW;
					internalPoint2.penetrationWorldRadius = penetrationRadius;
					if (internalPoint2.canChangePositionToProyectedPenisPosition && changePositionToProyectedPenisPosition)
					{
						internalPoint2.UpdatePenetrationPosition(ProyectedToPenisPosition);
					}
				}
			}
		}

		public bool CalcularEscalaDeBone(out float scaleX, out float scaleY, out float penetrationInfluenceW, Transform puntoBone, float escalaPorLocalPenisRadiusX, float escalaPorLocalPenisRadiusY, float penetrationInfluenceOutPower, float defaultScaleX = 1f, float defaultScaleY = 1f)
		{
			penetrationInfluenceW = 0f;
			scaleX = defaultScaleX;
			scaleY = defaultScaleY;
			if (!m_AllPuntosDicc.TryGetValue(puntoBone, out var value) || value.penetrationInfluenceW <= 0f)
			{
				return false;
			}
			penetrationInfluenceW = value.penetrationInfluenceW.OutPow(penetrationInfluenceOutPower);
			float num = value.penetrationWorldRadius / m_worldScale;
			float b = num * escalaPorLocalPenisRadiusX;
			float b2 = num * escalaPorLocalPenisRadiusY;
			scaleX = Mathf.Lerp(defaultScaleX, b, penetrationInfluenceW);
			scaleY = Mathf.Lerp(defaultScaleY, b2, penetrationInfluenceW);
			return true;
		}
	}
}
