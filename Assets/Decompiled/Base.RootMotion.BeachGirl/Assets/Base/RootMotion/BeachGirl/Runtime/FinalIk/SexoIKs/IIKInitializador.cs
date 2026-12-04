using Assets.TValle.BeachGirl.Runtime;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	public interface IIKInitializador
	{
		Vector3 axisEurleOffset { get; set; }

		Transform lokingBone { get; }

		void FixAxis(TipoDeSexIK tipo);
	}
}
