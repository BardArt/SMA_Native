using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class GameplayModel : ConfiguracionDeUsuarioModelo, ISeccionesDeConfiguracionModel
	{
		[Label("FPS Counter", "US")]
		[Toggle]
		public bool ShowFpsCounter;

		[LabelLocalizado("Hide all pubic hair", "US")]
		[Toggle]
		public bool hidePubics;

		[LabelLocalizado("Sync Hair and Eyebrow Colors", "US")]
		[Toggle]
		public bool syncHairAndEyebrowColors;

		[LabelLocalizado("Sync Eyebrow and Pubes Colors", "US")]
		[Toggle]
		public bool syncEyebrowAndPubesColors;

		[Deslizable(decimalesDibujar = 1, wholeNumbers = false)]
		[Range(0.1f, 10f)]
		[Label("Semen Duration Modifier", "US")]
		[Descripcion("-Semen on skin typically lasts 6 minutes.", "US")]
		public float semenDurationMod = 1f;

		[LabelLocalizado("Hero Is Transparent", "US")]
		[Toggle]
		public bool heroSkinIsTransparent;

		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 100f)]
		[Label("Hero Transparency", "US")]
		public float heroSkinAlpha = 50f;

		[LabelLocalizado("Use Legacy Go To", "US")]
		[Toggle]
		public bool useLegacyGoTo;

		[LabelLocalizado("Hair Hue Restrictions", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel hairHueConstraint;

		[LabelLocalizado("Eyebrow Hue Restrictions", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel eyebrowHueConstraint;

		[LabelLocalizado("Pubes Hue Restrictions", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel pubesHueConstraint;

		[LabelLocalizado("Eye Hue Restrictions", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel eyeHueConstraint;

		[LabelLocalizado("Lipstick Hue Restrictions", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel lipstickHueConstraint;

		[LabelLocalizado("Nipple Hue Restrictions", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel nippleHueConstraint;

		[DescripcionLocalizado("Not all clothing items can be restricted.", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[LabelLocalizado("Clothing Hue Restrictions", "US")]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel clothingHueConstraint;

		[DescripcionLocalizado("Not all clothing items can be restricted.", "US")]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft)]
		[LabelLocalizado("Underwear Hue Restrictions", "US")]
		[Panel(tipo = TipoDePanel.hueContraintPanel)]
		public HueConstraintModel underwearHueConstraint;

		public override SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.gameplay;

		public static void SendToConfig(GameplayModel configModel)
		{
			ConfiguracionGeneralDeGamePlay instance = Singleton<ConfiguracionGeneralDeGamePlay>.instance;
			instance.current.ShowFpsCounter = configModel.ShowFpsCounter;
			instance.current.semenDurationMod = configModel.semenDurationMod;
			instance.current.hairHueConstraint = HueConstraintModel.Parce(configModel.hairHueConstraint);
			instance.current.eyebrowHueConstraint = HueConstraintModel.Parce(configModel.eyebrowHueConstraint);
			instance.current.pubesHueConstraint = HueConstraintModel.Parce(configModel.pubesHueConstraint);
			instance.current.eyeHueConstraint = HueConstraintModel.Parce(configModel.eyeHueConstraint);
			instance.current.lipstickHueConstraint = HueConstraintModel.Parce(configModel.lipstickHueConstraint);
			instance.current.nippleHueConstraint = HueConstraintModel.Parce(configModel.nippleHueConstraint);
			instance.current.clothingHueConstraint = HueConstraintModel.Parce(configModel.clothingHueConstraint);
			instance.current.underwearHueConstraint = HueConstraintModel.Parce(configModel.underwearHueConstraint);
			instance.current.syncHairAndEyebrowColors = configModel.syncHairAndEyebrowColors;
			instance.current.syncEyebrowAndPubesColors = configModel.syncEyebrowAndPubesColors;
			instance.current.hidePubics = configModel.hidePubics;
			instance.current.heroSkinIsTransparent = configModel.heroSkinIsTransparent;
			instance.current.heroSkinAlpha = Mathf.InverseLerp(0f, 100f, configModel.heroSkinAlpha);
			instance.current.useLegacyGoTo = configModel.useLegacyGoTo;
		}

		public static GameplayModel FromConfig(ConfiguracionGeneralDeGamePlay.UserData data)
		{
			return new GameplayModel
			{
				ShowFpsCounter = data.ShowFpsCounter,
				semenDurationMod = data.semenDurationMod,
				hairHueConstraint = HueConstraintModel.Parce(data.hairHueConstraint),
				eyebrowHueConstraint = HueConstraintModel.Parce(data.eyebrowHueConstraint),
				pubesHueConstraint = HueConstraintModel.Parce(data.pubesHueConstraint),
				eyeHueConstraint = HueConstraintModel.Parce(data.eyeHueConstraint),
				lipstickHueConstraint = HueConstraintModel.Parce(data.lipstickHueConstraint),
				nippleHueConstraint = HueConstraintModel.Parce(data.nippleHueConstraint),
				clothingHueConstraint = HueConstraintModel.Parce(data.clothingHueConstraint),
				underwearHueConstraint = HueConstraintModel.Parce(data.underwearHueConstraint),
				syncHairAndEyebrowColors = data.syncHairAndEyebrowColors,
				syncEyebrowAndPubesColors = data.syncEyebrowAndPubesColors,
				hidePubics = data.hidePubics,
				heroSkinIsTransparent = data.heroSkinIsTransparent,
				heroSkinAlpha = Mathf.Lerp(0f, 100f, data.heroSkinAlpha),
				useLegacyGoTo = data.useLegacyGoTo
			};
		}

		public static GameplayModel FromDiskConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeGamePlay>.instance.fromDisk);
		}

		public static GameplayModel FromCurrentConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeGamePlay>.instance.current);
		}

		public static GameplayModel FromDefaultConfig()
		{
			return FromConfig(ConfiguracionGeneralDeGamePlay.UserData.@default);
		}
	}
}
