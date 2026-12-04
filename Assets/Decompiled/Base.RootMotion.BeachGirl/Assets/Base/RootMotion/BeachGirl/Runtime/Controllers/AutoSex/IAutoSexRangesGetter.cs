namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex
{
	public interface IAutoSexRangesGetter
	{
		bool EsConsentido(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante, out float offsetModTactil, out float offsetModPenetracion);

		bool EsMuyApretado(float anchoDePenetratorGlobal, FemalePenetracionTipo estimulado, ParteQuePuedeEstimular estimulante, out float offsetMod);

		bool EsMuyApretado(float anchoDePenetratorGlobal, ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante, out float offsetMod);

		RangeValueV2 GetRangeDeProfuncidadDeAutoSex(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante);

		RangeValueV2 GetRangeDeVelocidadDeAutoSex(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante);
	}
}
