using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.TValle.BeachGirl.Estimulos
{
	public interface ITouchablePuppetParte : IPuppetParte, IComponentEnabable
	{
		bool IsTouchedBy(ICharacter character, List<EstimuloTactil> toques);
	}
}
