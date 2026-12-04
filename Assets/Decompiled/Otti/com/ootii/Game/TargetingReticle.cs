using com.ootii.Graphics.UI;

namespace com.ootii.Game
{
	public class TargetingReticle : Reticle
	{
		public new static IReticle Instance
		{
			get
			{
				return Reticle.Instance;
			}
			set
			{
				Reticle.Instance = value;
			}
		}
	}
}
