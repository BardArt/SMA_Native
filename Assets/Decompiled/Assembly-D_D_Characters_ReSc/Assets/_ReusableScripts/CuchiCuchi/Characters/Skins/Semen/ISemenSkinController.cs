namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen
{
	public interface ISemenSkinController
	{
		void Add(SemenSelfPointToSemenSkinData Self, SemenPointToSemenSkinData Next);

		void Add(ref SemenSelfPointToSemenSkinData Self, ref SemenPointToSemenSkinData Next);
	}
}
