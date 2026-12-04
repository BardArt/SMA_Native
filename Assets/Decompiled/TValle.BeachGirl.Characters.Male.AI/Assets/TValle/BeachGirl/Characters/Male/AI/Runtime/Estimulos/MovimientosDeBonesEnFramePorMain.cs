using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos
{
	public class MovimientosDeBonesEnFramePorMain : EstimulosEnFrameMaleDependientesDeFemales
	{
		private List<MovimientosDeBonesByMainInFrame> m_InFrameComponents = new List<MovimientosDeBonesByMainInFrame>();

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> m_frameCambiosDeBones = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone>((ParteQuePuedeEstimular x) => (int)x);

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> m_framePeticionesDeCambiosDeBones = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone>((ParteQuePuedeEstimular x) => (int)x);

		[ReadOnlyUI]
		[SerializeField]
		private List<EstimuloPorManipulacionDeBone> m_estimulosEnframes = new List<EstimuloPorManipulacionDeBone>();

		private PoolDeInteraccionEstimulante<EstimuloPorManipulacionDeBone> m_pool = new PoolDeInteraccionEstimulante<EstimuloPorManipulacionDeBone>();

		private Comparison<(Character, EstimuloPorManipulacionDeBone)> m_comparadorDePriodidadDeEstimuloDESC;

		private static List<(Character, EstimuloPorManipulacionDeBone)> m_TEMP_Forzado = new List<(Character, EstimuloPorManipulacionDeBone)>();

		private static List<(Character, EstimuloPorManipulacionDeBone)> m_TEMP_Peticion = new List<(Character, EstimuloPorManipulacionDeBone)>();

		public IReadOnlyDictionary<int, EstimuloPorManipulacionDeBone> frameCambiosDeBones => m_frameCambiosDeBones;

		public IReadOnlyDictionary<int, EstimuloPorManipulacionDeBone> framePeticionesDeCambiosDeBones => m_framePeticionesDeCambiosDeBones;

		private static int comparadorDePriodidadDeEstimulo((Character, EstimuloPorManipulacionDeBone) a, (Character, EstimuloPorManipulacionDeBone) b)
		{
			float prioridadGeneral = a.Item2.prioridadGeneral;
			return b.Item2.prioridadGeneral.CompareTo(prioridadGeneral);
		}

		protected override void StartUnityEvent()
		{
			m_comparadorDePriodidadDeEstimuloDESC = comparadorDePriodidadDeEstimulo;
			base.StartUnityEvent();
		}

		public EstimuloPorManipulacionDeBone ProducirInstancia()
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
					MovimientosDeBonesByMainInFrame componentInChildren = character.GetComponentInChildren<MovimientosDeBonesByMainInFrame>();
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
				EstimuloPorManipulacionDeBone item = m_estimulosEnframes[i];
				m_pool.ReturnItem(item);
			}
			m_estimulosEnframes.Clear();
			m_frameCambiosDeBones.Clear();
			m_framePeticionesDeCambiosDeBones.Clear();
			for (int j = 0; j < ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC.Count; j++)
			{
				ParteQuePuedeEstimular key = ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC[j];
				EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone = null;
				EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone2 = null;
				try
				{
					for (int k = 0; k < m_InFrameComponents.Count; k++)
					{
						MovimientosDeBonesByMainInFrame movimientosDeBonesByMainInFrame = m_InFrameComponents[k];
						if (movimientosDeBonesByMainInFrame.enFrame.TryGetValue(key, out var value) && value != null)
						{
							m_TEMP_Forzado.Add((movimientosDeBonesByMainInFrame.character, value));
						}
						if (movimientosDeBonesByMainInFrame.enFramePeticiones.TryGetValue(key, out var value2) && value2 != null)
						{
							m_TEMP_Peticion.Add((movimientosDeBonesByMainInFrame.character, value2));
						}
					}
					if (m_TEMP_Forzado.Count > 0)
					{
						if (m_TEMP_Forzado.Count > 1)
						{
							m_TEMP_Forzado.Sort(m_comparadorDePriodidadDeEstimuloDESC);
						}
						estimuloPorManipulacionDeBone = m_TEMP_Forzado[0].Item2;
						_ = m_TEMP_Forzado[0];
					}
					if (m_TEMP_Peticion.Count > 0)
					{
						if (m_TEMP_Forzado.Count > 1)
						{
							m_TEMP_Peticion.Sort(m_comparadorDePriodidadDeEstimuloDESC);
						}
						estimuloPorManipulacionDeBone2 = m_TEMP_Peticion[0].Item2;
						_ = m_TEMP_Peticion[0];
					}
				}
				finally
				{
					m_TEMP_Forzado.Clear();
					m_TEMP_Peticion.Clear();
				}
				if (estimuloPorManipulacionDeBone != null)
				{
					EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone3 = ProducirInstancia();
					estimuloPorManipulacionDeBone.CopiarA(estimuloPorManipulacionDeBone3, convinarPartesEstimuladas: false);
					m_frameCambiosDeBones.Add(key, estimuloPorManipulacionDeBone3);
					m_estimulosEnframes.Add(estimuloPorManipulacionDeBone3);
				}
				if (estimuloPorManipulacionDeBone2 != null)
				{
					EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone4 = ProducirInstancia();
					estimuloPorManipulacionDeBone2.CopiarA(estimuloPorManipulacionDeBone4, convinarPartesEstimuladas: false);
					m_framePeticionesDeCambiosDeBones.Add(key, estimuloPorManipulacionDeBone4);
					m_estimulosEnframes.Add(estimuloPorManipulacionDeBone4);
				}
			}
		}
	}
}
