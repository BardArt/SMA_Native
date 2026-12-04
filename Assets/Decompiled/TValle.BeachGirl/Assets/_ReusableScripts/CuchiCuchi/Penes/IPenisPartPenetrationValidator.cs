using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Penes
{
	public interface IPenisPartPenetrationValidator
	{
		bool IsValid(PenisPart parte, BoneStretchedChain hole, RaycastHit hit);
	}
}
