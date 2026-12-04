using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class PositionLogger : CustomUpdatedMonobehaviourBase
	{
		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.fixedUpdate3;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.update3;

		public override GlobalUpdater.UpdateType? updateEvent3 => GlobalUpdater.UpdateType.lateUpdate3;

		public override void OnUpdateEvent1()
		{
			MonoBehaviour.print("Update: " + base.transform.position.ToString());
		}

		public override void OnUpdateEvent2()
		{
			MonoBehaviour.print("FixedUpdate: " + base.transform.position.ToString());
		}

		public override void OnUpdateEvent3()
		{
			MonoBehaviour.print("LateUpdate: " + base.transform.position.ToString());
		}
	}
}
