using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradoresAdminConMapa : AlteradoresAdmin
	{
		public abstract MapaDeValoresDeAlteradoresBase usandoBase { get; }

		public abstract void Save();
	}
}
