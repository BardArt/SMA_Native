using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas
{
	[CreateAssetMenu(fileName = "DatosDeUmbralSinIntervalo", menuName = "Objetos/Emociones/DatosDeUmbralSinIntervalo")]
	public class DatosDeUmbralSinIntervalo : AplicableScriptable, IDatosDeUmbral
	{
		[Tooltip("por cada segundo")]
		public ValorModificable estimulacionQueGenera;

		public SpotBonuses spotBonuses = SpotBonuses.@default;

		public float promedioMod = 0.5f;

		public float modPorEncima;

		public float modPorDebajo;

		RangeValueV2 IDatosDeUmbral.intervaloDeGeneracion
		{
			get
			{
				return RangeValueV2.Default;
			}
			set
			{
			}
		}

		ValorModificable IDatosDeUmbral.estimulacionQueGenera
		{
			get
			{
				return estimulacionQueGenera;
			}
			set
			{
				estimulacionQueGenera = value;
			}
		}

		SpotBonuses IDatosDeUmbral.spotBonuses
		{
			get
			{
				return spotBonuses;
			}
			set
			{
				spotBonuses = value;
			}
		}

		float IDatosDeUmbral.promedioMod
		{
			get
			{
				return promedioMod;
			}
			set
			{
				promedioMod = value;
			}
		}

		float IDatosDeUmbral.modPorEncima
		{
			get
			{
				return modPorEncima;
			}
			set
			{
				modPorEncima = value;
			}
		}

		float IDatosDeUmbral.modPorDebajo
		{
			get
			{
				return modPorDebajo;
			}
			set
			{
				modPorDebajo = value;
			}
		}
	}
}
