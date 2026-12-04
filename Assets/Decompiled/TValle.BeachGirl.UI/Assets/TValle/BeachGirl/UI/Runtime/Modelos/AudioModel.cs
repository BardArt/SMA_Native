using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class AudioModel : ConfiguracionDeUsuarioModelo, IModeloBindableOnUIPanel, IConfigModel
	{
		[Label("Master", "US")]
		[Range(0f, 100f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float master;

		[Label("Ambient", "US")]
		[Range(0f, 100f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float ambient;

		[Label("Voice", "US")]
		[Range(0f, 100f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float voice;

		[Label("Breathing", "US")]
		[Range(0f, 100f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float breathing;

		public override SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.audio;

		public static void SendToConfig(AudioModel configModel)
		{
			ConfiguracionGeneralDeAudio instance = Singleton<ConfiguracionGeneralDeAudio>.instance;
			instance.master = Mathf.InverseLerp(0f, 100f, configModel.master);
			instance.ambiente = Mathf.InverseLerp(0f, 100f, configModel.ambient);
			instance.voice = Mathf.InverseLerp(0f, 100f, configModel.voice);
			instance.breathing = Mathf.InverseLerp(0f, 100f, configModel.breathing);
		}

		public static AudioModel FromConfig(ConfiguracionGeneralDeAudio.UserData data)
		{
			return new AudioModel
			{
				master = Mathf.Lerp(0f, 100f, data.master),
				ambient = Mathf.Lerp(0f, 100f, data.ambiente),
				voice = Mathf.Lerp(0f, 100f, data.voice),
				breathing = Mathf.Lerp(0f, 100f, data.breathing)
			};
		}

		public static AudioModel FromDiskConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeAudio>.instance.fromDisk);
		}

		public static AudioModel FromCurrentConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeAudio>.instance.current);
		}

		public static AudioModel FromDefaultConfig()
		{
			return FromConfig(ConfiguracionGeneralDeAudio.UserData.@default);
		}
	}
}
