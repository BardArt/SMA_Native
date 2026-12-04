using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Materiales
{
	public abstract class MapaDeMaterialesGenerica<TData> : AplicableScriptable where TData : MaterialData
	{
		[SerializeField]
		private List<TData> m_materiales = new List<TData>();

		public List<TData> materiales => m_materiales;

		private void OnValidate()
		{
			for (int i = 0; i < m_materiales.Count; i++)
			{
				m_materiales[i]?.TryInitID();
			}
		}
	}
}
