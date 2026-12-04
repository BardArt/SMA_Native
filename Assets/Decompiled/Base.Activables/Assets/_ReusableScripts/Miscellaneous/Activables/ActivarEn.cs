using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	[RequireComponent(typeof(IActivableAndOr))]
	public abstract class ActivarEn : CustomUpdatedMonobehaviourBase
	{
		[Tooltip("si es true , desactivara en lugar de activar")]
		public bool invertir;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_updateEvent;

		private IActivableAndOr m_activable;

		private ModificadorDeBool m_mod;

		public override int updateEvent1Index => (int)m_updateEvent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_activable = GetComponent<IActivableAndOr>();
			if (m_activable == null)
			{
				throw new ArgumentNullException("m_activable", "m_activable null reference.");
			}
			if (!m_activable.isBinded)
			{
				m_activable.onBinded += M_activable_onBinded;
				SetManualStart();
			}
		}

		private void M_activable_onBinded(IActivableAndOr sender)
		{
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_mod = m_activable.ObtenerActivableModNotNull(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				m_mod = m_activable.ObtenerActivableModNotNull(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_mod?.TryRemoverDeOwner();
			m_mod = null;
		}

		protected abstract bool PuedeActivar();

		public override void OnUpdateEvent1()
		{
			if (invertir)
			{
				m_mod.valor.valor = !PuedeActivar();
			}
			else
			{
				m_mod.valor.valor = PuedeActivar();
			}
		}
	}
}
