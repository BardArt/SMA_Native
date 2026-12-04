using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public interface IDuracionDeOrgasmo
	{
		float currentDuracionTotalDeOrgasmo { get; }

		ExpresionVerbalData nextOrgasmSound { get; }

		bool nextOrgasmApretaraBoca { get; }

		void FlagSonidoDeOrgasmoUsado(ExpresionVerbalData usado);
	}
}
