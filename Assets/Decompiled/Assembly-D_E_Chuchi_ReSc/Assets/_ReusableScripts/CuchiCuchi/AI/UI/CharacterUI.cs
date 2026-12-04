using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	public abstract class CharacterUI : CustomMonobehaviour
	{
		public Sexo sexo;

		private Character m_character;

		[SerializeField]
		[ReadOnlyUI]
		private Character m_current;

		public Character current => m_current;

		public void ChangeTo(Character character)
		{
			m_character = character;
		}

		protected virtual void LateUpdate()
		{
			if (m_character != m_current)
			{
				if (m_character == null)
				{
					Clear();
					return;
				}
				Clear();
				Change();
			}
		}

		private void Clear()
		{
			m_current = null;
			OnCleared();
		}

		private void Change()
		{
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_current = m_character;
			OnChanged();
		}

		protected virtual void OnCleared()
		{
		}

		protected virtual void OnChanged()
		{
		}
	}
}
