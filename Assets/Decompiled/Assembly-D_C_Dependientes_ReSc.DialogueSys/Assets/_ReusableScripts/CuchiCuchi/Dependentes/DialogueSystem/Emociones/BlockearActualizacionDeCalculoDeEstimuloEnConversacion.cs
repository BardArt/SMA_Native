using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones
{
	public sealed class BlockearActualizacionDeCalculoDeEstimuloEnConversacion : CustomUpdatedMonobehaviourBase, CalculoDeEstimuloEnFrame.IPuedeActualizarse
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_blockeando;

		private Character m_character;

		public bool blockeando => m_blockeando;

		bool CalculoDeEstimuloEnFrame.IPuedeActualizarse.puedeActualizarse
		{
			get
			{
				if (DialogueManager.IsConversationActive)
				{
					Transform currentActor = DialogueManager.CurrentActor;
					Transform currentConversant = DialogueManager.CurrentConversant;
					if ((currentConversant != null && currentConversant.IsChildOf(m_character.transform)) || (currentActor != null && currentActor.IsChildOf(m_character.transform)))
					{
						m_blockeando = true;
					}
					else
					{
						m_blockeando = false;
					}
				}
				else
				{
					m_blockeando = false;
				}
				return !m_blockeando;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}
	}
}
