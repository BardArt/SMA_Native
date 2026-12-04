using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Memoria;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	public class CurrentModelsOnDiskNotInMemoryPortraitsGetter : CustomMonobehaviour, ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>
	{
		private List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> m_models = new List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>();

		List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> ICustomDePortraitsDisponibles<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>.ObtenerDisponibles()
		{
			m_models.Clear();
			m_models = (from e in ArchivosEnDisco.ExistentesPorFechaModificacion(".png", out var _, GameFolders.Tipo.charactersV2, GameFolders.Tipo.characters)
				where SePuedeImportar(e)
				select new MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>(e, e, CargarThumbnail, Item4: false)).ToList();
			return m_models;
		}

		private static bool SePuedeImportar(string nombreDeProtrait)
		{
			SaveLoadCharacters.Cargar(nombreDeProtrait, out var image, out var extradata);
			string text = null;
			try
			{
				if (extradata == null || extradata.Length == 0)
				{
					text = "Invalid Portrait File";
					return false;
				}
				string loadData = ((!SaveLoadCharacters.CustomDataIsZipped(extradata)) ? Encoding.UTF8.GetString(extradata) : Zipiry.Unzip(extradata));
				MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode> memoriaJsonGenerica = new MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode>();
				_ = (SavingFemaleCharacterJsonMemoryNode)memoriaJsonGenerica.root;
				memoriaJsonGenerica.root.Load(loadData);
				string nodeRuta = "root/NPC/";
				IJsonMemoryNode jsonMemoryNode = memoriaJsonGenerica.LeerDeep(nodeRuta);
				if (jsonMemoryNode == null)
				{
					text = "Invalid Save Data";
					return false;
				}
				IMemoryNode<string, string> memoryNode = jsonMemoryNode.children.FirstOrDefault();
				if (memoryNode == null)
				{
					text = "Invalid NPC Count";
					return false;
				}
				string nodeID = memoryNode.nodeID;
				return !MemoriaDeSujetosNpcFemenina.Contiene(GlobalSingletonV2<MemoriaJson>.instance, nodeID);
			}
			finally
			{
				Object.Destroy(image);
				if (!string.IsNullOrWhiteSpace(text))
				{
					ErrorDialog modal = Singleton<ModalWindow>.instance.MostrarErrorDialog();
					modal.pregunta.text = text;
					modal.aceptar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(modal);
					});
				}
			}
		}

		private static void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			SaveLoadCharacters.CargarThumbnail(nombreDeProtrait, ref loadedTexture, canBeEmpty: true);
		}

		public string GetToolTipOf(int index)
		{
			return string.Empty;
		}
	}
}
