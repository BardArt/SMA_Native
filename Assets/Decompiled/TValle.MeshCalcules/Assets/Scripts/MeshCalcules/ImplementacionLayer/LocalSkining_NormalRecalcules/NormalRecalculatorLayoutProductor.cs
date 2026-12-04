using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining;
using Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.LocalSkining_NormalRecalcules
{
	[RequireComponent(typeof(IVertexGroupSkinner))]
	[RequireComponent(typeof(IVertexGroupNormalRecalculator))]
	public class NormalRecalculatorLayoutProductor : MonoBehaviour, IVertexGroupNormalRecalculatorLayoutProductor
	{
		private IVertexGroupNormalRecalculator m_IVertexGroupNormalRecalculator;

		private IVertexGroupSkinner m_IVertexGroupSkinner;

		private void Awake()
		{
			m_IVertexGroupNormalRecalculator = GetComponent<IVertexGroupNormalRecalculator>();
			m_IVertexGroupSkinner = GetComponent<IVertexGroupSkinner>();
			if (m_IVertexGroupNormalRecalculator == null)
			{
				throw new ArgumentNullException("m_IVertexGroupNormalRecalculator", "m_IVertexGroupNormalRecalculator null reference.");
			}
			if (m_IVertexGroupSkinner == null)
			{
				throw new ArgumentNullException("m_IVertexGroupSkinner", "m_IVertexGroupSkinner null reference.");
			}
		}

		public IEnumerator ProducirLayout(Dictionary<int, int> meshIndexToExportIndex)
		{
			while (!m_IVertexGroupSkinner.initiated)
			{
				yield return null;
			}
			if (m_IVertexGroupSkinner.vertexCount != m_IVertexGroupNormalRecalculator.vertexCount)
			{
				throw new InvalidOperationException("VertexGroupSkinner y VertexGroupNormalRecalculator no estan bien configurados");
			}
			if (m_IVertexGroupSkinner.userBoneCount != m_IVertexGroupNormalRecalculator.userBoneCount)
			{
				throw new InvalidOperationException("VertexGroupSkinner y VertexGroupNormalRecalculator no usa los mismos vertexGroups");
			}
			for (int i = 0; i < m_IVertexGroupSkinner.vertexGroupsIndex.Count; i++)
			{
				if (m_IVertexGroupSkinner.vertexGroupsIndex[i] != m_IVertexGroupNormalRecalculator.vertexGroupsIndex[i])
				{
					throw new InvalidOperationException("VertexGroupSkinner y VertexGroupNormalRecalculator no usa los mismos vertexGroups O estan en orden diferente");
				}
			}
			m_IVertexGroupSkinner.ObtenerExportLayout(meshIndexToExportIndex);
		}
	}
}
