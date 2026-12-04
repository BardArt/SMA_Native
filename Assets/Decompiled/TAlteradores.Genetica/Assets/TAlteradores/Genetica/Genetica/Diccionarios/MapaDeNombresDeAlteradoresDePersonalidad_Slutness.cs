using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.RageMods;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunGrupoEstimuladas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModsGeneradas;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Diccionarios
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresDePersonalidad_Slutness", menuName = "Objetos/Alteradores/Mapa De Nombres De Alteradores De Personalidad Slutness")]
	public class MapaDeNombresDeAlteradoresDePersonalidad_Slutness : MapaBaseDeNombresDeAlteradores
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
			m_lista.AddRange(AlteracionesDeConsentCambiosPorSessiones.nombresDeAlteradoresTodos.Values);
			m_lista.AddRange(AlteracionesDeModsDeIntervalosDeConcentNecesarioSegunArousal.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeMaxEmocionPorGrupoDePlacer.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeMaxEmocionDePlacerModAlArousalMaxValuePorGrupo.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeConcentRequeridoModsPorGrupoDeParteEstimulante.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage.nombresDeAlteradoresTodos.Values);
			m_lista.AddRange(AlteracionesDePrivacidadGrupoDeParteEstimulada.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDePrivacidadGrupoDeParteEstimulante.nombresDeAlteradores.Values);
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionProfundidad_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionProfundidad_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionAnchura_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Vaginal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionAnchura_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Anal"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionProfundidad_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionAnchura_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Facial"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorCaricias"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracion"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionApertura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionApertura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionApertura"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionMovimiento"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionMovimiento"));
			m_lista.Add(AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionMovimiento"));
			m_lista.AddRange(AlteracionesDeErogenidadGrupoDeParteEstimulada.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeErogenidadGrupoDeParteEstimulantes.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeModsDeIntervalosDePlacerSegunArousal.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeModsDeIntervalosDePlacerSegunPlacer.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimulante.nombresDeAlteradoresErogenos.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimulado.nombresDeAlteradoresErogenos.Values);
			m_lista.AddRange(AlteracionesDeIncDeIntervalosPorGrupoEstimuladoP2.nombresDeAlteradoresErogenos.Values);
			m_lista.AddRange(AlteracionesDeEstimulosGeneradosPorGrupoEstimulantes.nombresDeAlteradoresErogeno.Values);
			m_lista.AddRange(AlteracionesDeEstimulosGeneradosPorGrupoEstimulado.nombresDeAlteradoresErogeno.Values);
			m_lista.AddRange(AlteracionesDeExpDeIntervalosPorGrupoEstimulado.nombresDeAlteradoresErogeno.Values);
			m_lista.AddRange(AlteracionesDeExpDeIntervalosPorGrupoEstimuladoP2.nombresDeAlteradoresErogeno.Values);
			m_lista.AddRange(AlteracionesDeExpDeIntervalosPorGrupoEstimulante.nombresDeAlteradoresErogeno.Values);
			m_set = new HashSet<string>(m_lista);
		}
	}
}
