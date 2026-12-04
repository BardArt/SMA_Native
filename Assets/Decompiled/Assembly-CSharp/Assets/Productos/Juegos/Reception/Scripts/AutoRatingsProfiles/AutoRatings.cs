using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles.UI;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Eventos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	[Obsolete("use simplified version", true)]
	public class AutoRatings : Singleton<AutoRatings>
	{
		[Serializable]
		public class GrupoProfilePar
		{
			public int grupoIndex = -1;

			public AutoRatingProfile profile;

			public bool IsValid()
			{
				if (grupoIndex > -1 && profile != null)
				{
					return profile.IsValid();
				}
				return false;
			}

			public void Reset()
			{
				profile?.Reset();
			}
		}

		public const string autoRatingsSaveName = "AutoRatings";

		public const string profilesSaveName = "Profiles";

		public const string profilesRuta = "root/AutoRatings/Profiles/";

		private static readonly Dictionary<int, string> numberNames = new Dictionary<int, string>
		{
			{ 0, "Zero" },
			{ 1, "One" },
			{ 2, "Two" },
			{ 3, "Three" },
			{ 4, "Four" },
			{ 5, "Five" },
			{ 6, "Six" },
			{ 7, "Seven" },
			{ 8, "Eight" },
			{ 9, "Nine" },
			{ 10, "Ten" }
		};

		private static readonly Dictionary<string, int> numberNamesInv = numberNames.ToDictionary((KeyValuePair<int, string> x) => x.Value, (KeyValuePair<int, string> x) => x.Key);

		[Obsolete("", true)]
		public AutoRatingProfilePreview profilePreviwer;

		[Obsolete("", true)]
		[ReadOnlyUI]
		[SerializeField]
		private AutoRatingProfilePreview m_instanceDePreviwer;

		private PanelEditorDeAutoRatingProfiles m_PanelEditorDeAutoRatingProfiles;

		private PanelProfilesDeGrupos m_PanelProfilesDeGrupos;

		[SerializeField]
		private GrupoProfilePar m_grupoA;

		[SerializeField]
		private GrupoProfilePar m_grupoB;

		[SerializeField]
		private GrupoProfilePar m_grupoC;

		[SerializeField]
		private GrupoProfilePar m_grupoD;

		[SerializeField]
		private GrupoProfilePar m_grupoE;

		[SerializeField]
		private GrupoProfilePar m_grupoF;

		[SerializeField]
		private GrupoProfilePar m_grupoG;

		[SerializeField]
		private GrupoProfilePar m_grupoH;

		[SerializeField]
		private GrupoProfilePar m_grupoI;

		[SerializeField]
		private GrupoProfilePar m_grupoJ;

		protected override void Awaking()
		{
			base.Awaking();
			m_grupoA = new GrupoProfilePar
			{
				grupoIndex = 0
			};
			m_grupoB = new GrupoProfilePar
			{
				grupoIndex = 1
			};
			m_grupoC = new GrupoProfilePar
			{
				grupoIndex = 2
			};
			m_grupoD = new GrupoProfilePar
			{
				grupoIndex = 3
			};
			m_grupoE = new GrupoProfilePar
			{
				grupoIndex = 4
			};
			m_grupoF = new GrupoProfilePar
			{
				grupoIndex = 5
			};
			m_grupoG = new GrupoProfilePar
			{
				grupoIndex = 6
			};
			m_grupoH = new GrupoProfilePar
			{
				grupoIndex = 7
			};
			m_grupoI = new GrupoProfilePar
			{
				grupoIndex = 8
			};
			m_grupoJ = new GrupoProfilePar
			{
				grupoIndex = 9
			};
			if (GlobalSingletonV2<MemoriaJson>.instance.isLoadedFromDisk)
			{
				Debug.LogError("deberia reinicicarse la memoria antes de cargar denuevo autoratings");
			}
			GlobalSingletonV2<MemoriaJson>.instance.loadedFromDisk += OnLoadedFromDisk;
			GlobalSingletonV2<MemoriaJson>.instance.onResetMemory += OnResetMem;
			m_PanelProfilesDeGrupos = GetComponentInChildren<PanelProfilesDeGrupos>();
			if (m_PanelProfilesDeGrupos == null)
			{
				throw new ArgumentNullException("m_PanelProfilesDeGrupos", "m_PanelProfilesDeGrupos null reference.");
			}
			m_PanelEditorDeAutoRatingProfiles = GetComponentInChildren<PanelEditorDeAutoRatingProfiles>();
			if (m_PanelEditorDeAutoRatingProfiles == null)
			{
				throw new ArgumentNullException("m_PanelEditorDeAutoRatingProfiles", "m_PanelEditorDeAutoRatingProfiles null reference.");
			}
		}

		private void Start()
		{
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

		[Obsolete("ahora es un singleton", true)]
		public AutoRatingProfilePreview GetPreviwer()
		{
			m_instanceDePreviwer.gameObject.SetActive(value: true);
			return m_instanceDePreviwer;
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

		public PanelProfilesDeGrupos OpenEditorDeGrupos()
		{
			m_PanelProfilesDeGrupos.CrearYDibujar();
			return m_PanelProfilesDeGrupos;
		}

		public void ReadDataFromMemory()
		{
			for (int i = 0; i < 10; i++)
			{
				GetGrupo(i).Reset();
			}
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/AutoRatings/Profiles/", crear: true);
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, string> datum in jsonMemoryNode.data)
			{
				if (string.IsNullOrWhiteSpace(datum.Key) || string.IsNullOrWhiteSpace(datum.Value) || !numberNamesInv.TryGetValue(datum.Key, out var value))
				{
					continue;
				}
				GetGrupo(value);
				if (!SaveLoadProfilePortraits.Existe(datum.Value))
				{
					list.Add(datum.Value);
					continue;
				}
				SaveLoadProfilePortraits.Cargar(datum.Value, out var image, out var extradata);
				if (image == null || extradata == null || extradata.Length == 0)
				{
					continue;
				}
				string json = Encoding.UTF8.GetString(extradata);
				try
				{
					AutoRatingWraper autoRatingWraper = JsonUtility.FromJson<AutoRatingWraper>(json);
					ChangeProfile(value, autoRatingWraper.modo, datum.Value, ref autoRatingWraper.simple, ref autoRatingWraper.completa, saveToMemory: false);
				}
				catch (Exception ex)
				{
					Debug.LogException(ex, this);
					Singleton<ModalWindow>.instance.AcumularErrores(ex.Message);
				}
				finally
				{
					UnityEngine.Object.Destroy(image);
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < list.Count; j++)
			{
				stringBuilder.Append(list[j]);
				if (!j.IsLastIndex(list.Count))
				{
					stringBuilder.Append(',');
					stringBuilder.Append(' ');
				}
			}
			string text = "Missing Auto-Rating profiles:\u00a0" + stringBuilder.ToString() + ".";
			if (Singleton<ModalWindow>.IsInScene)
			{
				ErrorDialog modal = Singleton<ModalWindow>.instance.MostrarErrorDialog();
				modal.pregunta.text = text;
				modal.aceptar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(modal);
				});
			}
			Debug.LogError(text, this);
		}

		public void ChangeProfile(int grupoIndex, int mode, string nombre, ref InterpretacionSimple simple, ref InterpretacionCompletaDeFemale complete, bool saveToMemory)
		{
			GrupoProfilePar grupo = GetGrupo(grupoIndex);
			grupo.grupoIndex = grupoIndex;
			if (grupo.profile == null)
			{
				grupo.profile = new AutoRatingProfile();
			}
			grupo.profile.mode = mode;
			grupo.profile.nombre = nombre;
			grupo.profile.simple = simple;
			grupo.profile.completa = complete;
			if (saveToMemory)
			{
				GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/AutoRatings/Profiles/", crear: true).AddData(numberNames[grupoIndex], nombre);
			}
		}

		public void RemoveProfile(int grupoIndex, bool saveToMemory)
		{
			GrupoProfilePar grupo = GetGrupo(grupoIndex);
			grupo.grupoIndex = grupoIndex;
			if (grupo.profile == null)
			{
				grupo.profile = new AutoRatingProfile();
			}
			grupo.profile.mode = -1;
			grupo.profile.nombre = string.Empty;
			grupo.profile.simple = default(InterpretacionSimple);
			grupo.profile.completa = default(InterpretacionCompletaDeFemale);
			if (saveToMemory)
			{
				GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/AutoRatings/Profiles/", crear: true).AddData(numberNames[grupoIndex], string.Empty);
			}
		}

		public bool GrupoEsDesblokeado(int grupoIndex)
		{
			if (!Singleton<PiscinasDeEventosDeEntrevista>.IsInScene)
			{
				return true;
			}
			if (grupoIndex < 0)
			{
				Debug.LogError("Index de grupo fue invalido", this);
				return false;
			}
			return grupoIndex < Singleton<PiscinasDeEventosDeEntrevista>.instance.GetNivelTotalClamped();
		}

		public GrupoProfilePar GetGrupo(int index)
		{
			return index switch
			{
				0 => m_grupoA, 
				1 => m_grupoB, 
				2 => m_grupoC, 
				3 => m_grupoD, 
				4 => m_grupoE, 
				5 => m_grupoF, 
				6 => m_grupoG, 
				7 => m_grupoH, 
				8 => m_grupoI, 
				9 => m_grupoJ, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public bool AutoRatingSeAplicaAGrupo(int profileIndex)
		{
			return GetGrupo(profileIndex).IsValid();
		}

		public bool AutoRatingFaltantePorConfig(int lvl)
		{
			lvl = Mathf.Clamp(lvl, 1, 10);
			for (int i = 0; i < lvl; i++)
			{
				if (!GetGrupo(i).IsValid())
				{
					return true;
				}
			}
			return false;
		}

		public AutoRatingProfile Score(int profileIndex, ref InterpretacionCompletaDeFemale interpretacion, IDictionary<string, float> aparienciaResult, IDictionary<string, float> personalidadResult)
		{
			if (!AutoRatingSeAplicaAGrupo(profileIndex))
			{
				throw new InvalidOperationException("No se puede aplicar auto rating a grupo index: " + profileIndex);
			}
			GrupoProfilePar grupo = GetGrupo(profileIndex);
			int mode = grupo.profile.mode;
			if (mode != 0)
			{
				if (mode != 1)
				{
					throw new ArgumentOutOfRangeException(grupo.profile.mode.ToString());
				}
			}
			else
			{
				grupo.profile.simple.ConvertirA(ref grupo.profile.completa);
			}
			AutoRatingHelper.Score(ref grupo.profile.completa, ref interpretacion, aparienciaResult, personalidadResult);
			return grupo.profile;
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			OpenEditor();
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				editorTimeVisible = false,
				text = "Opne Editor"
			};
		}
	}
}
