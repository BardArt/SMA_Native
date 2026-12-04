using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[CreateAssetMenu(fileName = "FeetBoneMap", menuName = "Mapas/Feet Bone Map")]
	public class FeetBoneMap : BoneMap
	{
		public BoneNameIndexPar root;

		public BoneNameIndexPar thumb;

		public BoneNameIndexPar index;

		public BoneNameIndexPar middle;

		public BoneNameIndexPar ring;

		public BoneNameIndexPar little;
	}
}
