using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Globales.Utilidades
{
	public class ActivateStateOnMainPanelGameOptions : CustomMonobehaviour
	{
		private bool? lastState;

		public bool stateOnShowing;

		public bool stateOnHiding;

		[ConstraintType(typeof(IActivableModificable), true)]
		[SerializeField]
		private List<Object> m_IActivableModificableObjects = new List<Object>();

		private List<ModificadorDeBool> m_modificadoresDeTargets = new List<ModificadorDeBool>();

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_modificadoresDeTargets.Clear();
			for (int i = 0; i < m_IActivableModificableObjects.Count; i++)
			{
				if (m_IActivableModificableObjects[i] is IActivableModificable activableModificable)
				{
					ModificadorDeBool modificadorDeBool = activableModificable.activadoModificable.ObtenerModificadorNotNull(this);
					modificadorDeBool.valor.valor = true;
					m_modificadoresDeTargets.Add(modificadorDeBool);
				}
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			for (int i = 0; i < m_modificadoresDeTargets.Count; i++)
			{
				m_modificadoresDeTargets[i]?.TryRemoverDeOwner();
			}
			m_modificadoresDeTargets.Clear();
		}

		private void Update()
		{
			bool flag = (Singleton<MainPanelGameOptions>.instance.isShowing ? stateOnShowing : stateOnHiding);
			if (!lastState.HasValue || lastState != flag)
			{
				lastState = flag;
				for (int i = 0; i < m_modificadoresDeTargets.Count; i++)
				{
					m_modificadoresDeTargets[i].valor.valor = flag;
				}
			}
		}
	}
}
