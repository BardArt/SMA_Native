using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Utilidades
{
	[RequireComponent(typeof(Interaccion))]
	public abstract class TransferirScalaToPivot : CustomUpdatedMonobehaviourBase
	{
		public Transform pivot;

		private Interaccion m_Interaccion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interaccion.comenzada += M_Interaccion_comenzada;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Interaccion.comenzada -= M_Interaccion_comenzada;
		}

		private void M_Interaccion_comenzada(Interaccion obj)
		{
			if (pivot == null)
			{
				throw new ArgumentNullException("root", "root null reference.");
			}
			if (obj.user == null)
			{
				throw new ArgumentNullException("obj.user", "obj.user null reference.");
			}
			Transform obj2 = ObtenerTarget(obj);
			if (obj2 == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			float num = pivot.parent.lossyScale.Escala();
			float num2 = obj2.lossyScale.Escala();
			pivot.localScale = Vector3.one * (num2 / num);
		}

		protected abstract Transform ObtenerTarget(Interaccion obj);
	}
}
