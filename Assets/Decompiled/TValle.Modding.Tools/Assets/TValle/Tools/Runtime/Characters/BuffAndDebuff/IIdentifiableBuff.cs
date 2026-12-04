using System.Runtime.CompilerServices;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public interface IIdentifiableBuff
	{
		ITuple id { get; }

		string stringId { get; }
	}
	public interface IIdentifiableBuff<T_ID> : IIdentifiableBuff where T_ID : struct, ITuple
	{
		T_ID valueId { get; }
	}
}
