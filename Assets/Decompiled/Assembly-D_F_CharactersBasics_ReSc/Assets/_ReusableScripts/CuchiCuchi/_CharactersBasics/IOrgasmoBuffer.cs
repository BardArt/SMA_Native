using System;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics
{
	public interface IOrgasmoBuffer
	{
		bool enOrgasmo { get; }

		event Action<object> onOrgasmoTick;

		void Add(IBufferDeMaxValueListiner listiner);

		void Remove(IBufferDeMaxValueListiner listiner);
	}
}
