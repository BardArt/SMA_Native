using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases
{
	[Serializable]
	public sealed class AlteradorDeTraitDePersonalidad : AlteradorDeEnumValueConZero<HumanTraitScore>
	{
		static AlteradorDeTraitDePersonalidad()
		{
			AlteradorDeEnumValueBasePara100Max<HumanTraitScore>.alteradorIndexToEnumValue = new Dictionary<int, int>(5);
			AlteradorDeEnumValueBasePara100Max<HumanTraitScore>.alteradorIndexToEnumValue.Add(2, 0);
			AlteradorDeEnumValueBasePara100Max<HumanTraitScore>.alteradorIndexToEnumValue.Add(3, 1);
			AlteradorDeEnumValueBasePara100Max<HumanTraitScore>.alteradorIndexToEnumValue.Add(4, 2);
			AlteradorDeEnumValueBasePara100Max<HumanTraitScore>.alteradorIndexToEnumValue.Add(1, 3);
			AlteradorDeEnumValueBasePara100Max<HumanTraitScore>.alteradorIndexToEnumValue.Add(0, 4);
		}

		public AlteradorDeTraitDePersonalidad(string name, HolderDeAlteradores holder, Func<HumanTraitScore> enumGetter, Action<HumanTraitScore> enumSetter)
			: base(name, holder, enumGetter, enumSetter)
		{
			flagForceUpdate = true;
		}

		public override int EnumAValor(HumanTraitScore e)
		{
			return (int)e;
		}

		public override HumanTraitScore valorAEnum(int valor)
		{
			return (HumanTraitScore)valor;
		}
	}
}
