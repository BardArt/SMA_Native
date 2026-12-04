using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public abstract class EstimuloInFrame : CustomUpdatedMonobehaviourBase
	{
		protected Character m_character;

		protected EmocionesFemeninas m_emos;

		public Character character => m_character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			m_emos = m_character.GetComponentInChildren<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("emos", "emos null reference.");
			}
			m_emos.updatingEmociones += UpdateEstimulo;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_emos != null)
			{
				m_emos.updatingEmociones -= UpdateEstimulo;
			}
		}

		private void UpdateEstimulo(EmocionesFemeninas emos)
		{
			if (base.isActiveAndEnabled)
			{
				OnUpdateEstimulo(emos);
			}
		}

		protected abstract void OnUpdateEstimulo(EmocionesFemeninas emos);
	}
}
