namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class DynamicHitSkin : ManualDynamicHitSkin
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

		protected override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar UpdateCollidersEvent",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar6()
		{
			base.OnAplicar6();
			ReSubscribeToGlobalUpdater();
		}
	}
}
