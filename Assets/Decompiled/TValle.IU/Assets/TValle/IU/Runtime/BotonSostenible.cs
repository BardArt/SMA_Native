using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime
{
	[RequireComponent(typeof(Button))]
	public class BotonSostenible : CustomMonobehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		public bool susteniendo;

		public event Action sostenido;

		void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
		{
			susteniendo = true;
		}

		void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
		{
			susteniendo = false;
		}

		private void Update()
		{
			if (susteniendo)
			{
				this.sostenido?.Invoke();
			}
		}
	}
}
