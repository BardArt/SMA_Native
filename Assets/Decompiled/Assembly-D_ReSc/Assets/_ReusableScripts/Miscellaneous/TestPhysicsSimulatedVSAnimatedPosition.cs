using System;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public class TestPhysicsSimulatedVSAnimatedPosition : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Posiciones
		{
			public Vector3 wPosition;

			public Vector3 lPosition;
		}

		public Posiciones updatePos = new Posiciones();

		public Posiciones LatePos = new Posiciones();

		public override int updateEvent1Index => 0;

		public override int updateEvent2Index => 42;

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			updatePos.lPosition = base.transform.localPosition;
			updatePos.wPosition = base.transform.position;
		}

		public override void OnUpdateEvent2()
		{
			base.OnUpdateEvent2();
			LatePos.lPosition = base.transform.localPosition;
			LatePos.wPosition = base.transform.position;
			_ = base.transform.position - updatePos.wPosition;
		}
	}
}
