using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Consolidaciones
{
	[Serializable]
	public class ConsolidacionDeItemsDeLista
	{
		[SerializeField]
		private List<ItemConsolidador> m_consolidaciones = new List<ItemConsolidador>();

		[NonSerialized]
		private List<UnityEngine.Object> m_temp2 = new List<UnityEngine.Object>();

		[NonSerialized]
		private List<IItemConsolidable> m_temp = new List<IItemConsolidable>();

		public void Destruir()
		{
			m_consolidaciones.Clear();
		}

		public void Consolidar(UnityEngine.Object contexto, params UnityEngine.Object[] items)
		{
			try
			{
				LoadTempList(items);
				Consolidar(m_temp2, contexto);
			}
			finally
			{
				m_temp2.Clear();
			}
		}

		public void Consolidar(UnityEngine.Object item, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(item);
				Consolidar(m_temp2, contexto);
			}
			finally
			{
				m_temp2.Clear();
			}
		}

		public bool Verificar(UnityEngine.Object item, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(item);
				return Verificar(m_temp2, contexto);
			}
			finally
			{
				m_temp2.Clear();
			}
		}

		public bool Verificar(UnityEngine.Object contexto, params UnityEngine.Object[] items)
		{
			try
			{
				LoadTempList(items);
				return Verificar(m_temp2, contexto);
			}
			finally
			{
				m_temp2.Clear();
			}
		}

		public void Consolidar(IReadOnlyList<UnityEngine.Object> items, UnityEngine.Object contexto)
		{
			if (!VerificarItems(items, contexto))
			{
				Debug.LogError("Items Fallaron Consolidacion, no se puede consolidar, hasta no corregir los errores", contexto);
				return;
			}
			m_consolidaciones.Clear();
			for (int i = 0; i < items.Count; i++)
			{
				UnityEngine.Object obj = items[i];
				if (obj == null)
				{
					m_consolidaciones.Clear();
					Debug.LogError("Error consolidando, uno de los items es nullo", contexto);
					return;
				}
				m_consolidaciones.Add(new ItemConsolidador(i, obj));
			}
			Debug.Log("Consolidacion exitosa");
		}

		public bool Verificar(IReadOnlyList<UnityEngine.Object> items, UnityEngine.Object contexto)
		{
			bool flag = true;
			if (items.Count != m_consolidaciones.Count)
			{
				Debug.LogError("Items Fallaron Consolidacion, cantidad de items no concuerda", contexto);
				flag = false;
			}
			return VerificarItems(items, contexto) && flag;
		}

		private bool VerificarItems(IReadOnlyList<UnityEngine.Object> items, UnityEngine.Object contexto)
		{
			bool result = true;
			int num = Mathf.Min(items.Count, m_consolidaciones.Count);
			for (int i = 0; i < num; i++)
			{
				ItemConsolidador itemConsolidador = m_consolidaciones[i];
				UnityEngine.Object obj = items[i];
				if (obj == null)
				{
					result = false;
					Debug.LogError("Items Fallaron Consolidacion: item en index: " + i + " es nulo. deberia ser: " + itemConsolidador.consolidableID, contexto);
					continue;
				}
				string text = obj.Ruta();
				if (text != itemConsolidador.consolidableID)
				{
					result = false;
					Debug.LogError("Items Fallaron Consolidacion: item en index: " + i + " no coincide en id (" + text + "). deberia ser: " + itemConsolidador.consolidableID, contexto);
				}
			}
			return result;
		}

		public void Consolidar(IReadOnlyList<IItemConsolidable> items, UnityEngine.Object contexto)
		{
			if (!VerificarItems(items, contexto))
			{
				Debug.LogError("Items Fallaron Consolidacion, no se puede consolidar, hasta no corregir los errores", contexto);
				return;
			}
			m_consolidaciones.Clear();
			for (int i = 0; i < items.Count; i++)
			{
				IItemConsolidable itemConsolidable = items[i];
				if (itemConsolidable == null)
				{
					m_consolidaciones.Clear();
					Debug.LogError("Error consolidando, uno de los items es nullo", contexto);
					return;
				}
				m_consolidaciones.Add(new ItemConsolidador(i, itemConsolidable));
			}
			Debug.Log("Consolidacion exitosa", contexto);
		}

		public bool Verificar(IReadOnlyList<IItemConsolidable> items, UnityEngine.Object contexto)
		{
			bool flag = true;
			if (items.Count != m_consolidaciones.Count)
			{
				Debug.LogError("Items Fallaron Consolidacion, cantidad de items no concuerda", contexto);
				flag = false;
			}
			return VerificarItems(items, contexto) && flag;
		}

		private bool VerificarItems(IReadOnlyList<IItemConsolidable> items, UnityEngine.Object contexto)
		{
			bool result = true;
			int num = Mathf.Min(items.Count, m_consolidaciones.Count);
			for (int i = 0; i < num; i++)
			{
				ItemConsolidador itemConsolidador = m_consolidaciones[i];
				IItemConsolidable itemConsolidable = items[i];
				if (itemConsolidable == null)
				{
					result = false;
					Debug.LogError("Items Fallaron Consolidacion: item en index: " + i + " es nulo. deberia ser: " + itemConsolidador.consolidableID, contexto);
				}
				else if (itemConsolidable.consolidableID != itemConsolidador.consolidableID)
				{
					result = false;
					Debug.LogError("Items Fallaron Consolidacion: item en index: " + i + " no coincide en nombre ni en id. deberia ser: " + itemConsolidador.consolidableID, contexto);
				}
			}
			return result;
		}

		public void Consolidar(IItemsConsolidables items, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(items);
				Consolidar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public bool Verificar(IItemsConsolidables items, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(items);
				return Verificar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public void Consolidar(IReadOnlyList<IItemsConsolidables> items, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(items);
				Consolidar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public bool Verificar(IReadOnlyList<IItemsConsolidables> items, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(items);
				return Verificar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public void Consolidar(IItemConsolidable item, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(item);
				Consolidar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public void Consolidar(UnityEngine.Object contexto, params IItemConsolidable[] items)
		{
			try
			{
				LoadTempList(items);
				Consolidar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public bool Verificar(IItemConsolidable item, UnityEngine.Object contexto)
		{
			try
			{
				LoadTempList(item);
				return Verificar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public bool Verificar(UnityEngine.Object contexto, params IItemConsolidable[] items)
		{
			try
			{
				LoadTempList(items);
				return Verificar(m_temp, contexto);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		private void LoadTempList(IReadOnlyList<IItemsConsolidables> items)
		{
			if (m_temp.Count > 0)
			{
				m_temp.Clear();
			}
			for (int i = 0; i < items.Count; i++)
			{
				IItemsConsolidables itemsConsolidables = items[i];
				for (int j = 0; j < itemsConsolidables.items.Count; j++)
				{
					m_temp.Add(itemsConsolidables.items[j]);
				}
			}
		}

		private void LoadTempList(params UnityEngine.Object[] items)
		{
			if (m_temp2.Count > 0)
			{
				m_temp2.Clear();
			}
			m_temp2.AddRange(items);
		}

		private void LoadTempList(UnityEngine.Object item)
		{
			if (m_temp2.Count > 0)
			{
				m_temp2.Clear();
			}
			m_temp2.Add(item);
		}

		private void LoadTempList(IItemConsolidable item)
		{
			if (m_temp.Count > 0)
			{
				m_temp.Clear();
			}
			m_temp.Add(item);
		}

		private void LoadTempList(params IItemConsolidable[] items)
		{
			if (m_temp.Count > 0)
			{
				m_temp.Clear();
			}
			m_temp.AddRange(items);
		}

		private void LoadTempList(IItemsConsolidables items)
		{
			if (m_temp.Count > 0)
			{
				m_temp.Clear();
			}
			for (int i = 0; i < items.items.Count; i++)
			{
				m_temp.Add(items.items[i]);
			}
		}
	}
}
