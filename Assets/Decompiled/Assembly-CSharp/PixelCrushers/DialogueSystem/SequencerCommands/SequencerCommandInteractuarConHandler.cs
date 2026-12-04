using Assets;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandInteractuarConHandler : SequencerCommand
	{
		public void Start()
		{
			try
			{
				InteraccionesBasicasDeFemale componentEnCharacter = base.Sequencer.Speaker.GetComponentEnCharacter<InteraccionesBasicasDeFemale>();
				if (componentEnCharacter == null)
				{
					Debug.LogWarning("no se encontro InteraccionesBasicasDeFemale");
					return;
				}
				int num = GetParameterAsInt(0);
				if (num == 0)
				{
					InteraccionSegundariaName interaccionSegundariaName = GetParameter(0, "None").ToEnum(InteraccionSegundariaName.None);
					if (interaccionSegundariaName != InteraccionSegundariaName.None)
					{
						num = (int)interaccionSegundariaName;
					}
					else
					{
						InteraccionPrimariaName interaccionPrimariaName = GetParameter(0, "None").ToEnum(InteraccionPrimariaName.None);
						if (interaccionPrimariaName != InteraccionPrimariaName.None)
						{
							num = (int)interaccionPrimariaName;
						}
					}
				}
				if (num == 0)
				{
					Debug.LogWarning("no se reconoce interaccion con id: " + GetParameterAsInt(0));
				}
				if (!Interactuar(componentEnCharacter, num))
				{
					Debug.LogWarning("no se pudo interactuar con Id: " + GetParameterAsInt(0));
				}
			}
			finally
			{
				Stop();
			}
		}

		private bool Interactuar(InteraccionesBasicasDeFemale interacciones, int id)
		{
			if (!interacciones.TryObtenerSiEsValida(id, out Interaccion interaccion))
			{
				return false;
			}
			return interaccion.EjecutarConHandler();
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
