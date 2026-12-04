using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts
{
	public abstract class MapaDeModificacionDeRandomizadoParaAltDeGruposQueCompartenValores : MapaDeModificacionDeRandomizadoBase
	{
		[Serializable]
		public class Modificador
		{
			public SerializableType type;

			public Randomizado.ModificadorSimpleParaNombre[] mods;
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

		protected abstract IList<(ICollection<string>, float, float, Type)> ObtenerNombresDeTyposDeAlteradoresHolder();

		protected override void OnApplyTo(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults)
		{
			for (int i = 0; i < m_mods.Length; i++)
			{
				Randomizado.ModificadorSimpleParaNombre[] mods = m_mods[i].mods;
				foreach (Randomizado.ModificadorSimpleParaNombre modificadorSimpleParaNombre in mods)
				{
					if (!modificadoresDeAlterador.TryGetValue(modificadorSimpleParaNombre.name, out var value))
					{
						Debug.LogWarning("no se encontro mod de alterador: " + modificadorSimpleParaNombre.name + " en targets a modificar", this);
						continue;
					}
					if (!defaults.TryGetValue(modificadorSimpleParaNombre.name, out var value2))
					{
						Debug.LogError("no se encontro mod de alterador: " + modificadorSimpleParaNombre.name + " en defaults", this);
						continue;
					}
					if (value.modificadores.Length != value2.modificadores.Length)
					{
						Debug.LogError("target modificadores y defaults modificadores NO tiene la misma cantidad: " + modificadorSimpleParaNombre.name, this);
					}
					if (value.modificadores.Length > 1)
					{
						Debug.LogError("Este no es el modificador de modificadores adecuado para " + value.alteradorName, this);
					}
					value.modificadores[0] = modificadorSimpleParaNombre.Modificar(value.modificadores[0], m_minMod, m_maxMod, value2.modificadores[0]);
				}
			}
		}

		protected override void OnInit()
		{
			m_minMod = AlteradorDeEnumValueSinZero<GrupoQueCompartenValores>.EnumToValor(AlteradorDeEnumValueSinZero<GrupoQueCompartenValores>.min, AlteradorDeEnumValueSinZero<GrupoQueCompartenValores>.count) / 100f;
			m_maxMod = AlteradorDeEnumValueSinZero<GrupoQueCompartenValores>.EnumToValor(AlteradorDeEnumValueSinZero<GrupoQueCompartenValores>.max, AlteradorDeEnumValueSinZero<GrupoQueCompartenValores>.count) / 100f;
			IList<(ICollection<string>, float, float, Type)> list = ObtenerNombresDeTyposDeAlteradoresHolder();
			m_mods = new Modificador[list.Count];
			int num = 0;
			foreach (var item5 in list)
			{
				Type item = item5.Item4;
				ICollection<string> item2 = item5.Item1;
				Modificador modificador = new Modificador();
				Randomizado.ModificadorSimpleParaNombre[] array = (modificador.mods = new Randomizado.ModificadorSimpleParaNombre[item2.Count]);
				modificador.type = new SerializableType(item);
				float item3 = item5.Item2;
				float item4 = item5.Item3;
				int num2 = 0;
				foreach (string item6 in item2)
				{
					Randomizado.ModificadorSimpleParaNombre modificadorSimpleParaNombre = new Randomizado.ModificadorSimpleParaNombre();
					string text = item6;
					modificadorSimpleParaNombre.SetPowers(item3, item4);
					modificadorSimpleParaNombre.SetName(text);
					array[num2] = modificadorSimpleParaNombre;
					num2++;
				}
				m_mods[num] = modificador;
				num++;
			}
		}
	}
}
