using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct IKPassEventData
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_index;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_esUltimo;

		public int index => m_index;

		public bool esUltimo => m_esUltimo;

		public IKPassEventData(int Index, bool EsUltimo)
		{
			m_index = Index;
			m_esUltimo = EsUltimo;
		}
	}
}
