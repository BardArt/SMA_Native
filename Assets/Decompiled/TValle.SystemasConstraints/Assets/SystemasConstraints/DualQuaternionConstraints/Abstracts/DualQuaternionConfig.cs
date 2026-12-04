using System;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts
{
	[Serializable]
	public class DualQuaternionConfig
	{
		[Header("x para 01 y para 02")]
		public float2 weights = new float2(0.3333f, 0.3333f);

		[Header("el axis con el q los bones apuntan hacia adelante")]
		public float3 forwardAxis = new float3(0f, 0f, 1f);
	}
}
