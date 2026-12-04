using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	public class CurrentModelsInCampaingPortraitsGetter : CustomMonobehaviour, ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>
	{
		private Dictionary<int, string> m_infoDeIndex = new Dictionary<int, string>();

		private List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> m_disponibles = new List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>();

		List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>.ObtenerDisponibles()
		{
			m_disponibles.Clear();
			m_infoDeIndex.Clear();
			PiscinaDeCampaingActual instance = Singleton<PiscinaDeCampaingActual>.instance;
			if (!instance.CampaingExiste())
			{
				Debug.LogError("No se pueden cargar portraits de modelos en campaña que no existe", this);
				return m_disponibles;
			}
			MemoriaJson instance2 = GlobalSingletonV2<MemoriaJson>.instance;
			foreach (ISujetoIdentificableNpc item2 in (IEnumerable<ISujetoIdentificableNpc>)instance)
			{
				if (item2 is ISujetoCalificable { interviewed: false })
				{
					string text = item2.NpcID.ToString();
					MemoriaDeSMAModelosFemeninas.GetNombres(instance2, text, out var _, out var _, out var nombreCompleto);
					MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool> item = new MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>(text, nombreCompleto, CargarThumbnail, Item4: false);
					m_disponibles.Add(item);
				}
			}
			return m_disponibles;
		}

		private static void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			loadedTexture = MemoriaDeSMAModelosFemeninas.GetPortrait(GlobalSingletonV2<MemoriaJson>.instance, idDeProtrait);
		}

		public string GetToolTipOf(int index)
		{
			if (!m_disponibles.ContieneIndex(index))
			{
				return string.Empty;
			}
			if (!m_infoDeIndex.TryGetValue(index, out var value))
			{
				string npcID = m_disponibles[index].item1;
				ISujetoIdentificableNpc sujetoIdentificableNpc = Singleton<PiscinaDeCampaingActual>.instance.FirstOrDefault((ISujetoIdentificableNpc npc) => npc.NpcID.ToString() == npcID);
				if (sujetoIdentificableNpc == null)
				{
					value = string.Empty;
				}
				else
				{
					string text = sujetoIdentificableNpc.dataContainer.FindData("height");
					string text2 = sujetoIdentificableNpc.dataContainer.FindData("chest");
					string text3 = sujetoIdentificableNpc.dataContainer.FindData("waist");
					string text4 = sujetoIdentificableNpc.dataContainer.FindData("hips");
					value = "<B><I>" + "Height".GetLocalizedText() + "</I></B>: " + text + "\n";
					value = value + "<B><I>" + "Chest".GetLocalizedText() + "</I></B>: " + text2 + "\n";
					value = value + "<B><I>" + "Waist".GetLocalizedText() + "</I></B>: " + text3 + "\n";
					value = value + "<B><I>" + "Hips".GetLocalizedText() + "</I></B>: " + text4;
				}
				m_infoDeIndex.Add(index, value);
			}
			return value;
		}
	}
}
