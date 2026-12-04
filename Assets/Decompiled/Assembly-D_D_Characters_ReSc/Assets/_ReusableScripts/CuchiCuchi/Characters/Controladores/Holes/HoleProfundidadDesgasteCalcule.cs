using System;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes
{
	[Serializable]
	public class HoleProfundidadDesgasteCalcule
	{
		private OrganHoleController m_controller;

		public float generalMod = 1f;

		public float power = 1.5f;

		public float start = 0.425f;

		public float end = 1.05f;

		public float damagePorSegAtStart = 0.00125f;

		public float damagePorSegAtEnd = 0.025f;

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
			if (collector != null)
			{
				HolePointsDataCollector.Estado actualReal = collector.actualReal;
				float maxProfundidadPhysicsLocal = collector.hole.maxProfundidadPhysicsLocal;
				float num2 = MathfExtension.InverseLerpUnclamped(0f, maxProfundidadPhysicsLocal, actualReal.DeepMovementHole);
				if (num2 < start)
				{
					return 0f;
				}
				float t = MathfExtension.InverseLerpUnclamped(start, end, num2);
				float num3 = Mathf.LerpUnclamped(damagePorSegAtStart, damagePorSegAtEnd, t) * generalMod;
				num += num3 * Time.deltaTime;
			}
			float num4 = m_controller.profundidad.currentAI.Inverse01().InPow(power);
			return (num + aumentoAgregado) * num4;
		}
	}
}
