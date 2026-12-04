namespace Assets.Base.Plugins.Runtime.UI
{
	public abstract class DynamicUIElementAttribute : OrderAttribute
	{
		public bool enabled { get; set; } = true;

		public abstract UIElementoDinamico tipo { get; }

		protected DynamicUIElementAttribute()
			: base(0)
		{
		}
	}
}
