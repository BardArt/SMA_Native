using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	[Obsolete("", true)]
	public interface ICodosIKEffector : IIKCustomEffector
	{
		ICodoIKEffector derecho { get; }

		ICodoIKEffector izquierdo { get; }
	}
}
