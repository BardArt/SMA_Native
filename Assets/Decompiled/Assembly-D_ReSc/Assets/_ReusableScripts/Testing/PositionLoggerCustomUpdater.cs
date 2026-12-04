using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class PositionLoggerCustomUpdater : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private GlobalUpdater.UpdateType update1;

		[SerializeField]
		private GlobalUpdater.UpdateType update2 = GlobalUpdater.UpdateType.fixedUpdate1;

		[SerializeField]
		private GlobalUpdater.UpdateType update3 = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		[SerializeField]
		private GlobalUpdater.UpdateType update4 = GlobalUpdater.UpdateType.lateUpdate1;

		[SerializeField]
		private GlobalUpdater.UpdateType update5 = GlobalUpdater.UpdateType.lateUpdateAfterCameraController;

		[SerializeField]
		private GlobalUpdater.UpdateType update6 = GlobalUpdater.UpdateType.yieldEndOfFrame1;

		public override int updateEvent1Index => (int)update1;

		public override int updateEvent2Index => (int)update2;

		public override int updateEvent3Index => (int)update3;

		public override int updateEvent4Index => (int)update4;

		public override int updateEvent5Index => (int)update5;

		public override int updateEvent6Index => (int)update6;

		public override void OnUpdateEvent1()
		{
			MonoBehaviour.print(update1.ToString() + ":" + base.transform.position.ToString());
		}

		public override void OnUpdateEvent2()
		{
			MonoBehaviour.print(update2.ToString() + ":" + base.transform.position.ToString());
		}

		public override void OnUpdateEvent3()
		{
			MonoBehaviour.print(update3.ToString() + ":" + base.transform.position.ToString());
		}

		public override void OnUpdateEvent4()
		{
			MonoBehaviour.print(update4.ToString() + ":" + base.transform.position.ToString());
		}

		public override void OnUpdateEvent5()
		{
			MonoBehaviour.print(update5.ToString() + ":" + base.transform.position.ToString());
		}

		public override void OnUpdateEvent6()
		{
			MonoBehaviour.print(update6.ToString() + ":" + base.transform.position.ToString());
		}
	}
}
