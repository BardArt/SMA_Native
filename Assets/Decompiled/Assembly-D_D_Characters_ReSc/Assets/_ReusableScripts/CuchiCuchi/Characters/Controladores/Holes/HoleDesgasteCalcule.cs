using System;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes
{
	[Serializable]
	public class HoleDesgasteCalcule
	{
		private OrganHoleController m_controller;

		public float generalMod = 1f;

		public float power = 1.5f;

		public float localCenterMovement = 0.0125f;

		public float localApertureChange = 0.02f;

		public float localPenisDeepMovementDmgPerSec = 0.002f;

		public float start = 0.75f;

		public float end = 1.2f;

		public float damagePorAtStartMod = 0.1f;

		public float damagePorAtEndMod = 1f;

		public void Init(OrganHoleController controller)
		{
			if (controller == null)
			{
				throw new ArgumentNullException("controller", "controller null reference.");
			}
			m_controller = controller;
		}

		public float CalcularAumentoDeDesgaste(float aumentoAgregado)
		{
			HolePointsDataCollector collector = m_controller.holeController.collector;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			if (collector != null)
			{
				num += localCenterMovement * generalMod * collector.stepData.localCenterMovement;
				num3 += localApertureChange * generalMod * collector.stepData.localApertureChange;
				float maxMotionPerSecVirtualLocal = collector.hole.maxMotionPerSecVirtualLocal;
				float num4 = MathfExtension.InverseLerpUnclamped(0f, maxMotionPerSecVirtualLocal, Mathf.Clamp(collector.stepData.localHoleDeepVelocity, 0f, maxMotionPerSecVirtualLocal * 3f));
				if (num4 >= start)
				{
					float t = MathfExtension.InverseLerpUnclamped(start, end, num4);
					float num5 = localPenisDeepMovementDmgPerSec * Time.deltaTime * Mathf.LerpUnclamped(damagePorAtStartMod, damagePorAtEndMod, t) * generalMod;
					num2 += num5;
				}
			}
			float num6 = m_controller.motion.currentAI.Inverse01().InPow(power);
			return (num + num2 + num3 + aumentoAgregado) * num6;
		}
	}
}
