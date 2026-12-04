using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones
{
	[RequireComponent(typeof(ReductorDeEmocionValueEnMaxEmocionValue))]
	public class BlockearReduccionDeEmocionMaxValueEnConversacion : CustomMonobehaviour
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_blockeando;

		private Character m_character;

		private ReductorDeEmocionValueEnMaxEmocionValue m_reductor;

		private ModificadorDeBool m_puedeReducir;

		private bool conversando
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
				return m_blockeando;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reductor = GetComponent<ReductorDeEmocionValueEnMaxEmocionValue>();
			if (m_reductor == null)
			{
				throw new ArgumentNullException("m_reductor", "m_reductor null reference.");
			}
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_reductor.chekeandoSiPuedeReducir += M_reductor_checking;
			m_puedeReducir = m_reductor.puedeReducirValue.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_reductor)
			{
				m_reductor.chekeandoSiPuedeReducir -= M_reductor_checking;
			}
			m_puedeReducir?.TryRemoverDeOwner();
		}

		private void M_reductor_checking(object obj)
		{
			m_puedeReducir.valor.valor = !conversando;
		}
	}
}
