using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class HoleVirtualHardPoint
	{
		public string id;

		[SerializeField]
		private float m_profundidadLocal;

		[SerializeField]
		private float m_radiusLocal;

		public float resistenciaMod;

		public float passResistenciaMod;

		public float desgaste;

		public float maxDesgastePorSegundo;

		public float aiWeight = 1f;

		public void SetProfundidadLocal(float radius)
		{
			m_profundidadLocal = radius;
		}

		public float GetProfundidadLocalFromInternals()
		{
			return m_profundidadLocal;
		}

		public float GetProfundidadLocalFromHole(float worldInternalScale, float worldHoleScale)
		{
			return m_profundidadLocal * worldInternalScale / worldHoleScale;
		}

		public float GetWorldProfundidad(float worldInternalScale)
		{
			return m_profundidadLocal * worldInternalScale;
		}

		public void SetRadiusLocal(float radius)
		{
			m_radiusLocal = radius;
		}

		public float GetLocalRadiusFromInternals()
		{
			return m_radiusLocal;
		}

		public float GetLocalRadiusFromHole(float worldInternalScale, float worldHoleScale)
		{
			return m_radiusLocal * worldInternalScale / worldHoleScale;
		}

		public float GetWorldRadius(float worldInternalScale)
		{
			return m_radiusLocal * worldInternalScale;
		}

		public float LinealWeight(float currentPenetracionProfundidadLocal)
		{
			return MathfExtension.InverseLerpConMedio(m_profundidadLocal - m_radiusLocal, m_profundidadLocal, m_profundidadLocal + m_radiusLocal, currentPenetracionProfundidadLocal);
		}

		public float ToCenterWeight(float currentPenetracionProfundidadLocal)
		{
			return MathfExtension.InverseLerpAlMedio(m_profundidadLocal - m_radiusLocal, m_profundidadLocal, m_profundidadLocal + m_radiusLocal, currentPenetracionProfundidadLocal);
		}

		public float ToCenterWeightResistanciaInfluenced(float currentPenetracionProfundidadLocal)
		{
			return MathfExtension.InverseLerpAlMedio(Mathf.Lerp(m_profundidadLocal, m_profundidadLocal - m_radiusLocal, resistenciaMod), m_profundidadLocal, Mathf.Lerp(m_profundidadLocal, m_profundidadLocal + m_radiusLocal, resistenciaMod), currentPenetracionProfundidadLocal);
		}

		public float RadiusResistanciaInfluenced()
		{
			return m_radiusLocal * Mathf.Clamp01(resistenciaMod);
		}
	}
}
