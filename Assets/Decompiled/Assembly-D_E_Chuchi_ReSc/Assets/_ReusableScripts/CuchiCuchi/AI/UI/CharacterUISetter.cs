using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	public class CharacterUISetter : MonoBehaviour
	{
		public delegate void OnChangeToHandler(Character current);

		private List<CharacterUI> m_UIs = new List<CharacterUI>();

		private Character m_currentFem;

		private Character m_currentMale;

		private Guid m_currentFemID;

		private Guid m_currentMaleID;

		public Character currentFem => m_currentFem;

		public event OnChangeToHandler OnChangeToFem;

		public event OnChangeToHandler OnChangeToMale;

		protected void Awake()
		{
			GetComponentsInChildren(m_UIs);
		}

		private void Update()
		{
			Character current = TargetChar.current;
			Character current2 = MainChar.current;
			if (m_currentFem != current || m_currentFemID != (current?.ID_Unico).GetValueOrDefault())
			{
				for (int i = 0; i < m_UIs.Count; i++)
				{
					CharacterUI characterUI = m_UIs[i];
					if (characterUI.sexo == Sexo.femenino)
					{
						characterUI.ChangeTo(current);
					}
				}
				m_currentFem = current;
				m_currentFemID = (current?.ID_Unico).GetValueOrDefault();
				this.OnChangeToFem?.Invoke(m_currentFem);
			}
			if (!(m_currentMale != current2) && !(m_currentMaleID != (current2?.ID_Unico).GetValueOrDefault()))
			{
				return;
			}
			for (int j = 0; j < m_UIs.Count; j++)
			{
				CharacterUI characterUI2 = m_UIs[j];
				if (characterUI2.sexo == Sexo.masculino)
				{
					characterUI2.ChangeTo(current2);
				}
			}
			m_currentMale = current2;
			m_currentMaleID = (current2?.ID_Unico).GetValueOrDefault();
			this.OnChangeToMale?.Invoke(m_currentFem);
		}
	}
}
