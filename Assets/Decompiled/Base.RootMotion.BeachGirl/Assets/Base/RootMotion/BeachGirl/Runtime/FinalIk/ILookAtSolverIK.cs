using Assets.TValle.BeachGirl.Runtime;
using RootMotion.FinalIK;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public interface ILookAtSolverIK : ILookAt, IComponentStartable
	{
		LookAtIK mainLookAtIK { get; }
	}
}
