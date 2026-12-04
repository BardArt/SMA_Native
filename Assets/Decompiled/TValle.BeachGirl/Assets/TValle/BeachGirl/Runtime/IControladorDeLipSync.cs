using Assets._ReusableScripts;

namespace Assets.TValle.BeachGirl.Runtime
{
	public interface IControladorDeLipSync : IControllerColaDePrioridad, ICharacterHablador
	{
		bool PronunciarForzar(string texto);

		bool Pronunciar(string texto);

		IOrdenDeController PronunciarTexto2(string texto);
	}
}
