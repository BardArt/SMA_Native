using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia
{
	public class CharacterWallet : SingleControllerDeMemoriaDeCharacter
	{
		[Serializable]
		public class Transacion
		{
			public string senderName;

			public string currencySimbol;

			public UDateTime date;

			public float value;

			public string senderNameLocalized => senderName.GetLocalizedText();
		}

		public const string MemID = "wallet";

		public const string HistorialD = "history";

		public const string fiat = "fiat";

		public const string fiatSimbol = "$";

		[SerializeField]
		private StringKeyFloatValueDictionary m_wallet = new StringKeyFloatValueDictionary();

		[SerializeField]
		private List<Transacion> m_historial = new List<Transacion>();

		public float cantidadInicial = 200f;

		public bool msgChanges = true;

		protected override string nodeID => "wallet";

		public IReadOnlyList<Transacion> historial => m_historial;

		public event Action onChanged;

		public static float Leer(string personajeID)
		{
			return MemoriaDeCharacterBase.LeerFloatFromNonVolatil(personajeID, "wallet", "fiat", 0f);
		}

		public static void Registrar(string personajeID, float data)
		{
			MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, "wallet", "fiat", data);
		}

		public static void Borrar(string personajeID)
		{
			MemoriaDeCharacterBase.BorrarFromNonVolatil(personajeID, "wallet", "fiat");
		}

		public static void Change(string characterID, string currencyId, float value, string senderHumanRedableName, DateTime Date)
		{
			float num = MemoriaDeCharacterBase.LeerFloatFromNonVolatil(characterID, "wallet", currencyId, 0f);
			MemoriaDeCharacterBase.RegistrarToNonVolatil(characterID, "wallet", currencyId, num + value);
			JsonMemoryNode childMemoriaNonVolatil = MemoriaDeCharacterBase.GetChildMemoriaNonVolatil(characterID, "wallet", null, null, "history");
			Transacion transaccion = new Transacion
			{
				senderName = (string.IsNullOrWhiteSpace(senderHumanRedableName) ? "Unknown" : senderHumanRedableName),
				currencySimbol = ((currencyId != "fiat") ? "ND" : "$"),
				date = Date,
				value = value
			};
			AddToHistorial(childMemoriaNonVolatil, transaccion);
		}

		public static void AddToHistorial(IJsonMemoryNode historialMem, Transacion transaccion)
		{
			IJsonMemoryNode jsonMemoryNode = historialMem.FindChildNotNull<IJsonMemoryNode>(historialMem.children.Count.ToString(CultureInfo.InvariantCulture));
			jsonMemoryNode.AddData("senderName", transaccion.senderName);
			jsonMemoryNode.AddData("currencySimbol", transaccion.currencySimbol);
			jsonMemoryNode.AddData("date", transaccion.date.Serialized());
			jsonMemoryNode.AddData("value", transaccion.value);
		}

		public static void GetHistorial(string characterID, out IReadOnlyList<Transacion> transacciones)
		{
			JsonMemoryNode childMemoriaNonVolatil = MemoriaDeCharacterBase.GetChildMemoriaNonVolatil(characterID, "wallet", null, null, "history");
			List<Transacion> list = new List<Transacion>();
			LoadHistorial(childMemoriaNonVolatil, list);
			transacciones = list;
		}

		public override void LoadFromMemory()
		{
			m_wallet.Clear();
			if (m_memoria.data.Count == 0)
			{
				m_wallet.Add("fiat", cantidadInicial);
			}
			else
			{
				foreach (KeyValuePair<string, string> datum in m_memoria.data)
				{
					m_wallet.Add(datum.Key, m_memoria.FindDataFloat(datum.Key, 0f));
				}
			}
			m_historial.Clear();
			LoadHistorial(m_memoria.FindChildNotNull<IJsonMemoryNode>("history"), m_historial);
			if (!msgChanges)
			{
				return;
			}
			foreach (KeyValuePair<string, float> item in m_wallet)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Account Balance", "Your bank account balance has changed to".GetLocalizedText() + " <b>" + item.Value.ToString("C2") + "</B>", 1f, waitInFront: false, null, 15f);
			}
		}

		private static void LoadHistorial(IJsonMemoryNode hisMem, List<Transacion> historial)
		{
			for (int i = 0; i < hisMem.children.Count; i++)
			{
				IJsonMemoryNode jsonMemoryNode = hisMem.FindChild<IJsonMemoryNode>(i.ToString(CultureInfo.InvariantCulture));
				if (jsonMemoryNode != null)
				{
					historial.Add(new Transacion
					{
						senderName = jsonMemoryNode.FindData("senderName"),
						currencySimbol = jsonMemoryNode.FindData("currencySimbol"),
						date = jsonMemoryNode.FindData("date"),
						value = jsonMemoryNode.FindDataFloat("value", 0f)
					});
				}
			}
			historial.Sort((Transacion h1, Transacion h2) => h2.date.dateTime.CompareTo(h1.date.dateTime));
		}

		public override void SaveToMemory()
		{
			m_memoria.ResetMemoria();
			foreach (KeyValuePair<string, float> item in m_wallet)
			{
				m_memoria.AddData(item.Key, item.Value);
			}
			IJsonMemoryNode jsonMemoryNode = m_memoria.FindChildNotNull<IJsonMemoryNode>("history");
			jsonMemoryNode.ResetMemoria();
			DateTime dateTime = Singleton<TiempoDeJuego>.instance.tiempoActual.AddDays(-31.0);
			for (int i = 0; i < m_historial.Count; i++)
			{
				Transacion transacion = m_historial[i];
				if (!(transacion.date < dateTime))
				{
					IJsonMemoryNode jsonMemoryNode2 = jsonMemoryNode.FindChildNotNull<IJsonMemoryNode>(i.ToString(CultureInfo.InvariantCulture));
					jsonMemoryNode2.AddData("senderName", transacion.senderName);
					jsonMemoryNode2.AddData("currencySimbol", transacion.currencySimbol);
					jsonMemoryNode2.AddData("date", transacion.date.Serialized());
					jsonMemoryNode2.AddData("value", transacion.value);
				}
			}
		}

		public float Current(string id)
		{
			return Current(id, m_wallet);
		}

		public void Change(string id, float value, string senderHumanRedableName)
		{
			Change(id, value, senderHumanRedableName, m_wallet, m_historial, this);
			if (value != 0f && msgChanges)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Account Balance", "Your bank account balance has changed to".GetLocalizedText() + " <b>" + m_wallet[id].ToString("C2") + "</B>", 1f, waitInFront: false, null, 15f);
			}
			if (value != 0f)
			{
				this.onChanged?.Invoke();
			}
		}

		public static float Current(string id, StringKeyFloatValueDictionary wallet)
		{
			if (wallet.TryGetValue(id, out var value))
			{
				return value;
			}
			return 0f;
		}

		public static void Change(string id, float value, string senderHumanRedableName, StringKeyFloatValueDictionary wallet, List<Transacion> historial, Component context)
		{
			if (!wallet.ContainsKey(id))
			{
				wallet.Add(id, 0f);
			}
			float num = wallet[id];
			wallet[id] = num + value;
			historial.Insert(0, new Transacion
			{
				senderName = (string.IsNullOrWhiteSpace(senderHumanRedableName) ? "Unknown" : senderHumanRedableName),
				currencySimbol = ((id != "fiat") ? "ND" : "$"),
				date = Singleton<TiempoDeJuego>.instance.tiempoActual,
				value = value
			});
			try
			{
				while (historial.Count > 20)
				{
					historial.RemoveAt(20);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, context);
			}
		}
	}
}
