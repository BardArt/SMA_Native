namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	public interface IToesIKEffector : IIKCustomEffector
	{
		IToeIKEffector derecho { get; }

		IToeIKEffector izquierdo { get; }
	}
}
