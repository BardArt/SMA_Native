using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.TValle.BeachGirl.Estimulos.Informers
{
	public interface IInformerDeEstimulosUser
	{
		void RetornarInstancia<T>(T instnace) where T : InteracionEstimulanteBasica;

		T ProducirInstancia<T>() where T : InteracionEstimulanteBasica;
	}
}
