using System;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public interface IEndableOnDateBuff
	{
		bool infinite { get; }

		DateTime endTime { get; }
	}
}
