using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets
{
	public sealed class ConfiguracionGeneralDeGamePlay : Singleton<ConfiguracionGeneralDeGamePlay>
	{
		[Serializable]
		public struct UserData
		{
			public float semenDurationMod;

			public HueConstraint hairHueConstraint;

			public HueConstraint eyebrowHueConstraint;

			public HueConstraint pubesHueConstraint;

			public HueConstraint eyeHueConstraint;

			public HueConstraint lipstickHueConstraint;

			public HueConstraint nippleHueConstraint;

			public HueConstraint clothingHueConstraint;

			public HueConstraint underwearHueConstraint;

			public bool syncHairAndEyebrowColors;

			public bool syncEyebrowAndPubesColors;

			public bool hidePubics;

			public bool heroSkinIsTransparent;

			public float heroSkinAlpha;

			public bool useLegacyGoTo;

			public bool ShowFpsCounter;

			public static UserData @default => new UserData
			{
				semenDurationMod = 1f,
				hairHueConstraint = HueConstraint.all,
				eyebrowHueConstraint = HueConstraint.all,
				pubesHueConstraint = HueConstraint.all,
				eyeHueConstraint = HueConstraint.all,
				lipstickHueConstraint = HueConstraint.all,
				nippleHueConstraint = new HueConstraint
				{
					Red = true,
					Orange = true,
					Magenta = true
				},
				clothingHueConstraint = HueConstraint.all,
				underwearHueConstraint = HueConstraint.all,
				syncHairAndEyebrowColors = true,
				syncEyebrowAndPubesColors = true,
				hidePubics = false,
				heroSkinIsTransparent = false,
				heroSkinAlpha = 0.5f,
				useLegacyGoTo = false
			};
		}

		[Serializable]
		public struct HueConstraint
		{
			public bool Red;

			public bool Orange;

			public bool Yellow;

			public bool Chartreuse;

			public bool Green;

			public bool Aquamarine;

			public bool AquaBlue;

			public bool Cobalt;

			public bool Blue;

			public bool Violet;

			public bool Purple;

			public bool Magenta;

			public static HueConstraint all => new HueConstraint
			{
				Red = true,
				Orange = true,
				Yellow = true,
				Chartreuse = true,
				Green = true,
				Aquamarine = true,
				AquaBlue = true,
				Cobalt = true,
				Blue = true,
				Violet = true,
				Purple = true,
				Magenta = true
			};

			public Color Apply(Color input)
			{
				Color.RGBToHSV(input, out var H, out var S, out var V);
				if (HueEsValido(H.InterpretarHue()))
				{
					return input;
				}
				float hueValue = H;
				float hueValue2 = H;
				Hue hue = Hue.rojo;
				Hue hue2 = Hue.rojo;
				bool flag = false;
				bool flag2 = false;
				float num = 0f;
				float num2 = 0f;
				int num3 = 0;
				while (!flag && !flag2 && num3 < 6)
				{
					hue = hueValue.MasCercaArriba(out var distance);
					hue2 = hueValue2.MasCercaAbajo(out var distance2);
					num += distance;
					num2 += distance2;
					flag = HueEsValido(hue);
					flag2 = HueEsValido(hue2);
					hueValue = hue.InterpretarHue_Inverse();
					hueValue2 = hue2.InterpretarHue_Inverse();
					num3++;
				}
				if (!flag && !flag2)
				{
					return Color.black;
				}
				Hue hue3;
				if (flag && flag2)
				{
					hue3 = ((!(num <= num2)) ? hue2 : hue);
				}
				else if (flag)
				{
					hue3 = hue;
				}
				else
				{
					if (!flag2)
					{
						throw new ArgumentOutOfRangeException();
					}
					hue3 = hue2;
				}
				Color result = Color.HSVToRGB(hue3.InterpretarHue_Inverse(), S, V);
				result.a = input.a;
				return result;
			}

			public bool HueEsValido(Hue hue)
			{
				return hue switch
				{
					Hue.rojo => Red, 
					Hue.naranja => Orange, 
					Hue.amarillo => Yellow, 
					Hue.chartreuse => Chartreuse, 
					Hue.verde => Green, 
					Hue.acuamarino => Aquamarine, 
					Hue.aquaBlue => AquaBlue, 
					Hue.cobalt => Cobalt, 
					Hue.azul => Blue, 
					Hue.violeta => Violet, 
					Hue.morado => Purple, 
					Hue.magenta => Magenta, 
					_ => throw new ArgumentOutOfRangeException(hue.ToString()), 
				};
			}
		}

		public bool UseDiskData = true;

		public UserData current = UserData.@default;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_existeiaSave;

		public UserData fromDisk => FromDisk();

		public bool primeraVez => !m_existeiaSave;

		public event Action<ConfiguracionGeneralDeGamePlay> changed;

		private UserData FromDisk()
		{
			bool existeiaSave;
			return FromDisk(out existeiaSave);
		}

		private UserData FromDisk(out bool existeiaSave)
		{
			return ArchivosEnDisco.GetOrSaveJsonZipped(current, GameFolders.Tipo.config, "Gameplay", ".sav", out existeiaSave);
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				PlayerPrefs.SetInt("UnitySelectMonitor", 0);
				if (UseDiskData || !Application.isEditor)
				{
					UseDiskData = true;
					current = FromDisk(out m_existeiaSave);
				}
			}
		}

		public void SaveToDisk()
		{
			try
			{
				string str = JsonUtility.ToJson(current);
				string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.config, "Gameplay", ".sav");
				byte[] byteArray = Zipiry.Zip(str);
				ArchivosEnDisco.GuardarADisco(filePath, byteArray);
			}
			finally
			{
				OnChangedByUser();
			}
		}

		public void OnChangedByUser()
		{
			this.changed?.Invoke(this);
		}
	}
}
