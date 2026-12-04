using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones
{
	public sealed class PlacerMale : PlacerBase
	{
		public float maxDisminutionPerSeg = 1f;

		public float disminutionReturns = 0.1f;

		protected override bool limiteMinimoPuedeAlcanzar100 => false;

		public EmocionesMasculinas maleOwner => (EmocionesMasculinas)base.owner;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => 1f;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f;

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			float num = Mathf.Clamp01(base.value.mod);
			aumentoCrudo = aumento;
			if (aumento == 0f)
			{
				if (base.value.total < 100f)
				{
					DisminuirPorSegundo(ref aumento, maxDisminutionPerSeg * 0.0001f, maxDisminutionPerSeg, num.InInPow(6f, 2f, 0.5f));
				}
			}
			else
			{
				aumento *= Mathf.Lerp(1f, disminutionReturns, num);
			}
		}
	}
}
