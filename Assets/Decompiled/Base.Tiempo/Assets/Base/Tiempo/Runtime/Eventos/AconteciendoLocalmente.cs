using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.Base.Tiempo.Runtime.Eventos
{
	[Serializable]
	public class AconteciendoLocalmente<T_event> : CollecionDeEventos<T_event> where T_event : EventoUnico
	{
		[SerializeField]
		private ListaDeEventosUnicosV2<T_event> m_eventos = new ListaDeEventosUnicosV2<T_event>();

		public override IList<T_event> eventos => m_eventos;
	}
}
