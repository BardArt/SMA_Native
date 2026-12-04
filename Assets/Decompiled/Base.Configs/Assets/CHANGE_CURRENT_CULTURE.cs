using System.Globalization;
using System.Threading;
using UnityEngine;

namespace Assets
{
	public static class CHANGE_CURRENT_CULTURE
	{
		public static readonly CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
		public static void FixCultura()
		{
			if (!Application.isEditor)
			{
				Debug.Log("Fixing Culture");
			}
			if (!Thread.CurrentThread.CurrentCulture.Equals(culture))
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				Debug.Log("Fixing Culture to " + culture.Name + ", was " + currentCulture.Name);
				CultureInfo.DefaultThreadCurrentCulture = culture;
				Thread.CurrentThread.CurrentCulture = culture;
			}
			if (!Thread.CurrentThread.CurrentUICulture.Equals(culture))
			{
				CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
				Debug.Log("Fixing UI Culture to " + culture.Name + ", was " + currentUICulture.Name);
				CultureInfo.DefaultThreadCurrentUICulture = culture;
				Thread.CurrentThread.CurrentUICulture = culture;
			}
		}
	}
}
