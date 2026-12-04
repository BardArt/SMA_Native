using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class TestDebugDrawDispacement : AplicableBehaviour
	{
		public new GlobalUpdater.UpdateType updateEvent1 = GlobalUpdater.UpdateType.fixedUpdate1;

		public new GlobalUpdater.UpdateType updateEvent2 = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		private Vector3 beforeStepPos;

		public override int updateEvent1Index => (int)updateEvent1;

		public override int updateEvent2Index => (int)updateEvent2;

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			beforeStepPos = base.transform.position;
		}

		public override void OnUpdateEvent2()
		{
			base.OnUpdateEvent2();
		}
	}
}
