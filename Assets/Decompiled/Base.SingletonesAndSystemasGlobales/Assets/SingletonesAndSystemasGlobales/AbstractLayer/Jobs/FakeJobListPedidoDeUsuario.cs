using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	internal class FakeJobListPedidoDeUsuario : FakeJobList<PedidoDeUsuario>
	{
		public FakeJobListPedidoDeUsuario(int capacity)
			: base(capacity)
		{
		}

		public override void Resize(int Capacity)
		{
			if (!m_itemsNative.IsCreated)
			{
				throw new InvalidOperationException();
			}
			NativeArray<PedidoDeUsuario> target = new NativeArray<PedidoDeUsuario>(Mathf.Max(base.capacity * 2, Capacity), Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			JobResizeArray<PedidoDeUsuario> jobData = new JobResizeArray<PedidoDeUsuario>
			{
				source = m_itemsNative,
				target = target
			};
			IJobParallelForExtensions.Schedule(jobData, m_itemsNative.Length, m_itemsNative.Length.BatchCountSYNC()).Complete();
			jobData.source.Dispose();
			m_itemsNative = jobData.target;
		}
	}
}
