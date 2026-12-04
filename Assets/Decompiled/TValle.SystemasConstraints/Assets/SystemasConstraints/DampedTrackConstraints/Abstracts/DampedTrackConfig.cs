using System;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.DampedTrackConstraints.Abstracts
{
	[Serializable]
	public class DampedTrackConfig
	{
		[Header("el axis con le q se apuntara al target")]
		public float3 forwardAxis = new float3(0f, 0f, 1f);
	}
}
