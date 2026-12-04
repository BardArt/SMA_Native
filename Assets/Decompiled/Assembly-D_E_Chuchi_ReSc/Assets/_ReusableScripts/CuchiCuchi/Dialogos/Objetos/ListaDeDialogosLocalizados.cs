using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos
{
	public class ListaDeDialogosLocalizados<T_item> : ListaDeDialogos<T_item>, ICollecionDeDialogoInfoLocalizados, ICollecionDeDialogoInfo where T_item : DialogoInfo, new()
	{
		[HideInInspector]
		[SerializeField]
		private string m_cultura = "US";

		[SerializeField]
		private Localizacion m_Localizacion;

		[Obsolete("", true)]
		public string cultura => m_cultura;

		public Localizacion paraCulturas => m_Localizacion;

		public int paraCulturasFlags => (int)m_Localizacion;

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
	}
}
