namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class Alegria : Emocion
	{
		protected override bool modificadoresPuedenSubirHastaMaxValue => true;

		protected override bool limiteMinimoPuedeAlcanzar100 => true;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.alegriaGananciaPorPersonalidad;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad;

		public override float prioridad => 0f;

		public override ReaccionHumana reaccion => ReaccionHumana.alegria;

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			aumentoCrudo = aumento;
		}
	}
}
