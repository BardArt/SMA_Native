namespace Assets._ReusableScripts.Memorias.JsonMemorias.Mapas.Abstracts
{
	public abstract class MapaInyectorDeMemoriaString : AplicableScriptable
	{
		public StringKeyStringValueDictionary data = new StringKeyStringValueDictionary();

		public void OnLoad()
		{
			onLoading();
		}

		protected abstract void onLoading();
	}
}
