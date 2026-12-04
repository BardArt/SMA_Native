using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos
{
	public class DesvestidurasEnFramePorMain : EstimulosEnFrameMaleDependientesDeFemales
	{
		private List<DesvestidurasByMainInFrame> m_InFrameComponents = new List<DesvestidurasByMainInFrame>();

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> m_frameDesvestirudas = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir>((ParteQuePuedeEstimular x) => (int)x);

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> m_framePeticionesDeDesvestirudas = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir>((ParteQuePuedeEstimular x) => (int)x);

		[ReadOnlyUI]
		[SerializeField]
		private List<EstimuloPorDesvestir> m_estimulosEnframes = new List<EstimuloPorDesvestir>();

		private PoolDeInteraccionEstimulante<EstimuloPorDesvestir> m_pool = new PoolDeInteraccionEstimulante<EstimuloPorDesvestir>();

		private Comparison<(Character, EstimuloPorDesvestir)> m_comparadorDePriodidadDeEstimuloDESC;

		private static List<(Character, EstimuloPorDesvestir)> m_TEMP_Forzado = new List<(Character, EstimuloPorDesvestir)>();

		private static List<(Character, EstimuloPorDesvestir)> m_TEMP_Peticion = new List<(Character, EstimuloPorDesvestir)>();

		public IReadOnlyDictionary<int, EstimuloPorDesvestir> frameDesvestirudas => m_frameDesvestirudas;

		public IReadOnlyDictionary<int, EstimuloPorDesvestir> framePeticionesDeDesvestirudas => m_framePeticionesDeDesvestirudas;

		private static int comparadorDePriodidadDeEstimulo((Character, EstimuloPorDesvestir) a, (Character, EstimuloPorDesvestir) b)
		{
			float prioridadGeneral = a.Item2.prioridadGeneral;
			return b.Item2.prioridadGeneral.CompareTo(prioridadGeneral);
		}

		protected override void StartUnityEvent()
		{
			m_comparadorDePriodidadDeEstimuloDESC = comparadorDePriodidadDeEstimulo;
			base.StartUnityEvent();
		}

		public EstimuloPorDesvestir ProducirInstancia()
		{
			return m_pool.GetItem();
		}

		protected override void OnFemalesUpdated(IReadOnlyList<Character> femaleCharacters)
		{
			m_InFrameComponents.Clear();
			for (int i = 0; i < femaleCharacters.Count; i++)
			{
				Character character = femaleCharacters[i];
				if (!(character == null))
				{
					DesvestidurasByMainInFrame componentInChildren = character.GetComponentInChildren<DesvestidurasByMainInFrame>();
					if (componentInChildren != null)
					{
						m_InFrameComponents.Add(componentInChildren);
					}
				}
			}
		}

		protected override void UpdateEstimulos(EmocionesMasculinas emos)
		{
			for (int i = 0; i < m_estimulosEnframes.Count; i++)
			{
				EstimuloPorDesvestir item = m_estimulosEnframes[i];
				m_pool.ReturnItem(item);
			}
			m_estimulosEnframes.Clear();
			m_frameDesvestirudas.Clear();
			m_framePeticionesDeDesvestirudas.Clear();
			for (int j = 0; j < ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC.Count; j++)
			{
				ParteQuePuedeEstimular key = ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC[j];
				EstimuloPorDesvestir estimuloPorDesvestir = null;
				EstimuloPorDesvestir estimuloPorDesvestir2 = null;
				try
				{
					for (int k = 0; k < m_InFrameComponents.Count; k++)
					{
						DesvestidurasByMainInFrame desvestidurasByMainInFrame = m_InFrameComponents[k];
						if (desvestidurasByMainInFrame.frameDesvestirudas.TryGetValue(key, out var value) && value != null)
						{
							m_TEMP_Forzado.Add((desvestidurasByMainInFrame.character, value));
						}
						if (desvestidurasByMainInFrame.framePeticionesDeDesvestirudas.TryGetValue(key, out var value2) && value2 != null)
						{
							m_TEMP_Peticion.Add((desvestidurasByMainInFrame.character, value2));
						}
					}
					if (m_TEMP_Forzado.Count > 0)
					{
						if (m_TEMP_Forzado.Count > 1)
						{
							m_TEMP_Forzado.Sort(m_comparadorDePriodidadDeEstimuloDESC);
						}
						estimuloPorDesvestir = m_TEMP_Forzado[0].Item2;
						_ = m_TEMP_Forzado[0];
					}
					if (m_TEMP_Peticion.Count > 0)
					{
						if (m_TEMP_Forzado.Count > 1)
						{
							m_TEMP_Peticion.Sort(m_comparadorDePriodidadDeEstimuloDESC);
						}
						estimuloPorDesvestir2 = m_TEMP_Peticion[0].Item2;
						_ = m_TEMP_Peticion[0];
					}
				}
				finally
				{
					m_TEMP_Forzado.Clear();
					m_TEMP_Peticion.Clear();
				}
				if (estimuloPorDesvestir != null)
				{
					EstimuloPorDesvestir estimuloPorDesvestir3 = ProducirInstancia();
					estimuloPorDesvestir.CopiarA(estimuloPorDesvestir3, convinarPartesEstimuladas: false);
					m_frameDesvestirudas.Add(key, estimuloPorDesvestir3);
					m_estimulosEnframes.Add(estimuloPorDesvestir3);
				}
				if (estimuloPorDesvestir2 != null)
				{
					EstimuloPorDesvestir estimuloPorDesvestir4 = ProducirInstancia();
					estimuloPorDesvestir2.CopiarA(estimuloPorDesvestir4, convinarPartesEstimuladas: false);
					m_framePeticionesDeDesvestirudas.Add(key, estimuloPorDesvestir4);
					m_estimulosEnframes.Add(estimuloPorDesvestir4);
				}
			}
		}
	}
}
