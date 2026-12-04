using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia
{
	public class SimpleWallet : CustomMonobehaviour
	{
		[SerializeField]
		private StringKeyFloatValueDictionary m_wallet = new StringKeyFloatValueDictionary();

		[SerializeField]
		private List<CharacterWallet.Transacion> m_historial = new List<CharacterWallet.Transacion>();

		public event Action<string, float, string> onChanged;

		public float Current(string id)
		{
			return CharacterWallet.Current(id, m_wallet);
		}

		public void Change(string id, float value, string senderHumanRedableName)
		{
			CharacterWallet.Change(id, value, senderHumanRedableName, m_wallet, m_historial, this);
			if (value != 0f)
			{
				this.onChanged?.Invoke(id, value, senderHumanRedableName);
			}
		}
	}
}
