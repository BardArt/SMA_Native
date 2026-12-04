using Assets;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandCambioEmocionDirecto : SequencerCommand
	{
		public void Start()
		{
			try
			{
				Character character = ((!GetParameterAsBool(0, defaultValue: true)) ? base.Sequencer.Speaker.GetComponentEnRoot<Character>() : base.Sequencer.Listener.GetComponentEnRoot<Character>());
				EmocionesFemeninas componentInChildren = character.GetComponentInChildren<EmocionesFemeninas>();
				if (componentInChildren == null)
				{
					Debug.LogWarning("no se encontraron emociones humanas en " + character.name, character);
					return;
				}
				if (character.GetComponentInChildren<Personalidad>() == null)
				{
					Debug.LogWarning("no se encontro Personalidad en " + character.name, character);
					return;
				}
				float parameterAsFloat = GetParameterAsFloat(1, 0f);
				if (parameterAsFloat != 0f)
				{
					ReaccionHumana reaccionHumana = GetParameter(2, "None").ToEnum(ReaccionHumana.None);
					if (reaccionHumana == ReaccionHumana.None)
					{
						Debug.LogWarning("no se reconoce ReaccionHumana " + GetParameter(2, "None"));
					}
					else
					{
						ChangeValue(componentInChildren, reaccionHumana, parameterAsFloat);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		private void ChangeValue(EmocionesFemeninas emos, ReaccionHumana reaccion, float valor)
		{
			if (reaccion == ReaccionHumana.None || valor == 0f)
			{
				return;
			}
			Emocion emocion = emos.ObtenerEmocion(reaccion);
			if (!(emocion == null))
			{
				if (valor < 0f)
				{
					emocion.ReduceValueNextUpdate(0f - valor);
				}
				else
				{
					emocion.IncreaseValueNextUpdate(valor);
				}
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
