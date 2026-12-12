using System;
using System.Linq;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using TMPro;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class GraphicsModel : ConfiguracionDeUsuarioModelo, IModeloBindableOnUIPanel, IConfigModel
	{
		[Serializable]
		[Modelo]
		[Label("Post Process Effects", alignment = TextAlignmentOptions.MidlineLeft)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 375)]
		public class PostEffectsModel
		{
			[Toggle]
			[Label("Ambient occlusion", "US")]
			public bool ambientOcclusion;

			[Toggle]
			[Label("Anti-aliasing", "US")]
			public bool antiAliasing;

			[Toggle]
			[Label("Bloom", "US")]
			public bool bloom;

			[Toggle]
			[Label("Color/Gamma correction", "US")]
			public bool clorCorrection;

			[Toggle]
			[Label("Depth of field", "US")]
			public bool depthOfField;

			[Toggle]
			[Label("Film grain", "US")]
			public bool filmGrain;

			[Toggle]
			[Label("Motion blur", "US")]
			public bool motionBlur;

			[Toggle]
			[Label("Volumetric Fog", "US")]
			public bool volumetricFog;
		}

		public enum FullScreenTypo
		{
			[Label("Exclusive Full Screen", "US")]
			ExclusiveFullScreen,
			[Label("Full Screen Window", "US")]
			FullScreenWindow
		}

		[Toggle]
		[Label("Use Full Screen", "US")]
		public bool fullScreen;

		[Desplegable]
		[Label("Full Screen Mode", "US")]
		public FullScreenTypo fullScreenTypo;

		[Label("Exclusive Full Screen Refresh Rate", "US")]
		[DesplegableHelpBoton]
		[SecondaryActionDelegate(method = "ShowGuide_RefreshRate")]
		public double frecuencia;

		[Label("Resolution", "US")]
		[Descripcion("-It is recommended to select your monitor native resolution.", "US")]
		[Linked(to = "frecuencia")]
		[Desplegable]
		public Resolution resolucion;

		[Label("vSync Count", "US")]
		[SecondaryActionDelegate(method = "ShowGuide_VSync")]
		[DeslizableHelpBoton(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 3f)]
		public float vsyncCount;

		[Label("Render Scale", "US")]
		[Descripcion("-Try to get stable fps\n-Game works better with stable fps", "US")]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(25f, 100f)]
		public float ressScale;

		[Label("Image Quality", "US")]
		[Desplegable]
		public ConfiguracionGeneralDeGraficos.Quality quality;

		[Label("Hair Quality", "US")]
		[Descripcion("-Hair does not look good?\n Go to Troubleshooting", "US", fontSize = 14)]
		[Desplegable]
		public ConfiguracionGeneralDeGraficos.HairQuality hairQuality;

		[Toggle]
		[Label("Normal Recalculation", "US")]
		[Descripcion("-Disable to use legacy normal recalculation. Enable for full-body normal recalculation of female models, including their clothing.", "US", fontSize = 11)]
		public bool fullBodyNormalRecalculation;

		[Modelo]
		public PostEffectsModel postEffectsModel = new PostEffectsModel();

		public override SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.graphics;

		[ModeloExtraData(para = "frecuencia")]
		protected double[] frecuencias { get; set; }

		protected RefreshRate[] frecuenciaRatios { get; set; }

		[ModeloExtraData(para = "resolucion")]
		protected Resolution[] resoluciones { get; set; }

		private Resolution[] DisplayResolutions;

		public static void SendToConfig(GraphicsModel configModel)
		{
			FullScreenMode fullScreenMode = configModel.fullScreenTypo switch
			{
				FullScreenTypo.ExclusiveFullScreen => (!configModel.fullScreen) ? FullScreenMode.Windowed : FullScreenMode.ExclusiveFullScreen, 
				FullScreenTypo.FullScreenWindow => configModel.fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed, 
				_ => throw new ArgumentOutOfRangeException(configModel.fullScreenTypo.ToString()), 
			};
			ConfiguracionGeneralDeGraficos instance = Singleton<ConfiguracionGeneralDeGraficos>.instance;
			instance.fullScreenMode = fullScreenMode;
			instance.resolution = configModel.resolucion;
			instance.ressScale = Mathf.RoundToInt(configModel.ressScale);
			instance.quality = configModel.quality;
			instance.hairQuality = configModel.hairQuality;
			instance.current.fullBodyNormalRecalculation = configModel.fullBodyNormalRecalculation;
			instance.current.volumetricFog = configModel.postEffectsModel.volumetricFog;
			instance.current.antiAliasing = configModel.postEffectsModel.antiAliasing;
			instance.current.ambientOcclusion = configModel.postEffectsModel.ambientOcclusion;
			instance.current.bloom = configModel.postEffectsModel.bloom;
			instance.current.depthOfField = configModel.postEffectsModel.depthOfField;
			instance.current.motionBlur = configModel.postEffectsModel.motionBlur;
			instance.current.clorCorrection = configModel.postEffectsModel.clorCorrection;
			instance.current.filmGrain = configModel.postEffectsModel.filmGrain;
			instance.current.vSyncCount = Mathf.Clamp(Mathf.FloorToInt(configModel.vsyncCount), 0, 3);
			((IConfiguracionDeUsuario)instance).OnSetted();
		}

		public static GraphicsModel FromDiskConfig()
		{
			ConfiguracionGeneralDeGraficos instance = Singleton<ConfiguracionGeneralDeGraficos>.instance;
			((IConfiguracionDeUsuario)instance).OnGetted();
			return FromConfig(instance.fromDisk);
		}

		public static GraphicsModel FromCurrentConfig()
		{
			ConfiguracionGeneralDeGraficos instance = Singleton<ConfiguracionGeneralDeGraficos>.instance;
			((IConfiguracionDeUsuario)instance).OnGetted();
			return FromConfig(instance.current);
		}

		public static GraphicsModel FromDefaultConfig()
		{
			return FromConfig(ConfiguracionGeneralDeGraficos.UserData.@default);
		}

		public static GraphicsModel FromConfig(ConfiguracionGeneralDeGraficos.UserData data)
		{
			GraphicsModel graphicsModel = new GraphicsModel();
			FullScreenTypo fullScreenTypo;
			bool flag;
			switch (data.FullScreenMode)
			{
			case FullScreenMode.ExclusiveFullScreen:
				fullScreenTypo = FullScreenTypo.ExclusiveFullScreen;
				flag = true;
				break;
			case FullScreenMode.FullScreenWindow:
			case FullScreenMode.MaximizedWindow:
				fullScreenTypo = FullScreenTypo.FullScreenWindow;
				flag = true;
				break;
			case FullScreenMode.Windowed:
				fullScreenTypo = FullScreenTypo.ExclusiveFullScreen;
				flag = false;
				break;
			default:
				throw new ArgumentOutOfRangeException(data.FullScreenMode.ToString());
			}
			graphicsModel.fullScreenTypo = fullScreenTypo;
			graphicsModel.fullScreen = flag;
			Resolution resolutionUnity = data.ResolutionUnity;
			graphicsModel.frecuencia = resolutionUnity.refreshRateRatio.value;
			graphicsModel.resolucion = resolutionUnity;
			graphicsModel.ressScale = data.RessScale;
			graphicsModel.quality = data.Quality;
			graphicsModel.hairQuality = data.HairQuality;
			graphicsModel.fullBodyNormalRecalculation = data.fullBodyNormalRecalculation;
			graphicsModel.postEffectsModel.volumetricFog = data.volumetricFog;
			graphicsModel.postEffectsModel.antiAliasing = data.antiAliasing;
			graphicsModel.postEffectsModel.ambientOcclusion = data.ambientOcclusion;
			graphicsModel.postEffectsModel.bloom = data.bloom;
			graphicsModel.postEffectsModel.depthOfField = data.depthOfField;
			graphicsModel.postEffectsModel.motionBlur = data.motionBlur;
			graphicsModel.postEffectsModel.clorCorrection = data.clorCorrection;
			graphicsModel.postEffectsModel.filmGrain = data.filmGrain;
			graphicsModel.vsyncCount = Mathf.Clamp(data.vSyncCount, 0, 3);
			return graphicsModel;
		}

		[MemberValueChangedListener(member = "frecuencia")]
		protected void OnFrecuenciaChanged(IUIElementoConValor elemento)
		{
			IUIElementoConValor resolutionElement = (IUIElementoConValor)base.panel.elementoPorModelo["resolucion"];
			Resolution preferred = resolutionElement.GetValor() is Resolution current ? current : resolucion;
			ReloadResolutions(Convert.ToDouble(elemento.GetValor()));
			(elemento as IUIElementoConInvertLinkedElements)?.RefreshInvertLinked();
			resolutionElement.SetValor(GetClosestResolution(preferred), silenced: true);
		}

		protected override void Bindig()
		{
			base.Bindig();
			DisplayResolutions = Screen.resolutions.Where(res => res.refreshRateRatio.denominator != 0u).ToArray();
			if (DisplayResolutions.Length == 0)
			{
				Resolution current = Screen.currentResolution;
				current.width = current.width > 0 ? current.width : Screen.width;
				current.height = current.height > 0 ? current.height : Screen.height;
				if (current.refreshRateRatio.denominator == 0u)
				{
					current.refreshRateRatio = new RefreshRate { denominator = 1u };
				}
				DisplayResolutions = new[] { current };
			}
			frecuenciaRatios = DisplayResolutions.Select(res => res.refreshRateRatio).Distinct().OrderBy(rate => rate.value).ToArray();
			frecuencias = frecuenciaRatios.Select(rate => rate.value).Distinct().ToArray();
			if (!frecuencias.Contains(frecuencia))
			{
				frecuencia = frecuencias.OrderBy(rate => Math.Abs(rate - frecuencia)).First();
			}
			ReloadResolutions(frecuencia);
			resolucion = GetClosestResolution(resolucion);
		}

		private Resolution GetClosestResolution(Resolution Preferred)
		{
			return resoluciones.OrderBy(res => Math.Abs((long)res.width - Preferred.width) + Math.Abs((long)res.height - Preferred.height)).First();
		}

		public void ReloadResolutions(double freq)
		{
			ReloadResolutions(DisplayResolutions ?? Screen.resolutions, freq);
		}

		public void ReloadResolutions(Resolution[] resolutions, RefreshRate freq)
		{
			resoluciones = resolutions.Where((Resolution res) => res.refreshRateRatio.value == freq.value).ToArray();
		}

		public void ReloadResolutions(Resolution[] resolutions, double freq)
		{
			resoluciones = resolutions.Where((Resolution res) => res.refreshRateRatio.value == freq).ToArray();
		}

		private void ShowGuide_VSync()
		{
			InfoDialog modalPanel = Singleton<ModalWindow>.instance.MostrarBigInfoDialog();
			modalPanel.pregunta.text = "-<B>Zero</B> to turn off vSync.\n-<B>One</B> to turn on vSync, waiting for a single screen refresh.\n-<B>Two</B> to turn on vSync, waiting for two screen refreshes.\n  (limiting the max FPS to half the refresh rate of the monitor)\n <B><I> and so on...</B></I>\n\n\n<I>The physics engine in the game runs at a constant 120 frames per second. Allow the game to run at no more than 120 frames per second for the best experience.</I>";
			modalPanel.aceptar.onClick.AddListener(delegate
			{
				if (Singleton<ModalWindow>.IsInScene)
				{
					Singleton<ModalWindow>.instance.Clear(modalPanel);
				}
			});
		}

		private void ShowGuide_RefreshRate()
		{
			InfoDialog modalPanel = Singleton<ModalWindow>.instance.MostrarBigInfoDialog();
			modalPanel.pregunta.text = "The physics engine in the game runs at a constant 120 frames per second. Allow the game to run at no more than 120 frames per second for the best experience.";
			modalPanel.aceptar.onClick.AddListener(delegate
			{
				if (Singleton<ModalWindow>.IsInScene)
				{
					Singleton<ModalWindow>.instance.Clear(modalPanel);
				}
			});
		}
	}
}
