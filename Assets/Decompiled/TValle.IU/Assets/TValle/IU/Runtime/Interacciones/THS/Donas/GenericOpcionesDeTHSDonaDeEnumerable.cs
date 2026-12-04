using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public abstract class GenericOpcionesDeTHSDonaDeEnumerable<TEnum> : GenericOpcionesDeTHSDonaDeColleccion where TEnum : Enum
	{
		private static List<int> m_IntValores;

		private static List<string> m_Nombres;

		private static List<TEnum> m_Valores;

		[SerializeField]
		private List<TEnum> m_selectedEnums = new List<TEnum>();

		public static IReadOnlyList<TEnum> valores => m_Valores;

		public static IReadOnlyList<int> intValores => m_IntValores;

		public override int count => m_Valores.Count;

		public IReadOnlyList<TEnum> selectedEnums => m_selectedEnums;

		static GenericOpcionesDeTHSDonaDeEnumerable()
		{
			m_IntValores = new List<int>();
			m_Valores = new List<TEnum>();
			m_Nombres = new List<string>();
			foreach (TEnum item in typeof(TEnum).GetEnumValoresObject())
			{
				m_Valores.Add(item);
			}
			foreach (int item2 in typeof(TEnum).GetEnumValoresInt())
			{
				m_IntValores.Add(item2);
			}
			foreach (string enumValoresNombre in typeof(TEnum).GetEnumValoresNombres())
			{
				m_Nombres.Add(enumValoresNombre);
			}
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			m_selectedEnums.Clear();
		}

		protected override void OnItemSelectedStateChanged(THSDonaController.CurrentUserData currentUserData, bool isSelected, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			m_selectedEnums.Clear();
			for (int i = 0; i < base.selected.Count; i++)
			{
				THSDonaController.RadialItemData radialItemData = base.selected[i];
				m_selectedEnums.Add(m_Valores[radialItemData.id]);
			}
		}

		protected override bool PuedeDibujarIndex(int index)
		{
			return true;
		}

		protected override bool IndexEsGreyOut(int index)
		{
			return false;
		}

		protected override string TextDeIndex(int index)
		{
			return m_Valores[index].ToString();
		}

		protected override string KeyDeIndex(int index)
		{
			return TextDeIndex(index);
		}
	}
}
