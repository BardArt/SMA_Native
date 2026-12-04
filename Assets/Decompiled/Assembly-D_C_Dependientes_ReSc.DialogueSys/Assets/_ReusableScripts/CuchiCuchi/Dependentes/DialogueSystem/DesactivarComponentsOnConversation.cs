using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[Obsolete("usar activables", true)]
	public class DesactivarComponentsOnConversation : OnConversationBase
	{
		public DesactivarComponentsOn desactivarComponentsOn = new DesactivarComponentsOn();

		private Character m_character;

		protected void Awake()
		{
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override void OnConversationComienza(Transform currentActor, Transform currentConversant)
		{
			desactivarComponentsOn.OnComienza();
		}

		protected override void OnConversationTermina(Transform currentActor, Transform currentConversant)
		{
			desactivarComponentsOn.OnTermina();
		}

		protected override Transform ObtenerCurrentActor()
		{
			return m_character.transform;
		}
	}
}
