using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class Placer : PlacerBase
	{
		public float maxDisminutionPerSeg = 0.05f;

		public float disminutionReturnsV3 = 0.025f;

		protected override bool limiteMinimoPuedeAlcanzar100 => false;

		public EmocionesFemeninas femaleOwner => (EmocionesFemeninas)base.owner;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.placerGananciaPorPersonalidad;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			aumento *= Singleton<ConfiguracionGeneral>.instance.femaleGamePlay.placerMod;
			aumentoCrudo = aumento;
			float mod = base.value.mod;
			mod = Mathf.Clamp01(mod);
			if (aumento == 0f)
			{
				if (base.value.total < 100f)
				{
					DisminuirPorSegundo(ref aumento, maxDisminutionPerSeg * 0.001f, maxDisminutionPerSeg, mod.InPow(2f));
				}
			}
			else
			{
				aumento *= Mathf.Lerp(1f, disminutionReturnsV3, mod);
			}
		}
	}
}
