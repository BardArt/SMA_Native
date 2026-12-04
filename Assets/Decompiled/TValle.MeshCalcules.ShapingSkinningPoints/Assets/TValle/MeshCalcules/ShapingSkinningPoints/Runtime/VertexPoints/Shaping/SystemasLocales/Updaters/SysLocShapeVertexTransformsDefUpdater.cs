using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Shaping.SystemasLocales.Updaters
{
	[RequireComponent(typeof(SysLocShapeVertexTransforms))]
	public class SysLocShapeVertexTransformsDefUpdater : MonoBehaviour
	{
		public bool doShaping = true;

		private SysLocShapeVertexTransforms m_SysLocShapeVertexTransforms;

		private void Awake()
		{
			m_SysLocShapeVertexTransforms = GetComponent<SysLocShapeVertexTransforms>();
		}

		private void LateUpdate()
		{
			if (doShaping)
			{
				JobHandle dependsOn = m_SysLocShapeVertexTransforms.ShapePoints();
				m_SysLocShapeVertexTransforms.ShapeTransforms(dependsOn).Complete();
			}
		}
	}
}
