using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones.Abstracts;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Conversaciones.Abstracts
{
	public abstract class StartConversacionsAtEmocionMaxValue<TEmocion> : StartConversacionAtEmocionMaxValue<TEmocion> where TEmocion : Emocion
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutarNoHired;

		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutarHired;

		protected override void OnStartingConversacion(out string conversacion)
		{
			if (Singleton<SMAGameplayController>.instance.IsHired(m_character.ID_UnicoString))
			{
				conversacion = m_conversationEjecutarHired;
			}
			else
			{
				conversacion = m_conversationEjecutarNoHired;
			}
		}
	}
}
