using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias.Abstracts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria
{
	public class MaleCharInterpretacionesMemory : SingleControllerDeMemoriaDeCharacter
	{
		[Serializable]
		public class StringIntKey
		{
			public string name;

			public int value;

			public StringIntKey(string Name, int Value)
			{
				name = Name;
				value = Value;
			}

			public static implicit operator StringIntKey((string, int) tuple)
			{
				return new StringIntKey(tuple.Item1, tuple.Item2);
			}

			public static implicit operator (string, int)(StringIntKey key)
			{
				return (key.name, key.value);
			}
		}

		public class HashSetDeInterpretacionesGenerales : Dictionary<(string, int), DataGeneral>
		{
		}

		[Serializable]
		public class DataGeneral
		{
			public int cantidad;

			public void SumarAEste(DataGeneral other)
			{
				cantidad += other.cantidad;
			}
		}

		public const string MemID = "interpretaciones";

		private HashSet<Guid> m_SingularesParaInterpretaciones = new HashSet<Guid>();

		private HashSetDeInterpretacionesGenerales m_InterpretacionesGenerales = new HashSetDeInterpretacionesGenerales();

		public HashSetDeInterpretacionesGenerales interpretacionesGenerales => m_InterpretacionesGenerales;

		protected override string nodeID => "interpretaciones";

		public override void LoadFromMemory()
		{
			m_InterpretacionesGenerales.Clear();
			m_SingularesParaInterpretaciones.Clear();
			m_SingularesParaInterpretaciones.Add(Guid.Empty);
			foreach (KeyValuePair<string, string> datum in m_memoria.data)
			{
				if (!m_memoria.TryFindDataObject<StringIntKey, DataGeneral>(datum.Key, out var key, out var value, null, null))
				{
					Debug.LogError("No se pudo  deserializar data de diccionario de interpretaciones", this);
				}
				else
				{
					m_InterpretacionesGenerales.Add(key, value);
				}
			}
		}

		public override void SaveToMemory()
		{
			m_memoria.ResetMemoria();
			foreach (KeyValuePair<(string, int), DataGeneral> interpretacionesGenerale in m_InterpretacionesGenerales)
			{
				StringIntKey id = interpretacionesGenerale.Key;
				m_memoria.AddDataObject(id, interpretacionesGenerale.Value);
			}
		}

		public void RegistrarInterpretacion(Character afectada, ref InterpretacionCompletaDeFemale interpretacion)
		{
			if (!m_SingularesParaInterpretaciones.Contains(afectada.ID_Unico))
			{
				RegistrarInterpretacionDeRaza(m_InterpretacionesGenerales, interpretacion.interpretacionDeRaza.african, "interpretacionDeRaza", "african");
				RegistrarInterpretacionDeRaza(m_InterpretacionesGenerales, interpretacion.interpretacionDeRaza.asian, "interpretacionDeRaza", "asian");
				RegistrarInterpretacionDeRaza(m_InterpretacionesGenerales, interpretacion.interpretacionDeRaza.elf, "interpretacionDeRaza", "elf");
				RegistrarInterpretacionDeRaza(m_InterpretacionesGenerales, interpretacion.interpretacionDeRaza.hispanic, "interpretacionDeRaza", "hispanic");
				RegistrarInterpretacionDeRaza(m_InterpretacionesGenerales, interpretacion.interpretacionDeRaza.nordic, "interpretacionDeRaza", "nordic");
				RegistrarInterpretacionDeSizes(m_InterpretacionesGenerales, interpretacion.interpretacionDeSenos.size, "interpretacionDeSenos", "size");
				RegistrarInterpretacionDeSizes(m_InterpretacionesGenerales, interpretacion.interpretacionDeAss.size, "interpretacionDeAss", "size");
				RegistrarInterpretacionDeAltura(m_InterpretacionesGenerales, interpretacion.interpretacionDeBodySuperficial.altura, "interpretacionDeBodySuperficial", "altura");
				RegistrarInterpretacionDeCapacidad(m_InterpretacionesGenerales, interpretacion.interpretacionDeBodySuperficial.bodyfat, "interpretacionDeBodySuperficial", "bodyfat");
			}
		}

		private static void RegistrarInterpretacionDeCapacidad(HashSetDeInterpretacionesGenerales dicc, Interpretacion.Capacidad currentValue, params string[] ruta)
		{
			string field = string.Join('.', ruta);
			if (currentValue == Interpretacion.Capacidad.veryLow)
			{
				RegistrarInterpretacion(dicc, field, -2);
			}
			if (currentValue == Interpretacion.Capacidad.low)
			{
				RegistrarInterpretacion(dicc, field, -1);
			}
			if (currentValue == Interpretacion.Capacidad.medium)
			{
				RegistrarInterpretacion(dicc, field, 0);
			}
			if (currentValue == Interpretacion.Capacidad.high)
			{
				RegistrarInterpretacion(dicc, field, 1);
			}
			if (currentValue == Interpretacion.Capacidad.veryHigh)
			{
				RegistrarInterpretacion(dicc, field, 2);
			}
		}

		private static void RegistrarInterpretacionDeAltura(HashSetDeInterpretacionesGenerales dicc, Interpretacion.Height currentValue, params string[] ruta)
		{
			string field = string.Join('.', ruta);
			if (currentValue == Interpretacion.Height.veryShort)
			{
				RegistrarInterpretacion(dicc, field, -2);
			}
			if (currentValue == Interpretacion.Height.@short)
			{
				RegistrarInterpretacion(dicc, field, -1);
			}
			if (currentValue == Interpretacion.Height.normal)
			{
				RegistrarInterpretacion(dicc, field, 0);
			}
			if (currentValue == Interpretacion.Height.tall)
			{
				RegistrarInterpretacion(dicc, field, 1);
			}
			if (currentValue == Interpretacion.Height.veryTall)
			{
				RegistrarInterpretacion(dicc, field, 2);
			}
		}

		private static void RegistrarInterpretacionDeSizes(HashSetDeInterpretacionesGenerales dicc, Interpretacion.Size currentValue, params string[] ruta)
		{
			string field = string.Join('.', ruta);
			if (currentValue == Interpretacion.Size.verySmall)
			{
				RegistrarInterpretacion(dicc, field, -2);
			}
			if (currentValue == Interpretacion.Size.small)
			{
				RegistrarInterpretacion(dicc, field, -1);
			}
			if (currentValue == Interpretacion.Size.normal)
			{
				RegistrarInterpretacion(dicc, field, 0);
			}
			if (currentValue == Interpretacion.Size.large)
			{
				RegistrarInterpretacion(dicc, field, 1);
			}
			if (currentValue == Interpretacion.Size.veryLarge)
			{
				RegistrarInterpretacion(dicc, field, 2);
			}
		}

		private static void RegistrarInterpretacionDeRaza(HashSetDeInterpretacionesGenerales dicc, Interpretacion.CantidadNoContable currentValue, params string[] ruta)
		{
			string field = string.Join('.', ruta);
			if (currentValue == Interpretacion.CantidadNoContable.some)
			{
				RegistrarInterpretacion(dicc, field, 0);
			}
			if (currentValue == Interpretacion.CantidadNoContable.aLot)
			{
				RegistrarInterpretacion(dicc, string.Join('.', ruta), 1);
			}
			if (currentValue == Interpretacion.CantidadNoContable.tooMuch)
			{
				RegistrarInterpretacion(dicc, string.Join('.', ruta), 2);
			}
		}

		private static void RegistrarInterpretacion(HashSetDeInterpretacionesGenerales dicc, string field, int value)
		{
			(string, int) key = (field, value);
			if (!dicc.TryGetValue(key, out var value2))
			{
				value2 = new DataGeneral();
				dicc.Add(key, value2);
			}
			value2.cantidad++;
		}
	}
}
