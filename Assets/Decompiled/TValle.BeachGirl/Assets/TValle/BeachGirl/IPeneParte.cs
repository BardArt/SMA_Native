namespace Assets.TValle.BeachGirl
{
	public interface IPeneParte
	{
		float worldDistanceParteTipToHole { get; }

		float worldTipPenetrationDistance { get; }

		float worldBasePenetrationDistance { get; }

		float worldDeepDistance { get; }

		float deepMod { get; }

		float maxRadius { get; }

		float maxWorldRadius { get; }

		float maxWorldHeight { get; }

		float maxWorldThickness { get; }

		IPeneParteCollider mainCollider { get; }

		IPeneParteCollider complementoCollider { get; }
	}
}
