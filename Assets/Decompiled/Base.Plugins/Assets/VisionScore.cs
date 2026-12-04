using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class VisionScore
	{
		public bool debugDrawHorizontal;

		public bool debugDrawVertical;

		[Range(0f, 1f)]
		public float scoreMinHorizontal;

		[Range(0f, 1f)]
		public float scoreMaxHorizontal = 0.5f;

		[Range(0f, 1f)]
		public float scoreMinVertical;

		[Range(0f, 1f)]
		public float scoreMaxVertical = 0.5f;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_esIzquierda;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_esPorAbajo;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_esPorDetras;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_esScoreHorizontalRange;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_esScoreVerticalRange;

		[Header("1 si esta a los lados, 0 si esta justo detras o adelante")]
		[SerializeField]
		[ReadOnlyUI]
		private float m_calculedHorizontalScore = float.MaxValue;

		[Header("1 si esta arriba o abajo, 0 si esta en medio")]
		[SerializeField]
		[ReadOnlyUI]
		private float m_calculedVerticalScore = float.MaxValue;

		private float m_duration;

		private Vector3 m_lookingHitPoint;

		public bool esIzquierda => m_esIzquierda;

		public bool esPorAbajo => m_esPorAbajo;

		public bool esPorDetras => m_esPorDetras;

		public bool esScoreRange
		{
			get
			{
				if (m_esScoreHorizontalRange)
				{
					return m_esScoreVerticalRange;
				}
				return false;
			}
		}

		public float calculedHorizontalScore => m_calculedHorizontalScore;

		public float calculedVerticalScore => m_calculedHorizontalScore;

		public VisionScore()
		{
			m_calculedHorizontalScore = float.MaxValue;
			m_calculedVerticalScore = float.MaxValue;
		}

		public void SetDebugDrawData(float duration, Vector3 lookingHitPoint)
		{
			m_duration = duration;
			m_lookingHitPoint = lookingHitPoint;
		}

		public void Update(Quaternion chest, Vector3 lookForwardDirection, float scoreMods = 1f)
		{
			Vector3 vector = chest * Vector3.up;
			Vector3 vector2 = chest * Vector3.forward;
			Vector3 vector3 = chest * Vector3.right;
			vector = vector.normalized;
			vector2 = vector2.normalized;
			vector3 = vector3.normalized;
			Vector3 vector4 = Math3d.ProjectVectorOnPlane(vector, -lookForwardDirection);
			m_esIzquierda = Math3d.InverseTransformDirectionMath(chest, vector4).x < 0f;
			float num = Vector3.Dot(vector2, vector4.normalized);
			m_esPorDetras = num < 0f;
			m_calculedHorizontalScore = 1f - Mathf.Abs(num);
			m_esScoreHorizontalRange = m_calculedHorizontalScore * scoreMods >= scoreMinHorizontal && m_calculedHorizontalScore / scoreMods <= scoreMaxHorizontal;
			_ = debugDrawHorizontal;
			float num2 = Vector3.Dot(vector, Math3d.ProjectVectorOnPlane(vector3, -lookForwardDirection).normalized);
			m_esPorAbajo = num2 < 0f;
			m_calculedVerticalScore = Mathf.Abs(num2);
			m_esScoreVerticalRange = m_calculedVerticalScore * scoreMods >= scoreMinVertical && m_calculedVerticalScore / scoreMods <= scoreMaxVertical;
			_ = debugDrawVertical;
		}
	}
}
