using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class Dolor : Emocion
	{
		public float maxDisminutionPerSeg;

		private Arousal m_Arousal;

		private Alivio m_alivio;

		protected override bool limiteMinimoPuedeAlcanzar100 => false;

		public override float prioridad => 10f;

		public override ReaccionHumana reaccion => ReaccionHumana.dolor;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.dolorGananciaPorPersonalidad;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Arousal = base.owner.ObtenerEmocion(ReaccionHumana.arousal) as Arousal;
			m_alivio = base.owner.ObtenerEmocion(ReaccionHumana.alivio) as Alivio;
		}

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			float mod = base.owner.placer.value.mod;
			float mod2 = m_Arousal.value.mod;
			float num = mod * 0.25f + mod2;
			num = Mathf.Clamp01(num);
			aumento *= Singleton<ConfiguracionGeneralDeCheats>.instance.painGainMod;
			aumentoCrudo = aumento;
			if (aumento == 0f)
			{
				if (base.value.total < 100f && maxDisminutionPerSeg != 0f)
				{
					DisminuirPorSegundo(ref aumento, maxDisminutionPerSeg * 0.1f, maxDisminutionPerSeg, num);
				}
				return;
			}
			float total = m_alivio.value.total;
			float num2 = aumento;
			if (total > 0f && num2 > 0f)
			{
				if (total <= 100f)
				{
					m_alivio.ChangeValueNextUpdateModified(0f - num2);
				}
				if (total < num2)
				{
					aumento -= num2 - total;
					ModAumentoSegunPlacerArousal(ref aumento, num);
				}
				else
				{
					aumento = 0f;
				}
			}
			else
			{
				ModAumentoSegunPlacerArousal(ref aumento, num);
			}
		}

		private void ModAumentoSegunPlacerArousal(ref float aumento, float modPlacerVsArousal)
		{
			aumento *= Mathf.Lerp(1f, 0.25f, modPlacerVsArousal);
		}

		protected override void IncreaseValueNextUpdatePostMod(ref float amount)
		{
			amount *= Singleton<ConfiguracionGeneralDeCheats>.instance.painGainMod;
		}
	}
}
