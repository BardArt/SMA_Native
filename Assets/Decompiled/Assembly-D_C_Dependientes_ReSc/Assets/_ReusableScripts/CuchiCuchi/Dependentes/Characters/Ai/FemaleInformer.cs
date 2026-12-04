using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Ai
{
	public abstract class FemaleInformer : CustomUpdatedMonobehaviourBase
	{
		public bool debug;

		public bool debugDraw;

		protected FemaleChar m_FemaleChar;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleChar = GetComponentInParent<FemaleChar>();
			if (m_FemaleChar == null)
			{
				throw new ArgumentNullException("m_FemaleChar", "m_FemaleChar null reference.");
			}
		}
	}
}
