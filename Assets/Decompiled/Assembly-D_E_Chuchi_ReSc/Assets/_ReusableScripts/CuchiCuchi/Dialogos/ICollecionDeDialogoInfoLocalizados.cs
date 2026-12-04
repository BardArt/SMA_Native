namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	public interface ICollecionDeDialogoInfoLocalizados : ICollecionDeDialogoInfo
	{
		Localizacion paraCulturas { get; }

		int paraCulturasFlags { get; }

		bool ParaCultura(Localizacion localization);
	}
}
