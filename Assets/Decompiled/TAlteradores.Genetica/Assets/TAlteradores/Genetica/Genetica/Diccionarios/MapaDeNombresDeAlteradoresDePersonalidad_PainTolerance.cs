using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunGrupoEstimuladas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModsGeneradas;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Diccionarios
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresDePersonalidad_PainTolerance", menuName = "Objetos/Alteradores/Mapa De Nombres De Alteradores De Personalidad PainTolerance")]
	public class MapaDeNombresDeAlteradoresDePersonalidad_PainTolerance : MapaBaseDeNombresDeAlteradores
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
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionProfundidad_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionProfundidad_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionAnchura_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionAnchura_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionProfundidad_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionAnchura_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorGolpes"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorGolpes"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorGolpes"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionApertura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionApertura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionApertura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionMovimiento"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionMovimiento"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionMovimiento"));
			m_lista.AddRange(AlteracionesDeSensibilidadGrupoDeParteEstimulada.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeSensibilidadGrupoDeParteEstimulante.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeModsDeIntervalosDeDolorSegunArousal.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeModsDeIntervalosDeDolorSegunPlacer.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimulante.nombresDeAlteradoresSensibilidad.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimulado.nombresDeAlteradoresSensibilidad.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimuladoP2.nombresDeAlteradoresSensibilidad.Values);
			m_lista.AddRange(AlteracionesDeEstimulosGeneradosPorGrupoEstimulantes.nombresDeAlteradoresSensibilidad.Values);
			m_lista.AddRange(AlteracionesDeEstimulosGeneradosPorGrupoEstimulado.nombresDeAlteradoresSensibilidad.Values);
			m_lista.AddRange(AlteracionesDeExpDeIntervalosPorGrupoEstimulado.nombresDeAlteradoresSensibilidad.Values);
			m_lista.AddRange(AlteracionesDeExpDeIntervalosPorGrupoEstimuladoP2.nombresDeAlteradoresSensibilidad.Values);
			m_lista.AddRange(AlteracionesDeExpDeIntervalosPorGrupoEstimulante.nombresDeAlteradoresSensibilidad.Values);
			m_set = new HashSet<string>(m_lista);
		}
	}
}
