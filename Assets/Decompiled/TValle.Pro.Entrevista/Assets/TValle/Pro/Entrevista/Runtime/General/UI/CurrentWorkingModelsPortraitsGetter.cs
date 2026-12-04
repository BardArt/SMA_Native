using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	public class CurrentWorkingModelsPortraitsGetter : CustomMonobehaviour, ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>
	{
		private Dictionary<int, string> m_infoDeIndex = new Dictionary<int, string>();

		private List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> m_hired = new List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>();

		List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>.ObtenerDisponibles()
		{
			MemoriaJson instance = GlobalSingletonV2<MemoriaJson>.instance;
			IJsonMemoryNode jsonMemoryNode = instance.LeerDeep("root/Hired/");
			m_hired.Clear();
			if (jsonMemoryNode == null)
			{
				return m_hired;
			}
			foreach (IMemoryNode<string, string> child in jsonMemoryNode.children)
			{
				MemoriaDeSMAModelosFemeninas.GetNombres(instance, child.nodeID, out var _, out var _, out var nombreCompleto);
				MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool> item = new MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>(child.nodeID, nombreCompleto, CargarThumbnail, Item4: false);
				m_hired.Add(item);
			}
			return m_hired;
		}

		private static void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			loadedTexture = MemoriaDeSMAModelosFemeninas.GetPortrait(GlobalSingletonV2<MemoriaJson>.instance, idDeProtrait);
		}

		public string GetToolTipOf(int index)
		{
			if (!m_hired.ContieneIndex(index))
			{
				return string.Empty;
			}
			if (!m_infoDeIndex.TryGetValue(index, out var value))
			{
				string item = m_hired[index].item1;
				string text = (MemoriaDeNpc.GetFatigue(GlobalSingletonV2<MemoriaJson>.instance, item, 0f) / 100f).ToString("P0");
				value = "<B><I>" + "Fatigue".GetLocalizedText() + "</I></B>: " + text;
				m_infoDeIndex.Add(index, value);
			}
			return value;
		}
	}
}
