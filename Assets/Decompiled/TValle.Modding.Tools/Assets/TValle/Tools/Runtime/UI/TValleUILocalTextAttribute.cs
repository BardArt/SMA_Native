using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.Tools.Runtime.UI.Globals;

namespace Assets.TValle.Tools.Runtime.UI
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public abstract class TValleUILocalTextAttribute : TValleUIAttribute
	{
		private static Dictionary<(Type, Type, int), Dictionary<Language, string>> m_localizedStrings = new Dictionary<(Type, Type, int), Dictionary<Language, string>>();

		private static readonly Dictionary<string, string> firstCharToUpperCache = new Dictionary<string, string>();

		public Language localizationID { get; set; } = Language.en;

		public string text { get; set; }

		public TValleUILocalTextAttribute()
			: base(0)
		{
		}

		public TValleUILocalTextAttribute(string text, Language localizationID)
			: this(text)
		{
			this.localizationID = localizationID;
		}

		public TValleUILocalTextAttribute(string text)
			: base(0)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text", "text null reference.");
			}
			this.text = text;
		}

		public static string Localizado<Tenum, TLocal>(Tenum valor, Language localizacion) where Tenum : Enum, IConvertible where TLocal : TValleUILocalTextAttribute
		{
			Type typeFromHandle = typeof(Tenum);
			Type typeFromHandle2 = typeof(TLocal);
			InitLocalStrings(typeFromHandle, valor, out var dicc, typeFromHandle2);
			return UITextLocalizator.instance.GetLocalizedText(GetLocalizado(typeFromHandle, valor, dicc, localizacion));
		}

		public static string Localizado<Tenum>(Tenum valor, Language localizacion) where Tenum : Enum, IConvertible
		{
			Type typeFromHandle = typeof(Tenum);
			InitLocalStrings(typeFromHandle, valor, out var dicc);
			return UITextLocalizator.instance.GetLocalizedText(GetLocalizado(typeFromHandle, valor, dicc, localizacion));
		}

		public static string Localizado(Type enumType, object enumValue, Language localizacion)
		{
			InitLocalStrings(enumType, enumValue, out var dicc);
			return UITextLocalizator.instance.GetLocalizedText(GetLocalizado(enumType, enumValue, dicc, localizacion));
		}

		public static string Localizado(Type enumType, Type localType, object enumValue, Language localizacion)
		{
			InitLocalStrings(enumType, enumValue, out var dicc, localType);
			return UITextLocalizator.instance.GetLocalizedText(GetLocalizado(enumType, enumValue, dicc, localizacion));
		}

		public static string LocalizadoFirstCharToUpper<Tenum>(Tenum valor, Language localizacion) where Tenum : Enum, IConvertible
		{
			Type typeFromHandle = typeof(Tenum);
			InitLocalStrings(typeFromHandle, valor, out var dicc);
			return FirstCharToUpper(UITextLocalizator.instance.GetLocalizedText(GetLocalizado(typeFromHandle, valor, dicc, localizacion)));
		}

		private static string GetLocalizado(Type enumType, object enumValue, Dictionary<Language, string> dicc, Language localizacion)
		{
			if (dicc.TryGetValue(localizacion, out var value))
			{
				return value;
			}
			if (dicc.TryGetValue(Language.en, out value))
			{
				return value;
			}
			return Enum.GetName(enumType, enumValue);
		}

		private static void InitLocalStrings(Type enumType, object enumValue, out Dictionary<Language, string> dicc, Type localType = null)
		{
			int item = Convert.ToInt32(enumValue);
			if (localType == null)
			{
				localType = typeof(TValleUILocalTextAttribute);
			}
			(Type, Type, int) key = (enumType, localType, item);
			if (!m_localizedStrings.TryGetValue(key, out dicc))
			{
				dicc = new Dictionary<Language, string>();
				m_localizedStrings.Add(key, dicc);
				InitLocal(enumType, localType, enumValue, dicc);
			}
		}

		private static void InitLocal(Type enumType, Type localType, object enumValue, Dictionary<Language, string> dicc)
		{
			string name = Enum.GetName(enumType, enumValue);
			TValleUILocalTextAttribute[] array = enumType.GetField(name).GetCustomAttributes(inherit: false).OfType<TValleUILocalTextAttribute>()
				.ToArray();
			if (localType != typeof(TValleUILocalTextAttribute))
			{
				array = array.Where((TValleUILocalTextAttribute a) => a.GetType() == localType).ToArray();
			}
			if (array.Length != 0)
			{
				TValleUILocalTextAttribute[] array2 = array;
				foreach (TValleUILocalTextAttribute tValleUILocalTextAttribute in array2)
				{
					if (!dicc.ContainsKey(tValleUILocalTextAttribute.localizationID))
					{
						dicc.Add(tValleUILocalTextAttribute.localizationID, tValleUILocalTextAttribute.text);
					}
				}
			}
			else
			{
				dicc.Add(Language.en, name);
			}
		}

		public static string FirstCharToUpper(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (input == "")
			{
				throw new ArgumentException("input cannot be empty", "input");
			}
			if (firstCharToUpperCache.TryGetValue(input, out var value))
			{
				return value;
			}
			string text = input[0].ToString().ToUpper() + input.Substring(1);
			firstCharToUpperCache[input] = text;
			return text;
		}
	}
}
