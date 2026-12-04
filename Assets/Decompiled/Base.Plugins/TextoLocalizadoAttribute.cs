using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets;
using Assets.Base.Plugins.Runtime.UI;
using Assets.Base.Plugins.Runtime.UI.Globales;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public abstract class TextoLocalizadoAttribute : OrderAttribute
{
	private static Dictionary<(Type, Type, int), Dictionary<string, string>> m_localizedStringsForEnums = new Dictionary<(Type, Type, int), Dictionary<string, string>>();

	private static Dictionary<(MemberInfo fieldInfo, Type localizationTypo, string localizacion), string> m_localizedStringsForMembers = new Dictionary<(MemberInfo, Type, string), string>();

	private static List<TextoLocalizadoAttribute> m_TempTEXTLOCAL = new List<TextoLocalizadoAttribute>();

	public string localizationID { get; set; } = "US";

	public string text { get; set; }

	public TextoLocalizadoAttribute()
		: base(0)
	{
	}

	public TextoLocalizadoAttribute(string text, string localizationID)
		: this(text)
	{
		if (localizationID == null)
		{
			throw new ArgumentNullException("localizationID", "localizationID null reference.");
		}
		this.localizationID = localizationID;
	}

	public TextoLocalizadoAttribute(string text)
		: base(0)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text", "text null reference.");
		}
		this.text = text;
		localizationID = "US";
	}

	public static string Localizado(MemberInfo fieldInfo, string localizacion)
	{
		if (m_localizedStringsForMembers.TryGetValue((fieldInfo, typeof(TextoLocalizadoAttribute), localizacion), out var value))
		{
			return LocalizadorDeUI.instance.GetLocalizedText(value);
		}
		return GetCurrentLocalization<TextoLocalizadoAttribute>(fieldInfo, fieldInfo.GetCustomAttributes(), localizacion);
	}

	public static string Localizado<T_Buscando>(MemberInfo fieldInfo, string localizacion) where T_Buscando : TextoLocalizadoAttribute
	{
		if (m_localizedStringsForMembers.TryGetValue((fieldInfo, typeof(T_Buscando), localizacion), out var value))
		{
			return LocalizadorDeUI.instance.GetLocalizedText(value);
		}
		return GetCurrentLocalization<T_Buscando>(fieldInfo, fieldInfo.GetCustomAttributes(), localizacion);
	}

	private static string GetCurrentLocalization<T_Buscando>(MemberInfo fieldInfo, IEnumerable<Attribute> atributes, string localizacion) where T_Buscando : TextoLocalizadoAttribute
	{
		try
		{
			foreach (Attribute atribute in atributes)
			{
				if (atribute is T_Buscando)
				{
					m_TempTEXTLOCAL.Add((T_Buscando)atribute);
				}
			}
			if (m_TempTEXTLOCAL.Count == 0)
			{
				return null;
			}
			if (m_TempTEXTLOCAL.Count == 1)
			{
				return TryAddAndReturn(m_TempTEXTLOCAL[0] as T_Buscando);
			}
			foreach (TextoLocalizadoAttribute item in m_TempTEXTLOCAL)
			{
				if (string.Equals(localizacion, item.localizationID, StringComparison.InvariantCultureIgnoreCase))
				{
					return TryAddAndReturn(item as T_Buscando);
				}
			}
			return TryAddAndReturn(m_TempTEXTLOCAL[0] as T_Buscando);
		}
		finally
		{
			m_TempTEXTLOCAL.Clear();
		}
		string TryAddAndReturn(T_Buscando local)
		{
			if (local == null)
			{
				return null;
			}
			m_localizedStringsForMembers.TryAdd((fieldInfo, typeof(T_Buscando), localizacion), local.text);
			return LocalizadorDeUI.instance.GetLocalizedText(local.text);
		}
	}

	public static string Localizado<Tenum, TLocal>(Tenum valor, string localizacion) where Tenum : Enum, IConvertible where TLocal : TextoLocalizadoAttribute
	{
		Type typeFromHandle = typeof(Tenum);
		Type typeFromHandle2 = typeof(TLocal);
		InitLocalStringsEnum(typeFromHandle, valor, out var dicc, typeFromHandle2);
		return LocalizadorDeUI.instance.GetLocalizedText(GetEnumLocalizado(typeFromHandle, valor, dicc, localizacion));
	}

	public static string Localizado<Tenum>(Tenum valor, string localizacion) where Tenum : Enum, IConvertible
	{
		Type typeFromHandle = typeof(Tenum);
		InitLocalStringsEnum(typeFromHandle, valor, out var dicc);
		return LocalizadorDeUI.instance.GetLocalizedText(GetEnumLocalizado(typeFromHandle, valor, dicc, localizacion));
	}

	public static string Localizado(Type enumType, object enumValue, string localizacion)
	{
		InitLocalStringsEnum(enumType, enumValue, out var dicc);
		return LocalizadorDeUI.instance.GetLocalizedText(GetEnumLocalizado(enumType, enumValue, dicc, localizacion));
	}

	public static string Localizado(Type enumType, Type localType, object enumValue, string localizacion)
	{
		InitLocalStringsEnum(enumType, enumValue, out var dicc, localType);
		return LocalizadorDeUI.instance.GetLocalizedText(GetEnumLocalizado(enumType, enumValue, dicc, localizacion));
	}

	private static string GetEnumLocalizado(Type enumType, object enumValue, Dictionary<string, string> dicc, string localizacion)
	{
		if (dicc.TryGetValue(localizacion, out var value))
		{
			return value;
		}
		if (dicc.TryGetValue(Localizacion.US.ToString(), out value))
		{
			return value;
		}
		return Enum.GetName(enumType, enumValue);
	}

	private static void InitLocalStringsEnum(Type enumType, object enumValue, out Dictionary<string, string> dicc, Type localType = null)
	{
		int item = Convert.ToInt32(enumValue);
		if (localType == null)
		{
			localType = typeof(TextoLocalizadoAttribute);
		}
		(Type, Type, int) key = (enumType, localType, item);
		if (!m_localizedStringsForEnums.TryGetValue(key, out dicc))
		{
			dicc = new Dictionary<string, string>();
			m_localizedStringsForEnums.Add(key, dicc);
			InitLocalEnum(enumType, localType, enumValue, dicc);
		}
	}

	private static void InitLocalEnum(Type enumType, Type localType, object enumValue, Dictionary<string, string> dicc)
	{
		string name = Enum.GetName(enumType, enumValue);
		IEnumerable<TextoLocalizadoAttribute> enumerable = enumType.GetField(name).GetCustomAttributes(inherit: false).OfType<TextoLocalizadoAttribute>();
		if (localType != typeof(TextoLocalizadoAttribute))
		{
			enumerable = enumerable.Where((TextoLocalizadoAttribute a) => a.GetType() == localType);
		}
		foreach (TextoLocalizadoAttribute item in enumerable)
		{
			if (!dicc.ContainsKey(item.localizationID))
			{
				dicc.Add(item.localizationID, item.text);
			}
		}
	}
}
