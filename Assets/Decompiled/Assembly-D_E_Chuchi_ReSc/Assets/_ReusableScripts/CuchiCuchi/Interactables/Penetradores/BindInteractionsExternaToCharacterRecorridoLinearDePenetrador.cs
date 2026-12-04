using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables.Penetradores
{
	[Obsolete("reemplazado por handjob controller", true)]
	[RequireComponent(typeof(Interaccion))]
	public class BindInteractionsExternaToCharacterRecorridoLinearDePenetrador : CustomMonobehaviour
	{
		[Serializable]
		public class User
		{
			public RecorridoLinearDePenetrador recorridoLinearDePenetrador;

			public InteraccionRootRecorridoLinear recorrido;

			public GlobalUpdater.Corrutina coroutine;

			public SurfaceAndCenterPivotDeInteraction pivots;

			public void Clear(MonoBehaviour owner)
			{
				if (coroutine != null)
				{
					coroutine.Stop();
					coroutine = null;
				}
				if (recorrido != null)
				{
					recorrido.enabled = false;
					recorrido.targetTransform = null;
					recorrido = null;
				}
				pivots = null;
				recorridoLinearDePenetrador = null;
			}
		}

		public RecorridoDeLinearesOnMaleBody.Recorrido recorrido;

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
			if (!(obj.owner is IInteraccionesDeCharacterFemenino))
			{
				Debug.LogError("se requieren interacciones femeninas");
				return;
			}
			SurfaceAndCenterPivotDeInteraction component = m_Interaccion.GetComponent<SurfaceAndCenterPivotDeInteraction>();
			InteraccionRootRecorridoLinear interaccionRootRecorridoLinear = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.GetComponentInChildren<RecorridoDeLinearesOnMaleBody>().GetRecorrido(recorrido, recorridoSide);
			RecorridoLinearDePenetrador component2 = interaccionRootRecorridoLinear.GetComponent<RecorridoLinearDePenetrador>();
			if (m_User != null)
			{
				m_User.Clear(this);
			}
			m_User = null;
			m_User = new User();
			m_User.recorridoLinearDePenetrador = component2;
			m_User.recorrido = interaccionRootRecorridoLinear;
			m_User.pivots = component;
			m_User.recorrido.targetTransform = component.centerPivot;
			m_User.coroutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateAfterPupetMaster, this, UpdateSurfacePointRutine(m_User));
			m_User.recorrido.Init((PuntosGuiasRecorridoLinear.Config)null, (Transform[])null);
		}

		private void M_Interaccion_terminada(Interaccion obj)
		{
			if (m_User != null)
			{
				m_User.Clear(this);
			}
			m_User = null;
		}

		private IEnumerator UpdateSurfacePointRutine(User user)
		{
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(0.33f.Random(0.2f));
			while (true)
			{
				float escala = m_Interaccion.owner.character.escala;
				user.pivots.centerPivot.localScale = Vector3.one * escala;
				float z = user.recorridoLinearDePenetrador.penetrador.worldMaxWidth * 0.5f / escala;
				user.pivots.surfacePivot.localPosition = new Vector3(0f, 0f, z);
				yield return w;
			}
		}
	}
}
