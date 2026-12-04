using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Obsolete]
	public interface ITouchInformer
	{
		CharTouchEnum @enum { get; }

		bool IsTouchedByAnyChar(bool includePuppet = true);

		bool IsTouchedByAnyChar(IList<EstimuloTactil> result, bool includePuppet = true);

		bool IsTouchedBy(Character character, bool includePuppet = true);

		EstimuloTactil Touched(Character character, bool includePuppet = true);

		bool IsClutchByAnyChar(bool includePuppet = true);

		bool IsClutchByAnyChar(IList<EstimuloTactil> result, bool includePuppet = true);

		bool IsClutchBy(Character character, bool includePuppet = true);

		EstimuloTactil Clutched(Character character, bool includePuppet = true);
	}
}
