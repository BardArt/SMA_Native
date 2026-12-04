using System;
using Assets;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandAllowPlayerInputsOnEntry : SequencerCommand
	{
		[Obsolete("", true)]
		private PauseInputsOnConversation m_playerInputs;

		private ModificadorDeBool m_puedeMoverseEnConversacion;

		private bool esperandoaJugador;

		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				PauseInputsOnConversation pauseInputsOnConversation = ((!parameterAsBool) ? base.Sequencer.Listener.GetComponentEnRoot<PauseInputsOnConversation>(includeInactive: true) : base.Sequencer.Speaker.GetComponentEnRoot<PauseInputsOnConversation>(includeInactive: true));
				if (pauseInputsOnConversation == null)
				{
					Debug.LogError("PauseInputsOnConversation no existe en objeto.", (!parameterAsBool) ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				m_puedeMoverseEnConversacion = pauseInputsOnConversation.puedeMoverseEnConversacionModificable.ObtenerModificadorNotNull(this);
				m_puedeMoverseEnConversacion.valor.valor = true;
				esperandoaJugador = true;
			}
			finally
			{
				if (!esperandoaJugador)
				{
					Stop();
				}
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
			m_puedeMoverseEnConversacion?.TryRemoverDeOwner();
			esperandoaJugador = false;
		}
	}
}
