using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	[Obsolete("reemplazado por massage controller", true)]
	[RequireComponent(typeof(Interaccion))]
	public class BindOwnerInteractionsToMainCharacterRecorridoApoyo : CustomMonobehaviour
	{
		[Serializable]
		public class User
		{
			public InteraccionRootRecorridoCircular recorrido;

			public void Clear()
			{
				if (recorrido != null)
				{
					recorrido.enabled = false;
					recorrido.targetTransform = null;
				}
			}
		}

		public RecorridoDeMassgeOnMaleBody.Recorrido recorrido;

		public Side recorridoSide;

		public Side recorridoHandSide;

		private Interaccion m_Interaccion;

		[SerializeField]
		private User m_User;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interaccion.justAntesDeEjecutar += M_Interaccion_justAntesDeEjecutar;
			m_Interaccion.terminada += M_Interaccion_terminada;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_Interaccion != null)
			{
				m_Interaccion.justAntesDeEjecutar -= M_Interaccion_justAntesDeEjecutar;
				m_Interaccion.terminada -= M_Interaccion_terminada;
			}
		}

		private void M_Interaccion_justAntesDeEjecutar(Interaccion obj)
		{
			if (!(obj.owner is IInteraccionesDeCharacterFemenino interaccionesDeCharacterFemenino))
			{
				Debug.LogError("se requieren interacciones femeninas");
				return;
			}
			SurfacePivotDeInteraction component = interaccionesDeCharacterFemenino.Obtener((recorridoHandSide switch
			{
				Side.L => InteraccionSegundariaName.massageStartHandL, 
				Side.R => InteraccionSegundariaName.massageStartHandR, 
				_ => throw new ArgumentOutOfRangeException(recorridoHandSide.ToString()), 
			}).GetInteractionID()).instancia.GetComponent<SurfacePivotDeInteraction>();
			InteraccionRootRecorridoCircular interaccionRootRecorridoCircular = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.GetComponentInChildren<RecorridoDeMassgeOnMaleBody>().GetRecorrido(recorrido, recorridoSide);
			if (m_User != null)
			{
				m_User.Clear();
			}
			m_User = null;
			m_User = new User();
			m_User.recorrido = interaccionRootRecorridoCircular;
			m_User.recorrido.targetTransform = component.superficiePivot;
			m_User.recorrido.Init((PuntosGuiasRecorridoCircular.Config)null, (Transform[])null);
		}

		private void M_Interaccion_terminada(Interaccion obj)
		{
			if (m_User != null)
			{
				m_User.Clear();
			}
			m_User = null;
		}
	}
}
