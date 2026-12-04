using System;
using Unity.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	internal class SystemData : IDisposable
	{
		public NativeReference<float> fixedDeltaTime;

		public NativeReference<int> iterations;

		public NativeReference<float> collisionForce;

		public void Init()
		{
			fixedDeltaTime = new NativeReference<float>(Allocator.Persistent);
			iterations = new NativeReference<int>(Allocator.Persistent);
			collisionForce = new NativeReference<float>(Allocator.Persistent);
		}

		public void UpdateData(SistemaLocalDePuntosElasticosDeInternal sistema)
		{
			try
			{
				fixedDeltaTime.Value = Time.fixedDeltaTime;
				iterations.Value = sistema.configElastic.loops;
				collisionForce.Value = sistema.configElastic.collisionForce;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			if (fixedDeltaTime.IsCreated)
			{
				fixedDeltaTime.Dispose();
			}
			if (iterations.IsCreated)
			{
				iterations.Dispose();
			}
			if (collisionForce.IsCreated)
			{
				collisionForce.Dispose();
			}
		}
	}
}
