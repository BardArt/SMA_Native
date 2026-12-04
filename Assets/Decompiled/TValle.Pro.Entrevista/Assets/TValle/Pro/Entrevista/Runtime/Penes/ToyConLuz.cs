using System;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes
{
	public class ToyConLuz : CustomMonobehaviour
	{
		[SerializeField]
		private Light m_luz;

		private GrabbableProp m_self;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_self = GetComponent<GrabbableProp>();
			if (m_self == null)
			{
				throw new ArgumentNullException("m_self", "m_self null reference.");
			}
			if (m_luz == null)
			{
				m_luz = GetComponentInChildren<Light>();
			}
			if (m_luz == null)
			{
				throw new ArgumentNullException("m_luz", "m_luz null reference.");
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
			m_luz.enabled = false;
		}

		private void M_self_onStadoChanged(GrabbablePropEstado current, GrabbablePropEstado last, GrabbableProp sender)
		{
			switch (current)
			{
			case GrabbablePropEstado.None:
			case GrabbablePropEstado.NotGrabbed:
				m_luz.enabled = false;
				break;
			case GrabbablePropEstado.Grabbed:
			case GrabbablePropEstado.NotGrabbedButActivated:
				m_luz.enabled = true;
				break;
			default:
				throw new ArgumentOutOfRangeException(current.ToString());
			}
		}
	}
}
