namespace Assets._ReusableScripts.UI.Drawing
{
	public sealed class ConfirmablePreguntaAttribute : FontAttribute
	{
		public ConfirmablePreguntaAttribute()
		{
		}

		public ConfirmablePreguntaAttribute(string text)
			: base(text)
		{
		}

		public ConfirmablePreguntaAttribute(string text, string localizationID)
			: base(text, localizationID)
		{
		}
	}
}
