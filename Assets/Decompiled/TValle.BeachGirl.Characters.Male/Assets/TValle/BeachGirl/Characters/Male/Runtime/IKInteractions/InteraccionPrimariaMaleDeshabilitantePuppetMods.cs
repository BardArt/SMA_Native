using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.IKInteractions
{
	[RequireComponent(typeof(Interaccion))]
	public class InteraccionPrimariaMaleDeshabilitantePuppetMods : CustomMonobehaviour
	{
		private Interaccion m_Interaccion;

		private PuppetMusclePropMods m_mods;

		[SerializeField]
		private ModificadorDeFloat m_hipsMinPin;

		[SerializeField]
		private ModificadorDeFloat m_hipsMapping;

		[SerializeField]
		private ModificadorDeFloat m_spineMinPin;

		[SerializeField]
		private ModificadorDeFloat m_spineMapping;

		[SerializeField]
		private ModificadorDeFloat m_chestMinPin;

		[SerializeField]
		private ModificadorDeFloat m_chestMapping;

		[SerializeField]
		private ModificadorDeFloat m_piernaRMinPin;

		[SerializeField]
		private ModificadorDeFloat m_piernaRMapping;

		[SerializeField]
		private ModificadorDeFloat m_piernaLMinPin;

		[SerializeField]
		private ModificadorDeFloat m_piernaLMapping;

		[SerializeField]
		private ModificadorDeFloat m_headMinPin;

		[SerializeField]
		private ModificadorDeFloat m_headMapping;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interaccion.justAntesDeEjecutar += M_Interaccion_justAntesDeEjecutar;
			m_Interaccion.terminada += M_Interaccion_terminada;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Interaccion.justAntesDeEjecutar -= M_Interaccion_justAntesDeEjecutar;
			m_Interaccion.terminada -= M_Interaccion_terminada;
		}

		private void M_Interaccion_justAntesDeEjecutar(Interaccion obj)
		{
			ClearMods();
			m_mods = obj.owner.character.GetComponentInChildren<PuppetMusclePropMods>();
			PuppetMusclePropMods.PropModificables propModificables = m_mods.Obtener(HumanBodyBones.Hips);
			PuppetMusclePropMods.PropModificables propModificables2 = m_mods.Obtener(HumanBodyBones.Spine);
			PuppetMusclePropMods.PropModificables propModificables3 = m_mods.Obtener(HumanBodyBones.Chest);
			PuppetMusclePropMods.PropModificables propModificables4 = m_mods.Obtener(HumanBodyBones.RightUpperLeg);
			PuppetMusclePropMods.PropModificables propModificables5 = m_mods.Obtener(HumanBodyBones.LeftUpperLeg);
			m_mods.Obtener(HumanBodyBones.Neck);
			PuppetMusclePropMods.PropModificables propModificables6 = m_mods.Obtener(HumanBodyBones.Head);
			m_hipsMinPin = propModificables.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_hipsMapping = propModificables.valoresMinimos.mappingWeight.ObtenerModificadorNotNull(this);
			m_spineMinPin = propModificables2.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_spineMapping = propModificables2.valoresMinimos.mappingWeight.ObtenerModificadorNotNull(this);
			m_chestMinPin = propModificables3.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_chestMapping = propModificables3.valoresMinimos.mappingWeight.ObtenerModificadorNotNull(this);
			m_piernaRMinPin = propModificables4.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_piernaRMapping = propModificables4.valoresMinimos.mappingWeight.ObtenerModificadorNotNull(this);
			m_piernaLMinPin = propModificables5.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_piernaLMapping = propModificables5.valoresMinimos.mappingWeight.ObtenerModificadorNotNull(this);
			m_headMinPin = propModificables6.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_headMapping = propModificables6.valoresMinimos.mappingWeight.ObtenerModificadorNotNull(this);
			m_hipsMinPin.valor.valor = 1f;
			m_hipsMapping.valor.valor = 1f;
			m_spineMinPin.valor.valor = 1f;
			m_spineMapping.valor.valor = 1f;
			m_chestMinPin.valor.valor = 1f;
			m_chestMapping.valor.valor = 1f;
			m_piernaRMinPin.valor.valor = 1f;
			m_piernaRMapping.valor.valor = 1f;
			m_piernaLMinPin.valor.valor = 1f;
			m_piernaLMapping.valor.valor = 1f;
			m_headMinPin.valor.valor = 1f;
			m_headMapping.valor.valor = 1f;
		}

		private void M_Interaccion_terminada(Interaccion obj)
		{
			ClearMods();
		}

		private void ClearMods()
		{
			m_hipsMinPin?.TryRemoverDeOwner();
			m_hipsMapping?.TryRemoverDeOwner();
			m_spineMinPin?.TryRemoverDeOwner();
			m_spineMapping?.TryRemoverDeOwner();
			m_chestMinPin?.TryRemoverDeOwner();
			m_chestMapping?.TryRemoverDeOwner();
			m_piernaRMinPin?.TryRemoverDeOwner();
			m_piernaRMapping?.TryRemoverDeOwner();
			m_piernaLMinPin?.TryRemoverDeOwner();
			m_piernaLMapping?.TryRemoverDeOwner();
			m_headMinPin?.TryRemoverDeOwner();
			m_headMapping?.TryRemoverDeOwner();
		}
	}
}
