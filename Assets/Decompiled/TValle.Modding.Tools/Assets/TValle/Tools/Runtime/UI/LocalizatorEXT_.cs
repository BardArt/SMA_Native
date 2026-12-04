using Assets.TValle.Tools.Runtime.UI.Globals;

namespace Assets.TValle.Tools.Runtime.UI
{
	public static class LocalizatorEXT_
	{
		public static string GetLocalizedText(this string text)
		{
			return UITextLocalizator.instance.GetLocalizedText(text);
		}
	}
}
