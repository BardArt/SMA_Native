using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts
{
	public abstract class MapaDeModificacionDeRandomizadoParaAltDeUmbral : MapaDeModificacionDeRandomizadoBase
	{
		[Serializable]
		public class Modificador
		{
			public SerializableType type;

			public Randomizado.ModificadorSimpleParaNombreIndex intervaloMinMod;

			public Randomizado.ModificadorSimpleParaNombreIndex intervaloMaxMod;

			public Randomizado.ModificadorSimpleParaNombreIndex generacionMod;

			public Randomizado.ModificadorSimpleParaNombreIndex cercanoSpotMod;

			public Randomizado.ModificadorSimpleParaNombreIndex casiEnSpotMod;

			public Randomizado.ModificadorSimpleParaNombreIndex enSpotMod;
		}

		public struct ValueTupleAltUmbral
		{
			public (string, float, float) intervaloMin;

			public (string, float, float) intervaloMax;

			public (string, float, float) generacion;

			public (string, float, float) cercanoSpot;

			public (string, float, float) casiEnSpot;

			public (string, float, float) enSpot;

			public ValueTupleAltUmbral((string, float, float) IntervaloMin, (string, float, float) IntervaloMax, (string, float, float) Generacion, (string, float, float) CercanoSpot, (string, float, float) CasiEnSpot, (string, float, float) EnSpot)
			{
				intervaloMin = IntervaloMin;
				intervaloMax = IntervaloMax;
				generacion = Generacion;
				cercanoSpot = CercanoSpot;
				casiEnSpot = CasiEnSpot;
				enSpot = EnSpot;
			}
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

		protected abstract IDictionary<Type, ValueTupleAltUmbral> ObtenerNombresDeTyposDeAlteradoresHolder();

		protected override void OnApplyTo(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults)
		{
			for (int i = 0; i < m_mods.Length; i++)
			{
				Modificador modificador = m_mods[i];
				ApplyMod(modificadoresDeAlterador, defaults, modificador.intervaloMinMod);
				ApplyMod(modificadoresDeAlterador, defaults, modificador.intervaloMaxMod);
				ApplyMod(modificadoresDeAlterador, defaults, modificador.generacionMod);
				ApplyMod(modificadoresDeAlterador, defaults, modificador.cercanoSpotMod);
				ApplyMod(modificadoresDeAlterador, defaults, modificador.casiEnSpotMod);
				ApplyMod(modificadoresDeAlterador, defaults, modificador.enSpotMod);
			}
		}

		private void ApplyMod(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults, Randomizado.ModificadorSimpleParaNombreIndex mod)
		{
			try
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
			catch (Exception)
			{
				throw;
			}
		}

		private Modificador InitAltUmbral(KeyValuePair<Type, ValueTupleAltUmbral> par)
		{
			Modificador modificador = new Modificador();
			modificador.type = new SerializableType(par.Key);
			ValueTupleAltUmbral value = par.Value;
			InitAltUmbral(ref modificador.intervaloMinMod, 0, value.intervaloMin);
			InitAltUmbral(ref modificador.intervaloMaxMod, 1, value.intervaloMax);
			InitAltUmbral(ref modificador.generacionMod, 0, value.generacion);
			InitAltUmbral(ref modificador.cercanoSpotMod, 0, value.cercanoSpot);
			InitAltUmbral(ref modificador.casiEnSpotMod, 1, value.casiEnSpot);
			InitAltUmbral(ref modificador.enSpotMod, 2, value.enSpot);
			return modificador;
		}

		private void InitAltUmbral(ref Randomizado.ModificadorSimpleParaNombreIndex target, int index, (string, float, float) data)
		{
			if (target != null)
			{
				throw new InvalidOperationException();
			}
			target = new Randomizado.ModificadorSimpleParaNombreIndex();
			float item = data.Item2;
			float item2 = data.Item3;
			var (text, _, _) = data;
			target.SetPowers(item, item2);
			target.SetName(text);
			target.SetIndex(index);
		}

		protected override void OnInit()
		{
			m_minMod = 0f;
			m_maxMod = 1f;
			IDictionary<Type, ValueTupleAltUmbral> dictionary = ObtenerNombresDeTyposDeAlteradoresHolder();
			m_mods = new Modificador[dictionary.Count];
			int num = 0;
			foreach (KeyValuePair<Type, ValueTupleAltUmbral> item in dictionary)
			{
				Modificador modificador = InitAltUmbral(item);
				m_mods[num] = modificador;
				num++;
			}
		}
	}
}
