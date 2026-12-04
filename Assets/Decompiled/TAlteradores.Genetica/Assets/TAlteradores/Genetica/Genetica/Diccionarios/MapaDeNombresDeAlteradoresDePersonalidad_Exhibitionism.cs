using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.RageMods;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Diccionarios
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresDePersonalidad_Exhibitionism", menuName = "Objetos/Alteradores/Mapa De Nombres De Alteradores De Personalidad Exhibitionism")]
	public class MapaDeNombresDeAlteradoresDePersonalidad_Exhibitionism : MapaBaseDeNombresDeAlteradores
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
			m_lista.AddRange(AlteracionesDePrivacidadVisualGrupoDeParteEstimulada.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2.nombresDeAlteradoresTodos.Values);
			m_set = new HashSet<string>(m_lista);
		}
	}
}
