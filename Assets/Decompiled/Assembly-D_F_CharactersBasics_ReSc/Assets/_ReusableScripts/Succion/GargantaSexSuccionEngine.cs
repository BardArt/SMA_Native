using System;
using Assets.TValle.BeachGirl.Sexual;
using UnityEngine;

namespace Assets._ReusableScripts.Succion
{
	public sealed class GargantaSexSuccionEngine : SuccionEngine
	{
		private IBocaHole m_Hole;

		private ICharacterChupador m_chupador;

		[Range(0f, 1f)]
		public float weightForVolumenRadius = 1f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_chupador = this.GetComponentEnRoot<ICharacterChupador>();
			if (m_chupador == null)
			{
				throw new ArgumentNullException("m_chupador", "m_chupador null reference.");
			}
			m_Hole = this.GetComponentEnRoot<IBocaHole>();
			if (m_Hole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
		}

		protected override bool PuedeLiberarPresion()
		{
			return !m_chupador.presionEstaAislada;
		}

		protected override bool HayPiston()
		{
			return m_Hole.isPenetrated;
		}

		protected override bool HayPistonCambiandoPresion()
		{
			return m_Hole.currentOralSexTipo == TipoDeOralSex.conGarganta;
		}

		protected override bool HaySelloDePresion()
		{
			return HayPistonCambiandoPresion();
		}

		protected override float VolumenActualEnCentimetrosCubicos()
		{
			if (m_Hole.hardPoints.TryGetValue("GARGANTA", out var value))
			{
				float num = m_Hole.profundidadInternalsLocalActual - (value.GetProfundidadLocalFromInternals() - value.GetLocalRadiusFromInternals());
				if (num < 0f)
				{
					num = 0f;
				}
				float b = m_Hole.anchuraInternalsLocalActual * 100f;
				b = Mathf.Lerp(1f, b, weightForVolumenRadius);
				float num2 = b / 100f;
				return num2 * num2 * num * 1000000f;
			}
			return 0f;
		}
	}
}
