using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Penes
{
	public class PenisPartPunta : PenisPart, IPenisPartPuntaPenetratiosCallbacks, IPenisPartPenetratiosCallbacks
	{
		public sealed override void SetParam(Penetrador p, int i, PenisPoint pu, Transform bone)
		{
			base.SetParam(p, i, pu, bone);
			m_scaler.scaleAltura = true;
		}
	}
}
