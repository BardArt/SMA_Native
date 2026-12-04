using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.RageMods;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunGrupoEstimuladas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModsGeneradas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltVariosDePersonalidad", menuName = "Objetos/Genetica/Randomizado/Mapas de Alteradores Varios de Personalidad")]
	public class MapaRamModFem_AltVariosDePersonalidad : MapaDeModificacionDeRandomizadoParaAltGenericoDePerSingle
	{
		protected override IList<(ICollection<string> targetNombres, float inPow, float outPow, Type target)> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			List<(ICollection<string>, float, float, Type)> obj = new List<(ICollection<string>, float, float, Type)>
			{
				(AlteracionesDeMaxEmocionPorGrupoDePlacer.nombresDeAlteradores.Values, 2f, 3f, typeof(AlteracionesDeMaxEmocionPorGrupoDePlacer)),
				(AlteracionesDeMaxEmocionDePlacerModAlArousalMaxValuePorGrupo.nombresDeAlteradores.Values, 2f, 2f, typeof(AlteracionesDeMaxEmocionDePlacerModAlArousalMaxValuePorGrupo)),
				(AlteracionesDeConcentRequeridoModsPorGrupoDeParteEstimulante.nombresDeAlteradores.Values, 9f, 9f, typeof(AlteracionesDeConcentRequeridoModsPorGrupoDeParteEstimulante))
			};
			IEnumerable<string> source = AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2.nombresDeAlteradoresTodos.Values.ToList().Except(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2.nombresDeAlteradoresVisualRecibida.Values);
			obj.Add((source.ToArray(), 6f, 12f, typeof(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2)));
			obj.Add((AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2.nombresDeAlteradoresVisualRecibida.Values, 24f, 2f, typeof(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2)));
			IEnumerable<string> source2 = AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage.nombresDeAlteradoresTodos.Values.ToList().Except(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage.nombresDeAlteradoresVisualDada.Values);
			obj.Add((source2.ToArray(), 3f, 12f, typeof(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage)));
			obj.Add((AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage.nombresDeAlteradoresVisualDada.Values, 33f, 2f, typeof(AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage)));
			obj.Add((AlteracionesDeExpDeIntervalosPorGrupoEstimulado.nombresDeAlteradoresTodos.Values, 5f, 5f, typeof(AlteracionesDeExpDeIntervalosPorGrupoEstimulado)));
			obj.Add((AlteracionesDeExpDeIntervalosPorGrupoEstimuladoP2.nombresDeAlteradoresTodos.Values, 5f, 5f, typeof(AlteracionesDeExpDeIntervalosPorGrupoEstimuladoP2)));
			obj.Add((AlteracionesDeExpDeIntervalosPorGrupoEstimulante.nombresDeAlteradoresTodos.Values, 5f, 5f, typeof(AlteracionesDeExpDeIntervalosPorGrupoEstimulante)));
			obj.Add((AlteracionesDeIncDeIntervalosPorGrupoEstimulado.nombresDeAlteradoresTodos.Values, 3f, 3f, typeof(AlteracionesDeIncDeIntervalosPorGrupoEstimulado)));
			obj.Add((AlteracionesDeIncDeIntervalosPorGrupoEstimuladoP2.nombresDeAlteradoresTodos.Values, 3f, 3f, typeof(AlteracionesDeIncDeIntervalosPorGrupoEstimuladoP2)));
			obj.Add((AlteracionesDeIncDeIntervalosPorGrupoEstimulante.nombresDeAlteradoresTodos.Values, 3f, 3f, typeof(AlteracionesDeIncDeIntervalosPorGrupoEstimulante)));
			obj.Add(((from par in AlteracionesDeEstimulosGeneradosPorGrupoEstimulado.nombresDeAlteradoresTodos
				where par.Key.Item1 != "PrivacidadVisual"
				select par.Value).ToArray(), 3f, 3f, typeof(AlteracionesDeEstimulosGeneradosPorGrupoEstimulado)));
			obj.Add(((from par in AlteracionesDeEstimulosGeneradosPorGrupoEstimulado.nombresDeAlteradoresTodos
				where par.Key.Item1 == "PrivacidadVisual"
				select par.Value).ToArray(), 12f, 12f, typeof(AlteracionesDeEstimulosGeneradosPorGrupoEstimulado)));
			obj.Add((AlteracionesDeEstimulosGeneradosPorGrupoEstimulantes.nombresDeAlteradoresTodos.Values, 3f, 3f, typeof(AlteracionesDeEstimulosGeneradosPorGrupoEstimulantes)));
			return obj;
		}
	}
}
