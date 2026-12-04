using System;
using Assets.Base.Plugins.Runtime.UI;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class DescripcionDinamicaAttribute : OrderAttribute
{
	public delegate string DescripcionDinamicaHandler(out float widthMod, int index);

	public string dinamicoMethodTarget { get; set; }

	public DescripcionDinamicaAttribute()
		: base(0)
	{
	}
}
