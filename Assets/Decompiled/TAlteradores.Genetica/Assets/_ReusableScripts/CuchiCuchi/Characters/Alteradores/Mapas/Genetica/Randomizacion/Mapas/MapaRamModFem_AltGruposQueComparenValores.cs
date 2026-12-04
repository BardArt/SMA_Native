using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltGruposQueComparenValores", menuName = "Objetos/Genetica/Randomizado/Mapas de Alteradores Grupos Que Comparen Valores")]
	public class MapaRamModFem_AltGruposQueComparenValores : MapaDeModificacionDeRandomizadoParaAltDeGruposQueCompartenValores
	{
		protected override IList<(ICollection<string>, float, float, Type)> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			List<(ICollection<string>, float, float, Type)> list = new List<(ICollection<string>, float, float, Type)>();
			list.Add((AlteracionesDePrivacidadGrupoDeParteEstimulada.nombresDeAlteradores.Values, 12f, 12f, typeof(AlteracionesDePrivacidadGrupoDeParteEstimulada)));
			list.Add((AlteracionesDePrivacidadVisualGrupoDeParteEstimulada.nombresDeAlteradores.Values, 30f, 30f, typeof(AlteracionesDePrivacidadVisualGrupoDeParteEstimulada)));
			list.Add(((from par in AlteracionesDePrivacidadGrupoDeParteEstimulante.nombresDeAlteradores
				where par.Key != 256
				select par.Value).ToArray(), 12f, 12f, typeof(AlteracionesDePrivacidadGrupoDeParteEstimulante)));
			list.Add((new string[1] { AlteracionesDePrivacidadGrupoDeParteEstimulante.nombresDeAlteradores[ParteQuePuedeEstimular.ojos] }, 30f, 30f, typeof(AlteracionesDePrivacidadGrupoDeParteEstimulante)));
			list.Add((AlteracionesDeErogenidadGrupoDeParteEstimulada.nombresDeAlteradores.Values, 6f, 6f, typeof(AlteracionesDeErogenidadGrupoDeParteEstimulada)));
			list.Add((AlteracionesDeErogenidadVisualGrupoDeParteEstimulada.nombresDeAlteradores.Values, 4f, 4f, typeof(AlteracionesDeErogenidadVisualGrupoDeParteEstimulada)));
			list.Add((AlteracionesDeSensibilidadGrupoDeParteEstimulada.nombresDeAlteradores.Values, 9f, 9f, typeof(AlteracionesDeSensibilidadGrupoDeParteEstimulada)));
			list.Add((AlteracionesDeErogenidadGrupoDeParteEstimulantes.nombresDeAlteradores.Values, 6f, 6f, typeof(AlteracionesDeErogenidadGrupoDeParteEstimulantes)));
			list.Add((AlteracionesDeSensibilidadGrupoDeParteEstimulante.nombresDeAlteradores.Values, 9f, 9f, typeof(AlteracionesDeSensibilidadGrupoDeParteEstimulante)));
			return list;
		}
	}
}
