using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class ConstantMovementTesting : AplicableBehaviour
	{
		public bool moverEnFixedUpdate;

		public bool moverEnUpdate;

		public float metrosPorSegundo;

		public Vector3 direccionLocal;

		public float invertDirectionEvery;

		private float lastTime;

		private bool isFirstTime;

		public sealed override int updateEvent1Index => 0;

		public sealed override int updateEvent2Index => 12;

		public sealed override void OnUpdateEvent1()
		{
			if (invertDirectionEvery > 0f && (double)(Time.time - lastTime) > (isFirstTime ? ((double)invertDirectionEvery * 0.5) : ((double)invertDirectionEvery)))
			{
				isFirstTime = false;
				lastTime = Time.time;
				direccionLocal *= -1f;
			}
			if (moverEnUpdate)
			{
				float num = metrosPorSegundo * Time.deltaTime;
				Vector3 vector = base.transform.TransformDirection(direccionLocal.normalized);
				vector *= num;
				base.transform.position += vector;
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			if (moverEnFixedUpdate)
			{
				float num = metrosPorSegundo * Time.fixedDeltaTime;
				Vector3 vector = base.transform.TransformDirection(direccionLocal.normalized);
				vector *= num;
				base.transform.position += vector;
			}
		}
	}
}
