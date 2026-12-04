namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	internal struct PedidoDeUsuario
	{
		internal int id;

		internal bool add;

		internal PedidoDeUsuario(int Id, bool Add)
		{
			id = Id;
			add = Add;
		}
	}
}
