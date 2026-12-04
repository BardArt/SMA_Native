using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunGrupoEstimuladas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModsGeneradas;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Diccionarios
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresDePersonalidad_AngerManagement", menuName = "Objetos/Alteradores/Mapa De Nombres De Alteradores De Personalidad AngerManagement")]
	public class MapaDeNombresDeAlteradoresDePersonalidad_AngerManagement : MapaBaseDeNombresDeAlteradores
	{
		[NonSerialized]
		private List<string> m_lista;

		[NonSerialized]
		private HashSet<string> m_set;

		protected override IReadOnlyList<string> ListaDeNombres => m_lista;

		protected override IReadOnlyCollection<string> SetDeNombres => m_set;

		protected override void OnInit()
		{
			m_lista = new List<string>();
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorGolpes"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorGolpes"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorGolpes"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorMirar"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorMirar"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorMirar"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorSerMirado"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorSerMirado"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorSerMirado"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorDesvestidura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorDesvestidura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorDesvestidura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPeticionDesvestidura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorPeticionDesvestidura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionDesvestidura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorEjecutarPose"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorEjecutarPose"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorEjecutarPose"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPeticionEjecutarPose"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorPeticionEjecutarPose"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionEjecutarPose"));
			m_lista.AddRange(AlteracionesDeModsDeIntervalosDeRageSegunArousal.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeModsDeIntervalosDeRageSegunPlacer.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimulante.nombresDeAlteradoresPrivacidad.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimulado.nombresDeAlteradoresPrivacidad.Values);
			m_lista.AddRange(AlteracionesDeEstimulosGeneradosPorGrupoEstimulantes.nombresDeAlteradoresPrivacidad.Values);
			m_lista.AddRange(AlteracionesDeEstimulosGeneradosPorGrupoEstimulado.nombresDeAlteradoresPrivacidad.Values);
			m_lista.AddRange(AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoGustosPorHombres.Values);
			m_lista.AddRange(AlteracionesDeConsentPorGustos.nombresDeAlteradores.Values);
			m_set = new HashSet<string>(m_lista);
		}
	}
}
