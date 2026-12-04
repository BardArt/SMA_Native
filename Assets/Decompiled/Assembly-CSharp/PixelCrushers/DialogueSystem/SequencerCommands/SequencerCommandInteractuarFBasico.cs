using Assets;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandInteractuarFBasico : SequencerCommand
	{
		public void Start()
		{
			try
			{
				InteraccionesBasicasDeFemale componentEnCharacter = base.Sequencer.Speaker.GetComponentEnCharacter<InteraccionesBasicasDeFemale>();
				if (componentEnCharacter == null)
				{
					base.Sequencer.Listener.GetComponentEnCharacter<InteraccionesBasicasDeFemale>();
				}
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
						num = interaccionSegundariaName.GetInteractionID();
					}
					else
					{
						InteraccionPrimariaName interaccionPrimariaName = GetParameter(0, "None").ToEnum(InteraccionPrimariaName.None);
						if (interaccionPrimariaName != InteraccionPrimariaName.None)
						{
							num = interaccionPrimariaName.GetInteractionID();
						}
					}
				}
				bool parameterAsBool = GetParameterAsBool(1, defaultValue: true);
				if (num == 0)
				{
					Debug.LogWarning("no se reconoce interaccion con id: " + GetParameter(0, "None"));
				}
				if (!Interactuar(componentEnCharacter, num, parameterAsBool))
				{
					Debug.LogWarning("no se pudo interactuar con Id: " + GetParameter(0, "None"));
				}
			}
			finally
			{
				Stop();
			}
		}

		private bool Interactuar(InteraccionesBasicasDeFemale interacciones, int id, bool start)
		{
			if (!interacciones.TryObtenerSiEsValida(id, out Interaccion interaccion))
			{
				return false;
			}
			if (start)
			{
				float parameterAsFloat = GetParameterAsFloat(2, 10f);
				return interaccion.Ejecutar(int.MaxValue, parameterAsFloat, ControllerPrioridadConfig.interrumpir, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
			}
			interaccion.Detener();
			return true;
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
