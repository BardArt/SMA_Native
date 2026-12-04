namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public interface IFloatValuableBuff : IValuableBuff<float>
	{
		void InverseValue();

		bool ValueIsEmpty();

		bool ValueIsDisplayable();

		int ValuePriorty();
	}
}
