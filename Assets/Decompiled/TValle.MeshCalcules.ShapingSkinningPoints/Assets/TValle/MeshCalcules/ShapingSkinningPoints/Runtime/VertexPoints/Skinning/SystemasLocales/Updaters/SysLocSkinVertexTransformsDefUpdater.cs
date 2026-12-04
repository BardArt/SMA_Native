using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Skinning.SystemasLocales.Updaters
{
	[RequireComponent(typeof(SysLocSkinVertexTransforms))]
	public class SysLocSkinVertexTransformsDefUpdater : MonoBehaviour
	{
		public bool doSkinning = true;

		private SysLocSkinVertexTransforms m_SysLoc;

		private void Awake()
		{
			m_SysLoc = GetComponent<SysLocSkinVertexTransforms>();
		}

		private void LateUpdate()
		{
			if (doSkinning)
			{
				JobHandle dependsOn = m_SysLoc.SkinPoints();
				m_SysLoc.SkinTransforms(dependsOn).Complete();
			}
		}
	}
}
