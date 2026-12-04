using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Modales.Abstracts;
using Assets._ReusableScripts;
using UnityEngine;

namespace Assets.TValle.IU.Inputs.Runtime.Modales.Globales
{
	[RequireComponent(typeof(IModalWindow))]
	public class DisablePlayerInputsOnModalWindow : CustomMonobehaviour
	{
		private IModalWindow m_IModalWindow;

		[SerializeField]
		private ModificadorDeBool m_inputMod;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IModalWindow = GetComponent<IModalWindow>();
			if (m_IModalWindow == null)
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
			m_IModalWindow.showingStateChanged += M_IModalWindow_showingStateChanged;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_inputMod?.TryRemoverDeOwner();
			m_inputMod = null;
			if (m_IModalWindow != null)
			{
				m_IModalWindow.showingStateChanged -= M_IModalWindow_showingStateChanged;
			}
		}

		private void M_IModalWindow_showingStateChanged(IModalWindow obj)
		{
			if (m_inputMod != null)
			{
				m_inputMod.valor.valor = !obj.isShowing;
			}
		}
	}
}
