using System;
using System.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public class SonidosGenericosSegunInputSingle : CustomMonobehaviour, ISonidosSegunInput
	{
		public ReproductorDeSonidosUnaVezGenerico single;

		public SonidoProductor productor;

		public bool debugLog;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (single == null)
			{
				throw new ArgumentNullException("@single", "@single null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (productor == null || !productor.isStared)
			{
				yield return null;
			}
		}

		public void ReproducirParaInput(float input)
		{
			if (productor == null)
			{
				Debug.LogError("productor de sonido es nullo", this);
			}
			else if (MathfExtension.EnRango(input, single.config.minInput, single.config.maxInput))
			{
				ReproductorDeSonidosUnaVezGenerico reproductorDeSonidosUnaVezGenerico = single;
				reproductorDeSonidosUnaVezGenerico.RegistrarPedido(productor, productor.transform.position, input);
				if (debugLog)
				{
					Debug.Log("Se uso reproducotor: " + reproductorDeSonidosUnaVezGenerico.name + " para input: " + input, reproductorDeSonidosUnaVezGenerico);
				}
			}
			else
			{
				Debug.LogError("Reproductores de sonido tiene mal configurado sos rangos de inputs", this);
			}
		}
	}
}
