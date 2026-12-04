namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public abstract class AscoBase : Emocion
	{
		public sealed override float prioridad => 0.1f;

		public sealed override ReaccionHumana reaccion => ReaccionHumana.asco;
	}
}
