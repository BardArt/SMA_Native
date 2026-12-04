using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	public class MesitaParaHerramientasConSlots : CustomMonobehaviour
	{
		public Transform slot0;

		public Transform slot1;

		public Transform slot2;

		public Transform slot3;

		public Transform slot4;

		public Transform slot5;

		private int m_nextSlot;

		private Dictionary<GameObject, int> m_SlotDe = new Dictionary<GameObject, int>();

		public int GetNextSlotIndex()
		{
			int nextSlot = m_nextSlot;
			m_nextSlot++;
			return nextSlot;
		}

		public Transform GetNextSlot()
		{
			return GetSlot(GetNextSlotIndex());
		}

		public void SetSlot(int index, GameObject go)
		{
			m_SlotDe.AddOrReplase(go, index);
		}

		public int GetSlotIndex(GameObject go)
		{
			if (!m_SlotDe.TryGetValue(go, out var value))
			{
				value = m_nextSlot;
				m_nextSlot++;
				m_SlotDe.Add(go, value);
			}
			return value;
		}

		public Transform GetSlot(int index)
		{
			return index switch
			{
				0 => slot0, 
				1 => slot1, 
				2 => slot2, 
				3 => slot3, 
				4 => slot4, 
				5 => slot5, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public Transform GetSlot(GameObject go)
		{
			int slotIndex = GetSlotIndex(go);
			return GetSlot(slotIndex);
		}
	}
}
