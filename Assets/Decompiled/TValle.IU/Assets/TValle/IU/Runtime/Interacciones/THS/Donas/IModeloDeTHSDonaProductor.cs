namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public interface IModeloDeTHSDonaProductor
	{
		IModeloDeTHSDonaProductor previus { get; }

		bool Draw(IModeloDeTHSDonaProductor previus);

		THSDonaController.CurrentUserData ObtenerModelo();
	}
}
