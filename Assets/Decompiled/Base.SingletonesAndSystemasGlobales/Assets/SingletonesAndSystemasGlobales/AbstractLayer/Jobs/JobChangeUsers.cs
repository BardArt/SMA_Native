using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	internal struct JobChangeUsers : IJob
	{
		[ReadOnly]
		public NativeReference<int> changingUsersCount;

		[ReadOnly]
		public NativeArray<PedidoDeUsuario> changingUsers;

		[WriteOnly]
		public NativeParallelHashSet<EntityId> usersSet;

		[WriteOnly]
		public NativeParallelHashSet<EntityId> newUserSet;

		public void Execute()
		{
			int value = changingUsersCount.Value;
			for (int i = 0; i < value; i++)
			{
				PedidoDeUsuario pedidoDeUsuario = changingUsers[i];
				if (pedidoDeUsuario.add)
				{
					usersSet.Add(pedidoDeUsuario.id);
					newUserSet.Add(pedidoDeUsuario.id);
				}
				else
				{
					usersSet.Remove(pedidoDeUsuario.id);
				}
			}
		}
	}
}
