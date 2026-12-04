using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;

namespace Assets._ReusableScripts.CuchiCuchi.Penes
{
	public interface IPenisPenetratiosCallbacks
	{
		void TryingEnter(Penetraciones.TryPenetrationArgs args, Penetraciones penetracionesChecker);

		void OnEnter(Penetraciones penetracionesChecker);

		void OnStay(Penetraciones penetracionesChecker);

		void OnExit(Penetraciones penetracionesChecker);
	}
}
