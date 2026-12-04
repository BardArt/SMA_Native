using System;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts
{
	[Serializable]
	public class LimitAxisRotationConfig
	{
		[Header("el axis q se limitara")]
		public float3 rotationAxis = new float3(0f, 0f, 1f);

		[Header("max angle en grados")]
		public float maxAngle = 360f;
	}
}
