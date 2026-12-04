using Assets.FinalIk;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public interface ILookAtOjosTargets
	{
		LookAtIKTargets.Targets primarios { get; }

		LookAtIKTargets.Targets segundarios { get; }

		LookAtTargetWieghtParCollection primariosCollection { get; }

		LookAtTargetWieghtParCollection segundariosCollection { get; }
	}
}
