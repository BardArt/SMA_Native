using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltModIntEmoxEmo", menuName = "Objetos/Genetica/Randomizado/Mapas de Alteradores De intervalo de emocion por emocion")]
	public class MapaRamModFem_AltModIntEmoxEmo : MapaDeModificacionDeRandomizadoParaAltModDeIntervalosEmocionxEmocion
	{
		protected override IDictionary<Type, ICollection<ValueTupleAltModInter>> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			return new Dictionary<Type, ICollection<ValueTupleAltModInter>>
			{
				{
					typeof(AlteracionesDeModsDeIntervalosDeDolorSegunArousal),
					ValueTupleAltModInter.ObtenerValuesAlt(AlteracionesDeModsDeIntervalosDeDolorSegunArousal.nombresDeAlteradores.Values, 2f, 2f)
				},
				{
					typeof(AlteracionesDeModsDeIntervalosDeDolorSegunPlacer),
					ValueTupleAltModInter.ObtenerValuesAlt(AlteracionesDeModsDeIntervalosDeDolorSegunPlacer.nombresDeAlteradores.Values, 2f, 2f)
				},
				{
					typeof(AlteracionesDeModsDeIntervalosDePlacerSegunArousal),
					ValueTupleAltModInter.ObtenerValuesAlt(AlteracionesDeModsDeIntervalosDePlacerSegunArousal.nombresDeAlteradores.Values, 2f, 2f)
				},
				{
					typeof(AlteracionesDeModsDeIntervalosDePlacerSegunPlacer),
					ValueTupleAltModInter.ObtenerValuesAlt(AlteracionesDeModsDeIntervalosDePlacerSegunPlacer.nombresDeAlteradores.Values, 2f, 2f)
				},
				{
					typeof(AlteracionesDeModsDeIntervalosDeConcentNecesarioSegunArousal),
					ValueTupleAltModInter.ObtenerValuesAlt(AlteracionesDeModsDeIntervalosDeConcentNecesarioSegunArousal.nombresDeAlteradores.Values, 3f, 3f)
				},
				{
					typeof(AlteracionesDeModsDeIntervalosDeRageSegunArousal),
					ValueTupleAltModInter.ObtenerValuesAlt(AlteracionesDeModsDeIntervalosDeRageSegunArousal.nombresDeAlteradores.Values, 2f, 2f)
				},
				{
					typeof(AlteracionesDeModsDeIntervalosDeRageSegunPlacer),
					ValueTupleAltModInter.ObtenerValuesAlt(AlteracionesDeModsDeIntervalosDeRageSegunPlacer.nombresDeAlteradores.Values, 2f, 2f)
				}
			};
		}
	}
}
