using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones
{
	public sealed class AscoMale : AscoBase
	{
		protected override bool modificadoresPuedenSubirHastaMaxValue => true;

		protected override bool limiteMinimoPuedeAlcanzar100 => false;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => 1f;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f;

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			aumentoCrudo = aumento;
		}
	}
}
