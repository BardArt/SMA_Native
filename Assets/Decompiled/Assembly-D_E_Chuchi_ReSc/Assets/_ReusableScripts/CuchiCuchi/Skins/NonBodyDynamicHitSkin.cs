namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class NonBodyDynamicHitSkin : NonBodyManualDynamicHitSkin
	{
		public bool updateCollider = true;

		protected override void Scheduling()
		{
			base.Scheduling();
			if (updateCollider)
			{
				base.flagCanBake = true;
			}
		}
	}
}
