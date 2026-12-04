using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.IU.Runtime
{
	public class InputHintsCollection : Singleton<InputHintsCollection>
	{
		[Serializable]
		public class InputHint
		{
			public string id;

			public GameObject hintUI;
		}

		[SerializeField]
		private InputHint[] m_InputHints;

		private Dictionary<string, InputHint> m_InputHintsDic;

		protected override void Awaking()
		{
			base.Awaking();
			InputHint[] inputHints = m_InputHints;
			for (int i = 0; i < inputHints.Length; i++)
			{
				inputHints[i]?.hintUI?.SetActive(value: false);
			}
			m_InputHintsDic = m_InputHints.ToDictionary((InputHint par) => par.id);
		}

		public void Show(string id)
		{
			if (m_InputHintsDic.TryGetValue(id, out var value))
			{
				value?.hintUI?.SetActive(value: true);
			}
		}

		public void Hide(string id)
		{
			if (m_InputHintsDic.TryGetValue(id, out var value))
			{
				value?.hintUI?.SetActive(value: false);
			}
		}
	}
}
