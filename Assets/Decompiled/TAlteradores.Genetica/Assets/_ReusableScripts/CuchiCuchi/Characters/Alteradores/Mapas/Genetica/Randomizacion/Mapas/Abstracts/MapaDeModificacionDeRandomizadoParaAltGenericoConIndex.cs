using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts
{
	public abstract class MapaDeModificacionDeRandomizadoParaAltGenericoConIndex : MapaDeModificacionDeRandomizadoBase
	{
		[Serializable]
		public class Modificador
		{
			public string AlteradorNombre;

			public Dictionary<int, Randomizado.ModificadorAvanzadoParaNombreIndex> modsPorIndex;

			public Randomizado.ModificadorAvanzadoParaNombreIndex[] mods;
		}

		[Header("Se crean dinamicamente")]
		[ReadOnlyUI]
		[SerializeField]
		private Modificador[] m_mods;

		[ReadOnlyUI]
		[SerializeField]
		private float m_minMod;

		[ReadOnlyUI]
		[SerializeField]
		private float m_maxMod;

		protected abstract IList<Randomizado.DataAvanzada> ObtenerNombresDeTyposDeAlteradoresHolder();

		[Obsolete("se obtienen al momento de aplicar el random")]
		protected IReadOnlyDictionary<string, ModificadoresDeAlterador> ObtenerAlteradoresPreparados()
		{
			return null;
		}

		protected override void OnApplyTo(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults)
		{
			for (int i = 0; i < m_mods.Length; i++)
			{
				Modificador modificador = m_mods[i];
				if (!modificadoresDeAlterador.TryGetValue(modificador.AlteradorNombre, out var value))
				{
					Debug.LogWarning("no se encontro mod de alterador: " + modificador.AlteradorNombre + " en targets a modificar", this);
					continue;
				}
				if (!defaults.TryGetValue(modificador.AlteradorNombre, out var value2))
				{
					Debug.LogError("no se encontro mod de alterador: " + modificador.AlteradorNombre + " en defaults", this);
					continue;
				}
				if (value.modificadores.Length != value2.modificadores.Length)
				{
					Debug.LogError("target modificadores y defaults modificadores NO tiene la misma cantidad: " + modificador.AlteradorNombre, this);
				}
				int num = Mathf.Min(value.modificadores.Length, value2.modificadores.Length);
				for (int j = 0; j < num; j++)
				{
					if (modificador.modsPorIndex.TryGetValue(j, out var value3))
					{
						value.modificadores[j] = value3.Modificar(value.modificadores[j], m_minMod, m_maxMod, value2.modificadores[j]);
					}
				}
			}
		}

		protected override void OnInit()
		{
			m_minMod = 0f;
			m_maxMod = 1f;
			IEnumerable<IGrouping<string, Randomizado.DataAvanzada>> enumerable = from t in ObtenerNombresDeTyposDeAlteradoresHolder()
				group t by t.alteradorName;
			m_mods = new Modificador[enumerable.Count()];
			int num = 0;
			foreach (IGrouping<string, Randomizado.DataAvanzada> item in enumerable)
			{
				Modificador modificador = new Modificador();
				modificador.AlteradorNombre = item.Key;
				modificador.modsPorIndex = new Dictionary<int, Randomizado.ModificadorAvanzadoParaNombreIndex>(item.Count());
				foreach (Randomizado.DataAvanzada item2 in item)
				{
					if (modificador.modsPorIndex.ContainsKey(item2.modIndex))
					{
						Debug.LogError("Modificadores de Alterador: " + modificador.AlteradorNombre + ", ya contiene index: " + item2.modIndex, this);
						continue;
					}
					Randomizado.ModificadorAvanzadoParaNombreIndex modificadorAvanzadoParaNombreIndex = new Randomizado.ModificadorAvanzadoParaNombreIndex();
					modificadorAvanzadoParaNombreIndex.SetName(modificador.AlteradorNombre);
					modificadorAvanzadoParaNombreIndex.SetIndex(item2.modIndex);
					modificadorAvanzadoParaNombreIndex.SetModificador(item2.modificador);
					modificadorAvanzadoParaNombreIndex.SetMinMaxClamp(item2.clampA, item2.clampB, item2.clampC);
					Randomizado.OutMiddleIn powerA = item2.powerA;
					Randomizado.OutMiddleIn powerB = item2.powerB;
					Randomizado.OutMiddleIn powerC = item2.powerC;
					modificadorAvanzadoParaNombreIndex.SetPowers(powerA, powerB, powerC);
					modificador.modsPorIndex.Add(item2.modIndex, modificadorAvanzadoParaNombreIndex);
				}
				modificador.mods = modificador.modsPorIndex.Values.ToArray();
				m_mods[num] = modificador;
				num++;
			}
		}
	}
}
