using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class DisplacementPrinterTesting : CustomUpdatedMonobehaviourBase
	{
		public bool printUpdate;

		public bool printFixedUpdate;

		public Vector3 lastUpdatePosition;

		public Vector3 lastFixedUpdatePosition;

		public sealed override int updateEvent1Index => 0;

		public sealed override int updateEvent2Index => 12;

		public sealed override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			try
			{
				if (printUpdate)
				{
					Vector3 vector = base.transform.position - lastUpdatePosition;
					MonoBehaviour.print("***Update Vel: " + (vector / Time.deltaTime).magnitude + " Dis: " + vector.magnitude);
				}
			}
			finally
			{
				lastUpdatePosition = base.transform.position;
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			base.OnUpdateEvent2();
			try
			{
				if (printFixedUpdate)
				{
					Vector3 vector = base.transform.position - lastFixedUpdatePosition;
					MonoBehaviour.print("***FixedUpdate Vel: " + (vector / Time.fixedDeltaTime).magnitude + " Dis: " + vector.magnitude);
				}
			}
			finally
			{
				lastFixedUpdatePosition = base.transform.position;
			}
		}
	}
}
