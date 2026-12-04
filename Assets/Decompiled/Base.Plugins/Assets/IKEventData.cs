using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct IKEventData
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_ID;

		[ReadOnlyUI]
		[SerializeField]
		private int m_layer;

		[ReadOnlyUI]
		[SerializeField]
		private int m_IndexEnLayer;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_EsUltimoDeLayer;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_EsUltimoLayer;

		public int id => m_ID;

		public int layer => m_layer;

		public int indexEnLayer => m_IndexEnLayer;

		public bool esUltimoDeLayer => m_EsUltimoDeLayer;

		public bool esUltimoLayer => m_EsUltimoLayer;

		public IKEventData(int Id, int Llayer, int IndexEnLayer, bool EsUltimoDeLayer, bool EsUltimoLayer)
		{
			m_ID = Id;
			m_EsUltimoDeLayer = EsUltimoDeLayer;
			m_layer = Llayer;
			m_EsUltimoLayer = EsUltimoLayer;
			m_IndexEnLayer = IndexEnLayer;
		}
	}
}
