namespace Assets
{
	public interface ICharacterGuardableToMemory
	{
		public delegate void LoadHandler(object fromMemory, ICharacterGuardableToMemory character);

		public delegate void SaveHandler(object toMemory, ICharacterGuardableToMemory character);

		bool doSaveOnlyWhenActive { get; }

		bool doLoadOnlyWhenActive { get; }

		event LoadHandler memoryLoading;

		event LoadHandler memoryOnLoad;

		event LoadHandler memoryLoaded;

		event SaveHandler memorySaving;

		event SaveHandler memoryOnSave;

		event SaveHandler memorySaved;

		void DoLoadFromMemory(object fromMemory);

		void DoSaveToMemory(object toMemory);
	}
}
