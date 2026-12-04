using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales.Updaters
{
	[RequireComponent(typeof(SysLocSkinShapeVertexTransforms))]
	public class SysLocSkinShapeVertexTransformsDefUpdater : MonoBehaviour
	{
		public bool doSkinning = true;

		private SysLocSkinShapeVertexTransforms m_SysLoc;

		private void Awake()
		{
			m_SysLoc = GetComponent<SysLocSkinShapeVertexTransforms>();
		}

		private void LateUpdate()
		{
			if (doSkinning)
			{
				JobHandle dependsOn = m_SysLoc.SkinShapePoints();
				m_SysLoc.SkinShapeTransforms(dependsOn).Complete();
			}
		}
	}
}
