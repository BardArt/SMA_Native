using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets._ReusableScripts;
using UnityEngine;

namespace Assets.TValle.IU.Inputs.Runtime.Modales.Globales
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class DisablePlayerInputsOnGenericPanel : CustomMonobehaviour
	{
		private GenericUserPanelBase m_Panel;

		[SerializeField]
		private ModificadorDeBool m_inputMod;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Panel = GetComponent<GenericUserPanelBase>();
			if ((UnityEngine.Object)(object)m_Panel == null)
			{
				throw new ArgumentNullException("m_Panel", "m_Panel null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<PlayerInputProxy>.IsInScene)
			{
				m_inputMod = Singleton<PlayerInputProxy>.instance.activoModificableOverallAND.ObtenerModificadorNotNull(this);
			}
			m_Panel.showed += M_Panel_showed;
			m_Panel.hided += M_Panel_hided;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_inputMod?.TryRemoverDeOwner();
			m_inputMod = null;
			if ((UnityEngine.Object)(object)m_Panel != null)
			{
				m_Panel.showed -= M_Panel_showed;
				m_Panel.hided -= M_Panel_hided;
			}
		}

		private void M_Panel_hided(GenericUserPanelBase obj)
		{
			if (m_inputMod != null)
			{
				m_inputMod.valor.valor = true;
			}
		}

		private void M_Panel_showed(GenericUserPanelBase obj)
		{
			if (m_inputMod != null)
			{
				m_inputMod.valor.valor = false;
			}
		}
	}
}
