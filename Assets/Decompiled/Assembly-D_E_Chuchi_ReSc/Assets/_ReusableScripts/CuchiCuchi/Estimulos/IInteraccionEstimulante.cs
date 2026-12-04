using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	[Obsolete]
	public interface IInteraccionEstimulante
	{
		TipoDeEstimulo tipoDeEstimulo { get; }

		ParteDelCuerpoHumano partePrincipalEstimulada { get; }

		List<ParteDelCuerpoHumano> todasLasPartesEstimuladas { get; }

		Side side { get; }

		MonoBehaviour estimulante { get; }

		MonoBehaviour estimulado { get; }

		Transform transformEstimulante { get; }

		Transform transformEstimulado { get; }

		Vector3? posicionGlobalDelEstimulo { get; }

		Vector3? normalGlobalDelEstimulo { get; }
	}
}
