using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public static class TipoDePrendaHelper
	{
		public static bool EsEsencialFemenina(this MapaDeRopa.TipoDePrenda tipo)
		{
			if ((uint)(tipo - 3) <= 2u || tipo == MapaDeRopa.TipoDePrenda.swimsuit)
			{
				return true;
			}
			return false;
		}

		public static bool EsEsencialMasculino(this MapaDeRopa.TipoDePrenda tipo)
		{
			if ((uint)(tipo - 3) <= 2u)
			{
				return true;
			}
			return false;
		}

		public static bool EsEsencial(this MapaDeRopa.TipoDePrenda tipo, Sexo paraSexo)
		{
			return paraSexo switch
			{
				Sexo.masculino => tipo.EsEsencialMasculino(), 
				Sexo.femenino => tipo.EsEsencialFemenina(), 
				_ => false, 
			};
		}

		public static bool CheckTipoDePrendaCollectionEsEsencialValida(this MapaDeRopa.TipoDePrenda tipo, Sexo paraSexo, IReadOnlyList<MapaDeRopa.RopaData> ropaDataDeTipo)
		{
			switch (paraSexo)
			{
			case Sexo.masculino:
				if (tipo.EsEsencialMasculino() && ropaDataDeTipo.FirstOrDefault((MapaDeRopa.RopaData data) => data.probabilidadConfig.chance >= 100f) == null)
				{
					Debug.LogError("Tipo de prenda Esencial Masculina: " + tipo.ToString() + " no contiene ningun chance al 100");
					return false;
				}
				break;
			case Sexo.femenino:
				if (tipo.EsEsencialFemenina() && ropaDataDeTipo.FirstOrDefault((MapaDeRopa.RopaData data) => data.probabilidadConfig.chance >= 100f) == null)
				{
					Debug.LogError("Tipo de prenda Esencial Femenina: " + tipo.ToString() + " no contiene ningun chance al 100");
					return false;
				}
				break;
			}
			return true;
		}
	}
}
