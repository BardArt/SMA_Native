namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts
{
	public abstract class ConfiguracionDeUsuarioModelo : ConfigModel, IConfiguracionDeUsuarioModelo, IConfigModel, ISeccionesDeConfiguracionModel
	{
		public abstract SeccionesDeConfiguracion.Sections tipo { get; }
	}
}
