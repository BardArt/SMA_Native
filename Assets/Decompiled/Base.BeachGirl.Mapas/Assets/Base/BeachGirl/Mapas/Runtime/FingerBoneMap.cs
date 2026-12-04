using System;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	[CreateAssetMenu(fileName = "FingerBoneMap", menuName = "Mapa de bones de Male Finger")]
	public class FingerBoneMap : BoneMap, IPenisBoneMap
	{
		public string fingerRoot;

		public string fingerBase;

		public string fingerTip;

		public string fingerProximal;

		public string fingerMiddle;

		public string fingerDistal;

		string IPenisBoneMap.penisRoot => fingerRoot;

		string IPenisBoneMap.penisBase => fingerBase;

		string IPenisBoneMap.penisTip => fingerTip;

		string IPenisBoneMap.GetNameOfIndex(int index)
		{
			return index switch
			{
				0 => fingerProximal, 
				1 => fingerMiddle, 
				2 => fingerDistal, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}
	}
}
