using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[ProveedorBuffIds("ids")]
	public sealed class BuffManager : Singleton<BuffManager>
	{
		[SerializeField]
		private List<BuffMap> m_buff = new List<BuffMap>();

		private Dictionary<string, BuffMap> m_dicDeBuff = new Dictionary<string, BuffMap>();

		public static ICollection<string> ids => Singleton<BuffManager>.instance.m_dicDeBuff.Keys;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			m_dicDeBuff.Clear();
			for (int i = 0; i < m_buff.Count; i++)
			{
				BuffMap buffMap = m_buff[i];
				m_dicDeBuff.Add(buffMap.id, buffMap);
			}
		}

		public BuffMap GetMap(string id)
		{
			try
			{
				if (m_dicDeBuff.TryGetValue(id, out var value))
				{
					return value;
				}
				Debug.LogError("No se encontro mapa para buff: " + id);
				return null;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void ReCacheBuff()
		{
			if (!Application.isEditor)
			{
				Debug.LogError("No es puede llamar esta funcion en build", this);
			}
			else
			{
				StringSelectorV2Attribute.flagClearCache = true;
			}
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			ReCacheBuff();
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Refresh Cache De Buff",
				playTimeVisible = false
			};
		}
	}
}
