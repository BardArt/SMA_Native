namespace Assets
{
	public interface IFemaleCharacterIdleable : ICharacterIdleable
	{
		bool enAutoInteraccion { get; }

		bool enAutoInteraccionCoital { get; }

		bool enAutoInteraccionCoitalHead { get; }

		bool enAutoInteraccionCoitalHips { get; }

		bool enAutoInteraccionCoitalHands { get; }

		bool enAutoInteraccionMassage { get; }

		bool headEsIdle { get; }

		bool pelvisEsIdle { get; }

		bool handsEsIdle { get; }
	}
}
