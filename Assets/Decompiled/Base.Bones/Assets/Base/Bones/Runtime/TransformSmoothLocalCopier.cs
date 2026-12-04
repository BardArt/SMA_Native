using System;
using UnityEngine;

namespace Assets.Base.Bones.Runtime
{
	public class TransformSmoothLocalCopier : MonoBehaviour
	{
		[Serializable]
		public class Config
		{
			public float velocity;
		}

		public Transform toCopyFrom;

		public Config config = new Config();

		private float m_lastTime;

		public void DoUpdate()
		{
			try
			{
				if (base.enabled)
				{
					float num = Time.time - m_lastTime;
					Transform transform = base.transform;
					float t = num * config.velocity;
					Vector3 localPosition = Vector3.Lerp(transform.localPosition, toCopyFrom.localPosition, t);
					Vector3 localScale = Vector3.Lerp(transform.localScale, toCopyFrom.localScale, t);
					Quaternion localRotation = Quaternion.Lerp(transform.localRotation, toCopyFrom.localRotation, t);
					transform.localScale = localScale;
					transform.localPosition = localPosition;
					transform.localRotation = localRotation;
				}
			}
			finally
			{
				m_lastTime = Time.time;
			}
		}
	}
}
