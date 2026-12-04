using System;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts
{
	[Serializable]
	public class LimitAxisRotationPolarizedConfig
	{
		[Header("forward de constraint")]
		public float3 contraintAxis = new float3(0f, 0f, 1f);

		[Header("forward de target")]
		public float3 targetAxis = new float3(0f, 0f, 1f);

		public float3 contraintPlane = new float3(1f, 0f, 0f);

		[Header("max angle en grados")]
		public float maxAngle = 360f;
	}
}
