using Assets.TValle.BeachGirl.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICharTouchInformerV2
	{
		void EstimulosProducidosPor(ICharacter productor, ICharTouchInformerV2User user, DictionaryDeEstimulosTactiles result);
	}
}
