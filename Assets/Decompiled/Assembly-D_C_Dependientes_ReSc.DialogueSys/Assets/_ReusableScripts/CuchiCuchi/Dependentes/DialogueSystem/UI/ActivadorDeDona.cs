using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Globales;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.Miscellaneous.Activables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.UI
{
	[Obsolete("usar la version para THS")]
	[RequireComponent(typeof(IUsable))]
	[RequireComponent(typeof(IActivableAndOr))]
	public sealed class ActivadorDeDona : CustomUpdatedMonobehaviourBase
	{
		public LoaderOpcionesDeDonaBase opcionesDeDona;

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
				if (m_canShowConfigMenu != null)
				{
					m_canShowConfigMenu.valor.valor = true;
				}
			}
			if (opcionesDeDona == null || !opcionesDeDona.isDrawing)
			{
				flagToEnableConfigPanel = true;
			}
			else if ((!m_activator.currentEstado || Singleton<PlayerInputProxy>.instance.virtualesUI.canceled || (!Singleton<PlayerInputProxy>.instance.fire2.wasHeldDown && Singleton<PlayerInputProxy>.instance.fire2.clickedUp && Mathf.Abs(Singleton<PlayerInputProxy>.instance.cameraView.MouseXAxis) < 0.1f && Mathf.Abs(Singleton<PlayerInputProxy>.instance.cameraView.MouseYAxis) < 0.1f) || Singleton<MainDialogueSystemEvents>.instance.enConversacion) && opcionesDeDona.dona.currentUser.transform.IsChildOf(opcionesDeDona.transform))
			{
				opcionesDeDona.Hide();
				flagToEnableConfigPanel = true;
			}
		}

		private void M_usable_onUsado(Transform obj)
		{
			if (!(opcionesDeDona == null) && (!Singleton<MainPanelGameOptions>.existeEnScena || !Singleton<MainPanelGameOptions>.instance.isShowing))
			{
				if (m_canShowConfigMenu != null)
				{
					m_canShowConfigMenu.valor.valor = false;
				}
				flagToEnableConfigPanel = false;
				opcionesDeDona.Show();
			}
		}
	}
}
