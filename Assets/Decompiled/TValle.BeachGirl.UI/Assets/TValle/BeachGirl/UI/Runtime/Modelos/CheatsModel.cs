using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class CheatsModel : ConfiguracionDeUsuarioModelo, IModeloBindableOnUIPanel, IConfigModel
	{
		[Serializable]
		[Modelo]
		[Label("Main Character Penis", alignment = TextAlignmentOptions.MidlineLeft)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 270)]
		public class Penis
		{
			[Toggle(enabled = false)]
			[Label("Activate", "US")]
			public bool activate;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Size", "US")]
			[Descripcion("-Huge supermassive sizes may glitch out the game.", "US")]
			[Descripcion("-From 0.5x(0) to 1x(50) to 5x(100)", "US")]
			public float penisLargo = 50f;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Thickness", "US")]
			[Descripcion("-Huge supermassive sizes may glitch out the game.", "US")]
			[Descripcion("-From 0.66x(0) to 1x(50) to 1.5x(100)", "US")]
			public float penisAncho = 50f;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Stiffness ", "US")]
			[Descripcion("-From 0.1x(0) to 1x(50) to 10x(100)", "US")]
			public float penisRigidez = 50f;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Sensitivity", "US")]
			[Descripcion("-How much pleasure male character gains over time. through his dick.", "US")]
			[Descripcion("-From 0.1x(0) to 1x(50) to 10x(100)", "US")]
			public float heroSensibility = 50f;

			[Desplegable]
			[Label("Resilience", "US")]
			[Descripcion("Male character will ignore cum damage lol.", "US")]
			public Resilience heroResilience;
		}

		[Serializable]
		[Modelo]
		[Label("Main Character Appearance", alignment = TextAlignmentOptions.MidlineLeft)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 270)]
		public class Appearance
		{
			[Toggle(enabled = false)]
			[Label("Activate", "US")]
			public bool activate;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Height", "US")]
			[Descripcion("-From 0.2x(0) to 1x(50) to 2x(100)", "US")]
			public float heroHeight = 50f;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Muscular", "US")]
			[Descripcion("-From 0.1x(0) to 1x(50) to 10x(100)", "US")]
			public float heroMuscular = 50f;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Fat", "US")]
			[Descripcion("-From 0.1x(0) to 1x(50) to 10x(100)", "US")]
			public float heroFat = 50f;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Thin", "US")]
			[Descripcion("-From 0.1x(0) to 1x(50) to 10x(100)", "US")]
			public float heroThin = 50f;

			[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
			[Range(0f, 100f)]
			[Label("Old", "US")]
			[Descripcion("-From 0.1x(0) to 1x(50) to 10x(100)", "US")]
			public float heroOld = 50f;
		}

		public enum Forgiveness
		{
			[Label("Vanilla", "US")]
			vanilla,
			[Label("Unconditional", "US")]
			unconditional
		}

		public enum Resilience
		{
			[Label("Vanilla", "US")]
			vanilla,
			[Label("Infinite", "US")]
			infinite
		}

		[Toggle(enabled = false)]
		[Label("Activate Cheats", "US")]
		[Descripcion("Affects All Options below.", "US")]
		public bool activate;

		[Toggle]
		[Label("Activate Cheating Dialogue Options", "US")]
		[Descripcion("Find them in the \"Chat\" dialogue option.", "US")]
		public bool activateDialogueCheats;

		[Deslizable(decimalesDibujar = 2, wholeNumbers = false)]
		[Range(0.01f, 1f)]
		[Label("Female Pain Gain Modifier", "US")]
		[Descripcion("-Value of One is Vanilla Gaining.", "US")]
		[Descripcion("-Will stack up with other effects/modifiers.", "US")]
		public float heroinePainGain = 1f;

		[Deslizable(decimalesDibujar = 2, wholeNumbers = false)]
		[Range(0.01f, 1f)]
		[Label("Female Annoyance Gain Modifier", "US")]
		[Descripcion("-Value of One is Vanilla Gaining.", "US")]
		[Descripcion("-Will stack up with other effects/modifiers.", "US")]
		public float heroineAngerGain = 1f;

		[Desplegable]
		[Label("Female Forgiveness", "US")]
		[Descripcion("Tell her to Wait, if she wants to leave.", "US")]
		public Forgiveness heroineForgiveness;

		[Modelo]
		public Penis penis = new Penis();

		[Modelo]
		public Appearance appearance = new Appearance();

		public override SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.cheats;

		public static void SendToConfig(CheatsModel configModel)
		{
			ConfiguracionGeneralDeCheats.UserData d = new ConfiguracionGeneralDeCheats.UserData
			{
				activated = configModel.activate,
				activateDialogueCheats = configModel.activateDialogueCheats,
				activatedPenis = configModel.penis.activate,
				penisRigidez = MathfExtension.LerpConMedio(0.1f, 1f, 10f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.penis.penisRigidez)),
				penisLargo = MathfExtension.LerpConMedio(0.5f, 1f, 5f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.penis.penisLargo)),
				penisAncho = MathfExtension.LerpConMedio(0.6666f, 1f, 1.5f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.penis.penisAncho)),
				heroSensibility = MathfExtension.LerpConMedio(0.1f, 1f, 10f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.penis.heroSensibility)),
				heroIsResilience = ((configModel.penis.heroResilience != Resilience.vanilla) ? true : false),
				activatedAppearance = configModel.appearance.activate,
				heroHeight = MathfExtension.LerpConMedio(0.2f, 1f, 2f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.appearance.heroHeight)),
				heroMuscular = MathfExtension.LerpConMedio(0.1f, 1f, 10f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.appearance.heroMuscular)),
				heroFat = MathfExtension.LerpConMedio(0.1f, 1f, 10f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.appearance.heroFat)),
				heroThin = MathfExtension.LerpConMedio(0.1f, 1f, 10f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.appearance.heroThin)),
				heroOld = MathfExtension.LerpConMedio(0.1f, 1f, 10f, MathfExtension.InverseLerpConMedio(0f, 50f, 100f, configModel.appearance.heroOld)),
				heroinePainGain = Mathf.Clamp(configModel.heroinePainGain, 0.01f, 1f),
				heroineAngerGain = Mathf.Clamp(configModel.heroineAngerGain, 0.01f, 1f),
				heroineIsForgiveness = ((configModel.heroineForgiveness != Forgiveness.vanilla) ? true : false)
			};
			Singleton<ConfiguracionGeneralDeCheats>.instance.OverrideUserData(d);
		}

		public static CheatsModel FromDiskConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeCheats>.instance.fromDisk);
		}

		public static CheatsModel FromCurrentConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeCheats>.instance.current);
		}

		public static CheatsModel FromDefaultConfig()
		{
			return FromConfig(ConfiguracionGeneralDeCheats.UserData.@default);
		}

		public static CheatsModel FromConfig(ConfiguracionGeneralDeCheats.UserData data)
		{
			return new CheatsModel
			{
				activate = data.activated,
				activateDialogueCheats = data.activateDialogueCheats,
				penis = 
				{
					activate = data.activatedPenis,
					penisRigidez = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.1f, 1f, 10f, data.penisRigidez)),
					penisLargo = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.5f, 1f, 5f, data.penisLargo)),
					penisAncho = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.6666f, 1f, 1.5f, data.penisAncho)),
					heroSensibility = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.1f, 1f, 10f, data.heroSensibility)),
					heroResilience = (data.heroIsResilience ? Resilience.infinite : Resilience.vanilla)
				},
				appearance = 
				{
					activate = data.activatedAppearance,
					heroHeight = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.2f, 1f, 2f, data.heroHeight)),
					heroMuscular = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.1f, 1f, 10f, data.heroMuscular)),
					heroFat = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.1f, 1f, 10f, data.heroFat)),
					heroThin = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.1f, 1f, 10f, data.heroThin)),
					heroOld = MathfExtension.LerpConMedio(0f, 50f, 100f, MathfExtension.InverseLerpConMedio(0.1f, 1f, 10f, data.heroOld))
				},
				heroinePainGain = Mathf.Clamp(data.heroinePainGain, 0.01f, 1f),
				heroineAngerGain = Mathf.Clamp(data.heroineAngerGain, 0.01f, 1f),
				heroineForgiveness = (data.heroineIsForgiveness ? Forgiveness.unconditional : Forgiveness.vanilla)
			};
		}
	}
}
