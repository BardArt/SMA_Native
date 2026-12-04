using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class HoleEntradaHitSkin : EmulatedHitSkin, IHoleHitSkin
	{
		[Serializable]
		public class PhysicsConfig
		{
			[Tooltip("1 para aumento linal 2 para aumento exponencial cuadrado 3 cubico... etc")]
			public float outPower = 2f;

			public float maxDepenetrationVelocity = 4f;

			[Range(0f, 1f)]
			public float puntoMiddle = 0.25f;

			public float radiusInvMod = 1f;
		}

		[Serializable]
		public sealed class Check : SingleSphereProxyHitSkin.SphereCheck
		{
			[SerializeField]
			[ReadOnlyUI]
			private string m_id;

			[SerializeField]
			[ReadOnlyUI]
			private List<float> m_lastPenetrationWeights = new List<float>();

			[SerializeField]
			[ReadOnlyUI]
			private float m_max;

			public float lastPenetrationWeight => m_max;

			public string id => m_id;

			public Check(SphereCollider collider, float offsetEnMetros, string Id)
				: base(collider, offsetEnMetros)
			{
				m_id = Id;
			}

			public void AddPenWeigthDeCollider(float w, Collider col)
			{
				m_lastPenetrationWeights.Add(w);
			}

			public void AfterAllAddPensWeigthDeCollider()
			{
				for (int i = 0; i < m_lastPenetrationWeights.Count; i++)
				{
					m_max = Mathf.Max(m_lastPenetrationWeights[i], m_max);
				}
			}

			public void ResetWeights()
			{
				m_max = 0f;
				m_lastPenetrationWeights.Clear();
			}
		}

		private List<Collider> m_emptyList = new List<Collider>();

		private HashSet<Collider> m_emptySet = new HashSet<Collider>();

		[ReadOnlyUI]
		[SerializeField]
		private List<Check> m_checks = new List<Check>();

		private Dictionary<string, Check> m_checksDicc = new Dictionary<string, Check>();

		[Range(0f, 1f)]
		public float penisDirectionInfluence = 0.9f;

		private IHole m_hole;

		[ReadOnlyUI]
		[SerializeField]
		private SphereCollider m_dummyCollider;

		public PhysicsConfig physicsConfig = new PhysicsConfig();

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
				FemalePenetracionTipo.anus => BodyPartEnum.entradaAnus, 
				FemalePenetracionTipo.vag => BodyPartEnum.entradaVag, 
				FemalePenetracionTipo.facial => BodyPartEnum.entradaBoca, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			if (!hole.isStared)
			{
				throw new NotSupportedException();
			}
			m_hole = hole;
			SphereCollider sphereCollider = m_hole.entrada.CreateChild("HitSkinEntradaDummyCollider").gameObject.AddComponent<SphereCollider>();
			sphereCollider.transform.rotation = Quaternion.LookRotation(m_hole.worldOutHoleDirection, m_hole.worldUpHoleDirection);
			sphereCollider.radius = 0.001f;
			sphereCollider.isTrigger = true;
			sphereCollider.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.ignoreAll;
			m_dummyCollider = sphereCollider;
			UpdateDummyColliderDeEntrada(m_dummyCollider, m_hole, physicsConfig.radiusInvMod);
			Check check = new Check(m_dummyCollider, 0f, m_dummyCollider.name);
			m_checks.Add(check);
			m_checksDicc.Add(check.id, check);
			InitEmulated(bodyPartEnum, hole.fondoPhysics, VisualSkin);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_dummyCollider)
			{
				UnityEngine.Object.Destroy(m_dummyCollider.gameObject);
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			m_doUpdate = m_hole.isPenetrated;
			UpdateDummyColliderDeEntrada(m_dummyCollider, m_hole, physicsConfig.radiusInvMod);
			for (int i = 0; i < m_checks.Count; i++)
			{
				m_checks[i].ResetWeights();
			}
		}

		private static void UpdateDummyColliderDeEntrada(SphereCollider dummy, IHole hole, float radiusInvMod)
		{
			dummy.transform.rotation = Quaternion.LookRotation(hole.worldOutHoleDirection, hole.worldUpHoleDirection);
			float num = 0.010000001f * radiusInvMod;
			float num2 = 0.05f - num;
			dummy.radius = num2 * hole.worldScaleReal / hole.worldHoleScale;
			float num3 = 0.03f * hole.worldScaleReal / hole.worldHoleScale;
			dummy.center = Vector3.forward * num3;
		}

		protected sealed override bool DetectedColliderIsValid(Collider other)
		{
			if (m_hole.isPenetrated && m_hole.IsPenetratedBy(other))
			{
				return m_hole.PenetradoPor().EsPuntaOrLastPart(other);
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
			float distance;
			Vector3 direction;
			bool num = Physics.ComputePenetration(otherCollider, transform2.position, transform2.rotation, sphereCollider, transform.position, transform.rotation, out direction, out distance);
			direction = -direction;
			if (num)
			{
				float num2 = 1f;
				Vector3 worldOutHoleDirection = m_hole.worldOutHoleDirection;
				float num3 = sphereCollider.radius * checker.currentColliderEscala;
				float num4 = MathfExtension.InverseLerpConMedio(0f, num3 * physicsConfig.puntoMiddle, num3, distance).InOutPow(physicsConfig.outPower, physicsConfig.puntoMiddle);
				IPene pene = m_hole.PenetradoPor();
				if (pene != null)
				{
					direction = Vector3.Lerp(direction, (pene.root.position - m_hole.entrada.position).normalized, penisDirectionInfluence).normalized;
				}
				float value = Vector3.Dot(worldOutHoleDirection, emulatedRelativeVelocity);
				float t = MathfExtension.InverseLerpConMedio(-1f, 0f, 1f, value);
				t = MathfExtension.LerpConMedio(0f, 0.333f, 1f, t);
				physicsRelativeVelocity = direction * (physicsConfig.maxDepenetrationVelocity * num4 * num2) * t;
				((Check)checker).AddPenWeigthDeCollider(Mathf.InverseLerp(0f, num3, distance) * num2, otherCollider);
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
