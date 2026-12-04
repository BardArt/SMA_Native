using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDefaultInterpretacion", menuName = "Objetos/Genetica/Mapa Singleton Default Interpretacion")]
	public class MapaSingletonDefaultInterpretacion : MapaSingleton<MapaSingletonDefaultInterpretacion>
	{
		public InterpretacionCompletaDeFemale interpretacion;

		protected override void OnJuegoLanzado()
		{
		}
	}
}
