using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	public class SimplifiedAutoRatings : Singleton<SimplifiedAutoRatings>
	{
		public const string autoRatingsSaveName = "AutoRatings";

		public const string profileSaveName = "Profile";

		public const string archivoName = "Archive";

		public const string interpretacion = "Interpretation";

		public const string picture = "Pic";

		public const string profilesRuta = "root/AutoRatings/Profile/";

		private PanelEditorDeAutoRatingProfiles m_PanelEditorDeAutoRatingProfiles;

		[SerializeReference]
		private AutoRatingProfile m_grupo;

		public AutoRatingProfile autoRatingProfile
		{
			get
			{
				if (m_grupo == null || !m_grupo.IsValid())
				{
					return null;
				}
				return m_grupo;
			}
		}

		protected override void Awaking()
		{
			base.Awaking();
			if (GlobalSingletonV2<MemoriaJson>.instance.isLoadedFromDisk)
			{
				Debug.LogError("deberia reinicicarse la memoria antes de cargar denuevo autoratings");
			}
			GlobalSingletonV2<MemoriaJson>.instance.loadedFromDisk += OnLoadedFromDisk;
			GlobalSingletonV2<MemoriaJson>.instance.onResetMemory += OnResetMem;
			m_PanelEditorDeAutoRatingProfiles = GetComponentInChildren<PanelEditorDeAutoRatingProfiles>();
			if (m_PanelEditorDeAutoRatingProfiles == null)
			{
				throw new ArgumentNullException("m_PanelEditorDeAutoRatingProfiles", "m_PanelEditorDeAutoRatingProfiles null reference.");
			}
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (SingletonV2<MemoriaJson>.IsInScene)
			{
				GlobalSingletonV2<MemoriaJson>.instance.onResetMemory -= OnResetMem;
				GlobalSingletonV2<MemoriaJson>.instance.loadedFromDisk -= OnLoadedFromDisk;
			}
		}

		protected override void OnThisIsDuplicated_Destroy()
		{
			base.OnThisIsDuplicated_Destroy();
			if (SingletonV2<MemoriaJson>.IsInScene)
			{
				GlobalSingletonV2<MemoriaJson>.instance.onResetMemory -= OnResetMem;
				GlobalSingletonV2<MemoriaJson>.instance.loadedFromDisk -= OnLoadedFromDisk;
			}
			for (int i = 0; i < base.transform.childCount; i++)
			{
				if (base.transform.GetChild(i) != null)
				{
					UnityEngine.Object.Destroy(base.transform.GetChild(i).gameObject);
				}
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}

		private void OnResetMem(MemoriaJson obj)
		{
			ReadDataFromMemory();
		}

		private void OnLoadedFromDisk(MemoriaJson obj)
		{
			ReadDataFromMemory();
		}

		public PanelEditorDeAutoRatingProfiles OpenEditor(string profileName = null)
		{
			m_PanelEditorDeAutoRatingProfiles.CrearYDibujar();
			if (!string.IsNullOrWhiteSpace(profileName))
			{
				m_PanelEditorDeAutoRatingProfiles.LoadProfile(profileName);
			}
			return m_PanelEditorDeAutoRatingProfiles;
		}

		public void ReadDataFromMemory()
		{
			m_grupo?.Reset();
			try
			{
				IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/AutoRatings/Profile/", crear: true);
				string text = jsonMemoryNode.FindData("Interpretation", null);
				if (!string.IsNullOrWhiteSpace(text))
				{
					string nombre = jsonMemoryNode.FindData("Archive", null);
					Texture2D imagen = LoadProfilePictureFromMemory(jsonMemoryNode);
					AutoRatingWraper autoRatingWraper = JsonUtility.FromJson<AutoRatingWraper>(text);
					ChangeProfile(autoRatingWraper.modo, nombre, ref autoRatingWraper.simple, ref autoRatingWraper.completa, imagen, saveToMemory: false);
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				Singleton<ModalWindow>.instance.AcumularErrores(ex.Message);
			}
		}

		private Texture2D LoadProfilePictureFromMemory(IJsonMemoryNode profilesMem)
		{
			Texture2D texture2D = profilesMem.FindDataImage("Pic");
			if (texture2D == null)
			{
				string text = "Could not find current profile image in memory";
				Debug.LogError(text, this);
				Singleton<ModalWindow>.instance.AcumularErrores(text);
				texture2D = new Texture2D(2, 2);
			}
			return texture2D;
		}

		public Texture2D LoadProfilePictureFromMemory()
		{
			IJsonMemoryNode profilesMem = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/AutoRatings/Profile/", crear: true);
			return LoadProfilePictureFromMemory(profilesMem);
		}

		public void ChangeProfile(int mode, string nombre, ref InterpretacionSimple simple, ref InterpretacionCompletaDeFemale complete, Texture2D imagen, bool saveToMemory)
		{
			m_grupo?.Reset();
			if (m_grupo == null)
			{
				m_grupo = new AutoRatingProfile();
			}
			m_grupo.mode = mode;
			m_grupo.nombre = nombre;
			m_grupo.simple = simple;
			m_grupo.completa = complete;
			m_grupo.picture = imagen;
			if (!m_grupo.IsValid())
			{
				throw new InvalidOperationException("profile data no es valida");
			}
			if (saveToMemory)
			{
				IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/AutoRatings/Profile/", crear: true);
				jsonMemoryNode.AddData("Archive", nombre);
				string data = JsonUtility.ToJson(new AutoRatingWraper
				{
					modo = mode,
					simple = simple,
					completa = complete
				});
				jsonMemoryNode.AddData("Interpretation", data);
				jsonMemoryNode.AddData("Pic", imagen);
			}
		}

		public void RemoveProfile(bool saveToMemory)
		{
			m_grupo?.Reset();
			if (saveToMemory)
			{
				GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/AutoRatings/Profile/", crear: true).ClearData();
			}
		}

		public bool AutoRatingSeAplica()
		{
			return autoRatingProfile != null;
		}

		public AutoRatingProfile Score(ref InterpretacionCompletaDeFemale interpretacion, IDictionary<string, float> aparienciaResult, IDictionary<string, float> personalidadResult)
		{
			if (!AutoRatingSeAplica())
			{
				throw new InvalidOperationException("No se puede aplicar auto rating");
			}
			AutoRatingProfile autoRatingProfile = this.autoRatingProfile;
			int mode = autoRatingProfile.mode;
			if (mode != 0)
			{
				if (mode != 1)
				{
					throw new ArgumentOutOfRangeException(autoRatingProfile.mode.ToString());
				}
			}
			else
			{
				autoRatingProfile.simple.ConvertirA(ref autoRatingProfile.completa);
			}
			AutoRatingHelper.Score(ref autoRatingProfile.completa, ref interpretacion, aparienciaResult, personalidadResult);
			return autoRatingProfile;
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Load Newer",
				editorTimeVisible = false
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			List<string> moved;
			string text = ArchivosEnDisco.ExistentesPorFechaModificacion(".png", out moved, GameFolders.Tipo.autoRatingPortraitsV2).First();
			SaveLoadProfilePortraits.Cargar(text, out var image, out var extradata);
			AutoRatingWraper autoRatingWraper = JsonUtility.FromJson<AutoRatingWraper>(Encoding.UTF8.GetString(extradata));
			ChangeProfile(autoRatingWraper.modo, text, ref autoRatingWraper.simple, ref autoRatingWraper.completa, image, saveToMemory: true);
		}
	}
}
