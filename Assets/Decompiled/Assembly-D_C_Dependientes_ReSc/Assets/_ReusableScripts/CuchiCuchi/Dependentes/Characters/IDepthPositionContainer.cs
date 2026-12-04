namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public interface IDepthPositionContainer
	{
		float minDepth { get; }

		float maxDepth { get; }

		float defaultDepth { get; set; }

		float depthPosition { get; set; }
	}
}
