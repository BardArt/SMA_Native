using System;
using System.Linq;
using System.Text;
using Assets.Base.Genetica.Runtime.NPCs;
using Assets.Productos.Juegos.Reception;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Genetica;
using Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Tiempo;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class EntrevistaFemaleCharacterFromPoolOrMemOrDisk : ActrividadConFemaleNpc
	{
		[Serializable]
		public class ConfigDePiscinas
		{
			[Obsolete("", true)]
			[Tooltip("obsolete")]
			public bool loadFromPool = true;
		}

		[Header("-> Entrevista con Pool Female Characteres <-")]
		[ReadOnlyUI]
		[SerializeField]
		private int m_femaleSelectedMode;

		[ReadOnlyUI]
		[SerializeField]
		private PiscinaDeNpcsManager piscinaManager;

		[ReadOnlyUI]
		[SerializeField]
		private EventoDiarioHorario m_currentEvento;

		[SerializeField]
		[ReadOnlyUI]
		private EntrevistaFemaleCharacterFromPoolConfigAndData m_EntrevistaFemaleCharacterFromPoolConfigAndData;

		protected override bool destruirNpcOnEndAvtivity => m_femaleSelectedMode == 1;

		protected override bool deleteFromMemNpcOnEndAvtivity => m_femaleSelectedMode == 1;

		public bool femaleCharacterCanBeRated => m_femaleSelectedMode == 0;

		public PiscinaDeNpcsManager currentPiscinaManager => piscinaManager;

		public EventoDiarioHorario currentEvento => m_currentEvento;

		protected override bool generateFemaleRopa => m_femaleSelectedMode == 0;

		protected override bool DoLoadNpc => true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_EntrevistaFemaleCharacterFromPoolConfigAndData = GetComponentInChildren<EntrevistaFemaleCharacterFromPoolConfigAndData>();
			if (m_EntrevistaFemaleCharacterFromPoolConfigAndData == null)
			{
				throw new ArgumentNullException("m_EntrevistaFemaleCharacterFromPoolConfigAndData", "m_EntrevistaFemaleCharacterFromPoolConfigAndData null reference.");
			}
		}

		protected override void LoadingNPC(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			m_femaleSelectedMode = PlayerPrefs.GetInt("SelectedModelToInterviewMode");
			switch (m_femaleSelectedMode)
			{
			case 0:
				piscinaManager = Singleton<PiscinaDeCampaingActual>.instance.ObtenerPiscinaDeCurrentEvento(forzar: true, out m_currentEvento);
				if (piscinaManager == null)
				{
					throw new ArgumentNullException("piscinaManager", "piscinaManager null reference.");
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_femaleSelectedMode.ToString());
			case 1:
				break;
			}
		}

		protected override ISujetoIdentificableNpc LoadNpc(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			string npcSlectedByPlayer = PlayerPrefs.GetString("SelectedModelToInterview");
			ISujetoIdentificableNpc sujetoIdentificableNpc;
			switch (m_femaleSelectedMode)
			{
			case 0:
				sujetoIdentificableNpc = (ISujetoIdentificableNpc)piscinaManager.NPCs.FirstOrDefault((UnityEngine.Object n) => ((ISujetoIdentificableNpc)n).NpcID.ToString() == npcSlectedByPlayer);
				if (sujetoIdentificableNpc == null)
				{
					throw new ArgumentNullException("npc", "npc null reference.");
				}
				rootForManagerLogicInCharacter.GetComponentNotNull<PiscinaNpcDeSujetoComponent>().Bind(piscinaManager, sujetoIdentificableNpc as SujetoIdentificableNpcAlteradoresFemeninos);
				break;
			case 1:
			{
				SaveLoadCharacters.Cargar(npcSlectedByPlayer, out var image, out var extradata);
				try
				{
					if (extradata == null || extradata.Length == 0)
					{
						ErrorDialog modal = Singleton<ModalWindow>.instance.MostrarErrorDialog();
						modal.pregunta.text = "Invalid Portrait File";
						modal.aceptar.onClick.AddListener(delegate
						{
							Singleton<ModalWindow>.instance.Clear(modal);
						});
						characterEnScena.gameObject.SetActive(value: false);
						sujetoIdentificableNpc = null;
						break;
					}
					string loadData = ((!SaveLoadCharacters.CustomDataIsZipped(extradata)) ? Encoding.UTF8.GetString(extradata) : Zipiry.Unzip(extradata));
					MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode> memoriaJsonGenerica = new MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode>();
					SavingFemaleCharacterJsonMemoryNode savingFemaleCharacterJsonMemoryNode = (SavingFemaleCharacterJsonMemoryNode)memoriaJsonGenerica.root;
					memoriaJsonGenerica.root.Load(loadData);
					sujetoIdentificableNpc = MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoriaFirstOrDefault(memoriaJsonGenerica);
					LoaderDeNpcFemeninos.Load(characterEnScena, sujetoIdentificableNpc, updateNombrables: true, memoriaJsonGenerica);
					if (savingFemaleCharacterJsonMemoryNode.ropa != null)
					{
						ConjuntoDeRopa ropa = savingFemaleCharacterJsonMemoryNode.ropa;
						IRopaDeCharacterAdmin componentInChildren = characterEnScena.self.GetComponentInChildren<IRopaDeCharacterAdmin>();
						if (componentInChildren != null)
						{
							componentInChildren.generar = false;
						}
						if (AsyncSingleton<RopaParaAvatarUnificado>.IsInScene && AsyncSingleton<MaterialesParaRopa>.IsInScene)
						{
							IRopaManager componentInChildren2 = characterEnScena.self.GetComponentInChildren<IRopaManager>();
							if (componentInChildren2 != null && ropa != null)
							{
								ConjuntoDeRopa.VerificarYCorregirIntegridadPiezasConMsg(ropa);
								ConjuntoDeRopa.VerificarYCorregirIntegridadMaterialesConMsg(ropa);
								((MonoBehaviour)componentInChildren2).StartCoroutine(componentInChildren2.LoadConjuntoAsset(ropa, removerExistentes: true));
							}
						}
					}
					LoaderDeNpcFemeninos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, sujetoIdentificableNpc, characterEnScena, image);
				}
				finally
				{
					UnityEngine.Object.Destroy(image);
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(m_femaleSelectedMode.ToString());
			}
			LoaderDeNpcFemeninos.Load(characterEnScena, sujetoIdentificableNpc, updateNombrables: false, GlobalSingletonV2<MemoriaJson>.instance);
			GlobalUpdater.instancia.Invokar(delegate
			{
				characterEnScena?.GetComponentInChildren<ICharacterAutoRateable>()?.DoAutoRating();
			}, 1f);
			return sujetoIdentificableNpc;
		}

		protected override void EscribirFemaleRopaToMemory(IConjuntoDeRopa loadedConjunto)
		{
			if (loadedConjunto == null || loadedConjunto.piezas.Count == 0)
			{
				Debug.LogError("cant save female outfit to memory, it was empty or null", base.currentFemaleCharacter);
			}
			else
			{
				LoaderDeNpcFemeninos.SaveFemaleRopaToMemory(GlobalSingletonV2<MemoriaJson>.instance, base.npc.NpcID.ToString(), loadedConjunto);
			}
		}

		public void CalificarCurrentFemale()
		{
			if (!femaleCharacterCanBeRated)
			{
				throw new InvalidOperationException("verifiar antes de calificar female q esta pueda ser calificada");
			}
			if (!Singleton<PiscinaDeCampaingActual>.IsInScene)
			{
				Debug.LogError("No se pudo calificar Char: " + base.currentFemaleCharacter.ID_Unico.ToString() + ", por q piscina Campaing no existe", this);
				return;
			}
			Guid iD_Unico = base.currentFemaleCharacter.ID_Unico;
			Singleton<PiscinaDeCampaingActual>.instance.SetFemaleRate(iD_Unico);
		}

		public void CurrentFemaleWasInterviewed()
		{
			switch (m_femaleSelectedMode)
			{
			case 0:
			{
				if (!Singleton<PiscinaDeCampaingActual>.IsInScene)
				{
					Debug.LogError("No se pudo entrevistar Char: " + base.currentFemaleCharacter.ID_Unico.ToString() + ", por q piscina Campaing no existe", this);
					break;
				}
				Guid iD_Unico = base.currentFemaleCharacter.ID_Unico;
				Singleton<PiscinaDeCampaingActual>.instance.SetFemaleAsInterviewed(iD_Unico);
				break;
			}
			case 1:
				if (base.npc is ISujetoCalificable sujetoCalificable)
				{
					sujetoCalificable.interviewed = true;
					MemoriaDeSujetosNpcFemenina.Escribir_DATA_DeNpcAMemoria(GlobalSingletonV2<MemoriaJson>.instance, base.npc);
				}
				MemoriaDeSujetosNpcFemenina.EscribirNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, base.npc);
				break;
			default:
				throw new ArgumentOutOfRangeException(m_femaleSelectedMode.ToString());
			}
		}
	}
}
