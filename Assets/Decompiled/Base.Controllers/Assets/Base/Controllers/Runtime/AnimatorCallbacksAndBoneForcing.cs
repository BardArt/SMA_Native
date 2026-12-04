using System;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets.Base.Controllers.Runtime
{
	public class AnimatorCallbacksAndBoneForcing : AnimatorCallbacks
	{
		private AnimController m_animController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_animController = this.GetComponentEnRoot<AnimController>();
			if (m_animController == null)
			{
				throw new ArgumentNullException("m_animController", "m_animController null reference.");
			}
		}

		protected override void OnAnimatorIK(int layerIndex)
		{
			base.OnAnimatorIK(layerIndex);
		}
	}
}
