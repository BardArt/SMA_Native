using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	public interface IToeIKEffector
	{
		float rotationWeight { get; set; }

		Quaternion rotation { get; set; }

		Vector3 offsetRotation { get; set; }

		void Solve();
	}
}
