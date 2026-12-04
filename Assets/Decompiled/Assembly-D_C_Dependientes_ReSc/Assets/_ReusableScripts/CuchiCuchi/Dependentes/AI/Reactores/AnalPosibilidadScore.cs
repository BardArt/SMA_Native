using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores
{
	public abstract class AnalPosibilidadScore : AutoSexPosibilidadScore<IAnusHole>
	{
		private CoolDown m_anglesCalculeCooldown = new CoolDown(1f);

		public override Deseos.ThresholdPositivo deseosThresholdPositivo => m_Deseos.thresholdsPositivos.trasero;

		public override Deseos.ThresholdNegativo deseosThresholdNegativo => m_Deseos.thresholdsNegativo.trasero;

		public override ParteDelCuerpoHumano paraEstimulado => ParteDelCuerpoHumano.ano;

		protected override TraitHumano trait => TraitHumano.leGustaHacerEjercicioNoNatural;

		public override float currentDeseoPercentage => m_Deseos.valores.traseroPercentage;

		protected override void CalcularEvacion(Vector3 worldTargetPosition, float score, ref Vector3 anglesOffsets, ref bool evadingEsPositivo)
		{
			evadingEsPositivo = true;
			if (m_anglesCalculeCooldown.isOn)
			{
				anglesOffsets = base.resultados.anglesOffsets;
				return;
			}
			m_anglesCalculeCooldown.ApplyRandomMod(0.5f);
			Vector3 vector = worldTargetPosition - m_Hole.entrada.position;
			if (!(vector == Vector3.zero))
			{
				Quaternion quaternion = Quaternion.LookRotation(m_Hole.worldOutHoleDirection, m_Hole.worldUpHoleDirection);
				Quaternion to = Quaternion.LookRotation(vector, m_Hole.worldUpHoleDirection);
				to = Quaternion.RotateTowards(quaternion, to, 60f);
				Quaternion quaternion2 = Quaternion.Inverse(quaternion) * to;
				float t = (score * -1f).OutPow(base.config.evacionOutPowerV2);
				anglesOffsets = Vector3.Lerp(Vector3.zero, quaternion2.eulerAngles, t);
				anglesOffsets.z = 0f;
			}
		}
	}
}
