using System;
using UnityEngine;

namespace Assets._ReusableScripts.Consolidaciones
{
	[Serializable]
	public struct ItemConsolidador : IItemConsolidable, IConsolidador
	{
		[SerializeField]
		[ReadOnlyUI]
		private int m_index;

		[SerializeField]
		[ReadOnlyUI]
		private string m_ruta;

		public int index => m_index;

		public string consolidableID => m_ruta;

		public ItemConsolidador(int index, IItemConsolidable item)
			: this(index, item?.consolidableID)
		{
		}

		public ItemConsolidador(int index, UnityEngine.Object obj)
			: this(index, obj.Ruta())
		{
		}

		private ItemConsolidador(int index, string name)
		{
			if (index < 0)
			{
				throw new InvalidOperationException();
			}
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new InvalidOperationException();
			}
			m_index = index;
			m_ruta = name;
		}

		public bool Verificar(IItemConsolidable item, UnityEngine.Object contexto)
		{
			if (item == null)
			{
				Debug.LogError("Items Fallaron Consolidacion: es nulo. deberia ser: " + consolidableID, contexto);
				return false;
			}
			if (consolidableID != item.consolidableID)
			{
				Debug.LogError("Items Fallaron Consolidacion: no coincide en nombre ni en id. deberia ser: " + consolidableID, contexto);
				return false;
			}
			return true;
		}

		public bool Verificar(UnityEngine.Object item, UnityEngine.Object contexto)
		{
			if (item == null)
			{
				Debug.LogError("Items Fallaron Consolidacion: es nulo. deberia ser: " + consolidableID, contexto);
				return false;
			}
			if (consolidableID != item.Ruta())
			{
				Debug.LogError("Items Fallaron Consolidacion: no coincide en nombre ni en id. deberia ser: " + consolidableID, contexto);
				return false;
			}
			return true;
		}
	}
}
