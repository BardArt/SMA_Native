using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDefaultInterpretacionData", menuName = "Objetos/Genetica/Mapa Singleton Default Interpretacion Data")]
	public class MapaSingletonDefaultInterpretacionData : MapaSingleton<MapaSingletonDefaultInterpretacionData>
	{
		[Header("Data")]
		public PersonalidadData personalidadData = new PersonalidadData();

		public DeseosData deseosData = new DeseosData();

		public HairData hairData = new HairData();

		public PubicHairData pubicHairData = new PubicHairData();

		public BodySkinData bodySkinData = new BodySkinData();

		public HoleRangesData holeRangesData = new HoleRangesData();

		public NalgasSkinRangesData nalgasSkinRangesData = new NalgasSkinRangesData();

		public FacialSkinData facialSkinData = new FacialSkinData();

		public SenosSkinRangesData senosSkinRangesData = new SenosSkinRangesData();

		public RazaData razaData = new RazaData();

		[Header("Interpretacion")]
		public InterpretacionCompletaDeFemale interpretacion;

		protected override void OnJuegoLanzado()
		{
		}
	}
}
