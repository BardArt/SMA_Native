namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public abstract class PlacerBase : Emocion
	{
		public sealed override float prioridad => 1f;

		public sealed override ReaccionHumana reaccion => ReaccionHumana.placer;
	}
}
