using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Informers.Overriders.Abstracts
{
	public abstract class InformerOverriderDePartePrincipalEstimuladaBase : CustomMonobehaviour
	{
		public abstract ParteDelCuerpoHumano? IsOverriden(ParteDelCuerpoHumano principal, InteracionEstimulanteBasica estimulo);
	}
}
