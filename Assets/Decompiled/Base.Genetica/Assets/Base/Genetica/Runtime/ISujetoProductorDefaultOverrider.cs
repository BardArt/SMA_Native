using Assets._ReusableScripts.Genetica;

namespace Assets.Base.Genetica.Runtime
{
	public interface ISujetoProductorDefaultOverrider
	{
		T GetDefault<T>(string piscinaID) where T : class, ISujeto;
	}
}
