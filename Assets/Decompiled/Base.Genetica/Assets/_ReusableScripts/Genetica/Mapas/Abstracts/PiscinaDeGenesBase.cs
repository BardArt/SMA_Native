namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public abstract class PiscinaDeGenesBase : AplicableScriptable
	{
		public PiscinaDeGenesConfig config = new PiscinaDeGenesConfig();

		public abstract int Count { get; }

		public abstract int CountGrupos { get; }
	}
}
