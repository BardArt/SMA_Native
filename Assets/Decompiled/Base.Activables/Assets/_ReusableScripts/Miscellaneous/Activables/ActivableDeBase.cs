using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public abstract class ActivableDeBase<T_Target> : ActivableDeBase
	{
		protected abstract void AddTargetIfValid(T_Target target);

		public void Bind(List<T_Target> targets, bool defaultActiveState, GlobalUpdater.UpdateType? updateEvent = null)
		{
			if (base.isBinded || targets == null)
			{
				throw new InvalidOperationException();
			}
			m_defaultActiveState = defaultActiveState;
			foreach (T_Target target in targets)
			{
				AddTargetIfValid(target);
			}
			if (updateEvent.HasValue)
			{
				m_updateEvent = updateEvent.Value;
			}
			bind();
		}

		protected sealed override void bind()
		{
			m_binded = true;
			m_modificable = new ModificableDeBool(m_defaultActiveState);
			OnBinded();
		}
	}
	public abstract class ActivableDeBase : CustomUpdatedMonobehaviourBase, IActivableAndOr
	{
		[SerializeField]
		private bool m_autoBind;

		[SerializeField]
		private ActivableMode m_mode;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_updateEvent = GlobalUpdater.UpdateType.update2;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_current;

		[Tooltip("si es true , desactivara en lugar de activar")]
		public bool invertirActivable;

		[SerializeField]
		protected bool m_defaultActiveState = true;

		[ReadOnlyUI]
		[SerializeField]
		protected bool m_binded;

		[SerializeField]
		protected ModificableDeBool m_modificable;

		private bool? m_lastState;

		public override int updateEvent1Index => (int)m_updateEvent;

		public bool currentEstado => m_current;

		public bool isBinded => m_binded;

		public ActivableMode mode => m_mode;

		public event IActivableAndEventHandler<IActivableAndOr> onBinded;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!m_binded)
			{
				bind();
			}
		}

		protected abstract void bind();

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			SetState(!invertirActivable);
		}

		public ModificadorDeBool ObtenerActivableModNotNull(UnityEngine.Object obj)
		{
			if (!isBinded && m_autoBind)
			{
				bind();
			}
			return m_modificable.ObtenerModificadorNotNull(obj);
		}

		public ModificadorDeBool ObtenerActivableModNotNull(string id)
		{
			if (!isBinded && m_autoBind)
			{
				bind();
			}
			return m_modificable.ObtenerModificadorNotNull(id);
		}

		public override void OnUpdateEvent1()
		{
			switch (mode)
			{
			case ActivableMode.and:
				m_current = m_modificable.And(!invertirActivable);
				break;
			case ActivableMode.or:
			{
				bool flag = m_modificable.Or(valor: false);
				if (invertirActivable)
				{
					flag = !flag;
				}
				m_current = flag;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(mode.ToString());
			}
			if (!m_lastState.HasValue || m_current != m_lastState)
			{
				SetState(m_current);
				m_lastState = m_current;
			}
		}

		protected virtual void OnBinded()
		{
			this.onBinded?.Invoke(this);
		}

		protected abstract void SetState(bool active);
	}
}
