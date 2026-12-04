using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public class EnableOnActivableState : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private GlobalUpdater.UpdateType updateEvent;

		public bool inverse;

		[ConstraintType(typeof(IActivable), true)]
		[SerializeField]
		private Object m_target;

		[CoolArrayItem]
		public List<Behaviour> enabables = new List<Behaviour>();

		private bool? m_lastState;

		public override GlobalUpdater.UpdateType? updateEvent1 => updateEvent;

		public IActivable target => m_target as IActivable;

		public override void OnUpdateEvent1()
		{
			if (target != null && (!m_lastState.HasValue || m_lastState.Value != target.activado))
			{
				m_lastState = target.activado;
				for (int i = 0; i < enabables.Count; i++)
				{
					enabables[i].enabled = (inverse ? (!target.activado) : target.activado);
				}
			}
		}
	}
}
