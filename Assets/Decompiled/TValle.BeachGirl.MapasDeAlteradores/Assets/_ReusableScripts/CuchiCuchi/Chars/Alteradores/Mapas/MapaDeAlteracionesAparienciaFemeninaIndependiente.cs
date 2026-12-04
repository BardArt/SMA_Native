using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeAlteracionesAparienciaFemeninaIndependiente", menuName = "Objetos/Alteradores/Mapa De Alteraciones Apariencia Femenina Independiente")]
	public class MapaDeAlteracionesAparienciaFemeninaIndependiente : MapaDeAlteracionesAparienciaFemeninaBase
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

		protected override void OnGenerandoValoresLoadAlteradoresExtra(ICollection<string> nombresExtra)
		{
			base.OnGenerandoValoresLoadAlteradoresExtra(nombresExtra);
			string[] nombres = DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombres;
			foreach (string item in nombres)
			{
				nombresExtra.Add(item);
			}
		}

		[Obsolete("", true)]
		public void Generar()
		{
			string[] nombres = DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombres;
			if (nombres == null || nombres.Length == 0)
			{
				throw new InvalidOperationException();
			}
			HashSet<string> nombresSet = DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombresSet;
			for (int num = m_modificadores.Count - 1; num >= 0; num--)
			{
				if (!nombresSet.Contains(m_modificadores[num].alteradorName))
				{
					m_modificadores.RemoveAt(num);
				}
			}
			for (int i = 0; i < nombres.Length; i++)
			{
				string n = nombres[i];
				ModificadoresDeAlterador modificadoresDeAlterador = m_modificadores.FirstOrDefault((ModificadoresDeAlterador m) => m.alteradorName == n);
				if (modificadoresDeAlterador != null)
				{
					modificadoresDeAlterador.index = i;
					continue;
				}
				ModificadoresDeAlterador modificadoresDeAlterador2 = new ModificadoresDeAlterador();
				modificadoresDeAlterador2.index = i;
				modificadoresDeAlterador2.alteradorName = n;
				MapaDeValoresDeAlteradoresBase.ValoresAleatorios(modificadoresDeAlterador2, 1f, null);
				m_modificadores.Add(modificadoresDeAlterador2);
			}
			m_modificadores.Sort((ModificadoresDeAlterador x, ModificadoresDeAlterador y) => x.index.CompareTo(y.index));
		}

		protected override void OnRandomizarGuiada(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults)
		{
			MapaDeAlteracionesAparienciaFemeninaBase.RandomizarAparienciaDesdeMapasPorDefecto(alteradoresDefaults, m_preparedAlteradoresDicc);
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
