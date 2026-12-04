using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi;

namespace Assets
{
	public sealed class CurrentTargetChar : CurrentMainCharacter<CurrentTargetChar, TargetChar>
	{
		protected override void OnChanged(TargetChar nuevo, TargetChar viejo)
		{
			base.OnChanged(nuevo, viejo);
			if (viejo != null && viejo.character is IFemaleChar)
			{
				viejo.gameObject.tag = "FemaleCharacter";
			}
			if (nuevo != null && nuevo.character is IFemaleChar)
			{
				nuevo.gameObject.tag = "MainFemaleCharacter";
			}
		}
	}
}
