using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias
{
	public class ModificadorDeIngresosDeAgenciasDeCharacter : CustomMonobehaviour
	{
		[Serializable]
		public class Modificacion
		{
			public string agenciaID;

			public ModificableDeFloat modificable = new ModificableDeFloat(1f);
		}

		[SerializeReference]
		private List<Modificacion> m_modificaciones = new List<Modificacion>();

		private Dictionary<string, Modificacion> m_modificacionesDeAgencias = new Dictionary<string, Modificacion>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_modificaciones.Clear();
			m_modificacionesDeAgencias.Clear();
		}

		public ModificadorDeFloat GetModificadorGeneralNotNullDeAgencia(string agenciaID)
		{
			if (!m_modificacionesDeAgencias.TryGetValue(agenciaID, out var value))
			{
				if (Singleton<OtrasAgencias>.instance.ObtenerAgencia(agenciaID) == null)
				{
					Debug.LogError("No existe agencia de id: " + agenciaID, this);
					return null;
				}
				value = new Modificacion();
				value.agenciaID = agenciaID;
				m_modificacionesDeAgencias.Add(agenciaID, value);
				m_modificaciones.Add(value);
			}
			return value.modificable.ObtenerModificadorNotNull(this);
		}

		public ModificadorDeFloat GetModificadorNotNullDeAgencia(string agenciaID, string modId)
		{
			if (!m_modificacionesDeAgencias.TryGetValue(agenciaID, out var value))
			{
				if (Singleton<OtrasAgencias>.instance.ObtenerAgencia(agenciaID) == null)
				{
					Debug.LogError("No existe agencia de id: " + agenciaID, this);
					return null;
				}
				value = new Modificacion();
				value.agenciaID = agenciaID;
				m_modificacionesDeAgencias.Add(agenciaID, value);
				m_modificaciones.Add(value);
			}
			return value.modificable.ObtenerModificadorNotNull(modId);
		}

		public ModificableDeFloat GetModifiacableDeAgencia(string agenciaID)
		{
			if (m_modificacionesDeAgencias.TryGetValue(agenciaID, out var value))
			{
				return value.modificable;
			}
			return null;
		}
	}
}
