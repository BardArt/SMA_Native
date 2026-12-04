using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public abstract class OralPosibilidadScore : AutoSexPosibilidadScore<IBocaHole>
	{
		private IOralAt m_oralIK;

		public override Deseos.ThresholdPositivo deseosThresholdPositivo => m_Deseos.thresholdsPositivos.labios;

		public override Deseos.ThresholdNegativo deseosThresholdNegativo => m_Deseos.thresholdsNegativo.labios;

		public override ParteDelCuerpoHumano paraEstimulado => ParteDelCuerpoHumano.bocaInterno;

		protected override TraitHumano trait => TraitHumano.leGustaChupar;

		public override float currentDeseoPercentage => m_Deseos.valores.labiosPercentage;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_oralIK = this.GetComponentEnRoot<IOralAt>();
			if (m_oralIK == null)
			{
				throw new ArgumentNullException("m_oralIK", "m_oralIK null reference.");
			}
		}

		protected override void CalcularEvacion(Vector3 worldTargetPosition, float score, ref Vector3 anglesOffsets, ref bool evadingEsPositivo)
		{
			float anguloHorizontal = m_oralIK.estadisticasHaciaTarget.anguloHorizontal;
			float anguloHorizontal2 = m_oralIK.estadisticasHead.anguloHorizontal;
			float num = Mathf.Abs(anguloHorizontal);
			float num2 = Mathf.Abs(anguloHorizontal2);
			if ((((anguloHorizontal < 0f && anguloHorizontal2 < 0f) || (anguloHorizontal > 0f && anguloHorizontal2 > 0f)) && num2 > 45f) || (num2 > 10f && num > 10f && num > num2))
			{
				evadingEsPositivo = anguloHorizontal >= 0f;
			}
			float y = 60 * (evadingEsPositivo ? 1 : (-1));
			Vector3 b = new Vector3(0f, y, 0f);
			float t = (score * -1f).OutPow(base.config.evacionOutPowerV2);
			anglesOffsets = Vector3.Lerp(Vector3.zero, b, t);
		}
	}
}
