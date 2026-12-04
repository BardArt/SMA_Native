using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public interface ISostenibleObjetoEvents : ISostenibleObjeto
	{
		void OnSostenido(AgarranteObjeto por);

		void OnSoltado(AgarranteObjeto por);
	}
}
