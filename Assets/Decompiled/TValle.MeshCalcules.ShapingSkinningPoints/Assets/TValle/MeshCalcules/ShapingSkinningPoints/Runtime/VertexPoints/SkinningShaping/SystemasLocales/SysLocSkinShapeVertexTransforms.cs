using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales
{
	[RequireComponent(typeof(SysLocSkinShapeVertexPoints))]
	public class SysLocSkinShapeVertexTransforms : MonoBehaviour
	{
		public bool usarScalas;

		private bool m_init;

		private JobHandle? m_lastShapeHandler;

		[NonReorderable]
		[SerializeField]
		private List<Transform> m_transforms = new List<Transform>();

		private SysLocSkinShapeVertexPoints m_SysLoc;

		private TransformAccessArray m_pointsAccess;

		private NativeArray<int> m_transHashes;

		private Dictionary<string, Transform> m_transPorNombre = new Dictionary<string, Transform>();

		public IReadOnlyDictionary<string, Transform> transPorNombre => m_transPorNombre;

		public bool initiated => m_init;

		private void Awake()
		{
			m_SysLoc = GetComponent<SysLocSkinShapeVertexPoints>();
		}

		private IEnumerator Start()
		{
			while (!m_SysLoc.isInitiated)
			{
				yield return null;
			}
			Initiate();
		}

		private void OnDestroy()
		{
			m_transPorNombre = null;
			if (m_transHashes.IsCreated)
			{
				m_transHashes.Dispose();
			}
			if (m_pointsAccess.isCreated)
			{
				m_pointsAccess.Dispose();
			}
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
			if (m_SysLoc.points.Count < m_transforms.Count)
			{
				throw new InvalidOperationException();
			}
			m_pointsAccess = new TransformAccessArray(m_transforms.ToArray());
			m_transHashes = new NativeArray<int>(m_transforms.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_transPorNombre = m_transforms.ToDictionary((Transform t) => t.name);
			for (int num = 0; num < m_transforms.Count; num++)
			{
				Transform transform = m_transforms[num];
				int hashCode = transform.name.GetHashCode();
				try
				{
					if (!m_SysLoc.indexDePointNameHash.TryGetValue(hashCode, out var _))
					{
						throw new InvalidOperationException("No existe point con nombre " + transform.name);
					}
				}
				catch (Exception)
				{
					throw;
				}
				m_transHashes[num] = hashCode;
			}
			m_init = true;
		}

		public void AddTransform(Transform trans)
		{
			if (m_init)
			{
				throw new NotSupportedException();
			}
			m_transforms.Add(trans);
		}

		public void ClearTransforms()
		{
			if (m_init)
			{
				throw new InvalidOperationException();
			}
			m_transforms.Clear();
		}

		public void RefreshTransformsPoints()
		{
			if (m_init)
			{
				throw new NotSupportedException();
			}
			m_SysLoc = GetComponent<SysLocSkinShapeVertexPoints>();
			m_SysLoc.ClearPoints();
			for (int i = 0; i < m_transforms.Count; i++)
			{
				m_SysLoc.AddPoint(m_transforms[i], out var _);
			}
		}

		public JobHandle SkinShapePoints(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			return m_SysLoc.SkinShapePoints(dependsOn);
		}

		public JobHandle SkinShapeTransforms(JobHandle dependsOn = default(JobHandle))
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
					pointHash = m_transHashes.AsReadOnly(),
					pointsWorldPosition = m_SysLoc.pointsWorldPosition,
					pointsWorldRotation = m_SysLoc.pointsWorldRotation,
					pointsWorldScale = m_SysLoc.pointsWorldScale,
					indexDeHash = m_SysLoc.indexDePointNameHash
				}.Schedule(m_pointsAccess, dependsOn);
			}
			else
			{
				m_lastShapeHandler = new TransformsSetPosRotJob
				{
					pointHash = m_transHashes.AsReadOnly(),
					pointsWorldPosition = m_SysLoc.pointsWorldPosition,
					pointsWorldRotation = m_SysLoc.pointsWorldRotation,
					indexDeHash = m_SysLoc.indexDePointNameHash
				}.Schedule(m_pointsAccess, dependsOn);
			}
			return m_lastShapeHandler.Value;
		}
	}
}
