using System;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Miscellaneous
{
	public class CopyCharacterRootBone : TrasnformCopier
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			m_Event1 = GlobalUpdater.UpdateType.lateUpdate1;
			m_useEvent2 = false;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			componentInParent.stared += Character_stared;
		}

		private void Character_stared(object sender)
		{
			Init(base.transform, (sender as Character).rootBoneTransform);
		}
	}
}
