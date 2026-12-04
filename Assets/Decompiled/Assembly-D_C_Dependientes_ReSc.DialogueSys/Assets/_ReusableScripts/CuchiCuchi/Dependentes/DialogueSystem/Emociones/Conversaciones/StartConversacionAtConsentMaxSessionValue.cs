using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones.Abstracts;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones
{
	public class StartConversacionAtConsentMaxSessionValue : StartConversacionPorBufferOnMax
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutar;

		protected override void OnStartingConversacion(out string conversacion)
		{
			conversacion = m_conversationEjecutar;
		}

		protected override BufferDeMaxValue InitBuffer()
		{
			return m_character.GetComponentInChildren<ConsentPorInteraciones>()?.maxValueBuffer;
		}
	}
}
