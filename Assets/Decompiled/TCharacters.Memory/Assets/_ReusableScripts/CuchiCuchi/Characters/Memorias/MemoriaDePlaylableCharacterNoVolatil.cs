using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Memorias
{
	[Obsolete("reemplazado por memoria de interacciones", true)]
	[MemoriaRelatedBehaviour]
	public class MemoriaDePlaylableCharacterNoVolatil : MemoriaDeCharacterBase
	{
		public class HashSetDeEstimulosGeneralesParaCharacter : Dictionary<Guid, HashSetDeEstimulosGenerales>
		{
		}

		public class HashSetDeEstimulosGenerales : Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), DataGeneral>
		{
		}

		public class HashSetDeEmocionesMaximasGenerales : Dictionary<int, DataGeneral>
		{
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

		[Serializable]
		public class EstimuloKey
		{
			public int tipo;

			public int direccion;

			public int estimulada;

			public int estimulante;

			public EstimuloKey(TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante)
			{
				this.tipo = (int)tipo;
				this.direccion = (int)direccion;
				this.estimulada = (int)estimulada;
				this.estimulante = (int)estimulante;
			}

			public static implicit operator EstimuloKey((TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) tuple)
			{
				return new EstimuloKey(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
			}

			public static implicit operator (TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular)(EstimuloKey key)
			{
				return ((TipoDeEstimulo)key.tipo, (DireccionDeEstimulo)key.direccion, (ParteDelCuerpoHumano)key.estimulada, (ParteQuePuedeEstimular)key.estimulante);
			}
		}

		public class HashSetDeEstimulosEspecificos : Dictionary<string, HashSetDeEstimulosGenerales>
		{
		}

		[Serializable]
		public class DataEspecifica : DataGeneral
		{
			public string victimaID;
		}

		private const string estimulosSingularesMemKey = "EstimulosSingulares";

		private const string emocionesMaxMemKey = "EmocionesMax";

		private const string interpretacionesMemKey = "interpretaciones";

		private const string estimulosDataKey = "Estimulos";

		private HashSet<Guid> m_SingularesParaEstimulos = new HashSet<Guid>();

		private HashSet<Guid> m_SingularesParaInterpretaciones = new HashSet<Guid>();

		private HashSetDeEstimulosGenerales m_estimulosSingulares = new HashSetDeEstimulosGenerales();

		private HashSetDeEmocionesMaximasGenerales m_emocionesMaxGenerales = new HashSetDeEmocionesMaximasGenerales();

		private HashSetDeInterpretacionesGenerales m_InterpretacionesGenerales = new HashSetDeInterpretacionesGenerales();

		public override bool permanente => true;

		public HashSetDeInterpretacionesGenerales interpretacionesGenerales => m_InterpretacionesGenerales;

		public HashSetDeEmocionesMaximasGenerales emocionesMaxGenerales => m_emocionesMaxGenerales;

		public HashSetDeEstimulosGenerales estimulosSingulares => m_estimulosSingulares;

		public override string selfMemKeyName => "Estimulos";

		protected override void OnLoadMemory(JsonMemoryNode m_memoria)
		{
			m_estimulosSingulares.Clear();
			m_SingularesParaEstimulos.Clear();
			m_SingularesParaEstimulos.Add(Guid.Empty);
			JsonMemoryNode jsonMemoryNode = m_memoria.FindChildNotNull("EstimulosSingulares");
			foreach (KeyValuePair<string, string> datum in jsonMemoryNode.data)
			{
				if (!jsonMemoryNode.TryFindDataObject<EstimuloKey, DataGeneral>(datum.Key, out var key, out var value, null, null))
				{
					Debug.LogError("No se pudo  deserializar data de diccionario de estimulos", this);
				}
				else
				{
					m_estimulosSingulares.Add(key, value);
				}
			}
			m_emocionesMaxGenerales.Clear();
			JsonMemoryNode jsonMemoryNode2 = m_memoria.FindChildNotNull("EmocionesMax");
			foreach (KeyValuePair<string, string> datum2 in jsonMemoryNode2.data)
			{
				DataGeneral value2;
				if (!Enum.TryParse<ReaccionHumana>(datum2.Key, out var result))
				{
					Debug.LogError("No se pudo  deserializar key de diccionario de emociones max", this);
				}
				else if (!jsonMemoryNode2.TryFindDataObject<DataGeneral>(datum2.Key, out value2, null))
				{
					Debug.LogError("No se pudo  deserializar data de diccionario de emociones max", this);
				}
				else
				{
					m_emocionesMaxGenerales.Add((int)result, value2);
				}
			}
			m_InterpretacionesGenerales.Clear();
			m_SingularesParaInterpretaciones.Clear();
			m_SingularesParaInterpretaciones.Add(Guid.Empty);
			JsonMemoryNode jsonMemoryNode3 = m_memoria.FindChildNotNull("interpretaciones");
			foreach (KeyValuePair<string, string> datum3 in jsonMemoryNode3.data)
			{
				if (!jsonMemoryNode3.TryFindDataObject<StringIntKey, DataGeneral>(datum3.Key, out var key2, out var value3, null, null))
				{
					Debug.LogError("No se pudo  deserializar data de diccionario de interpretaciones", this);
				}
				else
				{
					m_InterpretacionesGenerales.Add(key2, value3);
				}
			}
		}

		protected override void OnSavingMemory(JsonMemoryNode m_memoria)
		{
			JsonMemoryNode jsonMemoryNode = m_memoria.FindChildNotNull("EstimulosSingulares");
			jsonMemoryNode.ResetMemoria();
			foreach (KeyValuePair<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), DataGeneral> estimulosSingulare in m_estimulosSingulares)
			{
				EstimuloKey id = estimulosSingulare.Key;
				jsonMemoryNode.AddDataObject(id, estimulosSingulare.Value);
			}
			JsonMemoryNode jsonMemoryNode2 = m_memoria.FindChildNotNull("EmocionesMax");
			jsonMemoryNode2.ResetMemoria();
			foreach (KeyValuePair<int, DataGeneral> emocionesMaxGenerale in m_emocionesMaxGenerales)
			{
				jsonMemoryNode2.AddDataObject(emocionesMaxGenerale.Key.ToString(CultureInfo.InvariantCulture), emocionesMaxGenerale.Value);
			}
			JsonMemoryNode jsonMemoryNode3 = m_memoria.FindChildNotNull("interpretaciones");
			jsonMemoryNode3.ResetMemoria();
			foreach (KeyValuePair<(string, int), DataGeneral> interpretacionesGenerale in m_InterpretacionesGenerales)
			{
				StringIntKey id2 = interpretacionesGenerale.Key;
				jsonMemoryNode3.AddDataObject(id2, interpretacionesGenerale.Value);
			}
		}

		public void RegistrarEstimulo(Character afectada, ParteQuePuedeEstimular estimulante, InteracionEstimulanteBasica estimulo)
		{
			DireccionDeEstimulo direccion = estimulo.tipo switch
			{
				DireccionDeEstimulo.recibida => DireccionDeEstimulo.dada, 
				DireccionDeEstimulo.dada => DireccionDeEstimulo.recibida, 
				_ => throw new ArgumentOutOfRangeException(estimulo.tipo.ToString()), 
			};
			for (int i = 0; i < estimulo.partesDelCuerpoHumanoEstimuladas.Count; i++)
			{
				RegistrarEstimulo(afectada, estimulante, estimulo.partesDelCuerpoHumanoEstimuladas[i], direccion, estimulo.tipoDeEstimulo);
			}
		}

		public void RegistrarEstimulo(Character afectada, ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimulo tipoDeEstimulo)
		{
			RegistrarEstimuloSingular(afectada, estimulante, estimulada, direccion, tipoDeEstimulo);
		}

		public void RegistrarEstimuloSingular(Character afectada, ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimulo tipoDeEstimulo)
		{
			if (!m_SingularesParaEstimulos.Contains(afectada.ID_Unico))
			{
				(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) key = (tipoDeEstimulo, direccion, estimulada, estimulante);
				if (!m_estimulosSingulares.TryGetValue(key, out var value))
				{
					value = new DataGeneral();
					m_estimulosSingulares.Add(key, value);
				}
				value.cantidad++;
			}
		}

		public void RegistrarEmocionMax(Emocion emocion)
		{
			if (!m_emocionesMaxGenerales.TryGetValue((int)emocion.reaccion, out var value))
			{
				value = new DataGeneral();
				m_emocionesMaxGenerales.Add((int)emocion.reaccion, value);
			}
			value.cantidad++;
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
