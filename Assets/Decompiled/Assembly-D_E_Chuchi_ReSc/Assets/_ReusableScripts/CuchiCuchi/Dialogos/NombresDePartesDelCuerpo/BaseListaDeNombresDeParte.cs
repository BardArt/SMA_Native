using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo
{
	public abstract class BaseListaDeNombresDeParte<T_dialogoInfo, T_ParteEnum> : ListaDeDialogos<T_dialogoInfo> where T_dialogoInfo : DialogoInfoParteDelCuerpo, new() where T_ParteEnum : struct
	{
		[SerializeField]
		private Localizacion m_Localizacion = (Localizacion)(-1);

		[SerializeField]
		private T_ParteEnum m_parte;

		public T_ParteEnum parte => m_parte;

		public Localizacion paraCulturas => m_Localizacion;

		public int paraCulturasFlags => (int)m_Localizacion;

		public void CopiarDe(BaseListaDeNombresDeParte<T_dialogoInfo, T_ParteEnum> other)
		{
			m_Localizacion = other.m_Localizacion;
			m_parte = other.m_parte;
		}

		public bool ParaCultura(Localizacion localization)
		{
			return paraCulturasFlags.IsAnyFlagSet((int)localization);
		}

		protected override void OnInitiated()
		{
			base.OnInitiated();
			if (m_Localizacion == Localizacion.None)
			{
				throw new InvalidOperationException();
			}
		}

		public DialogoInfoParteDelCuerpo ObtenerReal()
		{
			try
			{
				CheckInit();
				if (m_items.Count == 0)
				{
					return null;
				}
				for (int i = 0; i < m_items.Count; i++)
				{
					T_dialogoInfo val = m_items[i];
					if (val.esNombreReal)
					{
						return val;
					}
				}
				return ObtenerPrimero();
			}
			catch (Exception)
			{
				throw;
			}
		}

		public bool TienePlural()
		{
			CheckInit();
			if (m_items.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < m_items.Count; i++)
			{
				if (m_items[i].plural)
				{
					return true;
				}
			}
			return false;
		}

		public DialogoInfoParteDelCuerpo ObtenerPluralOrFirst()
		{
			try
			{
				CheckInit();
				if (m_items.Count == 0)
				{
					return null;
				}
				for (int i = 0; i < m_items.Count; i++)
				{
					T_dialogoInfo val = m_items[i];
					if (val.plural)
					{
						return val;
					}
				}
				Debug.LogError("No Plural Found For " + m_parte, this);
				return ObtenerPrimero();
			}
			catch (Exception)
			{
				throw;
			}
		}

		public DialogoInfoParteDelCuerpo ObtenerSingularOrFirst()
		{
			try
			{
				CheckInit();
				if (m_items.Count == 0)
				{
					return null;
				}
				for (int i = 0; i < m_items.Count; i++)
				{
					T_dialogoInfo val = m_items[i];
					if (val.singular)
					{
						return val;
					}
				}
				Debug.LogError("No Singular Found For " + m_parte, this);
				return ObtenerPrimero();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
