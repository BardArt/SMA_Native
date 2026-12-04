using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Informers;
using Assets.TValle.BeachGirl.Estimulos;
using Assets.TValle.BeachGirl.Estimulos.Informers;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos
{
	public class TouchesEnFrameDeMain : EstimulosEnFrameMaleDependientesDeFemales, IInformerDeEstimulosUser
	{
		private List<TouchesByMainInFrame> m_InFrameComponents = new List<TouchesByMainInFrame>();

		[ReadOnlyUI]
		[SerializeField]
		private List<EstimuloTactil> m_estimulosEnframes = new List<EstimuloTactil>();

		private DictionaryDeEstimulosTactiles m_InFrameToquesAFemales = new DictionaryDeEstimulosTactiles();

		private DictionaryDeEstimulosTactiles m_selfTouchResult = new DictionaryDeEstimulosTactiles();

		private PoolDeInteraccionEstimulante<EstimuloTactil> m_pool = new PoolDeInteraccionEstimulante<EstimuloTactil>();

		private PoolDeInteraccionEstimulante<EstimuloTactilDeSemen> m_poolSemen = new PoolDeInteraccionEstimulante<EstimuloTactilDeSemen>();

		private MaleSelfTouchInformer m_selfTouchesInf;

		private Comparison<(Character, EstimuloTactil)> m_comparadorDePriodidadDeEstimuloDESC;

		private static List<(Character, EstimuloTactil)> m_TEMP = new List<(Character, EstimuloTactil)>();

		public IReadOnlyDictionary<(int direccion, int estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> frameTouchAFemalesDeParteEstimulante => m_InFrameToquesAFemales;

		public IReadOnlyDictionary<(int direccion, int estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> frameTouchSelfDeParteEstimulante => m_selfTouchResult;

		private static int comparadorDePriodidadDeEstimulo((Character, EstimuloTactil) a, (Character, EstimuloTactil) b)
		{
			float prioridadGeneral = a.Item2.prioridadGeneral;
			return b.Item2.prioridadGeneral.CompareTo(prioridadGeneral);
		}

		protected override void StartUnityEvent()
		{
			m_comparadorDePriodidadDeEstimuloDESC = comparadorDePriodidadDeEstimulo;
			base.StartUnityEvent();
			m_selfTouchesInf = this.GetComponentEnRoot<MaleSelfTouchInformer>();
			if (m_selfTouchesInf == null)
			{
				throw new ArgumentNullException("m_selfTouchesInf", "m_selfTouchesInf null reference.");
			}
		}

		public void RetornarInstancia<T>(T isntance) where T : InteracionEstimulanteBasica
		{
			EstimuloTactil item = isntance as EstimuloTactil;
			if (isntance is EstimuloTactilDeSemen item2)
			{
				m_poolSemen.ReturnItem(item2);
			}
			else
			{
				m_pool.ReturnItem(item);
			}
		}

		public T ProducirInstancia<T>() where T : InteracionEstimulanteBasica
		{
			if (typeof(T) == typeof(EstimuloTactil))
			{
				return m_pool.GetItem() as T;
			}
			if (typeof(T) == typeof(EstimuloTactilDeSemen))
			{
				return m_poolSemen.GetItem() as T;
			}
			throw new NotSupportedException();
		}

		protected override void OnFemalesUpdated(IReadOnlyList<Character> femaleCharacters)
		{
			m_InFrameComponents.Clear();
			for (int i = 0; i < femaleCharacters.Count; i++)
			{
				Character character = femaleCharacters[i];
				if (!(character == null))
				{
					TouchesByMainInFrame componentInChildren = character.GetComponentInChildren<TouchesByMainInFrame>();
					if (componentInChildren != null)
					{
						m_InFrameComponents.Add(componentInChildren);
					}
				}
			}
		}

		protected override void UpdateEstimulos(EmocionesMasculinas emos)
		{
			if (m_InFrameToquesAFemales.Count > 0)
			{
				for (int i = 0; i < m_estimulosEnframes.Count; i++)
				{
					EstimuloTactil isntance = m_estimulosEnframes[i];
					RetornarInstancia(isntance);
				}
				m_estimulosEnframes.Clear();
				m_InFrameToquesAFemales.Clear();
			}
			for (int j = 0; j < ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC.Count; j++)
			{
				ParteQuePuedeEstimular estimulante = ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC[j];
				AddForDirection(DireccionDeEstimulo.dada, estimulante);
				AddForDirection(DireccionDeEstimulo.recibida, estimulante);
			}
			if (m_selfTouchResult.Count > 0)
			{
				foreach (KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item in m_selfTouchResult)
				{
					RetornarInstancia(item.Value.Item1);
					if (item.Value.Item2.Item1 != null)
					{
						RetornarInstancia(item.Value.Item2.Item1);
					}
				}
				m_selfTouchResult.Clear();
			}
			m_selfTouchesInf.EstimulosProducidosPor(character, this, m_selfTouchResult);
		}

		private void AddForDirection(DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante)
		{
			EstimuloTactil estimuloTactil = null;
			try
			{
				for (int i = 0; i < m_InFrameComponents.Count; i++)
				{
					TouchesByMainInFrame touchesByMainInFrame = m_InFrameComponents[i];
					if (touchesByMainInFrame.frameTouchesConPrioridad.TryGetValue(direccion, estimulante, out (EstimuloTactil, (EstimuloTactil, int)) value))
					{
						switch (direccion)
						{
						case DireccionDeEstimulo.recibida:
							m_TEMP.Add((touchesByMainInFrame.character, value.Item1));
							break;
						case DireccionDeEstimulo.dada:
							m_TEMP.Add((touchesByMainInFrame.character, value.Item2.Item1));
							break;
						default:
							throw new ArgumentOutOfRangeException(direccion.ToString());
						}
					}
				}
				if (m_TEMP.Count == 0)
				{
					return;
				}
				if (m_TEMP.Count > 1)
				{
					m_TEMP.Sort(m_comparadorDePriodidadDeEstimuloDESC);
				}
				estimuloTactil = m_TEMP[0].Item2;
				_ = m_TEMP[0];
			}
			finally
			{
				m_TEMP.Clear();
			}
			if (estimuloTactil != null)
			{
				EstimuloTactil estimuloTactil2 = ProducirInstancia(estimuloTactil);
				estimuloTactil.CopiarA(estimuloTactil2, convinarPartesEstimuladas: false);
				m_InFrameToquesAFemales.Add(direccion, estimulante, (original: estimuloTactil2, (invertido: null, estimulanteInvertido: 0)));
				m_estimulosEnframes.Add(estimuloTactil2);
			}
		}

		public T ProducirInstancia<T>(T other) where T : EstimuloTactil
		{
			if (other == null)
			{
				throw new ArgumentNullException("other", "other null reference.");
			}
			T val = ((!(other is EstimuloTactilDeSemen)) ? ((T)m_pool.GetItem()) : (m_poolSemen.GetItem() as T));
			if (val == null)
			{
				throw new InvalidCastException(typeof(T).FullName);
			}
			return val;
		}
	}
}
