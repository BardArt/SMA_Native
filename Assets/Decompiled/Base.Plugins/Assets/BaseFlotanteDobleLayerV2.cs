namespace Assets
{
	public abstract class BaseFlotanteDobleLayerV2<T, T2> where T : BaseFlotanteSingleLayer where T2 : BaseFlotanteSingleLayer
	{
		public T layer1;

		public T2 layer2;
	}
}
