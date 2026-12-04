using System;
using System.Collections.Generic;
using Assets;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandCambioEmocion : SequencerCommand
	{
		private List<(ReaccionHumana, float)> m_Temp = new List<(ReaccionHumana, float)>();

		public void Start()
		{
			try
			{
				Character character = ((!GetParameterAsBool(0, defaultValue: true)) ? base.Sequencer.Speaker.GetComponentEnRoot<Character>() : base.Sequencer.Listener.GetComponentEnRoot<Character>());
				bool parameterAsBool = GetParameterAsBool(1);
				float parameterAsFloat = GetParameterAsFloat(2, 0f);
				if (parameterAsFloat != 0f)
				{
					Personalidad.TipoDeRespuestaDeDialogoDePlayer tipoDeRespuestaDeDialogoDePlayer = GetParameter(3, "None").ToEnum(Personalidad.TipoDeRespuestaDeDialogoDePlayer.None);
					if (tipoDeRespuestaDeDialogoDePlayer == Personalidad.TipoDeRespuestaDeDialogoDePlayer.None)
					{
						Debug.LogWarning("no se reconoce TipoDeRespuestaDeDialogo " + GetParameter(3, "None"));
						return;
					}
					float parameterAsFloat2 = GetParameterAsFloat(4, 0f);
					ReaccionHumana reaccion = GetParameter(5, "None").ToEnum(ReaccionHumana.None);
					float parameterAsFloat3 = GetParameterAsFloat(6, 0f);
					ReaccionHumana item = GetParameter(7, "None").ToEnum(ReaccionHumana.None);
					float parameterAsFloat4 = GetParameterAsFloat(8, 0f);
					ReaccionHumana item2 = GetParameter(9, "None").ToEnum(ReaccionHumana.None);
					m_Temp.Add((item, parameterAsFloat3));
					m_Temp.Add((item2, parameterAsFloat4));
					Calcular(character, tipoDeRespuestaDeDialogoDePlayer, parameterAsFloat, reaccion, parameterAsFloat2, m_Temp, parameterAsBool);
				}
			}
			finally
			{
				m_Temp.Clear();
				Stop();
			}
		}

		public static void Calcular(Character character, Personalidad.TipoDeRespuestaDeDialogoDePlayer tipoDeRespuesta, float puntajeDeRespuesta, ReaccionHumana reaccion, float aumento, List<(ReaccionHumana, float)> overflows, bool autoGestuar = false)
		{
			EmocionesFemeninasBase componentEnCharacter = character.GetComponentEnCharacter<EmocionesFemeninasBase>();
			if (componentEnCharacter == null)
			{
				Debug.LogWarning("no se encontraron emociones humanas en " + character.name);
				return;
			}
			Personalidad componentEnCharacter2 = componentEnCharacter.GetComponentEnCharacter<Personalidad>();
			if (componentEnCharacter2 == null)
			{
				Debug.LogWarning("no se encontro Personalidad en " + character.name);
				return;
			}
			float overFlowMod;
			float num = componentEnCharacter2.CalcularModificadorDeRespuesta(out overFlowMod, tipoDeRespuesta, puntajeDeRespuesta);
			if (!autoGestuar)
			{
				ChangeValue(componentEnCharacter, reaccion, aumento * num);
			}
			else
			{
				ChangeValueAutoReacc(character, componentEnCharacter, reaccion, aumento * num);
			}
			if (!(overFlowMod >= 1f))
			{
				return;
			}
			overFlowMod -= 1f;
			for (int i = 0; i < overflows.Count; i++)
			{
				if (!autoGestuar)
				{
					ChangeValue(componentEnCharacter, overflows[i].Item1, overflows[i].Item2 * overFlowMod);
				}
				else
				{
					ChangeValueAutoReacc(character, componentEnCharacter, overflows[i].Item1, overflows[i].Item2 * overFlowMod);
				}
			}
		}

		public static void ChangeValue(EmocionesFemeninasBase emos, ReaccionHumana reaccion, float valor)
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

		public static void ChangeValueAutoReacc(Character femaleChar, EmocionesFemeninasBase emos, ReaccionHumana reaccion, float valor)
		{
			if (reaccion == ReaccionHumana.None || valor == 0f)
			{
				return;
			}
			Emocion emocion = emos.ObtenerEmocion(reaccion);
			if (emocion == null)
			{
				return;
			}
			if (valor < 0f)
			{
				emocion.ReduceValueNextUpdate(0f - valor);
			}
			else
			{
				emocion.IncreaseValueNextUpdate(valor);
			}
			if (!(femaleChar == null))
			{
				float num = Mathf.InverseLerp(0f, 10f, valor).OutPow(2f);
				float weightHead = Mathf.Clamp01(num.Random(0.75f));
				float weightHombros = Mathf.Clamp01(num.Random(0.75f));
				float num2 = Mathf.Lerp(3f, 10f, num);
				switch (reaccion)
				{
				case ReaccionHumana.concentToHero:
				case ReaccionHumana.placer:
				case ReaccionHumana.arousal:
				case ReaccionHumana.alegria:
				case ReaccionHumana.felicidad:
				case ReaccionHumana.desHielo:
					SequencerCommandSonrreir.Gestuar(femaleChar, num, weightHead, weightHombros, num2);
					break;
				case ReaccionHumana.dolor:
				case ReaccionHumana.tristeza:
					SequencerCommandSufrir.Gestuar(femaleChar, num, weightHead, weightHombros, num2 * 1.5f);
					break;
				case ReaccionHumana.rabia:
					SequencerCommandEnojar.Gestuar(femaleChar, num, weightHead, weightHombros, num2 * 2f);
					break;
				case ReaccionHumana.miedo:
					SequencerCommandAsustar.Gestuar(femaleChar, num, weightHead, weightHombros, num2 * 2f);
					break;
				default:
					throw new ArgumentOutOfRangeException(reaccion.ToString());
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
