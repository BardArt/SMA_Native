using System.Globalization;
using System.Reflection;

namespace Assets
{
	public static class Culture
	{
		public static bool SetDefault(CultureInfo culture)
		{
			if (!TrySetCulture20(culture) && !TrySetCulture40(culture))
			{
				return TrySetCulture45(culture);
			}
			return true;
		}

		public static bool SetUIDefault(CultureInfo culture)
		{
			if (!TrySetUICulture20(culture) && !TrySetUICulture40(culture))
			{
				return TrySetUICulture45(culture);
			}
			return true;
		}

		private static bool TrySetCulture45(CultureInfo culture)
		{
			return SetStaticPublicProperty("DefaultThreadCurrentCulture", culture);
		}

		private static bool TrySetUICulture45(CultureInfo culture)
		{
			return SetStaticPublicProperty("DefaultThreadCurrentUICulture", culture);
		}

		private static bool TrySetCulture40(CultureInfo culture)
		{
			return SetStaticPrivateField("s_userDefaultCulture", culture);
		}

		private static bool TrySetUICulture40(CultureInfo culture)
		{
			return SetStaticPrivateField("s_userDefaultUICulture", culture);
		}

		private static bool TrySetCulture20(CultureInfo culture)
		{
			return SetStaticPrivateField("m_userDefaultCulture", culture);
		}

		private static bool TrySetUICulture20(CultureInfo culture)
		{
			return SetStaticPrivateField("m_userDefaultUICulture", culture);
		}

		private static bool SetStaticPublicProperty(string name, CultureInfo value)
		{
			PropertyInfo property = typeof(CultureInfo).GetProperty(name, BindingFlags.Static | BindingFlags.Public);
			if (property == null)
			{
				return false;
			}
			property.SetValue(null, value, null);
			return true;
		}

		private static bool SetStaticPrivateField(string name, CultureInfo value)
		{
			FieldInfo field = typeof(CultureInfo).GetField(name, BindingFlags.Static | BindingFlags.NonPublic);
			if (field == null)
			{
				return false;
			}
			field.SetValue(null, value);
			return true;
		}
	}
}
