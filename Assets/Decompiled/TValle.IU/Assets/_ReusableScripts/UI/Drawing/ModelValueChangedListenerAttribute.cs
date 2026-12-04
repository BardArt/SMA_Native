using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class ModelValueChangedListenerAttribute : Attribute
	{
		public bool escucharTodosLosElementosAnteriores { get; set; }

		public bool escucharSubElementosDeEsteModel { get; set; }
	}
}
