using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos
{
	public abstract class SimpleHolderDeDialogosDeCulturas<T_dialogos, T_dialogoInfo> : SimpleHolderDeDialogos where T_dialogos : ListaDeDialogos<T_dialogoInfo> where T_dialogoInfo : DialogoInfo, new()
	{
		[SerializeField]
		private float m_modDeScore = 1f;

		[SerializeField]
		[CoolArrayItem]
		private List<T_dialogos> m_items;

		[NonSerialized]
		private bool m_init;

		private DiccionaryEnum<Localizacion, ListaDeDialogos> m_diccDeCulturas2;

		public override float modDeScore => m_modDeScore;

		public override int cantidadDeListasDeDialogos => m_items.Count;

		public override int cantidadDeDialogosInfo
		{
			get
			{
				int num = 0;
				for (int i = 0; i < m_items.Count; i++)
				{
					num += m_items[i].Count;
				}
				return num;
			}
		}

		public override bool IsValid()
		{
			CheckInit();
			foreach (T_dialogos item in m_items)
			{
				if (!item.IsValid())
				{
					return false;
				}
			}
			return cantidadDeListasDeDialogos > 0;
		}

		public override DialogoInfo ObtenerDialogo()
		{
			return Obtener();
		}

		public override DialogoInfo ObtenerDialogo(Localizacion localizacion, DialogoInfo last)
		{
			return Obtener(localizacion, last);
		}

		public T_dialogoInfo Obtener(Localizacion? localizacion = null, DialogoInfo last = null)
		{
			CheckInit();
			if (!localizacion.HasValue)
			{
				localizacion = Localizacion.US;
			}
			if (!m_diccDeCulturas2.TryGetValue(localizacion.Value, out var value))
			{
				return null;
			}
			return value.Obtener(last) as T_dialogoInfo;
		}

		protected override void OnDeshabilitado()
		{
			if (!m_init)
			{
				return;
			}
			foreach (KeyValuePair<int, ListaDeDialogos> item in m_diccDeCulturas2)
			{
				if (item.Value != null)
				{
					UnityEngine.Object.Destroy(item.Value);
				}
			}
			m_diccDeCulturas2 = null;
			m_init = false;
		}

		private void CheckInit()
		{
			if (m_init)
			{
				return;
			}
			if (Application.isPlaying)
			{
				m_init = true;
			}
			DiccionaryEnum<Localizacion, List<T_dialogos>> diccionaryEnum = new DiccionaryEnum<Localizacion, List<T_dialogos>>((Localizacion x) => (int)x);
			ICollection enumValoresObject = typeof(Localizacion).GetEnumValoresObject();
			foreach (T_dialogos item in m_items)
			{
				ICollecionDeDialogoInfoLocalizados collecionDeDialogoInfoLocalizados = item as ICollecionDeDialogoInfoLocalizados;
				if (collecionDeDialogoInfoLocalizados.paraCulturas == Localizacion.None)
				{
					Debug.LogWarning("mapa de dialogos no es para ninguna cultura.", item);
				}
				else
				{
					if (collecionDeDialogoInfoLocalizados == null)
					{
						continue;
					}
					foreach (Localizacion item2 in enumValoresObject)
					{
						if (collecionDeDialogoInfoLocalizados.ParaCultura(item2))
						{
							if (diccionaryEnum.TryGetValue(item2, out var value))
							{
								value.Add(item);
								continue;
							}
							diccionaryEnum.Add(item2, new List<T_dialogos> { item });
						}
					}
				}
			}
			m_diccDeCulturas2 = new DiccionaryEnum<Localizacion, ListaDeDialogos>((Localizacion x) => (int)x);
			foreach (KeyValuePair<int, List<T_dialogos>> item3 in diccionaryEnum)
			{
				ListaDeDialogos value2 = ListaDeDialogos<DialogoInfo>.UnificarMapasDeDialogoInfo<ListaDeDialogos, T_dialogos, T_dialogoInfo>(item3.Value);
				Localizacion key = (Localizacion)item3.Key;
				m_diccDeCulturas2.Add(key, value2);
			}
		}
	}
}
