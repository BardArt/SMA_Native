using Assets;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandStopInteraccionesPrimarias : SequencerCommand
	{
		public void Start()
		{
			try
			{
				IInteraccionesDeCharacter interaccionesDeCharacter = ((!GetParameterAsBool(0, defaultValue: true)) ? base.Sequencer.Listener.GetComponentEnCharacter<IInteraccionesDeCharacter>() : base.Sequencer.Speaker.GetComponentEnCharacter<IInteraccionesDeCharacter>());
				if (interaccionesDeCharacter == null)
				{
					Debug.LogWarning("no se encontro InteraccionesBasicasDeFemale");
					return;
				}
				foreach (InteraccionDeCharacter interaccionesPrimariasBasis in interaccionesDeCharacter.interaccionesPrimariasBases)
				{
					if (interaccionesPrimariasBasis.instancia.ejecutandose || interaccionesPrimariasBasis.instancia.algunaEstaEjecutandose)
					{
						interaccionesPrimariasBasis.instancia.Detener();
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
