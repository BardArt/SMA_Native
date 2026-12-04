using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class Fear : Emocion
	{
		public float maxDisminutionPerSeg = 120f;

		private Arousal m_Arousal;

		protected override bool limiteMinimoPuedeAlcanzar100 => false;

		public override float prioridad => 1f;

		public override ReaccionHumana reaccion => ReaccionHumana.miedo;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.miedoGananciaPorPersonalidad;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Arousal = base.owner.ObtenerEmocion(ReaccionHumana.arousal) as Arousal;
		}

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			float mod = base.owner.placer.value.mod;
			float mod2 = m_Arousal.value.mod;
			float num = mod * 0.25f + mod2;
			num = Mathf.Clamp01(num);
			aumento *= Singleton<ConfiguracionGeneralDeCheats>.instance.fearGainMod;
			aumentoCrudo = aumento;
			if (aumento == 0f)
			{
				if (base.value.total < 100f)
				{
					DisminuirPorSegundo(ref aumento, maxDisminutionPerSeg * 0.1f, maxDisminutionPerSeg, num);
				}
			}
			else
			{
				aumento *= Mathf.Lerp(1f, 0.5f, num);
			}
		}

		protected override void IncreaseValueNextUpdatePostMod(ref float amount)
		{
			amount *= Singleton<ConfiguracionGeneralDeCheats>.instance.fearGainMod;
		}
	}
}
