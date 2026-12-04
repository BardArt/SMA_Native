using System;
using System.Collections.Generic;
using InterfaceFields;
using UnityEngine;

namespace Assets
{
	[Serializable]
	[Obsolete]
	public class DesactivarComponentsOn
	{
		public bool recordarEstado = true;

		public bool desactivar = true;

		[ConstraintType(typeof(IActivable))]
		[CoolArrayItem]
		public List<UnityEngine.Object> componentes = new List<UnityEngine.Object>();

		[NonSerialized]
		private List<(IActivable, bool)> m_estados = new List<(IActivable, bool)>();

		[SerializeField]
		[ReadOnlyUI]
		private bool m_desactivando = true;

		public void OnComienza()
		{
			m_desactivando = desactivar;
			m_estados.Clear();
			for (int i = 0; i < componentes.Count; i++)
			{
				IActivable activable = (IActivable)componentes[i];
				m_estados.Add((activable, activable.activado));
				if (activable.activado != !m_desactivando)
				{
					activable.activado = !m_desactivando;
				}
			}
		}

		public void OnTermina()
		{
			for (int i = 0; i < m_estados.Count; i++)
			{
				IActivable item = m_estados[i].Item1;
				if (!recordarEstado)
				{
					if (item.activado != m_desactivando)
					{
						item.activado = m_desactivando;
					}
					continue;
				}
				bool item2 = m_estados[i].Item2;
				if (item.activado != item2)
				{
					item.activado = item2;
				}
			}
			m_estados.Clear();
		}
	}
}
