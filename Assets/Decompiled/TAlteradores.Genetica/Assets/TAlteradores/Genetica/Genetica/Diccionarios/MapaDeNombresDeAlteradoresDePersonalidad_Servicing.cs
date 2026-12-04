using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders.Deseos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Diccionarios
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresDePersonalidad_Servicing", menuName = "Objetos/Alteradores/Mapa De Nombres De Alteradores De Personalidad Servicing")]
	public class MapaDeNombresDeAlteradoresDePersonalidad_Servicing : MapaBaseDeNombresDeAlteradores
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
			m_lista.AddRange(AlteracionesDeDeseosIniciales.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeDeseosGainsIniciales.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeDeseosSensibilidadesIniciales.nombresDeAlteradores.Values);
			m_lista.AddRange(AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoServicing.Values);
			m_set = new HashSet<string>(m_lista);
		}
	}
}
