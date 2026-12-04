namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class Arousal : Emocion
	{
		public float disminucionPorSegundo;

		protected override bool modificadoresPuedenSubirHastaMaxValue => true;

		protected override bool limiteMinimoPuedeAlcanzar100 => true;

		public override float prioridad => 100f;

		public override ReaccionHumana reaccion => ReaccionHumana.arousal;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.arousalGananciaPorPersonalidad;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			if (aumento == 0f && base.value.total < 100f)
			{
				DisminuirPorSegundo(ref aumento, disminucionPorSegundo);
			}
			aumentoCrudo = aumento;
		}
	}
}
