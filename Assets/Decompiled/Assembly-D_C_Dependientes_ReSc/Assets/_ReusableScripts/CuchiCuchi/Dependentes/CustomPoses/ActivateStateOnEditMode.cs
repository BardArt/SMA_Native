using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.CustomPoses
{
	public class ActivateStateOnEditMode : CustomMonobehaviour
	{
		private bool? lastState;

		public bool stateOnEditing;

		public bool stateOnNoEditing;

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
			bool flag = (Singleton<SkeletonEditorMode>.instance.activado ? stateOnEditing : stateOnNoEditing);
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
