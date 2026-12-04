using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class CollecionDeCharacteresIDs : Singleton<CollecionDeCharacteresIDs>
	{
		[SerializeField]
		[CoolArrayItem]
		private List<MapaDeCharacteresIDs> m_extraIdsMapas = new List<MapaDeCharacteresIDs>();

		[SerializeField]
		private StringKeyIntValueDictionary m_dic;

		public int mainID => IdDe("MalePlayer");

		protected override void InitData(bool esEditorTime)
		{
			m_dic = new StringKeyIntValueDictionary(StringComparer.OrdinalIgnoreCase);
			foreach (MapaDeCharacteresIDs extraIdsMapa in m_extraIdsMapas)
			{
				foreach (MapaDeCharacteresIDs.Par listum in extraIdsMapa.lista)
				{
					if (m_dic.ContainsKey(listum.nombre))
					{
						Debug.LogWarning("Character repetido (" + listum.nombre + ") con id: " + listum.ID, extraIdsMapa);
					}
					m_dic.Add(listum.nombre, listum.ID);
				}
			}
		}

		public bool ContieneId(string nombre)
		{
			return m_dic.ContainsKey(nombre);
		}

		public int IdDe(string nombre)
		{
			try
			{
				return m_dic[nombre];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}
