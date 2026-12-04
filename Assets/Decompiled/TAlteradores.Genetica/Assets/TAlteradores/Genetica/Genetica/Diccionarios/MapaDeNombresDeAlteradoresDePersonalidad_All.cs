using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Diccionarios
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresDePersonalidad_All", menuName = "Objetos/Alteradores/Mapa De Nombres De Alteradores De Personalidad All")]
	public class MapaDeNombresDeAlteradoresDePersonalidad_All : MapaBaseDeNombresDeAlteradores
	{
		[NonSerialized]
		private string[] m_lista;

		[NonSerialized]
		private HashSet<string> m_set;

		protected override IReadOnlyList<string> ListaDeNombres => m_lista;

		protected override IReadOnlyCollection<string> SetDeNombres => m_set;

		protected override void OnInit()
		{
			SujetoMapasFemeninosDefectoGetter instance;
			if (Application.isPlaying)
			{
				GlobalSingletonV2<MapasSingletones>.instance.ForceInit<SujetoMapasFemeninosDefectoGetter>();
				instance = MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance;
			}
			else
			{
				instance = MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance;
			}
			m_lista = (from m in instance.personalidadDefaultMapa.ObtenerAlteradorModificadores()
				select m.alteradorName).ToArray();
			m_set = new HashSet<string>(m_lista);
		}
	}
}
