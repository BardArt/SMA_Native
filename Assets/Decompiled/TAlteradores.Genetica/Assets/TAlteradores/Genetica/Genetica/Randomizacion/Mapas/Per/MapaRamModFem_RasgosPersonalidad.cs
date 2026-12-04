using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders.Deseos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Randomizacion.Mapas.Per
{
	[CreateAssetMenu(fileName = "MapaRamModFem_RasgosPersonalidad", menuName = "Objetos/Genetica/Randomizado/Mapas de Personalidad - Rasgos Personalidad")]
	public class MapaRamModFem_RasgosPersonalidad : MapaDeModificacionDeRandomizadoParaAltGenericoDePerSingle
	{
		protected override IList<(ICollection<string> targetNombres, float inPow, float outPow, Type target)> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			return new List<(ICollection<string>, float, float, Type)>
			{
				(AlteracionesDeRasgosPersonalidad.nombresDeAlteradoresDePersonalidadRasgo.Values, 3f, 3f, typeof(AlteracionesDeRasgosPersonalidad)),
				(AlteracionesDeDeseosIniciales.nombresDeAlteradores.Values, 12f, 3f, typeof(AlteracionesDeDeseosIniciales)),
				(AlteracionesDeDeseosGainsIniciales.nombresDeAlteradores.Values, 6f, 6f, typeof(AlteracionesDeDeseosGainsIniciales)),
				(AlteracionesDeDeseosSensibilidadesIniciales.nombresDeAlteradores.Values, 6f, 6f, typeof(AlteracionesDeDeseosSensibilidadesIniciales)),
				(AlteracionesDeDeseosMaxIniciales.nombresDeAlteradores.Values, 3f, 24f, typeof(AlteracionesDeDeseosMaxIniciales))
			};
		}
	}
}
