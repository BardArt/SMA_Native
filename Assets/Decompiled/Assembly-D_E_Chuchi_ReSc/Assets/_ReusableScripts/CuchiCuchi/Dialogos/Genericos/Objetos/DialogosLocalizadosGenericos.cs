using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos
{
	[CreateAssetMenu(fileName = "DialogosLocalizadosGenericos", menuName = "Objetos/Dialogos/Genericos/Dialogos Localizados Genericos")]
	public sealed class DialogosLocalizadosGenericos : ListaDeDialogos<DialogoInfoGenerico>, ICollecionDeDialogoInfoLocalizados, ICollecionDeDialogoInfo, IDialogosLocalizadosGenericosKeyGenerator
	{
		[SerializeField]
		[HideInInspector]
		private int m_id;

		[SerializeField]
		private Localizacion m_Localizacion = (Localizacion)(-1);

		public int ID => m_id;

		public Localizacion paraCulturas => m_Localizacion;

		public int paraCulturasFlags => (int)m_Localizacion;

		void IDialogosLocalizadosGenericosKeyGenerator.GenerateKey()
		{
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
	}
}
