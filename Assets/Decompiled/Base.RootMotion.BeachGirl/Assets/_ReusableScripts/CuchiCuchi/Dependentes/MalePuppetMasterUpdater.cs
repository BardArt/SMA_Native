using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	[RequireComponent(typeof(PuppetMaster))]
	public sealed class MalePuppetMasterUpdater : PuppetMasterUpdater
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			lateUpdateOrder = GlobalUpdater.UpdateType.lateUpdateOnMalePupetMaster;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (lateUpdateOrder != GlobalUpdater.UpdateType.lateUpdateOnMalePupetMaster)
			{
				Debug.LogWarning("lateUpdateOrder no es en: " + GlobalUpdater.UpdateType.lateUpdateOnMalePupetMaster);
			}
		}
	}
}
