using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Penes
{
	public class PenisLocalRotationUserControl : AplicableBehaviour
	{
		[SerializeField]
		private bool m_activado;

		[SerializeField]
		private float m_sensivilidadRotation = 2f;

		[SerializeField]
		private float m_maxUpAngle = 60f;

		[SerializeField]
		private float m_maxRightAngle = 60f;

		private ModificableDeBool m_activadoOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private Penis m_penis;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update2;

		public bool activo
		{
			get
			{
				if (m_activadoOR.Or(m_activado))
				{
					return base.enabled;
				}
				return false;
			}
		}

		public ModificableDeBool activadoOR => m_activadoOR;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_penis == null)
			{
				m_penis = this.GetComponentEnRoot<Penis>();
				yield return null;
			}
			while (!m_penis.isStared)
			{
				yield return null;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_penis.userLocalRotation = Quaternion.identity;
		}

		public override void OnUpdateEvent1()
		{
			if (!activo)
			{
				m_penis.userLocalRotation = Quaternion.Slerp(m_penis.userLocalRotation, Quaternion.identity, Time.deltaTime);
			}
			else
			{
				if (!Singleton<PlayerInputProxy>.instance.fire1.heldDown || Singleton<PlayerInputProxy>.instance.fire2.heldDown)
				{
					return;
				}
				InputProxyVirtualesV2 toolMovement = Singleton<PlayerInputProxy>.instance.toolMovement;
				if (toolMovement.goingDown && toolMovement.wheelAxis == 0f)
				{
					ConfiguracionGeneralDeInputs.Axis2D viewportRotation = Singleton<ConfiguracionGeneralDeInputs>.instance.viewportRotation;
					float num = 1f;
					if (toolMovement.goingFaster)
					{
						num *= 2f;
					}
					if (toolMovement.goingSlower)
					{
						num /= 2f;
					}
					float num2 = viewportRotation.sensivilidadGeneral * m_sensivilidadRotation * num;
					float angle = toolMovement.MouseXAxis * num2 * viewportRotation.sensivilidadX;
					float num3 = toolMovement.MouseYAxis * num2 * viewportRotation.sensivilidadY;
					m_penis.userLocalRotation *= Quaternion.AngleAxis(angle, Vector3.up) * Quaternion.AngleAxis(0f - num3, Vector3.right);
					Vector3 vector = m_penis.userLocalRotation.eulerAngles.PolarizarAngulos();
					m_penis.userLocalRotation = Quaternion.AngleAxis(Mathf.Clamp(vector.y, 0f - m_maxUpAngle, m_maxUpAngle), Vector3.up) * Quaternion.AngleAxis(Mathf.Clamp(vector.x, 0f - m_maxRightAngle, m_maxRightAngle), Vector3.right);
				}
			}
		}
	}
}
