using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Oficinas;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	public class CurrentAvailableOfficesPortraitsGetter : CustomMonobehaviour, ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>>
	{
		private List<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>> m_availables = new List<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>>();

		List<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>> ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>>.ObtenerDisponibles()
		{
			m_availables.Clear();
			DisplayLocalizacion displayId = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId;
			IReadOnlyList<OficinaManager.OficinaScenes> oficinas = Singleton<OficinaManager>.instance.oficinas;
			int currentOfficeLvl = MemoriaDeSMAGamePlay.GetCurrentOfficeLvl();
			foreach (OficinaManager.OficinaScenes item4 in oficinas)
			{
				if (item4.oficinaLvl > currentOfficeLvl)
				{
					string item = ((displayId == DisplayLocalizacion.US) ? item4.inGameName : (item4.inGameNameLocalizada.ObtenerDeCurrentLocalization()?.original ?? item4.inGameName));
					string item2 = ((displayId == DisplayLocalizacion.US) ? item4.inGameDesc : (item4.inGameDescLocalizada.ObtenerDeCurrentLocalization()?.original ?? item4.inGameDesc));
					MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool> item3 = new MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>(item4.oficinaLvl.ToString(CultureInfo.InvariantCulture), item, item2, CargarThumbnail, Item5: false);
					m_availables.Add(item3);
				}
			}
			return m_availables;
		}

		private static void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			OficinaManager.OficinaScenes oficinaData = Singleton<OficinaManager>.instance.GetOficinaData(Convert.ToInt32(idDeProtrait, CultureInfo.InvariantCulture));
			loadedTexture = oficinaData.thumbnail;
		}

		public string GetToolTipOf(int index)
		{
			int officeLvl = Convert.ToInt32(m_availables[index].item1, CultureInfo.InvariantCulture);
			MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool> multipleValorElemento = m_availables[index];
			OficinaManager.OficinaScenes oficinaData = Singleton<OficinaManager>.instance.GetOficinaData(officeLvl);
			return "You'll have to pay".GetLocalizedText() + " " + oficinaData.weeklyRent.ToString("C0") + " " + "per week.".GetLocalizedText() + "\n\n" + multipleValorElemento.item3;
		}
	}
}
