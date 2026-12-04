using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones.Abstracts;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones
{
	public class StartConversacionAtDecepcionMaxValue : StartConversacionAtEmocionMaxValue<Decepcion>
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutar;

		protected override void OnStartingConversacion(out string conversacion)
		{
			conversacion = m_conversationEjecutar;
		}
	}
}
