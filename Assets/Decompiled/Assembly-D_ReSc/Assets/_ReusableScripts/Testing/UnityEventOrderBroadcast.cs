using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class UnityEventOrderBroadcast : AplicableBehaviour
	{
		public override int updateEvent1Index => 12;

		public override int updateEvent2Index => 0;

		public override int updateEvent3Index => 6;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			MonoBehaviour.print("AwakeUnityEvent");
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			MonoBehaviour.print("StartUnityEvent");
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			MonoBehaviour.print(((GlobalUpdater.UpdateType)updateEvent1Index/*cast due to .constrained prefix*/).ToString());
		}

		public override void OnUpdateEvent2()
		{
			base.OnUpdateEvent2();
			MonoBehaviour.print(((GlobalUpdater.UpdateType)updateEvent2Index/*cast due to .constrained prefix*/).ToString());
		}

		public override void OnUpdateEvent3()
		{
			base.OnUpdateEvent3();
			MonoBehaviour.print(((GlobalUpdater.UpdateType)updateEvent3Index/*cast due to .constrained prefix*/).ToString());
		}
	}
}
