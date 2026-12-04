using Assets.FinalIk;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public interface ILookAtHeadTargets
	{
		LookAtIKTargets.Targets primarios { get; }

		LookAtIKTargets.Targets segundarios { get; }

		LookAtTargetWieghtParCollection primariosCollection { get; }

		LookAtTargetWieghtParCollection segundariosCollection { get; }
	}
}
