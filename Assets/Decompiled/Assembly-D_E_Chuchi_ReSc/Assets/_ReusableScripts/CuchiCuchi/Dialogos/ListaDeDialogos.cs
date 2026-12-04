using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	public abstract class ListaDeDialogos<T_dialogoInfo> : ListaDeDialogosBase where T_dialogoInfo : DialogoInfo, new()
	{
		[SerializeField]
		protected List<T_dialogoInfo> m_items;

		private HashSet<T_dialogoInfo> m_itemsSet;

		[NonSerialized]
		protected bool m_init;

		[Obsolete]
		private static List<T_dialogoInfo> TEMP_encontrados = new List<T_dialogoInfo>();

		public IReadOnlyList<T_dialogoInfo> dialogosInfo => m_items;

		public override IReadOnlyList<DialogoInfo> dialogosInfoBase => m_items;

		public override int Count => m_items.Count;

		public static T_ListaDeDialogosResult UnificarDialogoInfo<T_ListaDeDialogosResult, T_ListaDeDialogos, T_DialogoInfo>(IReadOnlyList<T_DialogoInfo> dialogos) where T_ListaDeDialogosResult : ListaDeDialogos<DialogoInfo> where T_ListaDeDialogos : ListaDeDialogos<T_DialogoInfo> where T_DialogoInfo : DialogoInfo, new()
		{
			try
			{
				T_ListaDeDialogosResult val = ScriptableObject.CreateInstance<T_ListaDeDialogosResult>();
				List<T_DialogoInfo> list = new List<T_DialogoInfo>(dialogos.Count);
				foreach (T_DialogoInfo dialogo in dialogos)
				{
					T_DialogoInfo item = dialogo.CloneNoInicializado<T_DialogoInfo>();
					list.Add(item);
				}
				val.m_items = new List<DialogoInfo>(list);
				val.CheckInit();
				return val;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Erro ahead: " + ex.Message);
				throw ex;
			}
		}

		public static T_ListaDeDialogosResult UnificarMapasDeDialogoInfo<T_ListaDeDialogosResult, T_ListaDeDialogos, T_DialogoInfo>(IReadOnlyList<T_ListaDeDialogos> mapasDeDialogos) where T_ListaDeDialogosResult : ListaDeDialogos<DialogoInfo> where T_ListaDeDialogos : ListaDeDialogos<T_DialogoInfo> where T_DialogoInfo : DialogoInfo, new()
		{
			try
			{
				T_ListaDeDialogosResult val = ScriptableObject.CreateInstance<T_ListaDeDialogosResult>();
				List<T_DialogoInfo> list = new List<T_DialogoInfo>();
				foreach (T_ListaDeDialogos mapasDeDialogo in mapasDeDialogos)
				{
					if (mapasDeDialogo.Count == 0)
					{
						continue;
					}
					foreach (DialogoInfo item2 in mapasDeDialogo.dialogosInfoBase)
					{
						T_DialogoInfo item = item2.CloneNoInicializado<T_DialogoInfo>(mapasDeDialogo.name);
						list.Add(item);
					}
				}
				val.m_items = new List<DialogoInfo>(list);
				val.CheckInit();
				return val;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Erro ahead: " + ex.Message);
				throw ex;
			}
		}

		public void Add(IReadOnlyList<T_dialogoInfo> dialogos, bool insert)
		{
			try
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				List<T_dialogoInfo> list = ((m_items == null) ? new List<T_dialogoInfo>() : new List<T_dialogoInfo>(m_items));
				foreach (T_dialogoInfo dialogo in dialogos)
				{
					T_dialogoInfo item = dialogo.CloneNoInicializado<T_dialogoInfo>();
					if (!insert)
					{
						list.Add(item);
					}
					else
					{
						list.Insert(0, item);
					}
				}
				m_items = new List<T_dialogoInfo>(list);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Erro ahead: " + ex.Message, this);
				throw ex;
			}
		}

		public void Add(IReadOnlyList<ListaDeDialogos<T_dialogoInfo>> mapasDeDialogos, bool insert)
		{
			try
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				List<T_dialogoInfo> list = ((m_items == null) ? new List<T_dialogoInfo>() : new List<T_dialogoInfo>(m_items));
				foreach (ListaDeDialogos<T_dialogoInfo> mapasDeDialogo in mapasDeDialogos)
				{
					if (mapasDeDialogo.Count == 0)
					{
						continue;
					}
					foreach (DialogoInfo item2 in mapasDeDialogo.dialogosInfoBase)
					{
						T_dialogoInfo item = item2.CloneNoInicializado<T_dialogoInfo>();
						if (!insert)
						{
							list.Add(item);
						}
						else
						{
							list.Insert(0, item);
						}
					}
				}
				m_items = new List<T_dialogoInfo>(list);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Erro ahead: " + ex.Message, this);
				throw ex;
			}
		}

		public void Add(ListaDeDialogos<T_dialogoInfo> mapa, bool insert)
		{
			try
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				if (mapa.Count == 0)
				{
					return;
				}
				List<T_dialogoInfo> list = ((m_items == null) ? new List<T_dialogoInfo>() : new List<T_dialogoInfo>(m_items));
				foreach (DialogoInfo item2 in mapa.dialogosInfoBase)
				{
					T_dialogoInfo item = item2.CloneNoInicializado<T_dialogoInfo>();
					if (!insert)
					{
						list.Add(item);
					}
					else
					{
						list.Insert(0, item);
					}
				}
				m_items = new List<T_dialogoInfo>(list);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Erro ahead: " + ex.Message, this);
				throw ex;
			}
		}

		public virtual bool IsValid()
		{
			CheckInit();
			return Count > 0;
		}

		[Obsolete]
		public static T_dialogoInfo ObtenerDeVarios<T_Holder>(IList<T_Holder> holders, DialogoInfo last = null) where T_Holder : ListaDeDialogos<T_dialogoInfo>
		{
			try
			{
				if (holders == null || holders.Count == 0)
				{
					return null;
				}
				for (int i = 0; i < holders.Count; i++)
				{
					T_dialogoInfo val = holders[i].Obtener(last);
					if (val != null && val != last)
					{
						TEMP_encontrados.Add(val);
					}
				}
				if (TEMP_encontrados.Count == 0)
				{
					return null;
				}
				int index = UnityEngine.Random.Range(0, TEMP_encontrados.Count);
				return TEMP_encontrados[index];
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				TEMP_encontrados.Clear();
			}
		}

		public override DialogoInfo ObtenerDialogo()
		{
			return Obtener();
		}

		public override DialogoInfo ObtenerDialogo(DialogoInfo last)
		{
			return Obtener(last);
		}

		public T_dialogoInfo ObtenerPrimero()
		{
			try
			{
				CheckInit();
				if (m_items.Count == 0)
				{
					return null;
				}
				return m_items[0];
			}
			catch (Exception)
			{
				throw;
			}
		}

		public T_dialogoInfo Obtener(DialogoInfo last = null)
		{
			try
			{
				CheckInit();
				if (m_items.Count == 0)
				{
					return null;
				}
				if (m_items.Count == 1)
				{
					return m_items[0];
				}
				if (last == null || !m_itemsSet.Contains(last))
				{
					return InRange(UnityEngine.Random.value, inferiorInclusive: true, superiorInclusive: true, m_items) ?? throw new ArgumentNullException("result", "result null reference.");
				}
				if (m_items.Count == 2)
				{
					if (last.index == 0)
					{
						return m_items[last.index + 1];
					}
					return m_items[last.index - 1];
				}
				T_dialogoInfo val = null;
				float chanceRangeInferior = last.chanceRangeInferior;
				float num = 1f - last.chanceRangeSuperior;
				float num2 = chanceRangeInferior + num;
				if ((chanceRangeInferior / num2).ProcMod())
				{
					val = InRange(UnityEngine.Random.Range(0f, last.chanceRangeInferior), inferiorInclusive: true, superiorInclusive: false, m_items);
					if (val != null && val != last)
					{
						return val;
					}
				}
				else
				{
					val = InRange(UnityEngine.Random.Range(last.chanceRangeSuperior, 1f), inferiorInclusive: false, superiorInclusive: true, m_items);
					if (val != null && val != last)
					{
						return val;
					}
				}
				if (last.index == 0)
				{
					return m_items[last.index + 1];
				}
				return m_items[last.index - 1];
			}
			catch (Exception)
			{
				throw;
			}
		}

		private static T_dialogoInfo InRange(float range, bool inferiorInclusive, bool superiorInclusive, IList<T_dialogoInfo> dialogos)
		{
			for (int i = 0; i < dialogos.Count; i++)
			{
				T_dialogoInfo val = dialogos[i];
				bool num = (inferiorInclusive && range >= val.chanceRangeInferior) || (!inferiorInclusive && range > val.chanceRangeInferior);
				bool flag = (superiorInclusive && range <= val.chanceRangeSuperior) || (!superiorInclusive && range < val.chanceRangeSuperior);
				if (num && flag)
				{
					return val;
				}
			}
			return null;
		}

		protected void CheckInit()
		{
			try
			{
				if (!m_init)
				{
					OnInitiating();
					if (Application.isPlaying)
					{
						m_init = true;
					}
					float num = 0f;
					for (int i = 0; i < m_items.Count; i++)
					{
						m_items[i].FixChance();
						m_items[i].FixText();
						num += m_items[i].chance;
					}
					List<DialogoInfo> list = new List<DialogoInfo>(m_items.Count);
					for (int j = 0; j < m_items.Count; j++)
					{
						T_dialogoInfo val = m_items[j];
						val.Init(base.name, num, j, list);
						list.Add(val);
					}
					m_itemsSet = new HashSet<T_dialogoInfo>(m_items);
					OnInitiated();
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Erro ahead: " + ex.Message);
				throw ex;
			}
		}

		protected virtual void OnInitiating()
		{
		}

		protected virtual void OnInitiated()
		{
		}

		protected sealed override void AddDialogoInfo(string text)
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			string text2 = text.Trim();
			if (!string.IsNullOrEmpty(text2))
			{
				char c = text2[text2.Length - 1];
				if (c != '.' && char.IsLetterOrDigit(c))
				{
					text2 += ".";
				}
				T_dialogoInfo item = new T_dialogoInfo();
				((IDialogoInfoTextMods)item).text = text2;
				if (m_items == null)
				{
					m_items = new List<T_dialogoInfo>();
				}
				m_items.Add(item);
			}
		}

		public sealed override void ReordenarSegunChance()
		{
			m_items.Sort((T_dialogoInfo x, T_dialogoInfo y) => y.chance.CompareTo(x.chance));
		}

		public sealed override void AutoGenerar(string auto)
		{
			auto = auto.Trim();
			if (!string.IsNullOrEmpty(auto))
			{
				string[] array = auto.Split(new string[2] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					AddDialogoInfo(text);
				}
			}
		}

		public sealed override void RemoverRepetidos()
		{
			IEnumerable<T_dialogoInfo> source = from x in m_items
				group x by ((IDialogoInfoTextMods)x).text into x
				select x.First();
			m_items = source.ToList();
		}

		public sealed override void RemoverVacios()
		{
			foreach (T_dialogoInfo item in m_items)
			{
				((IDialogoInfoTextMods)item).text = ((IDialogoInfoTextMods)item).text.Trim();
			}
			IEnumerable<T_dialogoInfo> source = m_items.Where((T_dialogoInfo l) => !string.IsNullOrEmpty(((IDialogoInfoTextMods)l).text));
			m_items = source.ToList();
		}

		public sealed override string InvertAutoGenerar()
		{
			string text = string.Empty;
			foreach (T_dialogoInfo item in m_items)
			{
				text += ((IDialogoInfoTextMods)item).text;
				text += "\n";
			}
			return text;
		}
	}
}
