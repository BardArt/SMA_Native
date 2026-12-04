using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[RequireComponent(typeof(CapsuleCollider))]
	public sealed class CapsuleColliderSmoothScaler : ColliderSmoothScaler
	{
		private float def_radius;

		private float def_altura;

		private CapsuleCollider m_collider;

		public bool scaleRadius = true;

		public bool scaleAltura = true;

		[Range(0f, 1f)]
		public float flagAltoInfluenciaWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentAltoInfluenciaWeight = 1f;

		[SerializeField]
		private bool AltoInfluenciaChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_collider = GetComponent<CapsuleCollider>();
			if (m_collider == null)
			{
				throw new ArgumentNullException("m_collider", "m_collider null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			def_radius = m_collider.radius;
			def_altura = m_collider.height;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_currentAltoInfluenciaWeight = 0f;
		}

		protected override void CurrentScaleCalculed()
		{
			if (m_currentAltoInfluenciaWeight != flagAltoInfluenciaWeight)
			{
				if (flagToDecrease)
				{
					m_currentAltoInfluenciaWeight = Mathf.MoveTowards(m_currentAltoInfluenciaWeight, flagAltoInfluenciaWeight, base.reducionPorFU);
				}
				else
				{
					m_currentAltoInfluenciaWeight = Mathf.MoveTowards(m_currentAltoInfluenciaWeight, flagAltoInfluenciaWeight, base.aumentoPorFU);
				}
				AltoInfluenciaChanged = true;
			}
		}

		protected override void ActualizarScala(bool scaleChanged)
		{
			if (scaleChanged || AltoInfluenciaChanged)
			{
				if (scaleRadius)
				{
					m_collider.radius = def_radius * currentScale;
				}
				else if (m_collider.radius != def_radius)
				{
					m_collider.radius = def_radius;
				}
				if (scaleAltura)
				{
					m_collider.height = def_altura * Mathf.Lerp(1f, currentScale, m_currentAltoInfluenciaWeight);
				}
				else if (m_collider.height != def_altura)
				{
					m_collider.height = def_altura;
				}
				AltoInfluenciaChanged = false;
			}
		}

		protected override void ResertFlags()
		{
			flagAltoInfluenciaWeight = 0f;
		}
	}
}
