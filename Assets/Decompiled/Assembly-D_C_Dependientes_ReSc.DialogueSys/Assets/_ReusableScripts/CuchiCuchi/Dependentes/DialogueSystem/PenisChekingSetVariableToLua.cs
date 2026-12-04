using System;
using PixelCrushers.DialogueSystem;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class PenisChekingSetVariableToLua : CustomUpdatedMonobehaviourBase
	{
		private bool? n_lastState;

		private Penis m_penis;

		public sealed override int updateEvent1Index => 0;

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_penis = this.GetComponentEnCharacter<Penis>();
			if (m_penis == null)
			{
				throw new ArgumentNullException("m_penis", "m_penis null reference.");
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			n_lastState = null;
		}

		public sealed override void OnUpdateEvent1()
		{
			bool flag = !m_penis.isActiveAndEnabled || !m_penis.isStared || m_penis.hidden;
			if (!n_lastState.HasValue || flag != n_lastState.Value)
			{
				n_lastState = flag;
				DialogueLua.SetActorField("Player", "PeneAfuera", !flag);
			}
		}
	}
}
