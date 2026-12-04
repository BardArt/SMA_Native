using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class TestTransformConstantMovement : AplicableBehaviour
	{
		public GlobalUpdater.UpdateType updateEvent = GlobalUpdater.UpdateType.lateUpdate1;

		public Vector3 localAxisMovement = Vector3.forward;

		public float increase = 0.01f;

		public bool increaseIncrease = true;

		public override int updateEvent1Index => (int)updateEvent;

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			base.transform.position += base.transform.TransformDirection(localAxisMovement).normalized * increase * Time.deltaTime;
			if (increaseIncrease)
			{
				increase *= 1f + increase * Time.deltaTime;
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ReSubscribeToGlobalUpdater();
		}
	}
}
