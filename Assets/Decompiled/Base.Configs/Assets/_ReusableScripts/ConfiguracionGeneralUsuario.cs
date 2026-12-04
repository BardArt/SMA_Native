using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public sealed class ConfiguracionGeneralUsuario : Singleton<ConfiguracionGeneralUsuario>
	{
		public string playerName = "LoadName FromMEM";

		[SerializeField]
		private HeroConfig m_heroConfig = new HeroConfig();

		public HeroConfig heroConfig => m_heroConfig;

		protected override void InitData(bool esEditorTime)
		{
		}
	}
}
