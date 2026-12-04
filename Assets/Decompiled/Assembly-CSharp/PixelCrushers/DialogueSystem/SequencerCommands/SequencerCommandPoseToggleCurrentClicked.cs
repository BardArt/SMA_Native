using Assets;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandPoseToggleCurrentClicked : SequencerCommand
	{
		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				Character por = ((!parameterAsBool) ? base.Sequencer.Speaker.GetComponentEnRoot<Character>(includeInactive: true) : base.Sequencer.Listener.GetComponentEnRoot<Character>(includeInactive: true));
				bool flag = DialogueLua.GetVariable("SELECTED_POSE_FORZAR_EJECUTADO").AsBool || GetParameterAsBool(1);
				int asInt = DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt;
				bool asBool = DialogueLua.GetVariable("SELECTED_POSE_TRY_USAR_TRANSICION").AsBool;
				ICambioDePoseRegistrador cambioDePoseRegistrador = (parameterAsBool ? ((!flag) ? ((ICambioDePoseRegistrador)base.Sequencer.Speaker.GetComponentEnRoot<PeticionEstadoDeInteraccionesConAI>(includeInactive: true)) : ((ICambioDePoseRegistrador)base.Sequencer.Speaker.GetComponentEnRoot<CambiarEstadoDeInteraccionesConAI>(includeInactive: true))) : ((!flag) ? ((ICambioDePoseRegistrador)base.Sequencer.Listener.GetComponentEnRoot<PeticionEstadoDeInteraccionesConAI>(includeInactive: true)) : ((ICambioDePoseRegistrador)base.Sequencer.Listener.GetComponentEnRoot<CambiarEstadoDeInteraccionesConAI>(includeInactive: true))));
				if (cambioDePoseRegistrador == null)
				{
					Debug.LogError("ICambioDePoseRegistrador no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				cambioDePoseRegistrador.IDFlag = asInt;
				cambioDePoseRegistrador.RegistrarToggle(por, unaSolaVez: true, flag ? ParteQuePuedeEstimular.manos : ParteQuePuedeEstimular.boca, flag || DialogueLua.GetVariable("SELECTED_POSE_PUEDE_EJECUTARSE").AsBool, ejecutarAnimacionForzando: false, null, CambiaPoseActual: true, asBool);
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
