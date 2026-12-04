using UnityEngine;

public class SkeletonBoneRealName : MonoBehaviour
{
	[SerializeField]
	private string m_realName;

	public string realName => m_realName;
}
