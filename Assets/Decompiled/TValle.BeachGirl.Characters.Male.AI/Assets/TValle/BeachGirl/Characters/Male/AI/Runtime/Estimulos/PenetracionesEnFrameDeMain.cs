using System.Collections.Generic;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos
{
	public class PenetracionesEnFrameDeMain : EstimulosEnFrameMaleDependientesDeFemales
	{
		private List<PenetracionesByMainInFrame> m_InFrameComponents = new List<PenetracionesByMainInFrame>();

		[ReadOnlyUI]
		[SerializeField]
		private List<EstimuloPenetrante> m_estimulosEnframes = new List<EstimuloPenetrante>();

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPenetrante> m_InFrameToques = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPenetrante>((ParteQuePuedeEstimular x) => (int)x);

		private PoolDeInteraccionEstimulante<EstimuloPenetrante> m_pool = new PoolDeInteraccionEstimulante<EstimuloPenetrante>();

		public IReadOnlyDictionary<int, EstimuloPenetrante> framePenetracionesDeParteEstimulante => m_InFrameToques;

		public MaleChar maleCharacter => (MaleChar)character;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnFemalesUpdated(IReadOnlyList<Character> femaleCharacters)
		{
			m_InFrameComponents.Clear();
			for (int i = 0; i < femaleCharacters.Count; i++)
			{
				Character character = femaleCharacters[i];
				if (!(character == null))
				{
					PenetracionesByMainInFrame componentInChildren = character.GetComponentInChildren<PenetracionesByMainInFrame>();
					if (componentInChildren != null)
					{
						m_InFrameComponents.Add(componentInChildren);
					}
				}
			}
		}

		protected override void UpdateEstimulos(EmocionesMasculinas emos)
		{
			if (m_InFrameToques.Count > 0)
			{
				for (int i = 0; i < m_estimulosEnframes.Count; i++)
				{
					EstimuloPenetrante item = m_estimulosEnframes[i];
					m_pool.ReturnItem(item);
				}
				m_estimulosEnframes.Clear();
				m_InFrameToques.Clear();
			}
			for (int j = 0; j < m_InFrameComponents.Count; j++)
			{
				PenetracionesByMainInFrame penetracionesByMainInFrame = m_InFrameComponents[j];
				for (int k = 0; k < penetracionesByMainInFrame.penetracionesEnFrame.Count; k++)
				{
					PenetracionesByMainInFrame.Penetracion penetracion = penetracionesByMainInFrame.penetracionesEnFrame[k];
					if (!m_InFrameToques.ContainsKey(penetracion.estimulanteParte))
					{
						EstimuloPenetrante item2 = m_pool.GetItem();
						penetracion.estimulo.CopiarA(item2, convinarPartesEstimuladas: false);
						m_InFrameToques.Add(penetracion.estimulanteParte, item2);
						m_estimulosEnframes.Add(item2);
					}
				}
			}
		}
	}
}
