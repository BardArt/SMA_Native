using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises
{
	public class PenisPointCollider : BodyPartCollider, IPeneParteCollider
	{
		private CapsuleCollider m_collider;

		private PenisLinearChain m_chain;

		private Penetrador m_penetrator;

		private HashSet<Collider> m_misColliders;

		[ReadOnlyUI]
		[SerializeField]
		private float m_initialHeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_initialRadius;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_initialCenter;

		[ReadOnlyUI]
		[SerializeField]
		private float m_Height;

		[ReadOnlyUI]
		[SerializeField]
		private float m_Radius;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_Center;

		public ModificableDeFloat modificableDeAncho = new ModificableDeFloat(1f);

		public ModificableDeFloat modificableDeAlto = new ModificableDeFloat(1f);

		private ForcedFixedUpdateId m_physicsFrameId_WorldTipPos;

		private ForcedFixedUpdateId m_physicsFrameId_WorldBasePos;

		private Vector3 m_LastWorldTipPos;

		private Vector3 m_LastWorldBasePos;

		private CoroutineCapsule m_updateAnchoCoroutine;

		private bool m_forceUpdateCollider = true;

		public CapsuleCollider mainCollider => m_collider;

		public bool isTrigger
		{
			get
			{
				return m_collider.isTrigger;
			}
			set
			{
				m_collider.isTrigger = value;
			}
		}

		protected override HashSet<Collider> misColliders => m_misColliders;

		public override float contactOffset => 0.001f;

		public float height => m_Height;

		public float radius => m_Radius;

		public float worldRadius => m_Radius * m_penetrator.worldScale;

		public float worldHeight => m_Height * m_penetrator.worldScale;

		public Vector3 center => m_Center;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_updateAnchoCoroutine = new CoroutineCapsule(this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = false
			});
			m_updateAnchoCoroutine.Start(CheckAnchoChanged());
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				m_forceUpdateCollider = true;
				if (m_chain != null && m_collider != null)
				{
					IgnorarCollisiones();
				}
			}
		}

		private IEnumerator CheckAnchoChanged()
		{
			yield return new WaitForSeconds(0.2f * UnityEngine.Random.Range(0.9f, 1.1f));
			while (true)
			{
				UpdateSize(m_forceUpdateCollider);
				m_forceUpdateCollider = false;
				yield return null;
			}
		}

		public void UpdateSize(bool forceUpdateOnOwner)
		{
			bool flag = false;
			float num = modificableDeAncho.ModificarValor(m_initialRadius);
			if (num != m_Radius)
			{
				float num2 = (m_collider.radius = num);
				m_Radius = num2;
				flag = true;
			}
			float num4 = modificableDeAlto.ModificarValor(m_initialHeight);
			if (num4 != m_Height)
			{
				float num2 = (m_collider.height = num4);
				m_Height = num2;
				flag = true;
			}
			if (forceUpdateOnOwner && flag)
			{
				m_penetrator.FlagUpdateSizesData();
			}
		}

		public void IgnorarCollisiones()
		{
			if (m_chain.ignorarCollsiionesEntrePuntos)
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(m_collider, m_chain.currentChildColliders);
			}
			if (m_chain.ignorarCollsiionesConPadres)
			{
				ExtendedMonoBehaviour.IgnorarCollisiones(m_collider, m_chain.currentParentColliders);
			}
			ExtendedMonoBehaviour.IgnorarCollisiones(m_collider, m_chain.collidersParaIgnorar);
		}

		private void UpdateInitials()
		{
			m_Radius = (m_initialRadius = m_collider.radius);
			m_Height = (m_initialHeight = m_collider.height);
			m_Center = (m_initialCenter = m_collider.center);
		}

		public Vector3 GetLastColliderTipWorldPosition()
		{
			if (m_physicsFrameId_WorldTipPos.IsCurrent())
			{
				return m_LastWorldTipPos;
			}
			m_physicsFrameId_WorldTipPos = ForcedFixedUpdateId.current;
			m_LastWorldTipPos = ColliderTipWorldPosition();
			return m_LastWorldTipPos;
		}

		public Vector3 GetLastColliderBaseWorldPosition()
		{
			if (m_physicsFrameId_WorldBasePos.IsCurrent())
			{
				return m_LastWorldBasePos;
			}
			m_physicsFrameId_WorldBasePos = ForcedFixedUpdateId.current;
			m_LastWorldBasePos = ColliderInitialWorldPosition();
			return m_LastWorldBasePos;
		}

		public Vector3 ColliderTipWorldPosition()
		{
			return base.transform.TransformPoint(ColliderTipLocalPosition());
		}

		public Vector3 ColliderInitialWorldPosition()
		{
			return base.transform.TransformPoint(ColliderInitialLocalPosition());
		}

		public Vector3 ColliderInitialLocalPosition()
		{
			if (m_collider.direction != 2)
			{
				throw new NotImplementedException();
			}
			if (radius * 2f > height)
			{
				return -Vector3.forward * radius + center;
			}
			return -Vector3.forward * (height / 2f) + center;
		}

		public Vector3 ColliderTipLocalPosition()
		{
			if (m_collider.direction != 2)
			{
				throw new NotImplementedException();
			}
			if (radius * 2f > height)
			{
				return Vector3.forward * radius + center;
			}
			return Vector3.forward * (height / 2f) + center;
		}

		public void Crear(PenisLinearChain chain, Transform target, int direction)
		{
			float magnitude = base.transform.InverseTransformPoint(target.position).magnitude;
			CrearPene(chain, magnitude * 3f, magnitude, direction);
		}

		private void CrearPene(PenisLinearChain chain, float localLargo, float localRadius, int direction)
		{
			m_collider = base.gameObject.AddComponent<CapsuleCollider>();
			m_collider.direction = direction;
			switch (direction)
			{
			case 0:
				m_collider.center = new Vector3(localLargo * (1f / 6f), 0f, 0f);
				break;
			case 1:
				m_collider.center = new Vector3(0f, localLargo * (1f / 6f), 0f);
				break;
			case 2:
				m_collider.center = new Vector3(0f, 0f, localLargo * (1f / 6f));
				break;
			default:
				throw new ArgumentOutOfRangeException(direction.ToString());
			}
			m_collider.radius = localRadius;
			m_collider.height = localLargo;
			UpdateInitials();
			m_chain = chain;
			m_penetrator = chain.GetComponent<Penetrador>();
			if (m_penetrator == null)
			{
				throw new ArgumentNullException("m_penetrator", "m_penetrator null reference.");
			}
			IgnorarCollisiones();
			OnCreado();
		}

		public void Crear(PenisLinearChain chain, float localLargo, float localRadius, int direction)
		{
			m_collider = base.gameObject.AddComponent<CapsuleCollider>();
			m_collider.direction = direction;
			switch (direction)
			{
			case 0:
				m_collider.center = new Vector3(localLargo * 0.5f, 0f, 0f);
				break;
			case 1:
				m_collider.center = new Vector3(0f, localLargo * 0.5f, 0f);
				break;
			case 2:
				m_collider.center = new Vector3(0f, 0f, localLargo * 0.5f);
				break;
			default:
				throw new ArgumentOutOfRangeException(direction.ToString());
			}
			m_collider.radius = localRadius;
			m_collider.height = localLargo + localRadius * 2f;
			UpdateInitials();
			m_chain = chain;
			m_penetrator = chain.GetComponent<Penetrador>();
			if (m_penetrator == null)
			{
				throw new ArgumentNullException("m_penetrator", "m_penetrator null reference.");
			}
			IgnorarCollisiones();
			OnCreado();
		}

		public void Crear(PenisLinearChain chain, PenisPointCollider last, int direction)
		{
			m_collider = base.gameObject.AddComponent<CapsuleCollider>();
			m_collider.direction = direction;
			switch (direction)
			{
			case 0:
				m_collider.center = new Vector3(last.m_collider.center.z, 0f, 0f);
				break;
			case 1:
				m_collider.center = new Vector3(0f, last.m_collider.center.z, 0f);
				break;
			case 2:
				m_collider.center = new Vector3(0f, 0f, last.m_collider.center.z);
				break;
			default:
				throw new ArgumentOutOfRangeException(direction.ToString());
			}
			m_collider.radius = last.m_collider.radius;
			m_collider.height = last.m_collider.height;
			UpdateInitials();
			m_chain = chain;
			m_penetrator = chain.GetComponent<Penetrador>();
			if (m_penetrator == null)
			{
				throw new ArgumentNullException("m_penetrator", "m_penetrator null reference.");
			}
			IgnorarCollisiones();
			OnCreado();
		}

		public void CrearCopiando(PenisLinearChain chain, PenisPointCollider toCopy)
		{
			m_collider = ExtendedMonoBehaviour.CopyCollider(base.gameObject, toCopy.m_collider);
			UpdateInitials();
			m_chain = chain;
			m_penetrator = chain.GetComponent<Penetrador>();
			if (m_penetrator == null)
			{
				throw new ArgumentNullException("m_penetrator", "m_penetrator null reference.");
			}
			IgnorarCollisiones();
			OnCreado();
		}

		protected void OnCreado()
		{
			m_misColliders = new HashSet<Collider> { m_collider };
			initColliders();
		}
	}
}
