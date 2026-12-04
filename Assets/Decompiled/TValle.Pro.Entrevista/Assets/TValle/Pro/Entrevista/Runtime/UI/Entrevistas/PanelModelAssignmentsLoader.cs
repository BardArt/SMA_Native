using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.PortraitsYAcionesParaPortraits.Modelos;
using Assets.TValle.IU.Runtime.Drawing.PortraitsYAcionesParaPortraits.Paneles;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.General.UI;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	[RequireComponent(typeof(PanelDePortraitsEInformacionGeneral))]
	public class PanelModelAssignmentsLoader : AplicableBehaviour, IPanelOfModel
	{
		private const string ColorGreen = "<color=green>";

		private const string ColorRed = "<color=red>";

		private const string ColorEnd = "</color>";

		private PanelDePortraitsEInformacionGeneral m_PanelToDraw;

		[SerializeField]
		private List<string> m_historialSeleccionados = new List<string>();

		public bool isShowing => ((IPanelOfModel)m_PanelToDraw).isShowing;

		public bool isBinded => ((IPanelOfModel)m_PanelToDraw).isBinded;

		[Obsolete("Mal hecho", true)]
		public GenericUserPanelBase genericUserPanel => ((IPanelOfModel)m_PanelToDraw).genericUserPanel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PanelToDraw = GetComponent<PanelDePortraitsEInformacionGeneral>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_PanelToDraw.loading += M_PanelDePortraitsEInformacionGeneral_loading;
			m_PanelToDraw.loadingItems += M_PanelDePortraitsEInformacionGeneral_loadingItems;
			m_PanelToDraw.itemsFavoriteStateChanged += M_PanelDePortraitsEInformacionGeneral_itemsFavoriteStateChanged;
			m_PanelToDraw.loadingInformacionGeneraDePortrait += M_PanelDePortraitsEInformacionGeneral_loadingInformacionGeneraDePortrait;
			m_PanelToDraw.onCleared += M_PanelDePortraitsEInformacionGeneral_onCleared;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_PanelToDraw != null)
			{
				m_PanelToDraw.loading -= M_PanelDePortraitsEInformacionGeneral_loading;
				m_PanelToDraw.loadingItems -= M_PanelDePortraitsEInformacionGeneral_loadingItems;
				m_PanelToDraw.itemsFavoriteStateChanged -= M_PanelDePortraitsEInformacionGeneral_itemsFavoriteStateChanged;
				m_PanelToDraw.loadingInformacionGeneraDePortrait -= M_PanelDePortraitsEInformacionGeneral_loadingInformacionGeneraDePortrait;
				m_PanelToDraw.onCleared -= M_PanelDePortraitsEInformacionGeneral_onCleared;
			}
		}

		private void M_PanelDePortraitsEInformacionGeneral_loading(ref InformacionGeneralDePortraitModelo modelo, PanelDePortraitsEInformacionGeneral sender)
		{
			modelo.informacionGeneral = new ModelAssignmentModelo();
			ModelAssignmentModelo obj = (ModelAssignmentModelo)modelo.informacionGeneral;
			obj.onDeployClicked -= InformacionGeneralModel_onDeployClicked;
			obj.onDeployClicked += InformacionGeneralModel_onDeployClicked;
			obj.modelInfo.portrait.portrait = UnityEngine.Object.Instantiate(Singleton<SMAGameController>.instance.defaultFemaleProtraitTexture);
			obj.assignmentInfo.portrait.portrait = Singleton<SMAGameController>.instance.defaultJobProtraitTexture;
			modelo.title = "Talent Assignments".GetLocalizedText();
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Hired/", crear: true);
			modelo.portraitsLista.soloFavoritos = node.FindDataBool("soloFavoritos", defaultValue: false);
			((ISerializedDataContainer)node).TryFindDataArrayEmpty<string>("m_historialSeleccionados", out m_historialSeleccionados);
		}

		private void M_PanelDePortraitsEInformacionGeneral_loadingItems(bool soloFavoritos, string buscando, ref InformacionGeneralDePortraitModelo modelo, PanelDePortraitsEInformacionGeneral sender)
		{
			MemoriaJson mem = GlobalSingletonV2<MemoriaJson>.instance;
			IJsonMemoryNode contratadasMEM = mem.LeerDeep("root/Hired/");
			IEnumerable<IMemoryNode<string, string>> source = (from a in m_historialSeleccionados.Select((string id) => contratadasMEM.children.FirstOrDefault((IMemoryNode<string, string> a) => a.nodeID == id)).Distinct()
				where a != null && !string.IsNullOrWhiteSpace(a.nodeID)
				select a).Concat(contratadasMEM.children).Distinct();
			contratadasMEM.AddData("soloFavoritos", soloFavoritos);
			IEnumerable<IMemoryNode<string, string>> enumerable = source.Where(delegate(IMemoryNode<string, string> ag)
			{
				bool flag = contratadasMEM.FindChildNotNull<IJsonMemoryNode>(ag.nodeID).FindDataBool("Fav", defaultValue: false);
				if (soloFavoritos && !flag)
				{
					return false;
				}
				MemoriaDeSMAModelosFemeninas.GetNombres(mem, ag.nodeID, out var _, out var _, out var nombreCompleto);
				return !nombreCompleto.Filtrado(buscando);
			});
			enumerable = enumerable.Where((IMemoryNode<string, string> ag) => !contratadasMEM.FindChildNotNull<IJsonMemoryNode>(ag.nodeID).FindDataBool("wasAssigned", defaultValue: false)).Concat(enumerable).Distinct();
			IEnumerable<PortraitsListaModelo.Item> collection = enumerable.Select(delegate(IMemoryNode<string, string> ag)
			{
				IJsonMemoryNode node = contratadasMEM.FindChildNotNull<IJsonMemoryNode>(ag.nodeID);
				MemoriaDeSMAModelosFemeninas.GetNombres(mem, ag.nodeID, out var _, out var _, out var nombreCompleto);
				return new PortraitsListaModelo.Item(ag.nodeID, nombreCompleto, CargarThumbnail, (!node.FindDataBool("wasAssigned", defaultValue: false)) ? ("New".GetLocalizedText() + "!") : null, node.FindDataBool("Fav", defaultValue: false));
			});
			modelo.portraitsLista.items.Clear();
			modelo.portraitsLista.items.AddRange(collection);
		}

		private static void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			loadedTexture = MemoriaDeSMAModelosFemeninas.GetPortrait(GlobalSingletonV2<MemoriaJson>.instance, idDeProtrait);
		}

		private void M_PanelDePortraitsEInformacionGeneral_itemsFavoriteStateChanged(bool newValue, PortraitsListaModelo.Item portraitsData, PanelDePortraitsEInformacionGeneral sender)
		{
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Hired/" + portraitsData.ID, crear: true).AddData("Fav", newValue);
		}

		private void M_PanelDePortraitsEInformacionGeneral_loadingInformacionGeneraDePortrait(PortraitsListaModelo.Item portraitsData, int index, ref object subModeloInformacionGeneralDePortrait, PanelDePortraitsEInformacionGeneral sender)
		{
			ModelAssignmentModelo modelAssignmentModelo = subModeloInformacionGeneralDePortrait as ModelAssignmentModelo;
			modelAssignmentModelo.modelInfo.id = portraitsData.ID;
			if (modelAssignmentModelo.modelInfo.portrait.portrait != null)
			{
				UnityEngine.Object.Destroy(modelAssignmentModelo.modelInfo.portrait.portrait);
			}
			modelAssignmentModelo.modelInfo.portrait.portrait = MemoriaDeSMAModelosFemeninas.GetPortrait(GlobalSingletonV2<MemoriaJson>.instance, portraitsData.ID);
			MemoriaDeSMAModelosFemeninas.GetModeSalaryAndCommission(GlobalSingletonV2<MemoriaJson>.instance, portraitsData.ID, out var salary, out var commission);
			float fatigue = MemoriaDeNpc.GetFatigue(GlobalSingletonV2<MemoriaJson>.instance, portraitsData.ID, 0f);
			string text = ((fatigue < 10f) ? "<color=green>" : ("<color=#" + ColorUtility.ToHtmlStringRGBA(MathfExtension.LerpConMedio(Color.green, Color.yellow, Color.red, Mathf.InverseLerp(10f, 100f, fatigue).OutPow(3f))) + ">"));
			modelAssignmentModelo.modelInfo.modelName = new LabelParData("Name".GetLocalizedText(), portraitsData.nombreCompleto, string.Empty);
			modelAssignmentModelo.modelInfo.salary = new LabelParData("Salary".GetLocalizedText(), salary.ToString("C0"), string.Empty);
			modelAssignmentModelo.modelInfo.commission = new LabelParData("Commission".GetLocalizedText(), commission + "%", string.Empty);
			modelAssignmentModelo.modelInfo.fatigue = new LabelParData("Fatigue".GetLocalizedText(), text + (fatigue / 100f).ToString("P0") + "</color>", string.Empty);
			StringBuilder stringBuilder = new StringBuilder();
			MemoriaDeSMAModelosFemeninas.GetJobIntereses(GlobalSingletonV2<MemoriaJson>.instance, portraitsData.ID, out var nonSexual, out var softCore, out var hardcore);
			string text2;
			if (hardcore > 0f)
			{
				text2 = TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoExplicitoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower();
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=green>");
				stringBuilder.Append("Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoEspecialDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=green>");
				stringBuilder.Append("Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(text2);
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=green>");
				stringBuilder.Append("Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
			}
			else if (softCore > 0f)
			{
				text2 = TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoEspecialDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower();
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=green>");
				stringBuilder.Append("Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(text2);
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=green>");
				stringBuilder.Append("Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoExplicitoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=red>");
				stringBuilder.Append("Not Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
			}
			else if (nonSexual > 0f)
			{
				text2 = TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower();
				stringBuilder.Append(text2);
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=green>");
				stringBuilder.Append("Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoEspecialDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=red>");
				stringBuilder.Append("Not Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoExplicitoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=red>");
				stringBuilder.Append("Not Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
			}
			else
			{
				text2 = "None".GetLocalizedText();
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=red>");
				stringBuilder.Append("Not Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoEspecialDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=red>");
				stringBuilder.Append("Not Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TraitHumano.gustoPorTratoExplicitoDeClientes, "US").FirstLetterOrDefaultToUpperCaseOthersToLower());
				stringBuilder.Append(' ');
				stringBuilder.Append("<color=red>");
				stringBuilder.Append("Not Interested".GetLocalizedText());
				stringBuilder.AppendLine("</color>");
			}
			modelAssignmentModelo.modelInfo.JobInterests = new LabelParData("Interests".GetLocalizedText(), text2, stringBuilder.ToString());
			string jobOfFemale = MemoriaDeSMAModelosFemeninas.GetJobOfFemale(GlobalSingletonV2<MemoriaJson>.instance, portraitsData.ID);
			if (string.IsNullOrWhiteSpace(jobOfFemale) || !AsyncSingleton<JobsGetter>.instance.jobsDisponibles.ContainsKey(jobOfFemale))
			{
				modelAssignmentModelo.assignmentInfo.id = string.Empty;
				modelAssignmentModelo.assignmentInfo.portrait.portrait = Singleton<SMAGameController>.instance.defaultJobProtraitTexture;
				modelAssignmentModelo.assignmentInfo.portrait.onChangeJobClicked -= Portrait_onChangeJobClicked;
				modelAssignmentModelo.assignmentInfo.portrait.onChangeJobClicked += Portrait_onChangeJobClicked;
				modelAssignmentModelo.assignmentInfo.assignmentName = new LabelParData();
				modelAssignmentModelo.assignmentInfo.modelExperience = new LevelParData();
				modelAssignmentModelo.assignmentInfo.level = 0;
				modelAssignmentModelo.assignmentInfo.nivelesDisponiblesParaEsteJobParaEstaModelo = new string[1] { "None" };
				modelAssignmentModelo.assignmentInfo.assignmentDesc = new LabelParData();
				modelAssignmentModelo.assignmentInfo.DescDeNivelesDisponiblesParaEsteJobParaEstaModelo = null;
				modelAssignmentModelo.assignmentInfo.assignmentSalarioAtSelectedLevel = new LabelParData();
			}
			else
			{
				SetJobDataToModel(jobOfFemale, portraitsData.ID, modelAssignmentModelo.assignmentInfo);
			}
		}

		private void SetJobDataToModel(string jobID, string CharacterID, AssignmentInfoModelo modelo)
		{
			SMAJobMap jobMap = AsyncSingleton<JobsGetter>.instance.jobsDisponibles[jobID];
			int count = jobMap.levels.Count;
			bool flag = MemoriaDeSMAModelosFemeninas.AceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, CharacterID);
			bool flag2 = MemoriaDeSMAModelosFemeninas.AceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, CharacterID);
			bool flag3 = MemoriaDeSMAModelosFemeninas.AceptoErotico(GlobalSingletonV2<MemoriaJson>.instance, CharacterID);
			MemoriaDeSMAModelosFemeninas.GetJobIntereses(GlobalSingletonV2<MemoriaJson>.instance, CharacterID, out var nonSexual, out var softCore, out var hardcore);
			bool flag4 = hardcore > 0f;
			bool flag5 = softCore > 0f;
			bool flag6 = nonSexual > 0f;
			bool[] array = new bool[count];
			string[] array2 = new string[count];
			Color[] array3 = new Color[count];
			for (int i = 0; i < count; i++)
			{
				SMAJobMap.Level level = jobMap.levels[i];
				array3[i] = level.customColor;
				bool requiresEroticModeling = level.requiresEroticModeling;
				bool flag7 = !requiresEroticModeling && level.requiresLingerieModeling;
				bool flag8 = !requiresEroticModeling && !flag7 && level.requiresModelingCareer;
				bool flag9 = !requiresEroticModeling && !flag7 && !flag8;
				bool flag10 = (requiresEroticModeling && flag3) || (flag7 && flag2) || (flag8 && flag) || (flag9 ? true : false);
				string text = (flag10 ? "<color=green>" : "<color=red>");
				if (flag9)
				{
					array2[i] = "Modeling Requirement".GetLocalizedText() + ": " + text + "None.".GetLocalizedText() + "</color>";
				}
				if (flag8)
				{
					array2[i] = "Modeling Requirement".GetLocalizedText() + ": " + text + "Be a Model.".GetLocalizedText() + "</color>";
				}
				if (flag7)
				{
					array2[i] = "Modeling Requirement".GetLocalizedText() + ": " + text + "Be a Lingerie Model.".GetLocalizedText() + "</color>";
				}
				if (requiresEroticModeling)
				{
					array2[i] = "Modeling Requirement".GetLocalizedText() + ": " + text + "Be an Erotic Model.".GetLocalizedText() + "</color>";
				}
				bool requiresNonSexualInterest = level.requiresNonSexualInterest;
				bool flag11 = !requiresNonSexualInterest && level.requiresSoftcoreInterest;
				bool flag12 = !requiresNonSexualInterest && !flag11 && level.requiresHardcoreInterest;
				bool flag13 = !requiresNonSexualInterest && !flag11 && !flag12;
				bool flag14 = (flag12 && flag4) || (flag11 && flag5) || (requiresNonSexualInterest && flag6) || (flag13 ? true : false);
				text = (flag14 ? "<color=green>" : "<color=red>");
				if (flag13)
				{
					ref string reference = ref array2[i];
					reference = reference + "\n" + "Interest Requirement".GetLocalizedText() + ": " + text + "None.".GetLocalizedText() + "</color>";
				}
				if (requiresNonSexualInterest)
				{
					ref string reference = ref array2[i];
					reference = reference + "\n" + "Interest Requirement".GetLocalizedText() + ": " + text + "Companion Services (Non-Sexual).".GetLocalizedText() + "</color>";
				}
				if (flag11)
				{
					ref string reference = ref array2[i];
					reference = reference + "\n" + "Interest Requirement".GetLocalizedText() + ": " + text + "Girlfriend Services (Softcore).".GetLocalizedText() + "</color>";
				}
				if (flag12)
				{
					ref string reference = ref array2[i];
					reference = reference + "\n" + "Interest Requirement".GetLocalizedText() + ": " + text + "Escort Services (Explicit).".GetLocalizedText() + "</color>";
				}
				bool flag15 = true;
				if (!string.IsNullOrWhiteSpace(level.requiresJobId) && level.requiresJobLvl > 0 && AsyncSingleton<JobsGetter>.instance.jobsDisponibles.TryGetValue(level.requiresJobId, out var value))
				{
					string ingameName = value.GetIngameName(AsyncSingleton<JobsManager>.instance.gameLanguage);
					if (!string.IsNullOrWhiteSpace(ingameName))
					{
						flag15 = AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(level.requiresJobId, CharacterID).FindDataFloat("Exp", 0f) > (float)(level.requiresJobLvl - 1);
						text = (flag15 ? "<color=green>" : "<color=red>");
						string text2 = (flag15 ? "Cleared".GetLocalizedText() : "Pending".GetLocalizedText());
						ref string reference = ref array2[i];
						reference = reference + "\n" + ingameName + " Lvl " + level.requiresJobLvl + " " + text + text2 + "</color>";
					}
				}
				array[i] = flag10 && flag14 && flag15;
			}
			float num = MemoriaDeSMAModelosFemeninas.TryGetJobExp(CharacterID, jobID, 0f);
			if (num > 0f)
			{
				num += 0.0001f;
			}
			int num2 = Mathf.Min(count, Mathf.FloorToInt(num) + 1);
			bool[] array4 = new bool[count];
			for (int j = 0; j < count; j++)
			{
				array4[j] = false;
			}
			for (int k = 0; k < num2; k++)
			{
				array4[k] = true;
			}
			int num3 = 0;
			for (int l = 0; l < count; l++)
			{
				if (array4[l] && array[l])
				{
					num3 = l + 1;
				}
			}
			modelo.id = jobID;
			modelo.portrait.portrait = AsyncSingleton<JobsGetter>.instance.portraitDeJobs[jobID];
			modelo.portrait.onChangeJobClicked -= Portrait_onChangeJobClicked;
			modelo.portrait.onChangeJobClicked += Portrait_onChangeJobClicked;
			modelo.assignmentName = new LabelParData("Name".GetLocalizedText(), jobMap.GetIngameName(AsyncSingleton<JobsManager>.instance.gameLanguage, out var _), string.Empty);
			modelo.modelExperience = new LevelParData(count, num, array2, array3);
			modelo.levelIsValid = num3 > 0;
			modelo.level = Mathf.Clamp(MemoriaDeSMAModelosFemeninas.TryGetJobLevelAssigned(CharacterID, jobID, 0), 0, count);
			modelo.nivelesDisponiblesParaEsteJobParaEstaModelo = new string[num3];
			for (int m = 0; m < num3; m++)
			{
				modelo.nivelesDisponiblesParaEsteJobParaEstaModelo[m] = jobMap.GetLevelDesc(m, AsyncSingleton<JobsManager>.instance.gameLanguage).name;
			}
			modelo.assignmentDesc = new LabelParData("Description".GetLocalizedText(), (num3 == 0) ? ("<color=red>" + "Requirements are not met. Try persuading her to switch modeling type, or have her work on the required job or activity until she reaches the required level. If she is not interested in this type of work, nothing can be done.".GetLocalizedText() + "</color>") : jobMap.GetLevelDesc(modelo.level, AsyncSingleton<JobsManager>.instance.gameLanguage)?.desciption, string.Empty);
			modelo.DescDeNivelesDisponiblesParaEsteJobParaEstaModelo = jobMap.levels.Select((SMAJobMap.Level lvl, int level2) => jobMap.GetLevelDesc(level2, AsyncSingleton<JobsManager>.instance.gameLanguage).desciption).ToArray();
			float incomeMod = CalculadorDeIncomeDeJobSession.GetIncomeMod(CharacterID, jobID);
			Color incomeColor = CalculadorDeIncomeDeJobSession.GetIncomeColor(incomeMod);
			modelo.incomes = jobMap.levels.Select((SMAJobMap.Level lvl, int num4) => lvl.incomePerSession * incomeMod).ToArray();
			string[] array5 = modelo.incomes.Select((float inc) => "<color=#" + ColorUtility.ToHtmlStringRGB(incomeColor) + ">" + inc.ToString("C0") + "</color>").ToArray();
			string label = ((num3 == 0) ? null : array5[modelo.level]);
			modelo.assignmentSalarioAtSelectedLevel = new LabelParData("Income".GetLocalizedText(), label, "Warning: The more often you use the same job or activity with the same model, the worse its financial value becomes. The value returns to normal every weekend.".GetLocalizedText());
			modelo.SalarioDeNivelesDisponiblesParaEsteJobParaEstaModelo = array5;
		}

		private void Portrait_onChangeJobClicked(JobImageModelo obj)
		{
			if (m_PanelToDraw?.currentModel?.informacionGeneral is ModelAssignmentModelo modelAssignmentModelo && !string.IsNullOrWhiteSpace(modelAssignmentModelo.modelInfo?.id) && !DialogueManager.IsConversationActive)
			{
				CurrentAvailableJobsPortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarCurrentAvailableJobsPortraitsDialog();
				diag.GetComponentNotNull<CurrentAvailableJobsPortraitsGetter>();
				diag.panelDePortraits.portraitsModel.staring += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
				};
				diag.panelDePortraits.portraitsModel.canceling += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
				};
				diag.panelDePortraits.portraitsModel.onPortraitClicked += delegate(string jobID)
				{
					Singleton<ModalWindow>.instance.Clear(diag);
					ChangeJob(jobID);
				};
			}
		}

		private void ChangeJob(string jobID)
		{
			if (m_PanelToDraw?.currentModel?.informacionGeneral is ModelAssignmentModelo modelAssignmentModelo && !string.IsNullOrWhiteSpace(modelAssignmentModelo.modelInfo?.id))
			{
				SetJobDataToModel(jobID, modelAssignmentModelo.modelInfo?.id, modelAssignmentModelo.assignmentInfo);
				m_PanelToDraw.ReDrawDetalles();
			}
		}

		private void InformacionGeneralModel_onDeployClicked(ModelAssignmentModelo obj)
		{
			if (string.IsNullOrWhiteSpace(obj?.modelInfo?.id))
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Talent Deployment", "Please select a model first.", 3f, waitInFront: false);
				return;
			}
			if (string.IsNullOrWhiteSpace(obj?.assignmentInfo?.id))
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Talent Deployment", "Please select a job first.", 3f, waitInFront: false);
				return;
			}
			if (obj?.assignmentInfo?.levelIsValid != true)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Talent Deployment", "The model's career choices in modeling are inappropriate for this job. Talk to her about it.", 3f, waitInFront: false);
				return;
			}
			if (obj?.assignmentInfo?.incomes == null || obj.assignmentInfo.incomes.Length == 0)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Talent Deployment", "No Incomes Found.", 3f, waitInFront: false);
				return;
			}
			SMAJobMap sMAJobMap = AsyncSingleton<JobsGetter>.instance.jobsDisponibles[obj.assignmentInfo.id];
			int count = sMAJobMap.levels.Count;
			if (obj.assignmentInfo.level < 0 || obj.assignmentInfo.level >= count)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Talent Deployment", "Please select a valid Lvl first.", 3f, waitInFront: false);
				return;
			}
			if (!obj.assignmentInfo.incomes.ContieneIndex(obj.assignmentInfo.level))
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Talent Deployment", "No Income for Selected level Found.", 3f, waitInFront: false);
				return;
			}
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Hired/" + obj.modelInfo.id, crear: true).AddData("wasAssigned", data: true);
			MemoriaDeSMAModelosFemeninas.SetJobToFemale(GlobalSingletonV2<MemoriaJson>.instance, obj.modelInfo.id, obj.assignmentInfo.id);
			MemoriaDeSMAModelosFemeninas.SetJobLevelAssigned(obj.modelInfo.id, obj.assignmentInfo.id, obj.assignmentInfo.level);
			MemoriaDeSMAModelosFemeninas.SetNextJobIncome(obj.modelInfo.id, obj.assignmentInfo.id, obj.assignmentInfo.incomes[obj.assignmentInfo.level]);
			MemoriaDeSMAModelosFemeninas.SetJobLastDate(obj.modelInfo.id, obj.assignmentInfo.id, Singleton<TiempoDeJuego>.instance.now);
			MemoriaDeSMAModelosFemeninas.SetJobLastDate(obj.assignmentInfo.id, Singleton<TiempoDeJuego>.instance.now);
			MemoriaDeSMAModelosFemeninas.SetJobLastDate(GlobalSingletonV2<MemoriaJson>.instance, obj.modelInfo.id, Singleton<TiempoDeJuego>.instance.now);
			AsyncSingleton<JobsManager>.instance.GetMemory(obj.assignmentInfo.id);
			switch (sMAJobMap.otherPlayerType)
			{
			case SMAJobMap.OtherPlayerType.selfAdmin:
			{
				Guid empty = Guid.Empty;
				AsyncSingleton<JobsManager>.instance.StartJob(obj.assignmentInfo.id, obj.assignmentInfo.level, empty, Guid.Parse(obj.modelInfo.id));
				break;
			}
			case SMAJobMap.OtherPlayerType.employer_FromPool:
				throw new NotImplementedException();
			case SMAJobMap.OtherPlayerType.client_FromPool:
				throw new NotImplementedException();
			case SMAJobMap.OtherPlayerType.stranger_FromPool:
				throw new NotImplementedException();
			default:
				throw new ArgumentOutOfRangeException(sMAJobMap.otherPlayerType.ToString());
			}
		}

		private void M_PanelDePortraitsEInformacionGeneral_onCleared()
		{
			if (!(m_PanelToDraw?.currentModel?.informacionGeneral is ModelAssignmentModelo modelAssignmentModelo))
			{
				return;
			}
			if (modelAssignmentModelo?.modelInfo?.portrait != null)
			{
				if (modelAssignmentModelo.modelInfo.portrait.portrait != null)
				{
					UnityEngine.Object.Destroy(modelAssignmentModelo.modelInfo.portrait.portrait);
				}
				modelAssignmentModelo.modelInfo.portrait.portrait = null;
			}
			if (modelAssignmentModelo?.assignmentInfo?.portrait != null)
			{
				modelAssignmentModelo.assignmentInfo.portrait.portrait = null;
			}
		}

		public void ActualizarValoresDeModelo()
		{
			((IPanelOfModel)m_PanelToDraw).ActualizarValoresDeModelo();
		}

		public bool CanShow()
		{
			return ((IPanelOfModel)m_PanelToDraw).CanShow();
		}

		public void Clear()
		{
			((IPanelOfModel)m_PanelToDraw).Clear();
		}

		public void CrearYDibujar(DibujadorDynamico.ExtraData extraData = null)
		{
			((IPanelOfModel)m_PanelToDraw).CrearYDibujar(extraData);
		}

		public object CurrentModelObjectAndState(out bool changed)
		{
			return ((IPanelOfModel)m_PanelToDraw).CurrentModelObjectAndState(out changed);
		}

		public void Hide()
		{
			((IPanelOfModel)m_PanelToDraw).Hide();
		}

		public void Show()
		{
			((IPanelOfModel)m_PanelToDraw).Show();
		}

		public object GetLastDrawModel()
		{
			return ((IPanelOfModel)m_PanelToDraw).GetLastDrawModel();
		}
	}
}
