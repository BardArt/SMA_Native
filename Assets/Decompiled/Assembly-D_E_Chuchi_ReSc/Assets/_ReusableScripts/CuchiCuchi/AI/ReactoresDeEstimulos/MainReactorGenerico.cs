using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public class MainReactorGenerico : ReactorPadreSinLogicaACalculoDeEstimulo<ICalculoDeEstimulo>, IReactorInyectable, IReactor
	{
		[Header("uno a la vez es OBSOLETO")]
		[Tooltip("uno a la vez es OBSOLETO")]
		public bool reaccionarUnoALaVez;

		private List<ICalculoDeEstimulo> m_calculos = new List<ICalculoDeEstimulo>();

		public event IReactorReaccionandoHandler reaccionando;

		public event IReactorReaccionadoHandler reaccionado;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (reaccionarUnoALaVez)
			{
				Debug.LogWarning("Los reactores estan diseñados para funcionar mejor reaccionando todos a la vez");
			}
		}

		public bool Reaccionar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame, Comparison<ICalculoDeEstimulo> comparacion)
		{
			m_calculos.AddRange(resultadosEnFrame);
			this.reaccionando?.Invoke(m_calculos, this);
			m_calculos.Sort(comparacion);
			try
			{
				bool flag = false;
				if (debugLog)
				{
					MonoBehaviour.print("MAIN REACTOR REACCIOANDO....");
					MonoBehaviour.print("DATA....");
					foreach (ICalculoDeEstimulo calculo in m_calculos)
					{
						MonoBehaviour.print(JsonUtility.ToJson(calculo, prettyPrint: true));
					}
				}
				if (reaccionarUnoALaVez)
				{
					Debug.LogWarning("Muchos reacctores ya no son compatibles con este procedimiento.");
					for (int i = 0; i < m_calculos.Count; i++)
					{
						bool flag2 = ReaccionarACalculo(m_calculos[i]);
						flag = flag || flag2;
						if (debugLog)
						{
							if (!flag2)
							{
								MonoBehaviour.print("reaccion FALLIDA en data");
								MonoBehaviour.print(JsonUtility.ToJson(m_calculos[i], prettyPrint: true));
							}
							else
							{
								MonoBehaviour.print("reaccion CON EXITO en data");
								MonoBehaviour.print(JsonUtility.ToJson(m_calculos[i], prettyPrint: true));
							}
						}
					}
				}
				else
				{
					bool flag3 = ReaccionarACalculos(m_calculos);
					flag = flag || flag3;
					if (debugLog)
					{
						if (!flag3)
						{
							MonoBehaviour.print("reaccion FALLIDA en data");
							MonoBehaviour.print(JsonUtility.ToJson(m_calculos, prettyPrint: true));
						}
						else
						{
							MonoBehaviour.print("reaccion CON EXITO en data");
							MonoBehaviour.print(JsonUtility.ToJson(m_calculos, prettyPrint: true));
						}
					}
				}
				if (debugLog)
				{
					MonoBehaviour.print("MAIN REACTOR TERMINA CON: " + flag + "....");
				}
				return flag;
			}
			finally
			{
				m_calculos.Clear();
				this.reaccionado?.Invoke(this);
			}
		}

		protected sealed override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return true;
		}

		protected sealed override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}
	}
}
