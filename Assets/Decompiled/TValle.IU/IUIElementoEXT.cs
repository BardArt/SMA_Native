using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

public static class IUIElementoEXT
{
	public static void SetLocalizedText(this IUIElementoConLabel ui, string text)
	{
		ui.label.SetLocalizedText(text);
	}

	public static void SetLocalizedText(this TextMeshProUGUI textUI, string text)
	{
		textUI.text = Singleton<UILocalization>.instance.TryLocalize(text);
	}

	public static void SetLocalizedText(this IUIElementoConDescripcionSimple ui, string text)
	{
		ui.descripcion = Singleton<UILocalization>.instance.TryLocalize(text);
	}

	public static string GetLocalizedText(this string text)
	{
		return Singleton<UILocalization>.instance.TryLocalize(text);
	}
}
