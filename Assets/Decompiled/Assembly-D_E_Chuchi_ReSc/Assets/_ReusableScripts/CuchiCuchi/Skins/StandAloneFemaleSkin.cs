namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class StandAloneFemaleSkin : Skin
	{
		public bool isMainSkin;

		public bool isExtraMainSkin;

		public bool cloneMaterials;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ConfigSkinOnAdded(isMainSkin, isExtraMainSkin, cloneMaterials);
		}
	}
}
