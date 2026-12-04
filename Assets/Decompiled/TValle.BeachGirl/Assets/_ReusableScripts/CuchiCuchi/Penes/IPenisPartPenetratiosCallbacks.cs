using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Penes
{
	public interface IPenisPartPenetratiosCallbacks
	{
		void OnHelperHit(RaycastHit hit, BoneStretchedChain hole, float largoDeRayo);

		void TryingEnter(Penetraciones.TryPenetrationArgs args, PenisPartHit hit, Penetraciones penetracionesChecker);

		void OnEnter(PenisPartHit hit, Penetraciones penetracionesChecker);

		void OnStay(PenisPartHit hit, Penetraciones penetracionesChecker);

		void OnExit(Penetraciones penetracionesChecker);
	}
}
