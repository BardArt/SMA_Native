using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Masculinos
{
	public class ToggleMaleTransparencyUserController : CustomUpdatedMonobehaviourBase
	{
		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public override void OnUpdateEvent1()
		{
			InputProxyVirtualesV2 characterActions = Singleton<PlayerInputProxy>.instance.characterActions;
			if (characterActions.activo && characterActions.trasparentToggle)
			{
				bool heroSkinIsTransparent = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.heroSkinIsTransparent;
				Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.heroSkinIsTransparent = !heroSkinIsTransparent;
			}
		}
	}
}
