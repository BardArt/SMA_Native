using System;
using UnityEngine;

namespace Assets.TValle.UI
{
	[RequireComponent(typeof(Canvas))]
	public abstract class AlwaysOnScreenBase : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float maxDistance = 15f;

			public float upOffset = 0.5f;

			public float rightOffset = 0.05f;

			public float minX = 0.15f;

			public float maxX = 0.85f;

			public float minY = 0.15f;

			public float maxY = 0.85f;

			public float minZ = 1.5f;

			public float maxZ = float.MaxValue;
		}

		private Canvas m_Canvas;

		public Config config = new Config();

		public sealed override int updateEvent1Index => 42;

		protected abstract Vector3 curretnSorcePosition { get; }

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Canvas = GetComponent<Canvas>();
			UpdateScreenPos();
		}

		private void UpdateScreenPos()
		{
			Camera camera = m_Canvas.worldCamera;
			if (camera == null)
			{
				camera = Camera.main;
			}
			if (camera == null)
			{
				return;
			}
			Transform transform = camera.transform;
			Vector3 vector = curretnSorcePosition;
			if (Vector3.Distance(transform.position, vector) > config.maxDistance)
			{
				return;
			}
			Vector3 position = vector + transform.up * config.upOffset + transform.right * config.rightOffset;
			Vector3 position2 = camera.WorldToViewportPoint(position);
			if (!(position2.z > config.minZ) || !(position2.z < config.maxZ) || !(position2.x > config.minX) || !(position2.x < config.maxX) || !(position2.y > config.minY) || !(position2.y < config.maxY))
			{
				if (position2.z < 0f)
				{
					if (position2.y < 0.5f)
					{
						position2.y = config.maxY;
					}
					else
					{
						position2.y = config.minY;
					}
				}
				position2.x = Mathf.Clamp(position2.x, config.minX, config.maxX);
				position2.y = Mathf.Clamp(position2.y, config.minY, config.maxY);
				if (position2.z < 0f)
				{
					position2.x = 1f - position2.x;
				}
				position2.z = Mathf.Clamp(position2.z, config.minZ, config.maxZ);
				position = camera.ViewportToWorldPoint(position2);
			}
			m_Canvas.transform.position = position;
		}

		public sealed override void OnUpdateEvent1()
		{
			UpdateScreenPos();
		}
	}
}
