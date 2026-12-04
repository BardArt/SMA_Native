using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	public abstract class MapaSingletonDeMaleGuiasBase<T_Map> : MapaSingletonDeValoresUnicos<T_Map> where T_Map : MapaSingletonDeMaleGuiasBase<T_Map>
	{
		public const string RootDeGuiasName = "Guias";

		public const string offsetsSufijo = "_OFFSET";
	}
}
