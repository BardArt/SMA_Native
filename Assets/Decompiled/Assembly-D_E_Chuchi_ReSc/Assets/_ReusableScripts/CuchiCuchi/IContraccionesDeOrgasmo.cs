using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public interface IContraccionesDeOrgasmo
	{
		AnimationCurve contraccionCurva { get; }

		int currentContraccionesDeOrgasmo { get; }
	}
}
