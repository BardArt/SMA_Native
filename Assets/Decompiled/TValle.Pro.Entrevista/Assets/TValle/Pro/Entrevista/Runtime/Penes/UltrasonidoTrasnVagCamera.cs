using System;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes
{
	public class UltrasonidoTrasnVagCamera : AplicableBehaviour
	{
		[SerializeField]
		private Camera m_camera;

		[SerializeField]
		private GameObject m_monitor;

		private GrabbableProp m_self;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public GameObject monitor => m_monitor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_self = GetComponent<GrabbableProp>();
			if (m_self == null)
			{
				throw new ArgumentNullException("m_self", "m_self null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_self.onStadoChanged += M_self_onStadoChanged;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_self != null)
			{
				m_self.onStadoChanged -= M_self_onStadoChanged;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_camera.enabled = false;
		}

		private void M_self_onStadoChanged(GrabbablePropEstado current, GrabbablePropEstado last, GrabbableProp sender)
		{
			switch (current)
			{
			case GrabbablePropEstado.None:
			case GrabbablePropEstado.NotGrabbed:
				m_camera.enabled = false;
				break;
			case GrabbablePropEstado.Grabbed:
			case GrabbablePropEstado.NotGrabbedButActivated:
				m_camera.enabled = true;
				break;
			default:
				throw new ArgumentOutOfRangeException(current.ToString());
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_camera.enabled)
			{
				Transform parent = m_camera.transform.parent;
				Camera main = Camera.main;
				m_camera.transform.rotation = Quaternion.LookRotation(parent.forward, main.transform.up);
			}
		}
	}
}
