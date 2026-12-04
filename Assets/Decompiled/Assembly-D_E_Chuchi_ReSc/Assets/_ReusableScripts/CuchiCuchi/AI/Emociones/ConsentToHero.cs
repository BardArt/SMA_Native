namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class ConsentToHero : Emocion
	{
		protected override bool modificadoresPuedenSubirHastaMaxValue => true;

		protected override bool limiteMinimoPuedeAlcanzar100 => true;

		public override float prioridad => 100f;

		public override ReaccionHumana reaccion => ReaccionHumana.concentToHero;

		public override float? minValue => (!MainChar.instance) ? 0f : MainChar.instance.concentAura;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.consentGananciaPorPersonalidad;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			aumentoCrudo = aumento;
		}
	}
}
