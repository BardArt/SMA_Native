using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class Localization
	{
		private static bool useDefaultIfUndefined = true;

		public static string Language { get; set; }

		public static bool IsDefaultLanguage => string.IsNullOrEmpty(Language);

		public static bool UseDefaultIfUndefined
		{
			get
			{
				return useDefaultIfUndefined;
			}
			set
			{
				useDefaultIfUndefined = value;
			}
		}

		public static string GetLanguage(SystemLanguage systemLanguage)
		{
			return systemLanguage switch
			{
				SystemLanguage.Afrikaans => "af", 
				SystemLanguage.Arabic => "ar", 
				SystemLanguage.Basque => "eu", 
				SystemLanguage.Belarusian => "be", 
				SystemLanguage.Bulgarian => "bg", 
				SystemLanguage.Catalan => "ca", 
				SystemLanguage.Chinese => "zh", 
				SystemLanguage.Czech => "cs", 
				SystemLanguage.Danish => "da", 
				SystemLanguage.Dutch => "nl", 
				SystemLanguage.English => "en", 
				SystemLanguage.Estonian => "et", 
				SystemLanguage.Faroese => "fo", 
				SystemLanguage.Finnish => "fi", 
				SystemLanguage.French => "fr", 
				SystemLanguage.German => "de", 
				SystemLanguage.Greek => "el", 
				SystemLanguage.Hebrew => "he", 
				SystemLanguage.Hungarian => "hu", 
				SystemLanguage.Icelandic => "is", 
				SystemLanguage.Indonesian => "id", 
				SystemLanguage.Italian => "it", 
				SystemLanguage.Japanese => "ja", 
				SystemLanguage.Korean => "ko", 
				SystemLanguage.Latvian => "lv", 
				SystemLanguage.Lithuanian => "lt", 
				SystemLanguage.Norwegian => "no", 
				SystemLanguage.Polish => "pl", 
				SystemLanguage.Portuguese => "pt", 
				SystemLanguage.Romanian => "ro", 
				SystemLanguage.Russian => "ru", 
				SystemLanguage.SerboCroatian => "sr", 
				SystemLanguage.Slovak => "sk", 
				SystemLanguage.Slovenian => "sl", 
				SystemLanguage.Spanish => "es", 
				SystemLanguage.Swedish => "sv", 
				SystemLanguage.Thai => "th", 
				SystemLanguage.Turkish => "tr", 
				SystemLanguage.Ukrainian => "uk", 
				SystemLanguage.Vietnamese => "vi", 
				_ => null, 
			};
		}
	}
}
