using Assets;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandCambioEmocionEnListenerDirecto : SequencerCommand
	{
		public void Start()
		{
			try
			{
				EmocionesFemeninas componentEnCharacter = base.Sequencer.Listener.GetComponentEnCharacter<EmocionesFemeninas>();
				if (componentEnCharacter == null)
				{
					Debug.LogWarning("no se encontraron emociones humanas en " + base.Sequencer.Listener.name);
					return;
				}
				if (componentEnCharacter.GetComponentEnCharacter<Personalidad>() == null)
				{
					Debug.LogWarning("no se encontro Personalidad en " + base.Sequencer.Listener.name);
					return;
				}
				float parameterAsFloat = GetParameterAsFloat(0, 0f);
				if (parameterAsFloat != 0f)
				{
					ReaccionHumana reaccionHumana = GetParameter(1, "None").ToEnum(ReaccionHumana.None);
					if (reaccionHumana == ReaccionHumana.None)
					{
						Debug.LogWarning("no se reconoce ReaccionHumana " + GetParameter(1, "None"));
					}
					else
					{
						ChangeValue(componentEnCharacter, reaccionHumana, parameterAsFloat);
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
