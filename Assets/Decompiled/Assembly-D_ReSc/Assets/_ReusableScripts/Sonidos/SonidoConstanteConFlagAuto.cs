namespace Assets._ReusableScripts.Sonidos
{
	public class SonidoConstanteConFlagAuto : SonidoConstanteConFlag
	{
		public override int updateEvent1Index => 2;

		protected override bool EstaAutoActualizandose()
		{
			return true;
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			Actualizar();
		}
	}
}
