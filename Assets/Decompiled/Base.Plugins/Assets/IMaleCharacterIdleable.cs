namespace Assets
{
	public interface IMaleCharacterIdleable : ICharacterIdleable
	{
		bool handEsIdle { get; }

		bool pelvisEsIdle { get; }
	}
}
