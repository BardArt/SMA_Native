using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos
{
	[CreateAssetMenu(fileName = "DialogosLocalizadosGenericosConTipoDeRespuesta", menuName = "Objetos/Dialogos/Genericos/Dialogos Localizados Genericos Con Tipo De Respuesta")]
	public sealed class DialogosLocalizadosGenericosConTipoDeRespuesta : ListaDeDialogos<DialogoInfoGenericoConTipoDeRespuesta>, ICollecionDeDialogoInfoLocalizados, ICollecionDeDialogoInfo
	{
		[SerializeField]
		private Localizacion m_Localizacion = (Localizacion)(-1);

		[SerializeField]
		private Personalidad.TipoDeRespuestaDeDialogoDeHeroina m_para = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)(-1);

		public Localizacion paraCulturas => m_Localizacion;

		public Personalidad.TipoDeRespuestaDeDialogoDeHeroina paraTipos => m_para;

		public int paraCulturasFlags => (int)m_Localizacion;

		public int paraTiposFlags => (int)m_para;

		public bool ParaCultura(Localizacion localization)
		{
			return paraCulturasFlags.IsAnyFlagSet((int)localization);
		}

		public bool ParaTipo(Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipo)
		{
			return paraTiposFlags.IsAnyFlagSet((int)tipo);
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
