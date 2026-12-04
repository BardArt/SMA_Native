using RootMotion.FinalIK;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	public interface IHombrosIKEffector : IIKCustomEffector
	{
		IHombroIKEffector derecho { get; }

		IHombroIKEffector izquierdo { get; }

		IHombroIKEffector Obtener(Side side);

		IHombroIKEffector Obtener(FullBodyBipedEffector effector);
	}
}
