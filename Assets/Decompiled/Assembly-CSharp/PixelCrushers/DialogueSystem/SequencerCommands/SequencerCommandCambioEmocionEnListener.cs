using System.Collections.Generic;
using Assets;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandCambioEmocionEnListener : SequencerCommand
	{
		private List<(ReaccionHumana, float)> m_Temp = new List<(ReaccionHumana, float)>();

		public void Start()
		{
			try
			{
				FemaleChar componentEnRoot = base.Sequencer.Listener.GetComponentEnRoot<FemaleChar>();
				float parameterAsFloat = GetParameterAsFloat(0, 0f);
				if (parameterAsFloat != 0f)
				{
					Personalidad.TipoDeRespuestaDeDialogoDePlayer tipoDeRespuestaDeDialogoDePlayer = GetParameter(1, "None").ToEnum(Personalidad.TipoDeRespuestaDeDialogoDePlayer.None);
					if (tipoDeRespuestaDeDialogoDePlayer == Personalidad.TipoDeRespuestaDeDialogoDePlayer.None)
					{
						Debug.LogWarning("no se reconoce TipoDeRespuestaDeDialogo " + GetParameter(1, "None"));
						return;
					}
					float parameterAsFloat2 = GetParameterAsFloat(2, 0f);
					ReaccionHumana reaccion = GetParameter(3, "None").ToEnum(ReaccionHumana.None);
					float parameterAsFloat3 = GetParameterAsFloat(4, 0f);
					ReaccionHumana item = GetParameter(5, "None").ToEnum(ReaccionHumana.None);
					float parameterAsFloat4 = GetParameterAsFloat(6, 0f);
					ReaccionHumana item2 = GetParameter(7, "None").ToEnum(ReaccionHumana.None);
					m_Temp.Add((item, parameterAsFloat3));
					m_Temp.Add((item2, parameterAsFloat4));
					SequencerCommandCambioEmocion.Calcular(componentEnRoot, tipoDeRespuestaDeDialogoDePlayer, parameterAsFloat, reaccion, parameterAsFloat2, m_Temp);
				}
			}
			finally
			{
				m_Temp.Clear();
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
