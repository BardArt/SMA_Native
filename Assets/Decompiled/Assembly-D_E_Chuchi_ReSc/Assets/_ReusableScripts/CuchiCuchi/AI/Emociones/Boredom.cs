namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class Boredom : Emocion
	{
		protected override bool limiteMinimoPuedeAlcanzar100 => false;

		public override float prioridad => 1f;

		public override ReaccionHumana reaccion => ReaccionHumana.aburrimiento;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => 1f;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f;

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
		}
	}
}
