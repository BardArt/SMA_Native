using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos
{
	public class MiradasEnFrameDeMain : EstimulosEnFrameMale
	{
		public float range = 4f;

		[ReadOnlyUI]
		[SerializeField]
		private List<EstimuloVisual> m_estimulosEnframes = new List<EstimuloVisual>();

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> m_InFrameEstimulos = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual>((ParteQuePuedeEstimular x) => (int)x);

		private Comparison<EstimuloVisual> m_comparadorDePriodidadDeParteEstimulada;

		private PoolDeInteraccionEstimulante<EstimuloVisual> m_pool = new PoolDeInteraccionEstimulante<EstimuloVisual>();

		public IReadOnlyDictionary<int, EstimuloVisual> frameMiradasDeParteEstimulante => m_InFrameEstimulos;

		protected override void UpdateEstimulos(EmocionesMasculinas emos)
		{
			if (m_InFrameEstimulos.Count > 0)
			{
				for (int i = 0; i < m_estimulosEnframes.Count; i++)
				{
					EstimuloVisual item = m_estimulosEnframes[i];
					m_pool.ReturnItem(item);
				}
				m_estimulosEnframes.Clear();
				m_InFrameEstimulos.Clear();
			}
			AnimatorCharacter observadorMain = (AnimatorCharacter)character;
			if (BodyPartEnumHelpler.ViendoParametros(observadorMain, out var puntoVisualDeCharacter, out var direccionVisualDeCharacter) && BodyPartEnumHelpler.ViendoParteDelCuerpo(puntoVisualDeCharacter, direccionVisualDeCharacter, range, out var siendoObservado, out var hit, out var parte, out var side, 1f))
			{
				EstimuloVisual item2 = m_pool.GetItem();
				EstimuloVisual.PoblarEstimuloDeObservador(item2, prioridadesDePartesDelCuerpoHumano, enRango: true, observadorMain, null, siendoObservado, siendoObservado.boneTarget, puntoVisualDeCharacter, direccionVisualDeCharacter, hit.normal, hit.point, parte, side, DireccionDeEstimulo.recibida);
				if (item2 == null)
				{
					throw new ArgumentNullException("viendoA", "viendoA null reference.");
				}
				item2.SetTipoDeEstimuloVisual(TipoDeEstimuloVisual.normal);
				m_InFrameEstimulos.Add(ParteQuePuedeEstimular.ojos, item2);
				m_estimulosEnframes.Add(item2);
			}
		}
	}
}
