using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public class ReactorGenericoParaCalculosDeInteraccionDeMasPrioridad : ReactorGenerico
	{
		[Serializable]
		private struct DebugInfo
		{
			public ReaccionHumana ReaccionHumana;

			public ParteDelCuerpoHumano ParteDelCuerpoHumano;

			public ParteQuePuedeEstimular ParteQuePuedeEstimular;

			public DireccionDeEstimulo DireccionDeEstimulo;

			public Side Side;

			public TipoDeEstimulo TipoDeEstimulo;

			public double Prioridad;

			public static DebugInfo Get(ICalculoDeInteracionEstimulante calculo)
			{
				return new DebugInfo
				{
					ReaccionHumana = calculo.emocion.reaccion,
					ParteDelCuerpoHumano = calculo.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed),
					ParteQuePuedeEstimular = ((calculo as ICalculoDeEstimuloDeParteEstimulante)?.estimulanteParte).GetValueOrDefault(),
					DireccionDeEstimulo = calculo.estimuloBasico.tipo,
					Side = calculo.estimuloBasico.side,
					TipoDeEstimulo = calculo.estimuloBasico.tipoDeEstimulo,
					Prioridad = calculo.prioridad
				};
			}
		}

		private ICalculoDeInteracionEstimulante m_frameDeMasPrioridad;

		private ICalculoDeInteracionEstimulante m_sessionDeMasPrioridad;

		private double m_selectedframeDeMasPrioridad;

		private double m_selectedsessionDeMasPrioridad;

		private Comparison<ICalculoDeEstimulo> comparison;

		[Header("De mas prioridad config")]
		public bool fixDiscrepanciaEntreEstimulosDeMasPrioridad = true;

		private List<ICalculoDeInteracionEstimulante> m_temp = new List<ICalculoDeInteracionEstimulante>();

		[SerializeField]
		private bool m_debugShowInfo;

		[SerializeField]
		private DebugInfo m_frameInfo;

		[SerializeField]
		private DebugInfo m_sessionInfo;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			comparison = RecopiladorDeCalculosParaReactores.Comparacion2;
		}

		protected override void FiltrarArgumentos(List<object> args)
		{
			m_selectedframeDeMasPrioridad = 0.0;
			m_selectedsessionDeMasPrioridad = 0.0;
			base.FiltrarArgumentos(args);
			try
			{
				for (int i = 0; i < args.Count; i++)
				{
					if (!(args[i] is ICalculoDeInteracionEstimulante { estimuloBasico: not null } calculoDeInteracionEstimulante) || calculoDeInteracionEstimulante.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.None)
					{
						continue;
					}
					double num = calculoDeInteracionEstimulante.prioridad * Emocion.APrioridad(calculoDeInteracionEstimulante.emocion);
					switch (calculoDeInteracionEstimulante.tipo)
					{
					case TipoDeCalculoDeEstimulo.frame:
						if (m_frameDeMasPrioridad == null || m_selectedframeDeMasPrioridad < num)
						{
							m_frameDeMasPrioridad = calculoDeInteracionEstimulante;
							m_selectedframeDeMasPrioridad = num;
						}
						break;
					case TipoDeCalculoDeEstimulo.sesionComienza:
					case TipoDeCalculoDeEstimulo.sesionEnCurso:
					case TipoDeCalculoDeEstimulo.sesionTermina:
						if (m_sessionDeMasPrioridad == null || m_selectedsessionDeMasPrioridad < num)
						{
							m_sessionDeMasPrioridad = calculoDeInteracionEstimulante;
							m_selectedsessionDeMasPrioridad = num;
						}
						break;
					default:
						throw new ArgumentOutOfRangeException(calculoDeInteracionEstimulante.tipo.ToString());
					case TipoDeCalculoDeEstimulo.None:
						break;
					}
				}
				if (fixDiscrepanciaEntreEstimulosDeMasPrioridad && m_sessionDeMasPrioridad != null && m_frameDeMasPrioridad != null)
				{
					bool num2 = m_sessionDeMasPrioridad.emocion.reaccion.EsPositiva();
					bool flag = m_frameDeMasPrioridad.emocion.reaccion.EsPositiva();
					if (num2 != flag && m_sessionDeMasPrioridad.estimuloBasico.ContineAlgunaDeEstasPartes(m_frameDeMasPrioridad.estimuloBasico.partesDelCuerpoHumanoEstimuladas))
					{
						m_sessionDeMasPrioridad = null;
					}
				}
				if (m_sessionDeMasPrioridad != null)
				{
					m_temp.Add(m_sessionDeMasPrioridad);
				}
				if (m_frameDeMasPrioridad != null)
				{
					m_temp.Add(m_frameDeMasPrioridad);
				}
				m_temp.Sort(comparison);
				args.Clear();
				for (int j = 0; j < m_temp.Count; j++)
				{
					args.Add(m_temp[j]);
				}
			}
			finally
			{
				m_temp.Clear();
				m_sessionDeMasPrioridad = null;
				m_frameDeMasPrioridad = null;
			}
		}
	}
}
