using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltConcentPorGustos", menuName = "Objetos/Genetica/Randomizado/Mapas de Personalidad - Concent por Gustos")]
	public class MapaRamModFem_AltConcentPorGustos : MapaDeModificacionDeRandomizadoParaAltGenericoDePerSingle
	{
		protected override IList<(ICollection<string> targetNombres, float inPow, float outPow, Type target)> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			List<(ICollection<string>, float, float, Type)> obj = new List<(ICollection<string>, float, float, Type)> { (AlteracionesDeConsentPorGustos.nombresDeAlteradores.Values, 6f, 2f, typeof(AlteracionesDeConsentPorGustos)) };
			IEnumerable<string> source = AlteracionesDeConsentCambiosPorSessiones.nombresDeAlteradoresTodos.Values.Except(AlteracionesDeConsentCambiosPorSessiones.nombresDeAlteradoresMaxConsentPorPlacer.Values);
			obj.Add((source.ToList(), 2f, 2f, typeof(AlteracionesDeConsentCambiosPorSessiones)));
			Dictionary<string, string>.ValueCollection values = AlteracionesDeConsentCambiosPorSessiones.nombresDeAlteradoresMaxConsentPorPlacer.Values;
			obj.Add((values, 3f, 3f, typeof(AlteracionesDeConsentCambiosPorSessiones)));
			return obj;
		}
	}
}
