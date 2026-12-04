using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[CreateAssetMenu(fileName = "HandBonesMap", menuName = "Mapas/Hand Bones Map")]
	public class HandBonesMap : BoneMap, IHandBoneMap
	{
		public BoneNameIndexPar thumbNub;

		public BoneNameIndexPar indexNub;

		public BoneNameIndexPar middleNub;

		public BoneNameIndexPar ringNub;

		public BoneNameIndexPar littleNub;

		public string LeftThumbNub => thumbNub.l;

		public string LeftIndexNub => indexNub.l;

		public string LeftMiddleNub => middleNub.l;

		public string LeftRingNub => ringNub.l;

		public string LeftLittleNub => littleNub.l;

		public string RightThumbNub => thumbNub.r;

		public string RightIndexNub => indexNub.r;

		public string RightMiddleNub => middleNub.r;

		public string RightRingNub => ringNub.r;

		public string RightLittleNub => littleNub.r;
	}
}
