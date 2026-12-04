using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeAlteracionesPersonalidadFemeninaIndependiente", menuName = "Objetos/Alteradores/Mapa De Alteraciones Personalidad Femenina Independiente")]
	public class MapaDeAlteracionesPersonalidadFemeninaIndependiente : MapaDeAlteracionesPersonalidadFemeninaBase
	{
		[Space]
		[Header("Independiente")]
		[SerializeField]
		protected List<ModificadoresDeAlterador> m_modificadores = new List<ModificadoresDeAlterador>();

		protected override List<ModificadoresDeAlterador> alteradorModificadoresPropios => m_modificadores;

		public override IReadOnlyList<ModificadoresDeAlterador> ObtenerAlteradorModificadores()
		{
			return m_modificadores.ToArray();
		}

		public override void ReemplazarAlteradorModificadores(IReadOnlyList<ModificadoresDeAlterador> inyectados)
		{
			m_modificadores = new List<ModificadoresDeAlterador>(inyectados);
		}

		protected override void OnRandomizarGuiada(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults)
		{
			MapaDeValoresDeAlteradoresBase.RandomizarDefaultMethod(alteradoresDefaults, m_preparedAlteradoresDicc);
		}

		protected override void OnRandomizarNerfed(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults)
		{
			MapaDeValoresDeAlteradoresBase.RandomizarNerfedDefaultMethod(alteradoresDefaults, m_preparedAlteradoresDicc);
		}

		protected override void OnRandomizarCompleta(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults)
		{
			MapaDeValoresDeAlteradoresBase.RandomizarDefaultMethod(alteradoresDefaults, m_preparedAlteradoresDicc);
		}
	}
}
