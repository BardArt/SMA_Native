using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Vags;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Unity.Mathematics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals
{
	public class VagInternals : HoleInternal, IVagInternals, IHoleInternals
	{
		[Serializable]
		public class ConfigCervixCollisions
		{
			public float localColliderRadius = 0.0055f;

			public float localDisplacementToReposoPose = 0.01f;

			public float reposoPoseAngle = 80f;
		}

		[Serializable]
		public class DesgasteConfig
		{
			public float power = 3f;

			public float maxScaleMod = 12f;

			public float minScaleMod = 6f;
		}

		[Header("Vag")]
		[SerializeField]
		private VagHoleInnerConstraintsAdder m_VagHoleInnerConstraintsAdder;

		public ConfigLateral configLateral = new ConfigLateral();

		[Header("Puntos Elasticos")]
		[SerializeField]
		private Seccion m_canal = new Seccion();

		[SerializeField]
		private Seccion m_cervixCapRoot = new Seccion();

		[SerializeField]
		private Seccion m_overCanalRoot = new Seccion();

		[Header("Puntos")]
		[SerializeField]
		private Seccion m_cervixCap = new Seccion();

		[SerializeField]
		private Seccion m_overCanal = new Seccion();

		[SerializeField]
		private Seccion m_uterusTipSeccion = new Seccion();

		[SerializeField]
		private Transform m_overCanalRootBone;

		[SerializeField]
		private Transform m_overCanalTipBone;

		[Header("Vag Configs")]
		public float tipPositionByPenetrationOutPower = 1f;

		public ConfigScale configScaleForCanal = new ConfigScale();

		public ConfigScale configScaleForCapsule = new ConfigScale();

		public ConfigScale configScaleForOverCanal = new ConfigScale();

		private float m_defDistance_OverCanalTip_OverCanalRoot_Min;

		private float m_defDistance_OverCanalTip_OverCanalRoot_Max;

		private Vector3 m_overCanalTipDefaultPosFromOverCanalRoot;

		private float m_currentOverCanalPenetrationW;

		private Vector3 m_uterusTipDefaultPosFromRoot;

		[Header("Vag Cervix")]
		public float cervixPoseW = 1f;

		public ConfigPenetration cervixPenetrationConfig = new ConfigPenetration();

		public ConfigCervixCollisions configCervixCollisions = new ConfigCervixCollisions();

		[SerializeField]
		private Transform m_capsule;

		[SerializeField]
		private Transform m_cervix;

		[SerializeField]
		private Transform m_cervixPivot;

		[SerializeField]
		private Transform m_uterus;

		[SerializeField]
		private Transform m_uterusTip;

		[SerializeField]
		private Transform m_muscleAbdomen;

		[SerializeField]
		[ReadOnlyUI]
		private float m_cervixPoseWPorCollision = 1f;

		[SerializeField]
		private ModificableDeFloat m_cervixPoseModificable = new ModificableDeFloat(1f);

		private SphereCollider m_cervixCollider;

		private int m_cervixCollisionLayerMask;

		[ReadOnlyUI]
		[SerializeField]
		private float m_uterusToCervixDefaultDistance;

		private Vector3 m_localUterusTipPosFromCervix;

		private static Collider[] m_overlapingCervixResult = new Collider[100];

		private IVagDesgastable m_desgastable;

		[Header("Desgaste")]
		public DesgasteConfig desgasteConfig = new DesgasteConfig();

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentDesgaste;

		[Header("Hole Mount")]
		[SerializeField]
		private Transform m_holeRoot;

		public ModificableDeFloat cervixPoseModificable => m_cervixPoseModificable;

		public SphereCollider cervixCollider => m_cervixCollider;

		public Transform cervixPivot => m_cervixPivot;

		public Transform uterusTip => m_uterusTip;

		public Transform uterus => m_uterus;

		public Vector3 GetUterusTipDefaulPosition()
		{
			return m_root.TransformPoint(m_uterusTipDefaultPosFromRoot);
		}

		private void AwakeDesgaste()
		{
			m_desgastable = this.GetComponentEnRoot<IVagDesgastable>();
		}

		private void UpdateDesgaste()
		{
			m_currentDesgaste = m_desgastable.anchura.current;
		}

		private float2 GetCanalDefaultScale(float defaultScaleX, float defaultScaleY, int index, int cantidad)
		{
			float t = Mathf.InverseLerp(cantidad, 1f, index + 1).OutPow(desgasteConfig.power);
			float num = Mathf.Lerp(desgasteConfig.minScaleMod, desgasteConfig.maxScaleMod, t);
			float x = Mathf.Lerp(defaultScaleX, defaultScaleX * num, m_currentDesgaste);
			float y = Mathf.Lerp(defaultScaleY, defaultScaleY * num, m_currentDesgaste);
			return new float2(x, y);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_VagHoleInnerConstraintsAdder == null)
			{
				throw new ArgumentNullException("m_VagHoleInnerConstraintsAdder", "m_VagHoleInnerConstraintsAdder null reference.");
			}
			m_defDistance_OverCanalTip_OverCanalRoot_Max = Vector3.Distance(m_overCanalRootBone.position, m_overCanalTipBone.position);
			Transform parent = m_overCanalTipBone.parent;
			m_overCanalTipBone.parent = m_overCanalRootBone;
			m_overCanalRootBone.localScale = Vector3.one * 0.01f;
			m_overCanalTipBone.parent = parent;
			m_overCanalTipBone.localScale = Vector3.one;
			m_overCanalTipDefaultPosFromOverCanalRoot = m_overCanalRootBone.InverseTransformPointUnscaled(m_root, m_overCanalTipBone.position);
			m_defDistance_OverCanalTip_OverCanalRoot_Min = Vector3.Distance(m_overCanalRootBone.position, m_overCanalTipBone.position);
			m_uterusTipDefaultPosFromRoot = m_root.InverseTransformPoint(m_uterusTip.position);
			AwakeDesgaste();
		}

		private void MountHole()
		{
			ArmatureSkins componentEnRoot = m_hole.owner.GetComponentEnRoot<ArmatureSkins>();
			HashSet<Transform> holeBonesSet = new HashSet<Transform>(m_holeRoot.GetComponentsInChildren<Transform>());
			Skin.CambiarBonesReferences(componentEnRoot, m_SkinnedMeshRenderer, (Transform t) => holeBonesSet.Contains(t));
		}

		protected override void Started()
		{
			MountHole();
		}

		protected override void FixRotations()
		{
			base.FixRotations();
			ResetScales();
			UpdateOverCanalStretchToToTip();
		}

		private void ResetScales()
		{
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_canal_000, 2f, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 0, 6));
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_canal_001, 2f, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 1, 6));
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_canal_002, 2f, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 2, 6));
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_canal_003, 2f, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 3, 6));
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_canal_004, 2f, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 4, 6));
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_canal_005, 2f, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 5, 6));
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_cervixCapsule_000, 10f, new float2(configScaleForCapsule.defaultScaleX, configScaleForCapsule.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_VagHoleInnerConstraintsAdder.m_cervixCapsule_001, 10f, new float2(configScaleForCapsule.defaultScaleX, configScaleForCapsule.defaultScaleY));
			for (int i = 0; i < m_overCanal.bones.Count; i++)
			{
				HoleInternal.ResetScaleToStretchTo(m_overCanal.bones[i], 10f, configScaleForOverCanal.defaultScaleX, configScaleForOverCanal.defaultScaleY);
			}
		}

		private void UpdateOverCanalStretchToToTip()
		{
			Vector3 vector = m_overCanalRootBone.TransformPointUnscaled(m_root, m_overCanalTipDefaultPosFromOverCanalRoot);
			m_overCanalTipBone.position = Vector3.Lerp(m_overCanalTipBone.position, vector, Time.fixedDeltaTime * 10f);
			m_overCanalRootBone.localScale = Vector3.Lerp(m_overCanalRootBone.localScale, Vector3.one * 0.01f, Time.fixedDeltaTime * 10f);
			m_currentOverCanalPenetrationW = Mathf.Lerp(m_currentOverCanalPenetrationW, 0f, Time.fixedDeltaTime * 10f);
			if (m_hole.isPenetrated)
			{
				InternalPoint internalPoint = m_AllPuntosDicc[m_overCanalRootBone];
				m_hole.PenetradoPor().GetPuntaStartTipWorldPositions(1.025f, out var _, out var tipWorldPosition, out var tipForward);
				Vector3 vector2 = Math3d.ProjectPointOnLine(tipWorldPosition, tipForward, vector);
				Vector3 lhs = m_hole.entrada.position - vector2;
				Vector3 rhs = tipWorldPosition - vector2;
				if (Vector3.Dot(lhs, rhs) < 0f)
				{
					float num = internalPoint.penetrationInfluenceW.OutPow(tipPositionByPenetrationOutPower);
					Vector3 b = Math3d.ProjectPointOnPlane(tipForward, tipWorldPosition, m_overCanalTipBone.position);
					m_overCanalTipBone.position = Vector3.Lerp(m_overCanalTipBone.position, b, num);
					float value = Vector3.Distance(vector, m_overCanalTipBone.position);
					float num2 = MathfExtension.InverseLerpUnclamped(m_defDistance_OverCanalTip_OverCanalRoot_Min, m_defDistance_OverCanalTip_OverCanalRoot_Max, value);
					m_currentOverCanalPenetrationW = num2 * num;
					m_overCanalRootBone.localScale = Vector3.LerpUnclamped(Vector3.one * 0.01f, Vector3.one, m_currentOverCanalPenetrationW);
				}
			}
		}

		protected override void AfterElasticLoops()
		{
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_canal_000, configScaleForCanal, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 0, 6));
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_canal_001, configScaleForCanal, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 1, 6));
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_canal_002, configScaleForCanal, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 2, 6));
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_canal_003, configScaleForCanal, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 3, 6));
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_canal_004, configScaleForCanal, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 4, 6));
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_canal_005, configScaleForCanal, GetCanalDefaultScale(configScaleForCanal.defaultScaleX, configScaleForCanal.defaultScaleY, 5, 6));
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_cervixCapsule_000, configScaleForCapsule, new float2(configScaleForCapsule.defaultScaleX, configScaleForCapsule.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_VagHoleInnerConstraintsAdder.m_cervixCapsule_001, configScaleForCapsule, new float2(configScaleForCapsule.defaultScaleX, configScaleForCapsule.defaultScaleY));
			for (int i = 0; i < m_overCanal.bones.Count; i++)
			{
				HoleInternal.SetScaleToStretchTo(this, m_overCanal.bones[i], configScaleForOverCanal);
			}
			UpdateCervix();
			UpdateUterus();
			UpdateDesgaste();
		}

		private void UpdateCervix()
		{
			InternalPoint internalPoint = m_AllPuntosDicc[m_cervix];
			Vector3 cervixDefWPos = internalPoint.root.TransformPoint(internalPoint.defaultPositionFromRoot);
			UpdateCervixCollisions(cervixDefWPos);
			UpdateCervixPosePorDisplacement(cervixDefWPos);
			UpdateCervixPose();
		}

		private void UpdateUterus()
		{
			float num = Mathf.Lerp(m_uterusTip.localScale.z, 1f, Time.fixedDeltaTime * 2f);
			float num2 = 1f / Mathf.Sqrt(num);
			num2 = ((num2 > 2.25f) ? 2.25f : num2);
			m_uterusTip.localScale = new Vector3(num2, num2, num);
			Vector3 vector = Math3d.ProjectPointOnLine(m_muscleAbdomen.position, m_muscleAbdomen.forward, m_uterusTip.position);
			if (Vector3.Dot(m_muscleAbdomen.forward, vector - m_muscleAbdomen.position) > 0f)
			{
				float value = Vector3.Distance(vector, m_muscleAbdomen.position) * m_internalsWorldScale;
				m_uterusTip.position = Math3d.ProjectPointOnPlane(m_muscleAbdomen.forward, m_muscleAbdomen.position, m_uterusTip.position);
				float t = Mathf.InverseLerp(0f, m_uterusToCervixDefaultDistance, value);
				float num3 = Mathf.Lerp(1f, 0.001f, t);
				float num4 = 1f / Mathf.Sqrt(num3);
				num4 = ((num4 > 2.25f) ? 2.25f : num4);
				m_uterusTip.localScale = new Vector3(num4, num4, num3);
			}
		}

		protected override bool MaxAngleLateral1PointsOfRanges(out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius)
		{
			worldStartPoint = m_hole.entrada.position;
			worldEndPoint = m_hole.fondoPhysics.position;
			worldNormal = -m_hole.worldOutHoleDirection;
			worldConePoint = worldStartPoint + worldNormal * configLateral.point1Retroceso * m_hole.owner.escala;
			coneAngle = configLateral.maxAngle1;
			worldConeMaxRadius = Vector3.Distance(worldConePoint, worldEndPoint) * Mathf.Tan(coneAngle * (MathF.PI / 180f));
			worldStartPoint += worldNormal * m_hole.owner.escala * 0.001f;
			return true;
		}

		protected override void MaxAngleLateralLastPointsOfRanges(out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius)
		{
			MaxAngleLateral1PointsOfRanges(out worldStartPoint, out worldEndPoint, out worldNormal, out worldConePoint, out coneAngle, out worldConeMaxRadius);
		}

		protected override void ProducePoints(List<InternalPoint> puntos)
		{
			for (int i = 0; i < m_cervixCap.bones.Count; i++)
			{
				Transform punto = m_cervixCap.bones[i];
				puntos.Add(new InternalPoint(i)
				{
					punto = punto,
					root = m_cervixCap.root,
					config = m_cervixCap.config
				});
			}
			for (int j = 0; j < m_overCanal.bones.Count; j++)
			{
				Transform punto2 = m_overCanal.bones[j];
				puntos.Add(new InternalPoint(j)
				{
					punto = punto2,
					root = m_overCanal.root,
					config = m_overCanal.config
				});
			}
			ProduceCervixPoints(puntos);
		}

		private void ProduceCervixPoints(List<InternalPoint> puntos)
		{
			puntos.Add(new InternalPoint(0)
			{
				punto = m_cervix,
				root = m_capsule,
				config = cervixPenetrationConfig
			});
			puntos.Add(new InternalPoint(1)
			{
				punto = m_cervixPivot,
				root = m_capsule,
				config = cervixPenetrationConfig
			});
			puntos.Add(new InternalPoint(2)
			{
				punto = m_uterusTip,
				root = m_capsule,
				config = cervixPenetrationConfig
			});
		}

		protected override void ProduceElasticPoints(List<ElasticInternalPoint> puntos)
		{
			HoleInternal.ProduceSetionElasticPoints(puntos, null, m_canal, m_cervixCapRoot, canChangePositionToProyectedPenisPosition: true);
			puntos.Add(new ElasticInternalPoint(0)
			{
				punto = m_cervixCapRoot.bones.First(),
				root = m_cervixCapRoot.root,
				previus = m_canal.bones.Last(),
				next = m_overCanalRoot.bones.First(),
				config = m_cervixCapRoot.config,
				nextSmoothTimeMod = m_cervixCapRoot.nextSmoothTimeMod,
				previusSmoothTimeMod = m_cervixCapRoot.previusSmoothTimeMod,
				rootSmoothTimeMod = m_cervixCapRoot.rootSmoothTimeMod,
				canChangePositionToProyectedPenisPosition = true
			});
			puntos.Add(new ElasticInternalPoint(0)
			{
				punto = m_overCanalRoot.bones.First(),
				root = m_overCanalRoot.root,
				previus = m_cervixCapRoot.bones.First(),
				next = m_overCanalTipBone,
				config = m_overCanalRoot.config,
				nextSmoothTimeMod = m_overCanalRoot.nextSmoothTimeMod,
				previusSmoothTimeMod = m_overCanalRoot.previusSmoothTimeMod,
				rootSmoothTimeMod = m_overCanalRoot.rootSmoothTimeMod,
				canChangePositionToProyectedPenisPosition = true
			});
		}

		protected override void Starting()
		{
			m_cervixCollider = m_cervixPivot.GetComponentNotNull<SphereCollider>();
			m_cervixCollider.isTrigger = true;
			m_cervixCollisionLayerMask = ConfiguracionGlobal.layersStatic.penes.ToLayerMask();
			m_uterusToCervixDefaultDistance = Vector3.Distance(m_root.InverseTransformPoint(m_cervix.position), m_root.InverseTransformPoint(m_uterusTip.position));
			m_localUterusTipPosFromCervix = m_cervix.InverseTransformPoint(m_uterusTip.position);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_cervixCollider != null)
			{
				UnityEngine.Object.Destroy(m_cervixCollider);
			}
			m_cervixCollider = null;
		}

		private void UpdateCervixCollisions(Vector3 cervixDefWPos)
		{
			float num = m_cervixPivot.lossyScale.Escala();
			m_cervixCollider.radius = configCervixCollisions.localColliderRadius;
			InternalPoint internalPoint = m_AllPuntosDicc[m_uterusTip];
			Vector3 b = internalPoint.root.TransformPoint(internalPoint.defaultPositionFromRoot);
			m_cervixPoseWPorCollision = Mathf.Lerp(m_cervixPoseWPorCollision, 1f, Time.fixedDeltaTime * 2f);
			m_cervix.position = Vector3.Lerp(m_cervix.position, cervixDefWPos, Time.fixedDeltaTime * 2f);
			m_uterusTip.position = Vector3.Lerp(m_uterusTip.position, b, Time.fixedDeltaTime * 2f);
			int num2 = 0;
			try
			{
				num2 = Physics.OverlapSphereNonAlloc(m_cervixPivot.position, m_cervixCollider.radius * num, m_overlapingCervixResult, m_cervixCollisionLayerMask, QueryTriggerInteraction.Ignore);
				if (num2 <= 0)
				{
					return;
				}
				Vector3 position = m_cervixCollider.transform.position;
				Quaternion rotation = m_cervixCollider.transform.rotation;
				Vector3 zero = Vector3.zero;
				for (int i = 0; i < num2; i++)
				{
					Collider collider = m_overlapingCervixResult[i];
					Transform transform = collider.transform;
					if (Physics.ComputePenetration(m_cervixCollider, position, rotation, collider, transform.position, transform.rotation, out var direction, out var distance))
					{
						zero += direction.normalized * distance;
					}
				}
				if (zero != Vector3.zero)
				{
					Vector3 forward = m_muscleAbdomen.forward;
					if (Vector3.Dot(zero, forward) > 0f)
					{
						Vector3 vector = Vector3.Project(zero, forward);
						m_cervix.position += vector;
						m_uterusTip.position = m_cervix.TransformPoint(m_localUterusTipPosFromCervix);
					}
				}
			}
			finally
			{
				Array.Clear(m_overlapingCervixResult, 0, num2);
			}
		}

		private void UpdateCervixPosePorDisplacement(Vector3 cervixDefWPos)
		{
			float value = Vector3.Distance(cervixDefWPos, m_cervix.position) / m_worldScale;
			m_cervixPoseWPorCollision = 1f - Mathf.InverseLerp(0f, configCervixCollisions.localDisplacementToReposoPose, value);
		}

		private void UpdateCervixPose()
		{
			Transform capsule = m_capsule;
			InternalPoint internalPoint = m_AllPuntosDicc[m_cervix];
			InternalPoint internalPoint2 = m_AllPuntosDicc[m_cervixPivot];
			internalPoint.ResetRotation();
			internalPoint2.ResetRotation();
			float num = m_cervixPoseModificable.ModificarValor(m_cervixPoseWPorCollision);
			Quaternion quaternion = Quaternion.AngleAxis(configCervixCollisions.reposoPoseAngle * num * 0.5f, -capsule.right);
			m_cervix.rotation = quaternion * m_cervix.rotation;
			m_cervixPivot.rotation = quaternion * m_cervixPivot.rotation;
		}
	}
}
