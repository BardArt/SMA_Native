using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class ResetHandInteractionPoseOnConversation : OnConversationBase
	{
		private Character m_character;

		private HandControllerV2 controller;

		[NonSerialized]
		private float m_t = float.MaxValue;

		protected void Awake()
		{
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			controller = GetComponentInChildren<HandControllerV2>();
			if (controller == null)
			{
				throw new ArgumentNullException("controller", "controller null reference.");
			}
		}

		protected override Transform ObtenerCurrentActor()
		{
			return m_character.transform;
		}

		protected override void OnConversationComienza(Transform currentActor, Transform currentConversant)
		{
			m_t = 0f;
		}

		protected override void OnConversationTermina(Transform currentActor, Transform currentConversant)
		{
			m_t = 0f;
		}

		private void Update()
		{
			if (!controller.enabled)
			{
				m_t = float.MaxValue;
			}
			else if (!(m_t > 1f))
			{
				Vector2 b = new Vector2(0.5f, 0.6f);
				Vector2 b2;
				float b3;
				if (base.enConversacion)
				{
					b2 = new Vector2(1f, 0f);
					b3 = controller.handCameraController.depthPositionContainer.minDepth;
				}
				else
				{
					b2 = controller.GetCurrentInitialViewPosition();
					b3 = 0f;
				}
				m_t += Time.deltaTime;
				controller.handCameraController.viewPortPositionContainer.viewportPosition = Vector2.Lerp(controller.handCameraController.viewPortPositionContainer.viewportPosition, b2, m_t);
				controller.handCameraController.viewPortPositionContainer.viewportLookAtPosition = Vector2.Lerp(controller.handCameraController.viewPortPositionContainer.viewportLookAtPosition, b, m_t);
				controller.handCameraController.depthPositionContainer.depthPosition = Mathf.Lerp(controller.handCameraController.depthPositionContainer.depthPosition, b3, m_t);
			}
		}
	}
}
