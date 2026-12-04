using System;
using Assets.Base.Plugins.Runtime.UI;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class HeightDinamicoAttribute : OrderAttribute
{
	public delegate int HeightDinamicaHandler();

	public string dinamicoMethodTarget { get; set; }

	public HeightDinamicoAttribute()
		: base(0)
	{
	}
}
