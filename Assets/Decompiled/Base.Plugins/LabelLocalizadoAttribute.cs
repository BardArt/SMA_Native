using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class LabelLocalizadoAttribute : TextoLocalizadoAttribute
{
	public LabelLocalizadoAttribute()
	{
	}

	public LabelLocalizadoAttribute(string text)
		: base(text)
	{
	}

	public LabelLocalizadoAttribute(string text, string localizationID)
		: base(text, localizationID)
	{
	}
}
