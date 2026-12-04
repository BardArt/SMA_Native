using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using IngameDebugConsole;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Globales
{
	[RequireComponent(typeof(PanelGameOptions))]
	public class MainPanelGameOptions : Singleton<MainPanelGameOptions>
	{
		private PanelGameOptions m_PanelGameOptions;

		public ModificableDeBool canShowModificable => m_PanelGameOptions.canShowModificable;

		public bool canShow => m_PanelGameOptions.canShow;

		public bool isShowing => m_PanelGameOptions.dibujando;

		public PanelGameOptions main => m_PanelGameOptions;

		protected override void OnAwaked()
		{
			base.OnAwaked();
		}

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			m_PanelGameOptions = GetComponent<PanelGameOptions>();
		}

		private void Start()
		{
			DebugLogManager debugLogManager = DebugLogManager.Instance;
			debugLogManager.HideLogWindow();
			debugLogManager.gameObject.SetActive(value: false);
		}
	}
}
