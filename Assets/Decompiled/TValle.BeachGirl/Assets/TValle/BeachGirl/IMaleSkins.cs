namespace Assets.TValle.BeachGirl
{
	public interface IMaleSkins : IHitSkinnedCharacter, ISkinnedCharacter, IComponentStartable, IComponentAwakeable
	{
		ModificableDeBool enableHitSkinsOR { get; }

		void ReIgnoreConvexCollisionsAll(bool ignore);
	}
}
