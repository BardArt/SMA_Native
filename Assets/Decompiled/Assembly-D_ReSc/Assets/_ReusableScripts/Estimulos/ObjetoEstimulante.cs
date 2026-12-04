using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Estimulos
{
	public abstract class ObjetoEstimulante : CustomMonobehaviour
	{
		public enum Tipo
		{
			none,
			rigid,
			collider
		}

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastTimeUsed = float.MinValue;

		[ReadOnlyUI]
		[SerializeField]
		private Tipo m_tipo;

		[ReadOnlyUI]
		[SerializeField]
		private Rigidbody m_rigid;

		[ReadOnlyUI]
		[SerializeField]
		private ICharacterRoot m_characterRoot;

		[ReadOnlyUI]
		[SerializeField]
		private Collider[] m_colliders;

		public Tipo tipo => m_tipo;

		public Rigidbody rigid => m_rigid;

		public ICharacterRoot characterRoot => m_characterRoot;

		[Obsolete("un tocante objeto puede tener muchos colliders", true)]
		public Collider collider => null;

		public IReadOnlyList<Collider> colliders => m_colliders;

		public float lastTimeUsed => m_lastTimeUsed;

		public virtual void Init()
		{
			m_characterRoot = null;
			m_colliders = null;
			m_rigid = null;
			m_characterRoot = GetComponentInParent<ICharacterRoot>();
			m_rigid = GetComponentInParent<Rigidbody>();
			if (m_rigid != null)
			{
				m_tipo = Tipo.rigid;
				return;
			}
			m_colliders = GetComponentsInChildren<Collider>();
			if (m_colliders.Length != 0)
			{
				m_tipo = Tipo.collider;
			}
			else
			{
				m_tipo = Tipo.none;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Init();
		}

		public virtual void OnUsado()
		{
			m_lastTimeUsed = Time.time;
		}
	}
}
