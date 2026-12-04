using Assets;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandGoTo : SequencerCommand
	{
		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				Character character = ((!parameterAsBool) ? base.Sequencer.Listener.GetComponentEnRoot<Character>(includeInactive: true) : base.Sequencer.Speaker.GetComponentEnRoot<Character>(includeInactive: true));
				if (character == null)
				{
					Debug.LogError("Character no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				string parameter = GetParameter(1);
				bool parameterAsBool2 = GetParameterAsBool(2);
				GoToScenaManager instance = Singleton<GoToScenaManager>.instance;
				if (instance == null)
				{
					Debug.LogError("GoToScenaManager no existe.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				GoToScenaManager.GoTo goTo = instance.Obtener(parameter);
				if (goTo == null)
				{
					Debug.LogError("no existe GoTo con key " + parameter, parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				ICharacterNavegable componentEnRoot = character.GetComponentEnRoot<ICharacterNavegable>();
				if (Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.useLegacyGoTo || componentEnRoot == null)
				{
					instance.Apply(character, parameterAsBool2, goTo);
				}
				else
				{
					instance.NavTo(componentEnRoot, parameterAsBool2, goTo, 1f, 1f, OnlyStrafe: false);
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
