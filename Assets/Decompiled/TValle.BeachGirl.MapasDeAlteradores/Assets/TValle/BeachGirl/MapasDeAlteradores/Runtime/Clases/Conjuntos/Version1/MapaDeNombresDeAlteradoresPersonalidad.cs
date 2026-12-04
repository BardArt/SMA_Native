using System;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	[CreateAssetMenu(fileName = "MapaDeNombresDeAlteradoresPersonalidad", menuName = "Objetos/Alteradores/Mapa Singleton De Nombres De Alteradores de Personalidad")]
	public class MapaDeNombresDeAlteradoresPersonalidad : MapaSingleton<MapaDeNombresDeAlteradoresPersonalidad>
	{
		public MapaBaseDeNombresDeAlteradores all;

		public MapaBaseDeNombresDeAlteradores angerManagement;

		public MapaBaseDeNombresDeAlteradores painTolerance;

		public MapaBaseDeNombresDeAlteradores slutness;

		public MapaBaseDeNombresDeAlteradores exhibitionism;

		public MapaBaseDeNombresDeAlteradores servicing;

		public MapaBaseDeNombresDeAlteradores summarizing;

		protected override void OnJuegoLanzado()
		{
			if (all == null)
			{
				throw new ArgumentNullException("all", "all null reference.");
			}
			if (angerManagement == null)
			{
				throw new ArgumentNullException("angerManagement", "angerManagement null reference.");
			}
			if (painTolerance == null)
			{
				throw new ArgumentNullException("painTolerance", "painTolerance null reference.");
			}
			if (slutness == null)
			{
				throw new ArgumentNullException("slutness", "slutness null reference.");
			}
			if (exhibitionism == null)
			{
				throw new ArgumentNullException("exhibitionism", "exhibitionism null reference.");
			}
			if (servicing == null)
			{
				throw new ArgumentNullException("servicing", "servicing null reference.");
			}
			if (summarizing == null)
			{
				throw new ArgumentNullException("summarizing", "summarizing null reference.");
			}
		}
	}
}
