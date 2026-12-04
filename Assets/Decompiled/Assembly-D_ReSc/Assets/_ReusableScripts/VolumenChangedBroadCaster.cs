using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[RequireComponent(typeof(Collider))]
	public class VolumenChangedBroadCaster : CustomUpdatedMonobehaviourBase
	{
		public delegate void VolumenChangedHandler(TipoDeCollider tipo, Collider collider);

		public enum TipoDeCollider
		{
			box,
			sphere,
			capsule
		}

		protected struct Sphere
		{
			public float radius;

			public void SaveChanged(SphereCollider col)
			{
				radius = col.radius;
			}

			public bool IsChanged(SphereCollider col)
			{
				return radius != col.radius;
			}
		}

		protected struct Box
		{
			public Vector3 size;

			public void SaveChanged(BoxCollider col)
			{
				size = col.size;
			}

			public bool IsChanged(BoxCollider col)
			{
				Vector3 vector = col.size;
				if (size.x == vector.x && size.y == vector.y)
				{
					return size.z != vector.z;
				}
				return true;
			}
		}

		protected struct Capsule
		{
			public float radius;

			public float altura;

			public void SaveChanged(CapsuleCollider col)
			{
				radius = col.radius;
				altura = col.height;
			}

			public bool IsChanged(CapsuleCollider col)
			{
				if (radius == col.radius)
				{
					return altura != col.height;
				}
				return true;
			}
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent;

		[SerializeField]
		[ReadOnlyUI]
		private TipoDeCollider m_TipoDeCollider;

		private Collider m_collider;

		private Sphere m_EstadoSphere;

		private Box m_EstadoBox;

		private Capsule m_EstadoCapsule;

		public GlobalUpdater.UpdateType updateEvent
		{
			get
			{
				return m_UpdateEvent;
			}
			set
			{
				m_UpdateEvent = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		public TipoDeCollider tipoDeCollider => m_TipoDeCollider;

		public event VolumenChangedHandler volumenChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_collider = GetComponent<Collider>();
			if (m_collider == null)
			{
				throw new ArgumentNullException("m_collider", "m_collider null reference.");
			}
			m_TipoDeCollider = GetTipo(m_collider);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			SaveChanged();
		}

		private void SaveChanged()
		{
			switch (m_TipoDeCollider)
			{
			case TipoDeCollider.box:
				m_EstadoBox.SaveChanged((BoxCollider)m_collider);
				break;
			case TipoDeCollider.sphere:
				m_EstadoSphere.SaveChanged((SphereCollider)m_collider);
				break;
			case TipoDeCollider.capsule:
				m_EstadoCapsule.SaveChanged((CapsuleCollider)m_collider);
				break;
			default:
				throw new ArgumentOutOfRangeException(m_TipoDeCollider.ToString());
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			if (m_TipoDeCollider switch
			{
				TipoDeCollider.box => m_EstadoBox.IsChanged((BoxCollider)m_collider), 
				TipoDeCollider.sphere => m_EstadoSphere.IsChanged((SphereCollider)m_collider), 
				TipoDeCollider.capsule => m_EstadoCapsule.IsChanged((CapsuleCollider)m_collider), 
				_ => throw new ArgumentOutOfRangeException(m_TipoDeCollider.ToString()), 
			})
			{
				OnVolumenChanged();
				SaveChanged();
			}
		}

		protected void OnVolumenChanged()
		{
			this.volumenChanged?.Invoke(m_TipoDeCollider, m_collider);
		}

		private static TipoDeCollider GetTipo(Collider col)
		{
			if (col is BoxCollider)
			{
				return TipoDeCollider.box;
			}
			if (col is CapsuleCollider)
			{
				return TipoDeCollider.capsule;
			}
			if (col is SphereCollider)
			{
				return TipoDeCollider.sphere;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
