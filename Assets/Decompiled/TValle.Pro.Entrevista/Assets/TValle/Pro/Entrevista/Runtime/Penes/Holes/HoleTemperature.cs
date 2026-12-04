using System;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes.Holes
{
	public class HoleTemperature : CustomMonobehaviour
	{
		private float m_currentTemp;

		private IHole m_hole;

		private ParteDelCuerpoHumanoHole m_parte;

		private TemperaturaCorporal m_TemperaturaCorporal;

		public float currentTemp => m_currentTemp;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_hole = GetComponent<IHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			m_TemperaturaCorporal = this.GetComponentEnRoot<TemperaturaCorporal>();
			if (m_TemperaturaCorporal == null)
			{
				throw new ArgumentNullException("m_TemperaturaCorporal", "m_TemperaturaCorporal null reference.");
			}
			IHole hole = m_hole;
			if (!(hole is IVagHole))
			{
				if (!(hole is IAnusHole))
				{
					if (!(hole is IBocaHole))
					{
						throw new ArgumentOutOfRangeException(m_hole.ToString());
					}
					m_parte = ParteDelCuerpoHumanoHole.bocaInterno;
				}
				else
				{
					m_parte = ParteDelCuerpoHumanoHole.ano;
				}
			}
			else
			{
				m_parte = ParteDelCuerpoHumanoHole.vag;
			}
			Generate(m_parte);
		}

		private void Generate(ParteDelCuerpoHumanoHole hole)
		{
			switch (hole)
			{
			case ParteDelCuerpoHumanoHole.bocaInterno:
				m_currentTemp = m_TemperaturaCorporal.currentTemp - 0.2f;
				break;
			case ParteDelCuerpoHumanoHole.vag:
				m_currentTemp = m_TemperaturaCorporal.currentTemp + 0.3f;
				break;
			case ParteDelCuerpoHumanoHole.ano:
				m_currentTemp = m_TemperaturaCorporal.currentTemp + 0.3f;
				break;
			default:
				throw new ArgumentOutOfRangeException(hole.ToString());
			}
		}
	}
}
