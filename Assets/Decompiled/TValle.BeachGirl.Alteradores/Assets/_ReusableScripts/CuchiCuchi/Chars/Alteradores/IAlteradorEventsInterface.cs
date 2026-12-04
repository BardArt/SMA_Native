using System;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public interface IAlteradorEventsInterface
	{
		bool stared { get; }

		[Obsolete("", true)]
		void Awake();

		void Start();

		void Update();

		void ResetToStart(bool forceUpdate);

		void Destroyed(bool quitting);
	}
}
