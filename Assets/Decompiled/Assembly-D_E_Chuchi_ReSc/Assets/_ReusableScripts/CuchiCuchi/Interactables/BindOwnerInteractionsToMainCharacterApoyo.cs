using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous.Transforms;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	[Obsolete("reemplazado por massage controller", true)]
	[RequireComponent(typeof(Interaccion))]
	public class BindOwnerInteractionsToMainCharacterApoyo : CustomMonobehaviour
	{
		[Serializable]
		public class User
		{
			public MatrixFollower apoyoFollower;

			public void Clear()
			{
				if (apoyoFollower != null)
				{
					UnityEngine.Object.Destroy(apoyoFollower);
				}
			}
		}

		public PuntoDeApoyoSobreMaleBody apoyo;

		public Side apoyoSide;

		public Side apoyoHandSide;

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
			SurfacePivotDeInteraction component = interaccionesDeCharacterFemenino.Obtener((apoyoHandSide switch
			{
				Side.L => InteraccionSegundariaName.apoyarHandL, 
				Side.R => InteraccionSegundariaName.apoyarHandR, 
				_ => throw new ArgumentOutOfRangeException(apoyoSide.ToString()), 
			}).GetInteractionID()).instancia.GetComponent<SurfacePivotDeInteraction>();
			Transform transform = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.GetComponentInChildren<RecorridoDeMassgeOnMaleBody>().GetApoyo(apoyo, apoyoSide);
			if (m_User != null)
			{
				m_User.Clear();
			}
			m_User = null;
			m_User = new User();
			component.superficiePivot.SetPositionAndRotation(transform.position, transform.rotation);
			m_User.apoyoFollower = component.superficiePivot.gameObject.AddComponent<MatrixFollower>();
			m_User.apoyoFollower.target = transform;
			m_User.apoyoFollower.updateEvent = GlobalUpdater.UpdateType.beforeDynamicColliders;
			m_User.apoyoFollower.Init();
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
