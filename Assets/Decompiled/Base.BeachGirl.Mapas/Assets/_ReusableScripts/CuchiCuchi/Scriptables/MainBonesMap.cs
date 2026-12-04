using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[CreateAssetMenu(fileName = "MainBonesMap", menuName = "Mapas/Main Bones Map")]
	public class MainBonesMap : BoneMap
	{
		public string boneRoot;

		[Space]
		public BoneNameIndexPar clavicle;

		public BoneNameIndexPar clavicleDEF;

		[Space]
		public BoneNameIndexPar facial;

		[NonSerialized]
		[Obsolete("", true)]
		public BoneNameIndexPar nariz;

		[Space]
		public BoneNameIndexPar ojosDEF;

		[Space]
		public BoneNameIndexPar jaw;

		[Space]
		public BoneNameIndexPar neck01;

		[Space]
		public BoneNameIndexPar neck01_DEF;

		[Space]
		public BoneNameIndexPar spine02_DEF;

		[Space]
		public BoneNameIndexPar spine01_DEF;

		[Space]
		public BoneNameIndexPar pelvisLateral_DEF;
	}
}
