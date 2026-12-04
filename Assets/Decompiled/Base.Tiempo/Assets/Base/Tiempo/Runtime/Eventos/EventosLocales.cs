using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.Base.Tiempo.Runtime.Eventos
{
	[Serializable]
	public class EventosLocales<T_event> : CollecionDeEventosActualizable<T_event> where T_event : EventoUnico
	{
		[SerializeField]
		private ListaDeEventosUnicosV2<T_event> m_eventos = new ListaDeEventosUnicosV2<T_event>();

		public override IReadOnlyList<T_event> eventos => m_eventos;

		public void Remove(string eventoID)
		{
			if (string.IsNullOrWhiteSpace(eventoID))
			{
				throw new ArgumentNullException("eventoID", "eventoID null reference.");
			}
			if (Contains(eventoID))
			{
				Remover(m_eventos[eventoID]);
			}
		}

		public bool Contains(string eventoID)
		{
			return m_eventos.Contains(eventoID);
		}

		public T_event Get(string eventoID)
		{
			return m_eventos[eventoID];
		}

		protected override bool OnAddEvento(T_event evento)
		{
			return m_eventos.Add(evento);
		}

		protected override bool OnRemoverEvento(T_event evento)
		{
			return m_eventos.Remove(evento);
		}

		public override void Sort()
		{
			m_eventos.Sort();
		}
	}
}
