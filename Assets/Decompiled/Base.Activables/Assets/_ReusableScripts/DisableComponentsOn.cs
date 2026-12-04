using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[Serializable]
	[Obsolete]
	public class DisableComponentsOn
	{
		public bool recordarEstado = true;

		public bool disable = true;

		[CoolArrayItem]
		public List<Behaviour> componentes = new List<Behaviour>();

		[NonSerialized]
		private List<(Behaviour, bool)> m_estados = new List<(Behaviour, bool)>();

		[SerializeField]
		[ReadOnlyUI]
		private bool m_disabling = true;

		public void OnComienza()
		{
			m_disabling = disable;
			m_estados.Clear();
			for (int i = 0; i < componentes.Count; i++)
			{
				Behaviour behaviour = componentes[i];
				m_estados.Add((behaviour, behaviour.enabled));
				if (behaviour.enabled != !m_disabling)
				{
					behaviour.enabled = !m_disabling;
				}
			}
		}

		public void OnTermina()
		{
			for (int i = 0; i < m_estados.Count; i++)
			{
				Behaviour item = m_estados[i].Item1;
				if (!recordarEstado)
				{
					if (item.enabled != m_disabling)
					{
						item.enabled = m_disabling;
					}
					continue;
				}
				bool item2 = m_estados[i].Item2;
				if (item.enabled != item2)
				{
					item.enabled = item2;
				}
			}
			m_estados.Clear();
		}
	}
}
