using System;
using Assets.TValle.BeachGirl.Sexual;

namespace Assets._ReusableScripts.Succion
{
	public sealed class BocaSexSuccionEngine : SuccionEngine
	{
		private IBocaHole m_Hole;

		private ICharacterChupador m_chupador;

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

		protected override bool HayPiston()
		{
			return m_Hole.isPenetrated;
		}

		protected override bool HaySelloDePresion()
		{
			return m_chupador.presionEstaAislada;
		}

		protected override bool HayPistonCambiandoPresion()
		{
			return m_chupador.estaChupandoPene;
		}

		protected override float VolumenActualEnCentimetrosCubicos()
		{
			return m_Hole.anchuraHoleLocalActual * m_Hole.anchuraHoleLocalActual * m_Hole.profundidadHoleLocalActual * 1000000f;
		}

		protected override bool PuedeLiberarPresion()
		{
			return true;
		}
	}
}
