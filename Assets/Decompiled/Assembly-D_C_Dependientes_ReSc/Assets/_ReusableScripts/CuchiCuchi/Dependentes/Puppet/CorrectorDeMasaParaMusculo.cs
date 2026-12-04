using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	[RequireComponent(typeof(PuppetPart))]
	public class CorrectorDeMasaParaMusculo : CustomUpdatedMonobehaviourBase
	{
		public float weigthSumando = 1f;

		public float weigthRestando = 1f;

		private PuppetMusclePropMods m_PuppetMusclePropMods;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		private VolumenChangedBroadCaster m_VolumenChangedBroadCaster;

		private PuppetPart m_parte;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultVolumen;

		[SerializeField]
		private ModificadorDeFloat m_massMod;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetMusclePropMods = GetComponentInParent<PuppetMusclePropMods>();
			if (m_PuppetMusclePropMods == null)
			{
				throw new ArgumentNullException("m_PuppetMusclePropMods", "m_PuppetMusclePropMods null reference.");
			}
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			m_ScaleChangedBroadcaster.AddTarget(base.transform);
			m_VolumenChangedBroadCaster = this.GetComponentNotNull<VolumenChangedBroadCaster>();
			m_parte = GetComponent<PuppetPart>();
			m_parte.onInitiated += M_parte_onInitiated;
		}

		private void M_parte_onInitiated(object obj)
		{
			PuppetMusclePropMods.PropModificables propModificables = m_PuppetMusclePropMods.Obtener(m_parte.muscle);
			if (propModificables == null)
			{
				throw new ArgumentNullException("propModificable", "propModificable null reference.");
			}
			m_massMod = propModificables.modificables.muscleMass.ObtenerModificadorNotNull(this);
			switch (m_VolumenChangedBroadCaster.tipoDeCollider)
			{
			case VolumenChangedBroadCaster.TipoDeCollider.box:
				m_defaultVolumen = ExtendedMonoBehaviour.Volumen((BoxCollider)m_parte.muscle.colliders[0]);
				break;
			case VolumenChangedBroadCaster.TipoDeCollider.sphere:
				m_defaultVolumen = ExtendedMonoBehaviour.Volumen((SphereCollider)m_parte.muscle.colliders[0]);
				break;
			case VolumenChangedBroadCaster.TipoDeCollider.capsule:
				m_defaultVolumen = ExtendedMonoBehaviour.Volumen((CapsuleCollider)m_parte.muscle.colliders[0]);
				break;
			default:
				throw new ArgumentOutOfRangeException(m_VolumenChangedBroadCaster.tipoDeCollider.ToString());
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ScaleChangedBroadcaster.ScaleChanged += M_ScaleChangedBroadcaster_ScaleChanged;
			m_VolumenChangedBroadCaster.volumenChanged += M_VolumenChangedBroadCaster_volumenChanged;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_ScaleChangedBroadcaster.ScaleChanged -= M_ScaleChangedBroadcaster_ScaleChanged;
			m_VolumenChangedBroadCaster.volumenChanged -= M_VolumenChangedBroadCaster_volumenChanged;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_massMod?.TryRemoverDeOwner();
		}

		public void CalculeAndSetMass()
		{
			if (m_parte.isInitiated)
			{
				float num = m_VolumenChangedBroadCaster.tipoDeCollider switch
				{
					VolumenChangedBroadCaster.TipoDeCollider.box => ExtendedMonoBehaviour.Volumen((BoxCollider)m_parte.muscle.colliders[0]), 
					VolumenChangedBroadCaster.TipoDeCollider.sphere => ExtendedMonoBehaviour.Volumen((SphereCollider)m_parte.muscle.colliders[0]), 
					VolumenChangedBroadCaster.TipoDeCollider.capsule => ExtendedMonoBehaviour.Volumen((CapsuleCollider)m_parte.muscle.colliders[0]), 
					_ => throw new ArgumentOutOfRangeException(m_VolumenChangedBroadCaster.tipoDeCollider.ToString()), 
				} / m_defaultVolumen;
				if (num >= 1f)
				{
					m_massMod.valor.valor = Mathf.Lerp(1f, num, weigthSumando);
				}
				else
				{
					m_massMod.valor.valor = Mathf.Lerp(1f, num, weigthRestando);
				}
			}
		}

		private void M_VolumenChangedBroadCaster_volumenChanged(VolumenChangedBroadCaster.TipoDeCollider tipo, Collider collider)
		{
			CalculeAndSetMass();
		}

		private void M_ScaleChangedBroadcaster_ScaleChanged(ScaleChangedBroadcaster.Target target)
		{
			CalculeAndSetMass();
		}
	}
}
