using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public abstract class GrabbablePropFireAction : AplicableBehaviour
	{
		public delegate void OnFireActionWeightUpdatedHandler(float lastValue, float currentValue, float changeVelocityPerSecond, bool changed, bool increasing, GrabbablePropFireAction sender);

		protected GrabbableProp m_GrabbableProp;

		[Header("Fire Action")]
		[SerializeField]
		protected float m_fireInActionSpeed = 6f;

		[SerializeField]
		protected float m_fireOutActionSpeed = 6f;

		[SerializeField]
		[ReadOnlyUI]
		protected float m_currentFireActionTarget;

		[SerializeField]
		[ReadOnlyUI]
		protected float m_currentFireActionValue;

		[SerializeField]
		[ReadOnlyUI]
		protected float m_currentFireActionSpeedMod = 1f;

		[SerializeField]
		[ReadOnlyUI]
		protected float m_currentFireActionSpeedPerSecond;

		private bool m_waitForInputRelease;

		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public float fireActionWeight => m_currentFireActionValue;

		public float fireInActionSpeed => m_fireInActionSpeed;

		public float fireOutActionSpeed => m_fireOutActionSpeed;

		public float currentFireActionSpeedPerSecond => m_currentFireActionSpeedPerSecond;

		public event OnFireActionWeightUpdatedHandler fireActionUpdated;

		protected override void AwakeUnityEvent()
		{
			m_currentFireActionSpeedMod = 1f;
			base.AwakeUnityEvent();
			m_GrabbableProp = GetComponent<GrabbableProp>();
			if (m_GrabbableProp == null)
			{
				throw new ArgumentNullException("m_GrabbableToy", "m_GrabbableToy null reference.");
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			InputProxyVirtualesV2 toolMovement = Singleton<PlayerInputProxy>.instance.toolMovement;
			m_currentFireActionSpeedMod = 1f;
			if (toolMovement.goingFaster)
			{
				m_currentFireActionSpeedMod *= 3f;
			}
			if (toolMovement.goingSlower)
			{
				m_currentFireActionSpeedMod /= 3f;
			}
			if (m_GrabbableProp.estado == GrabbablePropEstado.Grabbed)
			{
				InputProxyFiringV2 fire = Singleton<PlayerInputProxy>.instance.fire1;
				if (m_waitForInputRelease && (fire.clickedUp || !fire.heldDown))
				{
					m_waitForInputRelease = false;
				}
				if (!m_waitForInputRelease)
				{
					if (fire.heldDown)
					{
						m_currentFireActionTarget = 1f;
					}
					else
					{
						m_currentFireActionTarget = 0f;
					}
				}
			}
			else if (m_GrabbableProp.estado == GrabbablePropEstado.NotGrabbed)
			{
				m_currentFireActionTarget = 0f;
				m_waitForInputRelease = true;
			}
			else
			{
				m_waitForInputRelease = true;
			}
			_ = m_currentFireActionTarget;
			bool increasing;
			float num;
			if (m_currentFireActionValue < m_currentFireActionTarget)
			{
				increasing = true;
				num = m_fireInActionSpeed;
			}
			else
			{
				increasing = false;
				num = m_fireOutActionSpeed;
			}
			float currentFireActionValue = m_currentFireActionValue;
			m_currentFireActionValue = Mathf.MoveTowards(m_currentFireActionValue, m_currentFireActionTarget, Time.deltaTime * num * m_currentFireActionSpeedMod);
			m_currentFireActionSpeedPerSecond = (m_currentFireActionValue - currentFireActionValue) / Time.deltaTime;
			bool changed = !currentFireActionValue.AlmostEqualV2(m_currentFireActionValue);
			OnFireActionWeightUpdated(changed, increasing);
			this.fireActionUpdated?.Invoke(currentFireActionValue, m_currentFireActionValue, m_currentFireActionSpeedPerSecond, changed, increasing, this);
		}

		protected abstract void OnFireActionWeightUpdated(bool changed, bool increasing);
	}
}
