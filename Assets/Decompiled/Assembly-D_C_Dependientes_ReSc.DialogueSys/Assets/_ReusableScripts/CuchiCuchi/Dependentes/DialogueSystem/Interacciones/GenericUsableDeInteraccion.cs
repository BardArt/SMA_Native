using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones
{
	[RequireComponent(typeof(GenericUsable))]
	public class GenericUsableDeInteraccion : CustomMonobehaviour
	{
		private GenericUsable m_GenericUsable;

		private Interaccion m_interaccion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GenericUsable = GetComponent<GenericUsable>();
			m_interaccion = GetComponentInParent<Interaccion>();
			if (m_interaccion == null)
			{
				throw new ArgumentNullException("m_interaccion", "m_interaccion null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_interaccion.comenzada += M_interaccion_comenzada;
			m_interaccion.terminada += M_interaccion_terminada;
			m_GenericUsable.onUsado += M_GenericUsable_onUsado;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_interaccion.comenzada -= M_interaccion_comenzada;
			m_interaccion.terminada -= M_interaccion_terminada;
			m_GenericUsable.onUsado -= M_GenericUsable_onUsado;
		}

		private void M_interaccion_terminada(Interaccion obj)
		{
			m_GenericUsable.puedeUsarse = true;
		}

		private void M_interaccion_comenzada(Interaccion obj)
		{
			m_GenericUsable.puedeUsarse = false;
		}

		private void M_GenericUsable_onUsado(Transform obj)
		{
			if (m_interaccion.owner != null)
			{
				m_interaccion.EjecutarMaxPrioridadTiempoIndefinido();
			}
		}
	}
}
