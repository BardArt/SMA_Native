using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class DescripcionLocalizadoAttribute : TextoLocalizadoAttribute
{
	public DescripcionLocalizadoAttribute()
	{
	}

	public DescripcionLocalizadoAttribute(string text)
		: base(text)
	{
	}

	public DescripcionLocalizadoAttribute(string text, string localizationID)
		: base(text, localizationID)
	{
	}
}
