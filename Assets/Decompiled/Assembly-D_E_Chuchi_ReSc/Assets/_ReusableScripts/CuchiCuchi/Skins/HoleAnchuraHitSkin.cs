using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class HoleAnchuraHitSkin : EmulatedHitSkin, IHoleHitSkin
	{
		[Serializable]
		public class PhysicsConfig
		{
			public float maxDepenetrationVelocity = 3f;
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

		[ReadOnlyUI]
		[SerializeField]
		private Check[] m_checks;

		private List<Collider> m_emptyList = new List<Collider>();

		private HashSet<Collider> m_emptySet = new HashSet<Collider>();

		[ReadOnlyUI]
		[SerializeField]
		private Check m_check;

		[Range(0f, 1f)]
		public float penisDirectionInfluence = 0.1f;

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

		public IHole hole => m_hole;

		public void Init(IHole hole, Skin VisualSkin, FemalePenetracionTipo tipo)
		{
			if (hole == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			BodyPartEnum bodyPartEnum = tipo switch
			{
				FemalePenetracionTipo.anus => BodyPartEnum.anchoAnus, 
				FemalePenetracionTipo.vag => BodyPartEnum.anchoVag, 
				FemalePenetracionTipo.facial => BodyPartEnum.anchoBoca, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			if (!hole.isStared)
			{
				throw new NotSupportedException();
			}
			m_hole = hole;
			SphereCollider sphereCollider = m_hole.entrada.CreateChild("HitSkinAnchuraDummyCollider").gameObject.AddComponent<SphereCollider>();
			sphereCollider.radius = 0.001f;
			sphereCollider.isTrigger = true;
			sphereCollider.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.ignoreAll;
			m_dummyCollider = sphereCollider;
			sphereCollider.enabled = false;
			UpdateDummyCollider(m_dummyCollider, m_hole);
			m_check = new Check(m_dummyCollider, 0f, m_dummyCollider.name);
			m_checks = new Check[1] { m_check };
			InitEmulated(bodyPartEnum, hole.entrada, VisualSkin);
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
			UpdateDummyCollider(m_dummyCollider, m_hole);
			m_check.ResetWeights();
		}

		private static void UpdateDummyCollider(SphereCollider col, IHole hole)
		{
			Transform transform = col.transform;
			transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			transform.localScale = Vector3.one;
			Transform transform2 = (hole.tieneInternals ? hole.internals.root : hole.entrada);
			float anchuraVirtualUnClampWeigth = hole.anchuraVirtualUnClampWeigth;
			if (anchuraVirtualUnClampWeigth < 0.85f)
			{
				col.enabled = false;
				return;
			}
			if (!col.enabled)
			{
				col.enabled = true;
			}
			float num = hole.maxAnchuraVirtualLocal * 0.5f;
			float profundidadInternalsLocalActual = hole.profundidadInternalsLocalActual;
			float num2 = profundidadInternalsLocalActual + num + 0.001f;
			Vector3 obj = (hole.isPenetrated ? transform2.InverseTransformDirection(hole.PenetradoPor().tipPhysics.forward) : (-Vector3.forward));
			Vector3 a = obj * num2;
			Vector3 b = obj * profundidadInternalsLocalActual;
			float t = Mathf.InverseLerp(0.85f, 1.15f, anchuraVirtualUnClampWeigth);
			Vector3 position = Vector3.Lerp(a, b, t);
			col.radius = num * hole.worldScaleReal / hole.worldHoleScale;
			col.center = transform.InverseTransformPoint(transform2.TransformPoint(position));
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
				float num = 1f;
				IPene pene = m_hole.PenetradoPor();
				if (pene != null)
				{
					direction = Vector3.Lerp(direction, -(m_hole.entrada.position - pene.root.position).normalized, penisDirectionInfluence).normalized;
					num = Mathf.InverseLerp(0f, 0.25f, pene.penetratingLengthMod.InPow(2f));
				}
				Vector3 worldOutHoleDirection = m_hole.worldOutHoleDirection;
				float num2 = Vector3.Dot(worldOutHoleDirection, direction);
				float b = sphereCollider.radius * checker.currentColliderEscala;
				float num3 = 1f;
				if (num2 <= 0f)
				{
					physicsRelativeVelocity = -worldOutHoleDirection * (physicsConfig.maxDepenetrationVelocity * num);
				}
				else
				{
					num3 = Mathf.InverseLerp(0f, b, distance).InPow(2f);
					physicsRelativeVelocity = -direction * (physicsConfig.maxDepenetrationVelocity * num3 * num);
				}
				((Check)checker).AddPenWeigthDeCollider(Mathf.InverseLerp(0f, b, distance) * num3 * num, otherCollider);
			}
			return true;
		}

		protected override void AfterProcesarCheckeo()
		{
			m_check.AfterAllAddPensWeigthDeCollider();
		}
	}
}
