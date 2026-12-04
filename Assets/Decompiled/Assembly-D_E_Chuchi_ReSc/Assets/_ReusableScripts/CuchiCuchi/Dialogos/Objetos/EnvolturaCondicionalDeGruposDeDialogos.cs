using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos
{
	public abstract class EnvolturaCondicionalDeGruposDeDialogos<T_GrupoDeDialogos, T_dialogos, T_dialogoInfo> : EnvolturaCondicionalDeGrupoDeDialogos where T_GrupoDeDialogos : SimpleHolderDeDialogosDeCulturas<T_dialogos, T_dialogoInfo>, IHolderDeCollecionDeDialogoInfo where T_dialogos : ListaDeDialogos<T_dialogoInfo> where T_dialogoInfo : DialogoInfo, new()
	{
		[CoolArrayItem]
		[SerializeField]
		private T_GrupoDeDialogos[] m_grupos;

		public override IReadOnlyList<IHolderDeCollecionDeDialogoInfo> grupos => gruposDeDialogos;

		public IReadOnlyList<T_GrupoDeDialogos> gruposDeDialogos => m_grupos;

		public override bool IsValid()
		{
			for (int i = 0; i < m_grupos.Length; i++)
			{
				if (!m_grupos[i].IsValid())
				{
					return false;
				}
			}
			return m_grupos.Length != 0;
		}

		[Obsolete("no usar envolturas para obtener textos", true)]
		public T_dialogoInfo Obtener(Localizacion? cultura = null, T_dialogoInfo last = null)
		{
			if (m_grupos.Length != 0)
			{
				Debug.LogWarning("No existe grupo", this);
				return null;
			}
			try
			{
				if (m_grupos == null || m_grupos.Length == 0)
				{
					return null;
				}
				int num = UnityEngine.Random.Range(0, m_grupos.Length);
				return m_grupos[num].Obtener(cultura, last);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
