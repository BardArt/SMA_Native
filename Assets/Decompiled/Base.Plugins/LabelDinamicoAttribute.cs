using System;
using Assets.Base.Plugins.Runtime.UI;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class LabelDinamicoAttribute : OrderAttribute
{
	public delegate string LabelDinamicaHandler();

	public string dinamicoMethodTarget { get; set; }

	public LabelDinamicoAttribute()
		: base(0)
	{
	}
}
