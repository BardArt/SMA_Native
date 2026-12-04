using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[CreateAssetMenu(fileName = "RootBonesMap", menuName = "Mapas/Mapa Corrector De Skin BoneRoot(obsolete)")]
	public class RootBonesMap : BoneMap
	{
		[Serializable]
		public class BodyPartRootNamePar
		{
			public string bodyPartName;

			public string rootBoneName;

			[Tooltip("Agranda los Bounds Mas alla de lo calculado")]
			public float boundsExpansion = 1f;

			public BodyPartRootNamePar()
			{
				boundsExpansion = 1f;
			}
		}

		[CoolArrayItem]
		public List<BodyPartRootNamePar> pares = new List<BodyPartRootNamePar>();
	}
}
