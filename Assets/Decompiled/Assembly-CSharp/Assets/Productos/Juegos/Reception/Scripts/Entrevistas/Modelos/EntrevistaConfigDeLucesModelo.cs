using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Scene Lighting Control", "US", fontStyle = FontStyles.Bold, alignment = TextAlignmentOptions.Top, height = 50)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 500)]
	public class EntrevistaConfigDeLucesModelo : ConfigModel, IModeloBindableOnUIPanel, IConfigModel
	{
		[Serializable]
		[Modelo]
		[Label("Intensity", alignment = TextAlignmentOptions.MidlineLeft)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 170)]
		public class Intensity
		{
			[Label("Sunlight ", "US")]
			[Range(1f, 99f)]
			[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
			[DescripcionLocalizado("Value of one, will turn off the light.", "US")]
			public float sun;

			[Label("Indoor Primary", "US")]
			[Range(1f, 99f)]
			[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
			[DescripcionLocalizado("Value of one, will turn off the light.", "US")]
			public float indoorPrimaria;

			[Label("Indoor Secondary", "US")]
			[Range(1f, 99f)]
			[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
			[DescripcionLocalizado("Value of one, will turn off the light.", "US")]
			public float indoorSegundaria;
		}

		[Serializable]
		[Modelo]
		[Label("Spot Light Mode", alignment = TextAlignmentOptions.MidlineLeft)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 160)]
		public class AI
		{
			[Label("Mode", "US")]
			[DesplegableConToolTip]
			public ConfiguracionDeLucesDeScena.ModoDeLuz mode;

			[Label("Following Mode", "US")]
			[DesplegableConToolTip]
			public ConfiguracionDeLucesDeScena.ModoDeSeguimiento folloingMode = ConfiguracionDeLucesDeScena.ModoDeSeguimiento.chest;
		}

		[Modelo]
		public Intensity intensity = new Intensity();

		[Modelo]
		public AI spotLightAI = new AI();

		public static void SendToConfig(EntrevistaConfigDeLucesModelo configModel)
		{
			Singleton<ConfiguracionDeLucesDeScena>.instance.current.sunIntensity = MathfExtension.LerpConMedio(1f / 15f, 1f, 15f, Mathf.InverseLerp(1f, 99f, configModel.intensity.sun));
			Singleton<ConfiguracionDeLucesDeScena>.instance.current.indoorPrimariaIntensity = MathfExtension.LerpConMedio(1f / 30f, 1f, 30f, Mathf.InverseLerp(1f, 99f, configModel.intensity.indoorPrimaria));
			Singleton<ConfiguracionDeLucesDeScena>.instance.current.indoorSecondaryIntensity = MathfExtension.LerpConMedio(1f / 30f, 1f, 30f, Mathf.InverseLerp(1f, 99f, configModel.intensity.indoorSegundaria));
			if (Singleton<ConfiguracionDeLucesDeScena>.instance.current.sunIntensity <= 1f / 15f)
			{
				Singleton<ConfiguracionDeLucesDeScena>.instance.current.sunIntensity = 0f;
			}
			if (Singleton<ConfiguracionDeLucesDeScena>.instance.current.indoorPrimariaIntensity <= 1f / 30f)
			{
				Singleton<ConfiguracionDeLucesDeScena>.instance.current.indoorPrimariaIntensity = 0f;
			}
			if (Singleton<ConfiguracionDeLucesDeScena>.instance.current.indoorSecondaryIntensity <= 1f / 30f)
			{
				Singleton<ConfiguracionDeLucesDeScena>.instance.current.indoorSecondaryIntensity = 0f;
			}
			Singleton<ConfiguracionDeLucesDeScena>.instance.current.spotMode = configModel.spotLightAI.mode;
			Singleton<ConfiguracionDeLucesDeScena>.instance.current.spotModeFolloing = configModel.spotLightAI.folloingMode;
		}

		public static void FromConfig(EntrevistaConfigDeLucesModelo modelo, ConfiguracionDeLucesDeScena.User_Data data)
		{
			modelo.intensity.sun = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(1f / 15f, 1f, 15f, data.sunIntensity));
			modelo.intensity.indoorPrimaria = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(1f / 30f, 1f, 30f, data.indoorPrimariaIntensity));
			modelo.intensity.indoorSegundaria = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(1f / 30f, 1f, 30f, data.indoorSecondaryIntensity));
			modelo.spotLightAI.mode = data.spotMode;
			modelo.spotLightAI.folloingMode = data.spotModeFolloing;
		}

		public static void FromCurrentConfig(EntrevistaConfigDeLucesModelo modelo)
		{
			ConfiguracionDeLucesDeScena instance = Singleton<ConfiguracionDeLucesDeScena>.instance;
			(instance as IConfiguracionDeUsuario)?.OnGetted();
			FromConfig(modelo, instance.current);
		}

		public static void FromDefaultConfig(EntrevistaConfigDeLucesModelo modelo)
		{
			FromConfig(modelo, ConfiguracionDeLucesDeScena.User_Data.@default);
		}

		protected override void OnDirtyChanged()
		{
			base.OnDirtyChanged();
			RefreshDisables();
		}

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
			RefreshDisables();
		}

		public void RefreshDisables()
		{
			((base.panel?.elementoPorModelo["spotLightAI"] as IUIPanel)?.elementoPorModelo["folloingMode"] as IUIElementoRefreshable)?.Refresh();
		}
	}
}
