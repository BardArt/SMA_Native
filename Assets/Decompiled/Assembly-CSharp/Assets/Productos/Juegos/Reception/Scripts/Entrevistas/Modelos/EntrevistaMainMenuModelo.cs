using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[IconPanelControl(listiner = "WarmUpShaders", toolTip = "Click to precompile shaders before playing. This helps prevent brief freezes (shader compilation stutters) that may occur the first time visual effects, materials, or lighting are displayed.")]
	[LabelDinamico(dinamicoMethodTarget = "GetTitle")]
	[FontProConfigUI(fontStyle = FontStyles.Bold, alignment = TextAlignmentOptions.Midline)]
	[Panel(height = 375, width = 450, tipo = TipoDePanel.scrollableFlotante)]
	public class EntrevistaMainMenuModelo : IModeloBindableOnUIPanel
	{
		[SerializeField]
		private bool m_existeSavedGame;

		[SerializeField]
		private bool m_existenCharacters;

		private IUIPanel m_panel;

		[ActivatedDelegates(para = "Continue")]
		public bool existeSavedGame
		{
			get
			{
				return m_existeSavedGame;
			}
			set
			{
				m_existeSavedGame = value;
			}
		}

		[ActivatedDelegates(para = "SingleInterview")]
		public bool existenCharacters
		{
			get
			{
				return false;
			}
			set
			{
				m_existenCharacters = value;
			}
		}

		IUIPanel IModeloBindableOnUIPanel.panel => m_panel;

		public event Action<EntrevistaMainMenuModelo> startClicked;

		public event Action<EntrevistaMainMenuModelo> continueClicked;

		public event Action<EntrevistaMainMenuModelo> singleClicked;

		public event Action<EntrevistaMainMenuModelo> designerClicked;

		public event Action<EntrevistaMainMenuModelo> onWarmUpShaders;

		[Label("Continue", "US")]
		[ClickableLabel(confirmar = false, enabled = true)]
		public void Continue()
		{
			this.continueClicked?.Invoke(this);
		}

		[Label("Start", "US")]
		[ClickableLabel(confirmar = false, enabled = true)]
		public void Start()
		{
			this.startClicked?.Invoke(this);
		}

		[Label("Designer (Beta)", "US")]
		[ClickableLabel(confirmar = false)]
		public void DesignerInterview()
		{
			this.designerClicked?.Invoke(this);
		}

		[Label("Single Interview (Under Reconstruction)", "US")]
		[ClickableLabel(confirmar = false, enabled = false)]
		public void SingleInterview()
		{
			this.singleClicked?.Invoke(this);
		}

		[Separador]
		[Label("Profile Editor", "US")]
		[ClickableLabel(confirmar = false)]
		public void ProfileEditor()
		{
			Singleton<SimplifiedAutoRatings>.instance.OpenEditor();
		}

		void IModeloBindableOnUIPanel.Bindig()
		{
			existeSavedGame = GlobalSingletonV2<MemoriaJson>.instance.ExisteDefaultFile(out var _);
			m_existenCharacters = SaveLoadJson.ExistenCharacters();
		}

		void IModeloBindableOnUIPanel.Binded(IUIPanel to)
		{
			m_panel = to;
		}

		void IModeloBindableOnUIPanel.Clearing()
		{
		}

		void IModeloBindableOnUIPanel.Cleared()
		{
			m_panel = null;
		}

		public string GetTitle()
		{
			return "Some Modeling Agency <color=#800000ff><i><size=-8>" + MapaSingleton<ConfiguracionGlobal>.instance.buildVersionA + "." + MapaSingleton<ConfiguracionGlobal>.instance.buildVersionB + "</size></i></color>";
		}

		public void WarmUpShaders()
		{
			this.onWarmUpShaders?.Invoke(this);
		}
	}
}
