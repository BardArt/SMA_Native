using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Alteradores.Runtime.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeAlteracionesPersonalidadFemeninaDependiente", menuName = "Objetos/Alteradores/Mapa De Alteraciones Personalidad Femenina Dependiente")]
	public class MapaDeAlteracionesPersonalidadFemeninaDependiente : MapaDeAlteracionesPersonalidadFemeninaBase
	{
		[Space]
		[Header("Dependiente")]
		[SerializeField]
		private MapaDeAlteracionesPersonalidadFemeninaIndependiente m_masterMap;

		[SerializeField]
		private List<MapaDeAlteracionesPersonalidadFemeninaDependiente> m_overridingMaps = new List<MapaDeAlteracionesPersonalidadFemeninaDependiente>();

		[Space]
		[SerializeField]
		[CoolArrayItem]
		protected List<ModificadoresDeAlterador> m_modificadoresPropios = new List<ModificadoresDeAlterador>();

		protected override List<ModificadoresDeAlterador> alteradorModificadoresPropios => m_modificadoresPropios;

		public void SetMasterMap(MapaDeAlteracionesPersonalidadFemeninaIndependiente master)
		{
			if (!(master == null))
			{
				m_masterMap = master;
			}
		}

		public void AddOverridingMap(MapaDeAlteracionesPersonalidadFemeninaDependiente overriding)
		{
			if (!(overriding == null) && !ContainsOverridingMap(overriding))
			{
				m_overridingMaps.RemoveAll((MapaDeAlteracionesPersonalidadFemeninaDependiente x) => x == null);
				m_overridingMaps.Add(overriding);
			}
		}

		public bool ContainsOverridingMap(MapaDeAlteracionesPersonalidadFemeninaDependiente other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other", "other null reference.");
			}
			if (other == this)
			{
				return true;
			}
			for (int i = 0; i < m_overridingMaps.Count; i++)
			{
				if (m_overridingMaps[i].ContainsOverridingMap(other))
				{
					return true;
				}
			}
			return false;
		}

		public override IReadOnlyList<ModificadoresDeAlterador> ObtenerAlteradorModificadores()
		{
			Dictionary<string, ModificadoresDeAlterador> dictionary = LoadOtherToDicc(crearNuevasnstancias: true);
			for (int i = 0; i < m_modificadoresPropios.Count; i++)
			{
				ModificadoresDeAlterador modificadoresDeAlterador = m_modificadoresPropios[i];
				if (dictionary.ContainsKey(modificadoresDeAlterador.alteradorName))
				{
					dictionary[modificadoresDeAlterador.alteradorName] = modificadoresDeAlterador;
				}
				else
				{
					dictionary.Add(modificadoresDeAlterador.alteradorName, modificadoresDeAlterador);
				}
			}
			return dictionary.Values.ToList();
		}

		public override void ReemplazarAlteradorModificadores(IReadOnlyList<ModificadoresDeAlterador> inyectados)
		{
			m_modificadoresPropios.Clear();
			Dictionary<string, ModificadoresDeAlterador> dictionary = LoadOtherToDicc(crearNuevasnstancias: false);
			foreach (ModificadoresDeAlterador inyectado in inyectados)
			{
				if (!dictionary.TryGetValue(inyectado.alteradorName, out var value) || !value.IgualA(inyectado))
				{
					m_modificadoresPropios.Add(inyectado);
				}
			}
		}

		private Dictionary<string, ModificadoresDeAlterador> LoadOtherToDicc(bool crearNuevasnstancias)
		{
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = m_masterMap.ObtenerAlteradorModificadores();
			Dictionary<string, ModificadoresDeAlterador> result = new Dictionary<string, ModificadoresDeAlterador>(readOnlyList.Count);
			AddFromOtherMap(readOnlyList, result, crearNuevasnstancias);
			foreach (MapaDeAlteracionesPersonalidadFemeninaDependiente overridingMap in m_overridingMaps)
			{
				AddFromOtherMap(overridingMap.alteradorModificadoresPropios, result, crearNuevasnstancias);
			}
			return result;
		}

		private static void AddFromOtherMap(IReadOnlyList<ModificadoresDeAlterador> source, Dictionary<string, ModificadoresDeAlterador> result, bool crearNuevasnstancias)
		{
			for (int i = 0; i < source.Count; i++)
			{
				ModificadoresDeAlterador modificadoresDeAlterador = ((!crearNuevasnstancias) ? source[i] : source[i].Copia());
				if (result.ContainsKey(modificadoresDeAlterador.alteradorName))
				{
					result[modificadoresDeAlterador.alteradorName] = modificadoresDeAlterador;
				}
				else
				{
					result.Add(modificadoresDeAlterador.alteradorName, modificadoresDeAlterador);
				}
			}
		}

		public override void GenerarValores(IConjuntoDeAlteraciones admin)
		{
			IReadOnlyDictionary<string, Alterador> readOnlyDictionary = admin.ObtenerTodos();
			if (readOnlyDictionary == null || readOnlyDictionary.Count == 0)
			{
				throw new InvalidOperationException();
			}
			for (int num = m_modificadoresPropios.Count - 1; num >= 0; num--)
			{
				if (!readOnlyDictionary.ContainsKey(m_modificadoresPropios[num].alteradorName))
				{
					m_modificadoresPropios.RemoveAt(num);
				}
			}
			m_modificadoresPropios.Sort((ModificadoresDeAlterador x, ModificadoresDeAlterador y) => x.index.CompareTo(y.index));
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
