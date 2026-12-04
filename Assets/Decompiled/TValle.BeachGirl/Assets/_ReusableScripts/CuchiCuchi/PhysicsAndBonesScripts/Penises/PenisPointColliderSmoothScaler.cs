using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises
{
	[RequireComponent(typeof(PenisPointCollider))]
	public class PenisPointColliderSmoothScaler : ColliderSmoothScaler
	{
		private PenisPointCollider m_PenisPointCollider;

		public bool scaleRadius = true;

		public bool scaleAltura = true;

		[Range(0f, 1f)]
		public float flagAltoInfluenciaWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentAltoInfluenciaWeight = 1f;

		[SerializeField]
		private bool AltoInfluenciaChanged;

		[SerializeField]
		private ModificadorDeFloat m_modDeAncho;

		[SerializeField]
		private ModificadorDeFloat m_modDeAlto;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PenisPointCollider = GetComponent<PenisPointCollider>();
			if (m_PenisPointCollider == null)
			{
				throw new ArgumentNullException("m_PenisPointCollider", "m_PenisPointCollider null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_modDeAncho = m_PenisPointCollider.modificableDeAncho.ObtenerModificadorNotNull(this);
			m_modDeAlto = m_PenisPointCollider.modificableDeAlto.ObtenerModificadorNotNull(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_currentAltoInfluenciaWeight = 0f;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_modDeAncho != null)
			{
				m_modDeAncho.valor.valor = 1f;
			}
			if (m_modDeAlto != null)
			{
				m_modDeAlto.valor.valor = 1f;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modDeAncho?.TryRemoverDeOwner();
			m_modDeAlto?.TryRemoverDeOwner();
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
					m_modDeAncho.valor.valor = currentScale;
				}
				else if (m_modDeAncho.valor.valor != 1f)
				{
					m_modDeAncho.valor.valor = 1f;
				}
				if (scaleAltura)
				{
					m_modDeAlto.valor.valor = Mathf.Lerp(1f, currentScale, m_currentAltoInfluenciaWeight);
				}
				else if (m_modDeAlto.valor.valor != 1f)
				{
					m_modDeAlto.valor.valor = 1f;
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
