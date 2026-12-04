using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Diccionarios
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresDePersonalidad_Summarizing", menuName = "Objetos/Alteradores/Mapa De Nombres De Alteradores De Personalidad Summarizing")]
	public class MapaDeNombresDeAlteradoresDePersonalidad_Summarizing : MapaBaseDeNombresDeAlteradores
	{
		[NonSerialized]
		private List<string> m_lista;

		[NonSerialized]
		private HashSet<string> m_set;

		protected override IReadOnlyList<string> ListaDeNombres => m_lista;

		protected override IReadOnlyCollection<string> SetDeNombres => m_set;

		protected override void OnInit()
		{
			MapaDeNombresDeAlteradoresPersonalidad mapaInstance;
			if (Application.isPlaying)
			{
				GlobalSingletonV2<MapasSingletones>.instance.ForceInit<SujetoMapasFemeninosDefectoGetter>();
				GlobalSingletonV2<MapasSingletones>.instance.ForceInit<MapaDeNombresDeAlteradoresPersonalidad>();
				mapaInstance = MapaSingleton<MapaDeNombresDeAlteradoresPersonalidad>.instance;
			}
			else
			{
				mapaInstance = MapaSingleton<MapaDeNombresDeAlteradoresPersonalidad>.instance;
			}
			m_lista = new List<string>(mapaInstance.all.listaDeNombres);
			m_lista.RemoveAll((string n) => mapaInstance.angerManagement.setDeNombres.Contains(n));
			m_lista.RemoveAll((string n) => mapaInstance.painTolerance.setDeNombres.Contains(n));
			m_lista.RemoveAll((string n) => mapaInstance.slutness.setDeNombres.Contains(n));
			m_lista.RemoveAll((string n) => mapaInstance.exhibitionism.setDeNombres.Contains(n));
			m_lista.RemoveAll((string n) => mapaInstance.servicing.setDeNombres.Contains(n));
			m_set = new HashSet<string>(m_lista);
		}
	}
}
