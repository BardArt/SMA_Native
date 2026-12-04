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
	public class CambioDePoseEnFramePorMain : EstimulosEnFrameMaleDependientesDeFemales
	{
		private List<CambiosDePoseByMainInFrame> m_InFrameComponents = new List<CambiosDePoseByMainInFrame>();

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> m_frameCambiosDePose = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose>((ParteQuePuedeEstimular x) => (int)x);

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> m_framePeticionesDeCambiosDePose = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose>((ParteQuePuedeEstimular x) => (int)x);

		[ReadOnlyUI]
		[SerializeField]
		private List<EstimuloPorCambiarPose> m_estimulosEnframes = new List<EstimuloPorCambiarPose>();

		private PoolDeInteraccionEstimulante<EstimuloPorCambiarPose> m_pool = new PoolDeInteraccionEstimulante<EstimuloPorCambiarPose>();

		private Comparison<(Character, EstimuloPorCambiarPose)> m_comparadorDePriodidadDeEstimuloDESC;

		private static List<(Character, EstimuloPorCambiarPose)> m_TEMP_Forzado = new List<(Character, EstimuloPorCambiarPose)>();

		private static List<(Character, EstimuloPorCambiarPose)> m_TEMP_Peticion = new List<(Character, EstimuloPorCambiarPose)>();

		public IReadOnlyDictionary<int, EstimuloPorCambiarPose> frameCambiosDePose => m_frameCambiosDePose;

		public IReadOnlyDictionary<int, EstimuloPorCambiarPose> framePeticionesDeCambiosDePose => m_framePeticionesDeCambiosDePose;

		private static int comparadorDePriodidadDeEstimulo((Character, EstimuloPorCambiarPose) a, (Character, EstimuloPorCambiarPose) b)
		{
			float prioridadGeneral = a.Item2.prioridadGeneral;
			return b.Item2.prioridadGeneral.CompareTo(prioridadGeneral);
		}

		protected override void StartUnityEvent()
		{
			m_comparadorDePriodidadDeEstimuloDESC = comparadorDePriodidadDeEstimulo;
			base.StartUnityEvent();
		}

		public EstimuloPorCambiarPose ProducirInstancia()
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
					CambiosDePoseByMainInFrame componentInChildren = character.GetComponentInChildren<CambiosDePoseByMainInFrame>();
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
				EstimuloPorCambiarPose item = m_estimulosEnframes[i];
				m_pool.ReturnItem(item);
			}
			m_estimulosEnframes.Clear();
			m_frameCambiosDePose.Clear();
			m_framePeticionesDeCambiosDePose.Clear();
			for (int j = 0; j < ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC.Count; j++)
			{
				ParteQuePuedeEstimular key = ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC[j];
				EstimuloPorCambiarPose estimuloPorCambiarPose = null;
				EstimuloPorCambiarPose estimuloPorCambiarPose2 = null;
				try
				{
					for (int k = 0; k < m_InFrameComponents.Count; k++)
					{
						CambiosDePoseByMainInFrame cambiosDePoseByMainInFrame = m_InFrameComponents[k];
						if (cambiosDePoseByMainInFrame.enFrame.TryGetValue(key, out var value) && value != null)
						{
							m_TEMP_Forzado.Add((cambiosDePoseByMainInFrame.character, value));
						}
						if (cambiosDePoseByMainInFrame.enFramePeticiones.TryGetValue(key, out var value2) && value2 != null)
						{
							m_TEMP_Peticion.Add((cambiosDePoseByMainInFrame.character, value2));
						}
					}
					if (m_TEMP_Forzado.Count > 0)
					{
						if (m_TEMP_Forzado.Count > 1)
						{
							m_TEMP_Forzado.Sort(m_comparadorDePriodidadDeEstimuloDESC);
						}
						estimuloPorCambiarPose = m_TEMP_Forzado[0].Item2;
						_ = m_TEMP_Forzado[0];
					}
					if (m_TEMP_Peticion.Count > 0)
					{
						if (m_TEMP_Forzado.Count > 1)
						{
							m_TEMP_Peticion.Sort(m_comparadorDePriodidadDeEstimuloDESC);
						}
						estimuloPorCambiarPose2 = m_TEMP_Peticion[0].Item2;
						_ = m_TEMP_Peticion[0];
					}
				}
				finally
				{
					m_TEMP_Forzado.Clear();
					m_TEMP_Peticion.Clear();
				}
				if (estimuloPorCambiarPose != null)
				{
					EstimuloPorCambiarPose estimuloPorCambiarPose3 = ProducirInstancia();
					estimuloPorCambiarPose.CopiarA(estimuloPorCambiarPose3, convinarPartesEstimuladas: false);
					m_frameCambiosDePose.Add(key, estimuloPorCambiarPose3);
					m_estimulosEnframes.Add(estimuloPorCambiarPose3);
				}
				if (estimuloPorCambiarPose2 != null)
				{
					EstimuloPorCambiarPose estimuloPorCambiarPose4 = ProducirInstancia();
					estimuloPorCambiarPose2.CopiarA(estimuloPorCambiarPose4, convinarPartesEstimuladas: false);
					m_framePeticionesDeCambiosDePose.Add(key, estimuloPorCambiarPose4);
					m_estimulosEnframes.Add(estimuloPorCambiarPose4);
				}
			}
		}
	}
}
