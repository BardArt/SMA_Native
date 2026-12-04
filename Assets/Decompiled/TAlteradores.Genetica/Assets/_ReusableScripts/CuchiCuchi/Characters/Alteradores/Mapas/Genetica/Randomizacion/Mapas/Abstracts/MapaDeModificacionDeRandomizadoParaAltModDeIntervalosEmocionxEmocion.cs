using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts
{
	public abstract class MapaDeModificacionDeRandomizadoParaAltModDeIntervalosEmocionxEmocion : MapaDeModificacionDeRandomizadoBase
	{
		[Serializable]
		public class Modificadores
		{
			public SerializableType type;

			public Modificador[] modificadores;
		}

		[Serializable]
		public class Modificador
		{
			public Randomizado.ModificadorSimpleParaNombreIndex min;

			public Randomizado.ModificadorSimpleParaNombreIndex max;

			public Randomizado.ModificadorSimpleParaNombreIndex power;
		}

		public struct ValueTupleAltModInter
		{
			public string name;

			public (float, float) minInOut;

			public (float, float) maxInOut;

			public (float, float) powerInOut;

			public ValueTupleAltModInter(string Name, (float, float) MinInOut, (float, float) MaxInOut, (float, float) PowerInOut)
			{
				name = Name;
				minInOut = MinInOut;
				maxInOut = MaxInOut;
				powerInOut = PowerInOut;
			}

			public static ICollection<ValueTupleAltModInter> ObtenerValuesAlt(ICollection<string> names, float inpow, float outpow)
			{
				List<ValueTupleAltModInter> list = new List<ValueTupleAltModInter>(names.Count);
				foreach (string name in names)
				{
					list.Add(new ValueTupleAltModInter(name, (inpow, outpow), (inpow, outpow), (inpow, outpow)));
				}
				return list;
			}
		}

		[Header("Se crean dinamicamente")]
		[ReadOnlyUI]
		[SerializeField]
		private Modificadores[] m_mods;

		[ReadOnlyUI]
		[SerializeField]
		private float m_minMod;

		[ReadOnlyUI]
		[SerializeField]
		private float m_maxMod;

		protected abstract IDictionary<Type, ICollection<ValueTupleAltModInter>> ObtenerNombresDeTyposDeAlteradoresHolder();

		protected override void OnApplyTo(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults)
		{
			for (int i = 0; i < m_mods.Length; i++)
			{
				Modificadores modificadores = m_mods[i];
				for (int j = 0; j < modificadores.modificadores.Length; j++)
				{
					Modificador modificador = modificadores.modificadores[j];
					ApplyMod(modificadoresDeAlterador, defaults, modificador.min);
					ApplyMod(modificadoresDeAlterador, defaults, modificador.max);
					ApplyMod(modificadoresDeAlterador, defaults, modificador.power);
				}
			}
		}

		private void ApplyMod(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults, Randomizado.ModificadorSimpleParaNombreIndex mod)
		{
			if (!modificadoresDeAlterador.TryGetValue(mod.name, out var value))
			{
				Debug.LogWarning("no se encontro mod de alterador: " + mod.name + " en targets a modificar", this);
				return;
			}
			if (!defaults.TryGetValue(mod.name, out var value2))
			{
				Debug.LogError("no se encontro mod de alterador: " + mod.name + " en defaults", this);
				return;
			}
			if (value.modificadores.Length != value2.modificadores.Length)
			{
				Debug.LogError("target modificadores y defaults modificadores NO tiene la misma cantidad: " + mod.name, this);
			}
			if (!value.modificadores.ContieneIndex(mod.index))
			{
				Debug.LogError("ModificadoresDeAlterador: " + mod.name + ", contiene una cantidad de modificadores no esperada: " + value.modificadores.Length, this);
			}
			else if (!value2.modificadores.ContieneIndex(mod.index))
			{
				Debug.LogError("defaults: " + mod.name + ", contiene una cantidad de modificadores no esperada: " + value.modificadores.Length, this);
			}
			else
			{
				value.modificadores[mod.index] = mod.Modificar(value.modificadores[mod.index], m_minMod, m_maxMod, value2.modificadores[mod.index]);
			}
		}

		private Modificadores InitAltUmbral(KeyValuePair<Type, ICollection<ValueTupleAltModInter>> par)
		{
			Modificadores modificadores = new Modificadores();
			ICollection<ValueTupleAltModInter> value = par.Value;
			modificadores.modificadores = new Modificador[value.Count];
			modificadores.type = new SerializableType(par.Key);
			int num = 0;
			foreach (ValueTupleAltModInter item in value)
			{
				Modificador modificador = new Modificador();
				modificadores.modificadores[num] = modificador;
				InitAltUmbral(ref modificador.min, 0, item.name, item.minInOut);
				InitAltUmbral(ref modificador.max, 1, item.name, item.maxInOut);
				InitAltUmbral(ref modificador.power, 2, item.name, item.powerInOut);
				num++;
			}
			return modificadores;
		}

		private void InitAltUmbral(ref Randomizado.ModificadorSimpleParaNombreIndex target, int index, string Name, (float, float) data)
		{
			if (target != null)
			{
				throw new InvalidOperationException();
			}
			target = new Randomizado.ModificadorSimpleParaNombreIndex();
			float item = data.Item1;
			float item2 = data.Item2;
			target.SetPowers(item, item2);
			target.SetName(Name);
			target.SetIndex(index);
		}

		protected override void OnInit()
		{
			m_minMod = 0f;
			m_maxMod = 1f;
			IDictionary<Type, ICollection<ValueTupleAltModInter>> dictionary = ObtenerNombresDeTyposDeAlteradoresHolder();
			m_mods = new Modificadores[dictionary.Count];
			int num = 0;
			foreach (KeyValuePair<Type, ICollection<ValueTupleAltModInter>> item in dictionary)
			{
				Modificadores modificadores = InitAltUmbral(item);
				m_mods[num] = modificadores;
				num++;
			}
		}
	}
}
