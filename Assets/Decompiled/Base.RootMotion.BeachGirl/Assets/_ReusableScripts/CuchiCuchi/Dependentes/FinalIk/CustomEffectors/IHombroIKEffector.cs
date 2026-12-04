using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	public interface IHombroIKEffector
	{
		FullBodyBipedChain chain { get; }

		FullBodyBipedEffector effector { get; }

		float rotationWeight { get; set; }

		Quaternion rotation { get; set; }

		[Obsolete]
		Quaternion rotationOffset { get; set; }

		void Solve();
	}
}
