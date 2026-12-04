using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Miscellaneous
{
	public class CopyCharacterAnimatorTransform : TrasnformCopier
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
			Animator componentEnCharacter = this.GetComponentEnCharacter<Animator>();
			if (componentEnCharacter == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			Init(base.transform, componentEnCharacter.transform);
		}
	}
}
