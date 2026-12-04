using Assets.Scripts.MeshCalcules;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.BeachGirl
{
	[RequireComponent(typeof(ISkeletonGeneral))]
	public class ISkeletonInitializer : MonoBehaviour
	{
		private ISkeletonGeneral m_skeleton;

		private void Awake()
		{
			m_skeleton = GetComponent<ISkeletonGeneral>();
			m_skeleton.Initiate();
		}
	}
}
