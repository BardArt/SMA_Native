using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Clases.Efectos;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Mapas.Buff;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias
{
	public class InitialCharacterBuffDeDesblokeoDeAgencias : CustomMonobehaviour
	{
		[SerializeField]
		[StringSelectorV2(typeof(ProveedorBuffIdsAttribute))]
		private List<string> m_buffIds = new List<string>();

		private BuffDeCharacter m_BuffDeCharacter;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_BuffDeCharacter = this.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				throw new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference.");
			}
			m_BuffDeCharacter.stared += M_BuffDeCharacter_stared;
		}

		private void M_BuffDeCharacter_stared(object sender)
		{
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < m_buffIds.Count; i++)
			{
				string text = m_buffIds[i];
				BuffMap map = Singleton<BuffManager>.instance.GetMap(text);
				if (!(map == null))
				{
					if (!hashSet.Add(text))
					{
						Debug.LogError("Ya hay un buff con id: " + text + " en este collecion", this);
					}
					if (!map.esVolatil)
					{
						Debug.LogError("No es recomendable añadir buff no volatiles de esta manera (cada vez q se inicie el juego con un save se van a stack up)", this);
					}
					AgenciasBuffMap agenciasBuffMap = map as AgenciasBuffMap;
					if (agenciasBuffMap == null)
					{
						Debug.LogError("buff: " + text + " no es un buff para agencias", this);
						continue;
					}
					BuffEvento eventoBuffParaAgencias = agenciasBuffMap.GetEventoBuffParaAgencias(Singleton<TiempoDeJuego>.instance.tiempoActual, string.Empty, new DesblokeoDeAgenciasArg());
					m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuffParaAgencias, sortAfter: false, UpdateStartTimeAndEndTime: true);
				}
			}
			m_BuffDeCharacter.eventos.Sort();
		}
	}
}
