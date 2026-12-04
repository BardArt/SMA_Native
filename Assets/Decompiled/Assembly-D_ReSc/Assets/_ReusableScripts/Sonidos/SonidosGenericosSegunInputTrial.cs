using System;
using System.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public class SonidosGenericosSegunInputTrial : CustomMonobehaviour, ISonidosSegunInput
	{
		public ReproductorDeSonidosUnaVezGenerico altos;

		public ReproductorDeSonidosUnaVezGenerico medios;

		public ReproductorDeSonidosUnaVezGenerico bajos;

		public SonidoProductor productor;

		public bool debugLog;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (altos == null)
			{
				throw new ArgumentNullException("altos", "altos null reference.");
			}
			if (medios == null)
			{
				throw new ArgumentNullException("medios", "suaves null reference.");
			}
			if (bajos == null)
			{
				throw new ArgumentNullException("bajos", "bajos null reference.");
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
				return;
			}
			ReproductorDeSonidosUnaVezGenerico reproductorDeSonidosUnaVezGenerico;
			if (MathfExtension.EnRango(input, altos.config.minInput, altos.config.maxInput))
			{
				reproductorDeSonidosUnaVezGenerico = altos;
			}
			else if (MathfExtension.EnRango(input, medios.config.minInput, medios.config.maxInput))
			{
				reproductorDeSonidosUnaVezGenerico = medios;
			}
			else
			{
				if (!MathfExtension.EnRango(input, bajos.config.minInput, bajos.config.maxInput))
				{
					Debug.LogError("Reproductores de sonido tiene mal configurado sos rangos de inputs", this);
					return;
				}
				reproductorDeSonidosUnaVezGenerico = bajos;
			}
			reproductorDeSonidosUnaVezGenerico.RegistrarPedido(productor, productor.transform.position, input);
			if (debugLog)
			{
				Debug.Log("Se uso reproducotor: " + reproductorDeSonidosUnaVezGenerico.name + " para input: " + input, reproductorDeSonidosUnaVezGenerico);
			}
		}
	}
}
