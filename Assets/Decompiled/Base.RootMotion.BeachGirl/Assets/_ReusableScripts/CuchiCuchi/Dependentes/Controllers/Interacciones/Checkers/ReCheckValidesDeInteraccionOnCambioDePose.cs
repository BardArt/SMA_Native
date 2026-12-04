using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers
{
	[RequireComponent(typeof(IInteraccionesDeCharacter))]
	public class ReCheckValidesDeInteraccionOnCambioDePose : CustomMonobehaviour
	{
		private AnimController m_AnimController;

		private IInteraccionesDeCharacter m_IInteraccionesDeCharacter;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AnimController = this.GetComponentEnRoot<AnimController>();
			m_IInteraccionesDeCharacter = GetComponent<IInteraccionesDeCharacter>();
			if (m_AnimController == null)
			{
				throw new ArgumentNullException("m_AnimController", "m_AnimController null reference.");
			}
			if (m_IInteraccionesDeCharacter == null)
			{
				throw new ArgumentNullException("m_IInteraccionesDeCharacter", "m_IInteraccionesDeCharacter null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_AnimController.poseChanged += M_AnimController_poseChanged;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_AnimController != null)
			{
				m_AnimController.poseChanged -= M_AnimController_poseChanged;
			}
		}

		private void M_AnimController_poseChanged(AnimController obj)
		{
			for (int i = 0; i < m_IInteraccionesDeCharacter.interaccionesBases.Count; i++)
			{
				InteraccionDeCharacter interaccionDeCharacter = m_IInteraccionesDeCharacter.interaccionesBases[i];
				if ((interaccionDeCharacter.instancia.ejecutandose || interaccionDeCharacter.instancia.algunaEstaEjecutandose) && !m_IInteraccionesDeCharacter.EsValidaParaCurrentAnimControllerBase(interaccionDeCharacter))
				{
					interaccionDeCharacter.instancia.Detener();
				}
			}
		}
	}
}
