using System;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Skinning.SystemasLocales
{
	[RequireComponent(typeof(SysLocSkinVertexPoints))]
	public class SysLocSkinVertexTransforms : MonoBehaviour
	{
		public bool usarScalas;

		private bool m_init;

		private JobHandle? m_lastShapeHandler;

		[NonReorderable]
		[SerializeField]
		private Transform[] m_points = new Transform[0];

		private SysLocSkinVertexPoints m_SysLoc;

		private TransformAccessArray m_pointsAccess;

		public bool initiated => m_init;

		private void Awake()
		{
			m_SysLoc = GetComponent<SysLocSkinVertexPoints>();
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
			if (m_SysLoc == null)
			{
				throw new ArgumentNullException("m_SysLocShapeVertexPoints", "m_SysLocShapeVertexPoints null reference.");
			}
			m_SysLoc.Initiate();
			if (m_SysLoc.points.Count != m_points.Length)
			{
				throw new InvalidOperationException();
			}
			m_pointsAccess = new TransformAccessArray(m_points);
			for (int i = 0; i < m_SysLoc.points.Count; i++)
			{
				PointInfo pointInfo = m_SysLoc.points[i];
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
			m_SysLoc = GetComponent<SysLocSkinVertexPoints>();
			m_SysLoc.ClearPoints();
			for (int i = 0; i < m_points.Length; i++)
			{
				m_SysLoc.AddPoint(m_points[i], out var _);
			}
		}

		public JobHandle SkinPoints(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			return m_SysLoc.SkinPoints(dependsOn);
		}

		public JobHandle SkinTransforms(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			m_lastShapeHandler?.Complete();
			m_lastShapeHandler = null;
			if (usarScalas)
			{
				m_lastShapeHandler = new TransformsSetPosRotScalJob
				{
					pointsWorldPosition = m_SysLoc.pointsWorldPosition,
					pointsWorldRotation = m_SysLoc.pointsWorldRotation,
					pointsWorldScale = m_SysLoc.pointsWorldScale
				}.Schedule(m_pointsAccess, dependsOn);
			}
			else
			{
				m_lastShapeHandler = new TransformsSetPosRotJob
				{
					pointsWorldPosition = m_SysLoc.pointsWorldPosition,
					pointsWorldRotation = m_SysLoc.pointsWorldRotation
				}.Schedule(m_pointsAccess, dependsOn);
			}
			return m_lastShapeHandler.Value;
		}
	}
}
