using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	public sealed class SelfDrawingAttribute : OrderAttribute
	{
		public string metodo { get; set; }

		public bool setConfig { get; set; }

		public SelfDrawingAttribute()
			: base(0)
		{
		}
	}
}
