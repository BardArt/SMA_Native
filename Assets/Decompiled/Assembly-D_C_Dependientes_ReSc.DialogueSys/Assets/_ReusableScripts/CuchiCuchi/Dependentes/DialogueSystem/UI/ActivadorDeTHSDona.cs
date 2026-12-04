using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.Miscellaneous.Activables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.UI
{
	public class ActivadorDeTHSDona : CustomUpdatedMonobehaviourBase
	{
		public LoaderDeTHSDona ownOpciones;

		private IActivableAndOr m_activator;

		private IUsable m_usable;

		[SerializeField]
		private ModificadorDeBool m_canShowConfigMenu;

		[NonSerialized]
		private bool flagToEnableConfigPanel;

		public override int updateEvent1Index => 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_usable = GetComponent<IUsable>();
			if (m_usable == null)
			{
				throw new ArgumentNullException("m_usable", "m_usable null reference.");
			}
			m_activator = GetComponent<IActivableAndOr>();
			if (m_activator == null)
			{
				throw new ArgumentNullException("m_activator", "m_activator null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_usable.onUsado += M_usable_onUsado;
			if (Singleton<MainPanelGameOptions>.existeEnScena)
			{
				m_canShowConfigMenu = Singleton<MainPanelGameOptions>.instance.canShowModificable.ObtenerModificadorNotNull(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_usable.onUsado -= M_usable_onUsado;
			m_canShowConfigMenu?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			if (flagToEnableConfigPanel)
			{
				flagToEnableConfigPanel = false;
				ChangeCanShowPanel(canShow: true);
			}
			if (!THSDonaController.instance.enUso || ownOpciones == null)
			{
				flagToEnableConfigPanel = true;
			}
			else
			{
				if (!THSDonaController.instance.currentUser.transform.IsChildOf(ownOpciones.transform))
				{
					return;
				}
				try
				{
					if (!m_activator.currentEstado || Singleton<MainDialogueSystemEvents>.instance.enConversacion)
					{
						THSDonaController.instance.StopDrawing();
						flagToEnableConfigPanel = true;
					}
					else if (Singleton<PlayerInputProxy>.instance.virtualesUI.canceled || (!Singleton<PlayerInputProxy>.instance.fire2.wasHeldDown && Singleton<PlayerInputProxy>.instance.fire2.clickedUp && Mathf.Abs(Singleton<PlayerInputProxy>.instance.cameraView.MouseXAxis) < 0.1f && Mathf.Abs(Singleton<PlayerInputProxy>.instance.cameraView.MouseYAxis) < 0.1f))
					{
						THSDonaController.instance.EmulateGoBack();
						flagToEnableConfigPanel = true;
					}
				}
				finally
				{
					ChangeCanShowPanel(canShow: false);
				}
			}
		}

		private void ChangeCanShowPanel(bool canShow)
		{
			if (m_canShowConfigMenu != null)
			{
				m_canShowConfigMenu.valor.valor = canShow;
			}
		}

		private void M_usable_onUsado(Transform obj)
		{
			if (!(ownOpciones == null) && (!Singleton<MainPanelGameOptions>.existeEnScena || !Singleton<MainPanelGameOptions>.instance.isShowing))
			{
				ChangeCanShowPanel(canShow: false);
				flagToEnableConfigPanel = false;
				ownOpciones.Draw(null);
			}
		}
	}
}
