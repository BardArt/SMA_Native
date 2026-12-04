namespace Assets._ReusableScripts.Miscellaneous.Transforms
{
	public sealed class TrasnformCopiadorManual : BaseTrasnFormCopiador
	{
		public void Copiar()
		{
			if (base.isActiveAndEnabled)
			{
				Follow();
			}
		}
	}
}
