using System;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics
{
	public interface IHoleRangos
	{
		IHoleRangoEspecifico motion { get; }

		[Obsolete("reemplazado por internals y hard  points", true)]
		IHoleRangoEspecifico profundidad { get; }

		IHoleRangoEspecifico anchura { get; }
	}
}
