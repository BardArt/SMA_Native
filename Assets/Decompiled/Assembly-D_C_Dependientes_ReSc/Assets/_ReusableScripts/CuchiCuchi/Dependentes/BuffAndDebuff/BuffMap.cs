using System;
using System.Text;
using Assets.Base.Plugins.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[CreateAssetMenu(fileName = "BuffMap", menuName = "Objetos/Buff/BuffMap")]
	public class BuffMap : AplicableScriptable
	{
		[Serializable]
		public class Duracion
		{
			public bool infinite;

			[Range(0f, 365f)]
			public int days;

			[Range(0f, 24f)]
			public int hours;

			[Range(0f, 60f)]
			public int minutes;

			[Range(0f, 60f)]
			public int seconds;

			public TimeSpan timeSpan => new TimeSpan(days, hours, minutes, seconds, 0);
		}

		[Serializable]
		public class Ticks
		{
			[Tooltip("cada cuanto se actualiza el efecto")]
			public float tickTimeMin = -1f;

			[Tooltip("cada cuanto se actualiza el efecto")]
			public float tickTimeMax = -1f;
		}

		public string id;

		[StringSelectorV2(typeof(ProveedorDeStacksTipoIdsAttribute))]
		public string tipoDeStackID;

		[StringSelectorV2(typeof(ProveedorEfectosIdsAttribute))]
		public string efectoId;

		public string nombre;

		[Space]
		public bool esVolatil;

		public bool hidden;

		public ItemQuality quality;

		public int priority;

		[Tooltip("el efecto solo puede aplicarse una vez")]
		public bool onlyOnce;

		[Tooltip("al finalizar el buff, no se ejecutara 'Remover' en el efecto")]
		public bool efectoPermanente;

		[Tooltip("Default duracion")]
		public Duracion duracion = new Duracion();

		public Ticks ticks = new Ticks();

		public BuffEvento GetEventoBuff(DateTime start, string idSegundaria, ArgumentoDeEfecto argumento, Duracion duracionOverride = null)
		{
			if (argumento == null)
			{
				throw new ArgumentNullException("argumento", "argumento null reference.");
			}
			BuffEvento buffEvento = new BuffEvento();
			SetConfigToNewEvent(buffEvento, start, idSegundaria, argumento, duracionOverride);
			return buffEvento;
		}

		public T GetEventoBuff<T>(DateTime start, string idSegundaria, ArgumentoDeEfecto argumento, Duracion duracionOverride = null) where T : BuffEvento, new()
		{
			if (argumento == null)
			{
				throw new ArgumentNullException("argumento", "argumento null reference.");
			}
			T val = new T();
			SetConfigToNewEvent(val, start, idSegundaria, argumento, duracionOverride);
			return val;
		}

		public static string GenerateBuffID(BuffMap buffMap, string idSegundaria)
		{
			return GenerateBuffID(buffMap.id, idSegundaria);
		}

		public static string GenerateBuffID(string buffMapID, string idSegundaria)
		{
			if (string.IsNullOrWhiteSpace(buffMapID))
			{
				throw new ArgumentNullException("buffMapID", "buffMapID null reference.");
			}
			if (string.IsNullOrWhiteSpace(idSegundaria))
			{
				return buffMapID;
			}
			return buffMapID + "." + idSegundaria;
		}

		public static string GenerateIdSegundaria(string idA, string idB)
		{
			if (string.IsNullOrWhiteSpace(idA))
			{
				throw new ArgumentNullException("idA", "idA null reference.");
			}
			if (string.IsNullOrWhiteSpace(idB))
			{
				throw new ArgumentNullException("idB", "idB null reference.");
			}
			return idA + "." + idB;
		}

		public static string GenerateIdSegundaria(string idA, string idB, string idC)
		{
			if (string.IsNullOrWhiteSpace(idC))
			{
				throw new ArgumentNullException("idC", "idC null reference.");
			}
			return GenerateIdSegundaria(idA, idB) + "." + idC;
		}

		public static string GenerateIdSegundaria(string idA, string idB, string idC, string idD)
		{
			if (string.IsNullOrWhiteSpace(idD))
			{
				throw new ArgumentNullException("idD", "idD null reference.");
			}
			return GenerateIdSegundaria(idA, idB, idC) + "." + idD;
		}

		public static string GenerateIdSegundaria(params string[] ids)
		{
			switch (ids.Length)
			{
			case 0:
				return string.Empty;
			case 1:
				return ids[0];
			case 2:
				return GenerateIdSegundaria(ids[0], ids[1]);
			case 3:
				return GenerateIdSegundaria(ids[0], ids[1], ids[2]);
			case 4:
				return GenerateIdSegundaria(ids[0], ids[1], ids[2], ids[3]);
			default:
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < ids.Length; i++)
				{
					string value = ids[i];
					if (string.IsNullOrWhiteSpace(value))
					{
						throw new ArgumentNullException("id", "id null reference.");
					}
					stringBuilder.Append(value);
					if (!i.IsLastIndex(ids.Length))
					{
						stringBuilder.Append('.');
					}
				}
				return stringBuilder.ToString();
			}
			}
		}

		protected virtual void SetConfigToNewEvent(BuffEvento r, DateTime start, string idSegundaria, ArgumentoDeEfecto argumento, Duracion duracionOverride = null)
		{
			if ((duracionOverride == null && !this.duracion.infinite && this.duracion.timeSpan == TimeSpan.Zero) || (duracionOverride != null && !duracionOverride.infinite && duracionOverride.timeSpan == TimeSpan.Zero))
			{
				Debug.LogError("buff " + r.id + " durara nada, muy posiblemente nunca inicie");
			}
			r.id = GenerateBuffID(id, idSegundaria);
			r.buffID = id;
			r.idSegundaria = idSegundaria;
			r.forceVolatil = esVolatil;
			r.SetInitialStacks();
			r.nombre = nombre;
			r.quality = quality;
			r.priority = priority;
			r.showMessageOnStart = false;
			r.startDateTime = start;
			Duracion duracion = ((duracionOverride == null) ? this.duracion : duracionOverride);
			if (duracion.infinite)
			{
				r.endDateTime = DateTime.MaxValue;
			}
			else
			{
				r.endDateTime = start + duracion.timeSpan;
			}
			r.efectoArgumento = argumento;
		}
	}
}
