using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases
{
	[Serializable]
	public sealed class AlteradorDeGrupoQueCompartenValores : AlteradorDeEnumValueSinZero<GrupoQueCompartenValores>
	{
		private bool m_esFixed;

		private GrupoQueCompartenValores m_fixedAt;

		public AlteradorDeGrupoQueCompartenValores(string name, HolderDeAlteradores holder, Func<GrupoQueCompartenValores> enumGetter, Action<GrupoQueCompartenValores> enumSetter)
			: base(name, holder, enumGetter, enumSetter)
		{
		}

		public AlteradorDeGrupoQueCompartenValores(GrupoQueCompartenValores fixedAt, string name, HolderDeAlteradores holder, Func<GrupoQueCompartenValores> enumGetter, Action<GrupoQueCompartenValores> enumSetter)
			: base(name, holder, enumGetter, enumSetter)
		{
			m_esFixed = true;
			m_fixedAt = fixedAt;
		}

		public override int EnumAValor(GrupoQueCompartenValores e)
		{
			return (int)e;
		}

		public override GrupoQueCompartenValores valorAEnum(int valor)
		{
			return (GrupoQueCompartenValores)valor;
		}
	}
}
