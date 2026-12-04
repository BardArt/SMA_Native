using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Volumenes;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	[RequireComponent(typeof(PuppetPart))]
	public class PuppetPartMainColliderVolumer : CustomUpdatedMonobehaviourBase, IModificableDeVolumenDeMusculo
	{
		public bool fixScala;

		private PuppetPart m_PuppetPart;

		[SerializeField]
		private BoxModificable m_BoxModificable;

		[SerializeField]
		private SphereModificable m_SphereModificable;

		[SerializeField]
		private CapsuleModificable m_CapsuleModificable;

		private TipoDeCollider m_Tipo;

		private Collider m_mainCollider;

		private Muscle m_muscle;

		public override int updateEvent1Index => 1;

		public override int updateEvent2Index => 7;

		public BoxModificable boxModificable => m_BoxModificable;

		public SphereModificable sphereModificable => m_SphereModificable;

		public CapsuleModificable capsuleModificable => m_CapsuleModificable;

		public TipoDeCollider tipo => m_Tipo;

		public Muscle muscle => m_PuppetPart.muscle;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetPart = GetComponent<PuppetPart>();
			if (!m_PuppetPart.isStared)
			{
				m_PuppetPart.stared += M_PuppetPart_stared;
			}
			else
			{
				M_PuppetPart_stared(m_PuppetPart);
			}
			SetManualStart();
		}

		private void M_PuppetPart_stared(object obj)
		{
			m_mainCollider = m_PuppetPart.muscle.colliders[0];
			if (m_mainCollider == null)
			{
				throw new ArgumentNullException("m_mainCollider", "m_mainCollider null reference.");
			}
			if (m_mainCollider is CapsuleCollider)
			{
				m_Tipo = TipoDeCollider.capsule;
				m_CapsuleModificable = new CapsuleModificable(m_mainCollider as CapsuleCollider);
			}
			else if (m_mainCollider is BoxCollider)
			{
				m_Tipo = TipoDeCollider.box;
				m_BoxModificable = new BoxModificable(m_mainCollider as BoxCollider);
			}
			else
			{
				if (!(m_mainCollider is CapsuleCollider))
				{
					throw new NotSupportedException();
				}
				m_Tipo = TipoDeCollider.sphere;
				m_SphereModificable = new SphereModificable(m_mainCollider as SphereCollider);
			}
			ManualStart();
		}

		public void Fix()
		{
			switch (m_Tipo)
			{
			case TipoDeCollider.sphere:
				m_SphereModificable.Fix();
				break;
			case TipoDeCollider.capsule:
				m_CapsuleModificable.Fix();
				break;
			case TipoDeCollider.box:
				m_BoxModificable.Fix();
				break;
			default:
				throw new ArgumentOutOfRangeException(m_Tipo.ToString());
			}
		}

		public void Actualziar()
		{
			switch (m_Tipo)
			{
			case TipoDeCollider.sphere:
				m_SphereModificable.Actualizar();
				break;
			case TipoDeCollider.capsule:
				m_CapsuleModificable.Actualizar();
				break;
			case TipoDeCollider.box:
				m_BoxModificable.Actualizar();
				break;
			default:
				throw new ArgumentOutOfRangeException(m_Tipo.ToString());
			}
		}

		public override void OnUpdateEvent1()
		{
			if (fixScala)
			{
				Fix();
			}
		}

		public override void OnUpdateEvent2()
		{
			Actualziar();
		}
	}
}
