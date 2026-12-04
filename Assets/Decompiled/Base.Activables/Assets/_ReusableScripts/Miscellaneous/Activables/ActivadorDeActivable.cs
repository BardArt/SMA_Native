using System;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public abstract class ActivadorDeActivable : Activador
	{
		[SerializeField]
		[ConstraintType(typeof(IActivableAndOr))]
		private UnityEngine.Object m_IActivable;

		private ModificadorDeBool m_modAct;

		public IActivableAndOr activableTarget => m_IActivable as IActivableAndOr;

		protected override void StartUnityEvent()
		{
			if (activableTarget == null)
			{
				throw new ArgumentNullException("activableTarget", "activableTarget null reference.");
			}
			if (!activableTarget.isBinded)
			{
				activableTarget.onBinded += ActivableTarget_onBinded;
			}
			else
			{
				ActivableTarget_onBinded(activableTarget);
			}
			base.StartUnityEvent();
		}

		private void ActivableTarget_onBinded(IActivableAndOr sender)
		{
			m_modAct = activableTarget.ObtenerActivableModNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modAct?.TryRemoverDeOwner();
		}

		protected sealed override bool PuedeHacerCheck()
		{
			if (activableTarget != null)
			{
				return activableTarget.isBinded;
			}
			return false;
		}

		protected sealed override void OnSetted(bool estado)
		{
			if (m_modAct != null)
			{
				m_modAct.valor.valor = estado;
			}
		}
	}
}
