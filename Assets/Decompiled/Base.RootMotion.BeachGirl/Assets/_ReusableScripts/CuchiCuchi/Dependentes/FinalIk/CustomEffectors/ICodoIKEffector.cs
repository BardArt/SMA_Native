using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	[Obsolete("", true)]
	public interface ICodoIKEffector
	{
		float weight { get; set; }

		Vector3 nodeDirection { get; set; }
	}
}
