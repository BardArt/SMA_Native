using System;
using System.IO;
using UnityEngine;

namespace Assets
{
	public static class GameFolders
	{
		public enum TipoMod
		{
			ropa,
			scripts
		}

		public enum Tipo
		{
			general = 0,
			[Obsolete("OLD", true)]
			save = 1,
			config = 2,
			[Obsolete("OLD", true)]
			saveV1 = 3,
			saveV2 = 6,
			characters = 4,
			charactersV2 = 7,
			[Obsolete("", true)]
			autoRatingPortraits = 5,
			autoRatingPortraitsV2 = 8,
			poses = 9,
			ropa = 10,
			gestos = 11,
			makeover = 12,
			moddingRopa = 50,
			moddingScripts = 51,
			saveLatestVersion = 99,
			testing = 100
		}

		public static readonly string companyName;

		public static readonly string productName;

		[Obsolete("", true)]
		public const string saveVersion = "v0.003";

		[Obsolete("", true)]
		public const string saveVersion1 = "v0.01";

		public const string saveVersion2 = "v08";

		public const string saveVersion3 = "v1";

		public static Tipo latestSave => Tipo.saveV2;

		static GameFolders()
		{
			companyName = Application.companyName;
			productName = "Some Modeling Agency";
		}

		public static string Obtener(Tipo tipo)
		{
			return tipo switch
			{
				Tipo.saveV2 => ToSavesV3(), 
				Tipo.characters => ToCharactersV3(), 
				Tipo.charactersV2 => ToCharactersV3(), 
				Tipo.autoRatingPortraitsV2 => ToAutoRatingProfilesV3(), 
				Tipo.general => General(), 
				Tipo.config => ToConfigs(), 
				Tipo.poses => ToPoses3(), 
				Tipo.ropa => ToOutfit3(), 
				Tipo.gestos => ToGestos(), 
				Tipo.makeover => ToMakeover(), 
				Tipo.testing => ToTesting(), 
				Tipo.moddingRopa => ToModding(TipoMod.ropa), 
				Tipo.moddingScripts => ToModding(TipoMod.scripts), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static string Local()
		{
			return Application.dataPath;
		}

		public static string General()
		{
			string text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			if (!string.IsNullOrWhiteSpace(companyName))
			{
				text = Path.Combine(text, companyName);
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
				}
			}
			if (!string.IsNullOrWhiteSpace(productName))
			{
				text = Path.Combine(text, productName);
				DirectoryInfo directoryInfo2 = Directory.CreateDirectory(text);
				if (!directoryInfo2.Exists)
				{
					directoryInfo2.Create();
				}
			}
			return text;
		}

		public static string ToDebugPrints()
		{
			string text = Path.Combine(General(), "DEBUG_PRINT");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToSaves()
		{
			string text = Path.Combine(General(), "Save", "v0.003");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToSavesV1()
		{
			string text = Path.Combine(General(), "Save", "v0.01");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToSavesV2()
		{
			string text = Path.Combine(General(), "Save", "v08");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToSavesV3()
		{
			string text = Path.Combine(General(), "Save", "v1");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToCharactersV1()
		{
			string text = Path.Combine(General(), "Characters", "v0.01");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToAutoRatingProfilesV1()
		{
			string text = Path.Combine(General(), "Profiles", "v0.01");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToCharactersV2()
		{
			string text = Path.Combine(General(), "Characters", "v08");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToCharactersV3()
		{
			string text = Path.Combine(General(), "Characters", "v1");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToOutfit()
		{
			string text = Path.Combine(General(), "Outfits", "v08");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToOutfit3()
		{
			string text = Path.Combine(General(), "Outfits", "v1");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToGestos()
		{
			string text = Path.Combine(General(), "Gestures", "v1");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToMakeover()
		{
			string text = Path.Combine(General(), "Makeover", "v1");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToPoses()
		{
			string text = Path.Combine(General(), "Poses", "v08");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToPoses3()
		{
			string text = Path.Combine(General(), "Poses", "v1");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		[Obsolete("", true)]
		public static string ToAutoRatingProfilesV2()
		{
			string text = Path.Combine(General(), "Profiles", "v08");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToAutoRatingProfilesV3()
		{
			string text = Path.Combine(General(), "Profiles", "v1");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToModding(TipoMod tipo)
		{
			string obj = Path.Combine(path3: tipo switch
			{
				TipoMod.ropa => "Clothing", 
				TipoMod.scripts => "Scripts", 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			}, path1: General(), path2: "Mods");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(obj);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return obj;
		}

		public static string ToTesting()
		{
			string text = Path.Combine(General(), "TESTING");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string ToConfigs()
		{
			string text = Path.Combine(General(), "Config");
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return text;
		}

		public static string GameDebugPrintPath(string fileName)
		{
			return Path.Combine(ToDebugPrints(), fileName + ".txt");
		}
	}
}
