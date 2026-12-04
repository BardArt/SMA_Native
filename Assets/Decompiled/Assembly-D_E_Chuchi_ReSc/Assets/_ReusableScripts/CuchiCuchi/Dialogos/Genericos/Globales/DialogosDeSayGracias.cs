using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Globales
{
	public class DialogosDeSayGracias : Singleton<DialogosDeSayGracias>
	{
		[SerializeField]
		private DialogosLocalizadosGenericosConTipoDeRespuesta[] m_dialogos;

		public void RandomLoadParaTipo(Localizacion localization, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipo, List<DialogoInfoGenericoConTipoDeRespuesta> result)
		{
			for (int i = 0; i < m_dialogos.Length; i++)
			{
				DialogosLocalizadosGenericosConTipoDeRespuesta dialogosLocalizadosGenericosConTipoDeRespuesta = m_dialogos[i];
				if (dialogosLocalizadosGenericosConTipoDeRespuesta.IsValid() && dialogosLocalizadosGenericosConTipoDeRespuesta.ParaCultura(localization) && dialogosLocalizadosGenericosConTipoDeRespuesta.ParaTipo(tipo))
				{
					DialogoInfoGenericoConTipoDeRespuesta item = dialogosLocalizadosGenericosConTipoDeRespuesta.Obtener();
					result.Add(item);
				}
			}
		}
	}
}
