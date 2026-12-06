using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	internal struct PedidoDeUsuario
	{
		internal EntityId id;

		internal bool add;

		internal PedidoDeUsuario(EntityId Id, bool Add)
		{
			id = Id;
			add = Add;
		}
	}
}
