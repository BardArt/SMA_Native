using Assets._ReusableScripts.Genetica.NPCs;

namespace Assets.Base.Genetica.Runtime.NPCs
{
	public interface ISujetoNpcProductorDefaultOverrider
	{
		T GetDefault<T>(string piscinaID) where T : class, ISujetoNpc;
	}
}
