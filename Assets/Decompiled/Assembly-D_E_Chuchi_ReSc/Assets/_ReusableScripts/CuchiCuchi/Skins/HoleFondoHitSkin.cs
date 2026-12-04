using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class HoleFondoHitSkin : EmulatedHitSkin, IHoleHitSkin
	{
		[Serializable]
		public class PhysicsConfig
		{
			[Tooltip("1 para aumento linal 2 para aumento exponencial cuadrado 3 cubico... etc")]
			public float outPower = 2f;

			public float maxDepenetrationVelocity = 4f;

			[Range(0f, 1f)]
			public float puntoMiddle = 0.25f;

			public float radiusInvMod = 3f;

			public float hardPointsResistenciaOutPower = 3f;
		}

		[Serializable]
		public sealed class Check : SingleSphereProxyHitSkin.SphereCheck
		{
			[SerializeField]
			[ReadOnlyUI]
			private string m_id;

			[SerializeField]
			[ReadOnlyUI]
			private List<float> m_lastPenetrationWeightsSpacial = new List<float>();

			[SerializeField]
			[ReadOnlyUI]
			private List<float> m_lastPenetrationWeightsResistente = new List<float>();

			[SerializeField]
			[ReadOnlyUI]
			private float m_maxPenSpacial;

			[SerializeField]
			[ReadOnlyUI]
			private float m_maxPenConResistencia;

			public float lastPenetrationWeightSpacial => m_maxPenSpacial;

			public float lastPenetrationWeightResistente => m_maxPenConResistencia;

			public string id => m_id;

			public Check(SphereCollider collider, float offsetEnMetros, string Id)
				: base(collider, offsetEnMetros)
			{
				m_id = Id;
			}

			public void AddPenWeigthDeCollider(float wSpacial, float wResistente, Collider col)
			{
				m_lastPenetrationWeightsSpacial.Add(wSpacial);
				m_lastPenetrationWeightsResistente.Add(wResistente);
			}

			public void AfterAllAddPensWeigthDeCollider()
			{
				for (int i = 0; i < m_lastPenetrationWeightsSpacial.Count; i++)
				{
					m_maxPenSpacial = Mathf.Max(m_lastPenetrationWeightsSpacial[i], m_maxPenSpacial);
				}
				for (int j = 0; j < m_lastPenetrationWeightsResistente.Count; j++)
				{
					m_maxPenConResistencia = Mathf.Max(m_lastPenetrationWeightsResistente[j], m_maxPenConResistencia);
				}
			}

			public void ResetWeights()
			{
				m_maxPenSpacial = (m_maxPenConResistencia = 0f);
				m_lastPenetrationWeightsSpacial.Clear();
				m_lastPenetrationWeightsResistente.Clear();
			}
		}

		public const string mainFondoCheckID = "MainFondo";

		private List<Collider> m_emptyList = new List<Collider>();

		private HashSet<Collider> m_emptySet = new HashSet<Collider>();

		[ReadOnlyUI]
		[SerializeField]
		private List<Check> m_checks = new List<Check>();

		private Dictionary<string, Check> m_checksDicc = new Dictionary<string, Check>();

		[Range(0f, 1f)]
		public float penisDirectionInfluence = 0.1f;

		private IHole m_hole;

		[ReadOnlyUI]
		[SerializeField]
		private List<SphereCollider> m_dummyColliders = new List<SphereCollider>();

		public PhysicsConfig physicsConfig = new PhysicsConfig();

		private Dictionary<SphereCollider, HoleVirtualHardPoint> m_hardPointDeDummyCollider = new Dictionary<SphereCollider, HoleVirtualHardPoint>();

		public sealed override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.beforeFixedUpdates1;

		public override Side side => Side.none;

		public override List<Collider> skinColliders => m_emptyList;

		public override HashSet<Collider> skinCollidersSet => m_emptySet;

		public override Rigidbody rigid => null;

		public IReadOnlyList<Check> checksDeCollisiones => m_checks;

		public IReadOnlyDictionary<string, Check> checksDeCollisionesDicc => m_checksDicc;

		public IHole hole => m_hole;

		public void Init(IHole hole, Skin VisualSkin, FemalePenetracionTipo tipo)
		{
			if (hole == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			BodyPartEnum bodyPartEnum = tipo switch
			{
				FemalePenetracionTipo.anus => BodyPartEnum.fondoAnus, 
				FemalePenetracionTipo.vag => BodyPartEnum.fondoVag, 
				FemalePenetracionTipo.facial => BodyPartEnum.fondoBoca, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			if (!hole.isStared)
			{
				throw new NotSupportedException();
			}
			m_hole = hole;
			SphereCollider sphereCollider = m_hole.fondoPhysics.CreateChild("MainFondo").gameObject.AddComponent<SphereCollider>();
			sphereCollider.transform.localPosition = m_hole.fondoPhysics.InverseTransformDirection(m_hole.worldOutHoleDirection).normalized * -0.01f;
			sphereCollider.radius = 0.001f;
			sphereCollider.isTrigger = true;
			sphereCollider.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.ignoreAll;
			m_dummyColliders.Add(sphereCollider);
			for (int i = 0; i < hole.hardPointsList.Count; i++)
			{
				HoleVirtualHardPoint holeVirtualHardPoint = hole.hardPointsList[i];
				SphereCollider sphereCollider2 = m_hole.entrada.CreateChild(holeVirtualHardPoint.id).gameObject.AddComponent<SphereCollider>();
				sphereCollider2.radius = 0.001f;
				sphereCollider2.isTrigger = true;
				sphereCollider2.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.ignoreAll;
				m_dummyColliders.Add(sphereCollider2);
				m_hardPointDeDummyCollider.Add(sphereCollider2, holeVirtualHardPoint);
			}
			UpdateDummyColliderDeFondo(m_dummyColliders[0], m_hole, physicsConfig.radiusInvMod);
			for (int j = 1; j < m_dummyColliders.Count; j++)
			{
				HoleVirtualHardPoint holeVirtualHardPoint2 = hole.hardPointsList[j - 1];
				UpdateDummyCollider(m_dummyColliders[j], holeVirtualHardPoint2.GetWorldProfundidad(m_hole.worldScaleReal), m_hole, holeVirtualHardPoint2.GetLocalRadiusFromHole(m_hole.worldScaleReal, m_hole.worldHoleScale), physicsConfig.puntoMiddle);
			}
			for (int k = 0; k < m_dummyColliders.Count; k++)
			{
				SphereCollider sphereCollider3 = m_dummyColliders[k];
				Check check = new Check(sphereCollider3, 0f, sphereCollider3.name);
				m_checks.Add(check);
				m_checksDicc.Add(check.id, check);
			}
			InitEmulated(bodyPartEnum, hole.fondoPhysics, VisualSkin);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			for (int i = 0; i < m_dummyColliders.Count; i++)
			{
				SphereCollider sphereCollider = m_dummyColliders[i];
				if ((bool)sphereCollider)
				{
					UnityEngine.Object.Destroy(sphereCollider.gameObject);
				}
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			m_doUpdate = m_hole.isPenetrated;
			UpdateDummyColliderDeFondo(m_dummyColliders[0], m_hole, physicsConfig.radiusInvMod);
			for (int i = 1; i < m_dummyColliders.Count; i++)
			{
				HoleVirtualHardPoint holeVirtualHardPoint = hole.hardPointsList[i - 1];
				UpdateDummyCollider(m_dummyColliders[i], holeVirtualHardPoint.GetWorldProfundidad(m_hole.worldScaleReal), m_hole, holeVirtualHardPoint.GetLocalRadiusFromHole(m_hole.worldScaleReal, m_hole.worldHoleScale), physicsConfig.puntoMiddle);
			}
			for (int j = 0; j < m_checks.Count; j++)
			{
				m_checks[j].ResetWeights();
			}
		}

		private static void UpdateDummyCollider(SphereCollider col, float profundidadGlobal, IHole hole, float radiusLocalDesdeHole, float puntoMiddle)
		{
			Vector3 vector = (hole.isPenetrated ? (-hole.PenetradoPor().tipPhysics.forward) : hole.worldOutHoleDirection);
			col.transform.position = hole.entrada.position - vector * profundidadGlobal;
			col.center = Vector3.zero;
			col.radius = radiusLocalDesdeHole * (1f + puntoMiddle);
		}

		private static void UpdateDummyColliderDeFondo(SphereCollider dummy, IHole hole, float radiusInvMod)
		{
			Vector3 vector = (hole.isPenetrated ? (-hole.PenetradoPor().tipPhysics.forward) : hole.worldOutHoleDirection);
			float num = hole.maxProfundidadPhysicsLocal * hole.worldScaleReal;
			dummy.transform.position = hole.entrada.position - vector * num;
			dummy.center = Vector3.zero;
			float maxProfundidadPhysicsLocal = hole.maxProfundidadPhysicsLocal;
			float num2 = maxProfundidadPhysicsLocal * 0.2f * radiusInvMod;
			float num3 = maxProfundidadPhysicsLocal - num2;
			dummy.radius = num3 * hole.worldScaleReal / hole.worldHoleScale;
		}

		protected sealed override bool DetectedColliderIsValid(Collider other)
		{
			if (m_hole.isPenetrated)
			{
				return m_hole.IsPenetratedBy(other);
			}
			return false;
		}

		protected sealed override IReadOnlyList<ColliderCheckerBase> ObtenerChecks()
		{
			return m_checks;
		}

		protected sealed override QueryTriggerInteraction ObtenerQueryTriggerInteraction()
		{
			return QueryTriggerInteraction.Collide;
		}

		protected sealed override int ObtenerLayersDeCasteo()
		{
			return MapaSingleton<ConfiguracionGlobal>.instance.layers.penes.ToLayerMask();
		}

		protected sealed override bool UsaPhysicsRelativeVelocity(IColisionEmuladaData data, ColliderCheckerBase checker, RaycastHit hit, Vector3 emulatedRelativeVelocity, out Vector3 physicsRelativeVelocity)
		{
			physicsRelativeVelocity = emulatedRelativeVelocity;
			SphereCollider sphereCollider = (SphereCollider)data.ownCollider;
			Collider otherCollider = data.otherCollider;
			Transform transform = sphereCollider.transform;
			Transform transform2 = otherCollider.transform;
			if (Physics.ComputePenetration(otherCollider, transform2.position, transform2.rotation, sphereCollider, transform.position, transform.rotation, out var direction, out var distance))
			{
				bool flag = true;
				float num = 1f;
				if (m_hardPointDeDummyCollider.TryGetValue(sphereCollider, out var value))
				{
					flag = false;
					num = value.resistenciaMod.OutPow(physicsConfig.hardPointsResistenciaOutPower);
				}
				Vector3 worldOutHoleDirection = m_hole.worldOutHoleDirection;
				float num2 = sphereCollider.radius * checker.currentColliderEscala;
				float num3 = MathfExtension.InverseLerpConMedio(0f, num2 * physicsConfig.puntoMiddle, num2, distance).InOutPow(physicsConfig.outPower, physicsConfig.puntoMiddle);
				IPene pene = m_hole.PenetradoPor();
				if (pene != null)
				{
					direction = Vector3.Lerp(direction, -(m_hole.entrada.position - pene.root.position).normalized, penisDirectionInfluence).normalized;
				}
				if (Vector3.Dot(worldOutHoleDirection, direction) <= 0f)
				{
					if (flag)
					{
						num3 = 1f;
					}
					physicsRelativeVelocity = -worldOutHoleDirection * (physicsConfig.maxDepenetrationVelocity * num3 * num);
				}
				else
				{
					physicsRelativeVelocity = -direction * (physicsConfig.maxDepenetrationVelocity * num3 * num);
				}
				float num4 = Mathf.InverseLerp(0f, num2, distance);
				((Check)checker).AddPenWeigthDeCollider(num4, num4 * num, otherCollider);
			}
			return true;
		}

		protected override void AfterProcesarCheckeo()
		{
			for (int i = 0; i < m_checks.Count; i++)
			{
				m_checks[i].AfterAllAddPensWeigthDeCollider();
			}
		}
	}
}
