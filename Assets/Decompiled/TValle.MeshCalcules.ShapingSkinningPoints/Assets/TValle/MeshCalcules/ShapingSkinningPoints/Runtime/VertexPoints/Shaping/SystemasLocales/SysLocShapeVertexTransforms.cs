using System;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Shaping.SystemasLocales
{
	[RequireComponent(typeof(SysLocShapeVertexPoints))]
	public class SysLocShapeVertexTransforms : MonoBehaviour
	{
		private bool m_init;

		private JobHandle? m_lastShapeHandler;

		[NonReorderable]
		[SerializeField]
		private Transform[] m_points = new Transform[0];

		private SysLocShapeVertexPoints m_SysLocShapeVertexPoints;

		private TransformAccessArray m_pointsAccess;

		public bool initiated => m_init;

		private void Awake()
		{
			m_SysLocShapeVertexPoints = GetComponent<SysLocShapeVertexPoints>();
		}

		private void Start()
		{
			Initiate();
		}

		private void OnDestroy()
		{
			m_pointsAccess.Dispose();
		}

		public void Initiate()
		{
			if (m_init)
			{
				return;
			}
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			if (m_SysLocShapeVertexPoints == null)
			{
				throw new ArgumentNullException("m_SysLocShapeVertexPoints", "m_SysLocShapeVertexPoints null reference.");
			}
			m_SysLocShapeVertexPoints.Initiate();
			if (m_SysLocShapeVertexPoints.points.Count != m_points.Length)
			{
				throw new InvalidOperationException();
			}
			m_pointsAccess = new TransformAccessArray(m_points);
			for (int i = 0; i < m_SysLocShapeVertexPoints.points.Count; i++)
			{
				PointInfo pointInfo = m_SysLocShapeVertexPoints.points[i];
				Transform transform = m_points[i];
				if (pointInfo.pointName != transform.name)
				{
					throw new InvalidOperationException();
				}
			}
			m_init = true;
		}

		public void RefreshPoints()
		{
			m_SysLocShapeVertexPoints = GetComponent<SysLocShapeVertexPoints>();
			m_SysLocShapeVertexPoints.ClearPoints();
			for (int i = 0; i < m_points.Length; i++)
			{
				m_SysLocShapeVertexPoints.AddPoint(m_points[i], out var _);
			}
		}

		public JobHandle ShapePoints(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			return m_SysLocShapeVertexPoints.ShapePoints(dependsOn);
		}

		public JobHandle ShapeTransforms(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			m_lastShapeHandler?.Complete();
			m_lastShapeHandler = null;
			m_lastShapeHandler = new TransformsSetPosRotJob
			{
				pointsWorldPosition = m_SysLocShapeVertexPoints.pointsWorldPosition,
				pointsWorldRotation = m_SysLocShapeVertexPoints.pointsWorldRotation
			}.Schedule(m_pointsAccess, dependsOn);
			return m_lastShapeHandler.Value;
		}
	}
}
