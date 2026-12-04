using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Randomizacion.Mapas.Apa
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltDeCondicionesMedicas", menuName = "Objetos/Genetica/Randomizado/Apariencia/Mapas de Alteradores De Condiciones Medicas")]
	public class MapaRamModFem_AltDeCondicionesMedicas : MapaDeModificacionDeRandomizadoParaAltGenericoConIndex
	{
		protected override IList<Randomizado.DataAvanzada> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			return new List<Randomizado.DataAvanzada>
			{
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Amigdalitis, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Amigdalitis, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Amigdalitis, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Amigdalitis, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Constripacion, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Constripacion, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Constripacion, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Constripacion, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_ColonIrritable, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_ColonIrritable, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_ColonIrritable, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_ColonIrritable, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FibrocysticBreast, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FibrocysticBreast, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FibrocysticBreast, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FibrocysticBreast, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FibrocysticBreast, 4, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Fiebre, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Fiebre, 1, 0.5f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalVascularProminence, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalVascularProminence, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, 1, 0.74f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, 2, 0.74f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, 3, 0.74f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, 4, 0.74f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_VaginalCyst, 5, 0.74f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Hemorroides, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Hemorroides, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Hemorroides, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_Hemorroides, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, 4, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_NabothianCysts, 5, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, 4, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, 5, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_MucosalIrregularity, 6, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FornixSwelling, 0, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FornixSwelling, 1, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FornixSwelling, 2, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FornixSwelling, 3, 0.333f, 0.5f, 99999f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Sick_FornixSwelling, 4, 0.333f, 0.5f, 99999f, 1f)
			};
		}
	}
}
