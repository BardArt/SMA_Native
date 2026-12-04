using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class BufferDeMaxValue
	{
		[ReadOnlyUI]
		[SerializeField]
		private List<ForcedUpdateId> m_buffer = new List<ForcedUpdateId>();

		[NonSerialized]
		private HashSetList<IBufferDeMaxValueListiner> m_listiners = new HashSetList<IBufferDeMaxValueListiner>();

		[NonSerialized]
		private List<(ForcedUpdateId, IList<IBufferDeMaxValueListiner>)> m_enQueue = new List<(ForcedUpdateId, IList<IBufferDeMaxValueListiner>)>();

		private HashSet<IBufferDeMaxValueListiner> m_llamados = new HashSet<IBufferDeMaxValueListiner>();

		public void Add(IBufferDeMaxValueListiner listiner)
		{
			if (listiner != null && !m_listiners.Add(listiner))
			{
				Debug.LogError("Tratando de añadir listiner repetido: " + listiner.name);
			}
		}

		public void Remove(IBufferDeMaxValueListiner listiner)
		{
			if (listiner != null)
			{
				m_listiners.Remove(listiner);
			}
		}

		public void DoUpdate()
		{
			try
			{
				for (int num = m_enQueue.Count - 1; num >= 0; num--)
				{
					IList<IBufferDeMaxValueListiner> item = m_enQueue[num].Item2;
					for (int num2 = item.Count - 1; num2 >= 0; num2--)
					{
						IBufferDeMaxValueListiner bufferDeMaxValueListiner = item[num2];
						if (bufferDeMaxValueListiner == null || !m_listiners.Contains(bufferDeMaxValueListiner))
						{
							item.RemoveAt(num2);
						}
						else if (m_llamados.Add(bufferDeMaxValueListiner) && bufferDeMaxValueListiner.OnMaxValue())
						{
							item.RemoveAt(num2);
						}
					}
					if (item.Count == 0)
					{
						m_enQueue.RemoveAt(num);
						m_buffer.RemoveAt(num);
					}
				}
			}
			finally
			{
				if (m_llamados.Count > 0)
				{
					m_llamados.Clear();
				}
			}
		}

		public void OnMaxValue()
		{
			ForcedUpdateId current = ForcedUpdateId.current;
			if (m_buffer.Contains(current))
			{
				Debug.LogError("Max value: Id Repetida");
				return;
			}
			m_buffer.Insert(0, current);
			(ForcedUpdateId, IList<IBufferDeMaxValueListiner>) item = (current, m_listiners.ToList());
			m_enQueue.Insert(0, item);
			for (int i = 0; i < item.Item2.Count; i++)
			{
				item.Item2[i]?.OnEnqueue();
			}
		}
	}
}
