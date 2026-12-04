using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.General.UI;
using Assets.TValle.Pro.Entrevista.Runtime.Oficinas;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos;
using Assets.TValle.Tools.Runtime.Memory;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Tiempo;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Eventos
{
	public class PagoDeCuentasSabadoEvento : CustomMonobehaviour
	{
		public bool activado = true;

		[SerializeField]
		private ModificadorDeBool m_playerInputEnabled;

		private GlobalUpdater.Corrutina m_PagarCorrutina;

		public event Action<PagoDeCuentasSabadoEvento> pagando;

		public event Action<PagoDeCuentasSabadoEvento> pagado;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Singleton<HorariosNormalesDeEntrevistas>.instance.eventosDeEntrevistas.FirstOrDefault((EventoDiarioHorario e) => e.id == "SaturdayMorning").stared += Evento_stared;
			m_playerInputEnabled = Singleton<PlayerInputProxy>.instance.activoModificableOverallAND.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_playerInputEnabled?.TryRemoverDeOwner();
		}

		private void Evento_stared(Evento obj)
		{
			this.pagando?.Invoke(this);
			if (!activado)
			{
				Debug.Log("****Saturday Event Not Activated", this);
				return;
			}
			if (m_PagarCorrutina != null && m_PagarCorrutina.alive)
			{
				throw new InvalidOperationException();
			}
			try
			{
				m_PagarCorrutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, PagarRutine(), OnPagarRutineEnded);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private IEnumerator PagarRutine()
		{
			Debug.Log("****Saturday Event Stared", this);
			m_playerInputEnabled.valor.valor = false;
			PanelMakeWeeklyPayments panel = Singleton<PanelMakeWeeklyPaymentsGetter>.instance.panel;
			WeeklyFinancesModelo modelo = panel.modelo;
			int currentOfficeLvl = MemoriaDeSMAGamePlay.GetCurrentOfficeLvl();
			OficinaManager.OficinaScenes oficinaData = Singleton<OficinaManager>.instance.GetOficinaData(currentOfficeLvl);
			List<string> hired = new List<string>();
			float num = 0f;
			MemoriaDeSMAModelosFemeninas.HiredNPCs(GlobalSingletonV2<MemoriaJson>.instance, hired);
			for (int i = 0; i < hired.Count; i++)
			{
				MemoriaDeSMAModelosFemeninas.GetModeSalaryAndCommission(GlobalSingletonV2<MemoriaJson>.instance, hired[i], out var salary, out var _);
				num += salary;
			}
			float totalToPay = oficinaData.weeklyRent + num;
			modelo.toPayLabel = new LabelData2(string.Empty, "Expense Obligations".GetLocalizedText() + ":", string.Empty, null);
			modelo.rentExpense = new LabelData2(string.Empty, "Rent Expense".GetLocalizedText() + " " + oficinaData.weeklyRent.ToString("C0"), string.Empty, Color.red);
			modelo.talentSalaries = new LabelData2(string.Empty, "Talent Salaries".GetLocalizedText() + " " + num.ToString("C0"), string.Empty, Color.red);
			modelo.totalLabel = new LabelData2(string.Empty, "Total".GetLocalizedText() + ": " + totalToPay.ToString("C0"), string.Empty, Color.red);
			string mainCharID = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
			DateTime aWeekAgo = Singleton<TiempoDeJuego>.instance.now.AddDays(-6.0);
			CharacterWallet.GetHistorial(mainCharID, out var transacciones);
			IEnumerable<CharacterWallet.Transacion> source = transacciones.Where((CharacterWallet.Transacion x) => x.date >= aWeekAgo);
			List<CharacterWallet.Transacion> source2 = source.Where((CharacterWallet.Transacion x) => x.value > 0f).ToList();
			List<CharacterWallet.Transacion> source3 = source.Where((CharacterWallet.Transacion x) => x.value < 0f).ToList();
			modelo.incomeVsExpenses.income.title = "Earnings".GetLocalizedText();
			modelo.incomeVsExpenses.income.items = source2.Select((CharacterWallet.Transacion inc) => new LabelData2(string.Empty, inc.senderNameLocalized + " " + inc.value.ToString("C2") + " " + ((DateTime)inc.date).ToString("dd/MM/yy"), string.Empty, Color.green)).ToList();
			modelo.incomeVsExpenses.expenses.title = "Expenses".GetLocalizedText();
			modelo.incomeVsExpenses.expenses.items = source3.Select((CharacterWallet.Transacion inc) => new LabelData2(string.Empty, inc.senderNameLocalized + " " + Mathf.Abs(inc.value).ToString("C2") + " " + ((DateTime)inc.date).ToString("dd/MM/yy"), string.Empty, Color.red)).ToList();
			bool payClicked = false;
			Action value = delegate
			{
				panel.ClearLeaveCallBacks();
				payClicked = true;
			};
			panel.onPayClicked += value;
			panel.onUpgradeOfficeClick += OnUpdradeOffice;
			panel.CrearYDibujar();
			while (!payClicked)
			{
				yield return null;
			}
			panel.Clear();
			CharacterWallet.Change(mainCharID, "fiat", 0f - totalToPay, "Expense Obligations".GetLocalizedText(), Singleton<TiempoDeJuego>.instance.now);
			CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<CharacterWallet>()?.LoadFromMemory();
			for (int num2 = 0; num2 < hired.Count; num2++)
			{
				float fatigue = MemoriaDeNpc.GetFatigue(GlobalSingletonV2<MemoriaJson>.instance, hired[num2], 0f);
				float t = UnityEngine.Random.value.InPow(6f);
				float fatigue2 = Mathf.Lerp(0f, fatigue * 0.5f, t);
				MemoriaDeNpc.SetFatigue(GlobalSingletonV2<MemoriaJson>.instance, hired[num2], fatigue2);
			}
			foreach (KeyValuePair<string, SMAJobMap> jobsDisponible in AsyncSingleton<JobsGetter>.instance.jobsDisponibles)
			{
				float jobFatige = MemoriaDeSMAModelosFemeninas.GetJobFatige(jobsDisponible.Key, 0f);
				float t2 = UnityEngine.Random.value.InPow(6f);
				float fatigue3 = Mathf.Lerp(0f, jobFatige, t2);
				MemoriaDeSMAModelosFemeninas.SetJobFatige(jobsDisponible.Key, fatigue3);
				if (jobsDisponible.Key == "tvalle.jobs.photoshoot")
				{
					IContextMemory memory = AsyncSingleton<JobsManager>.instance.GetMemory(jobsDisponible.Key);
					List<string> empleadoresStringID = MemoriaDeSMAJobs.GetEmpleadoresStringID(memory);
					MemoriaDeSMAJobs.DeleteEmpleadoresID(memory);
					if (empleadoresStringID != null)
					{
						foreach (string item in empleadoresStringID)
						{
							LoaderDeNpcMasculinos.EraseNPCFromMemory(item);
							Debug.Log(item + " erased from memory");
						}
					}
				}
				for (int num3 = 0; num3 < hired.Count; num3++)
				{
					string npcID = hired[num3];
					float npcFatigeInJob = MemoriaDeSMAModelosFemeninas.GetNpcFatigeInJob(jobsDisponible.Key, npcID, 0f);
					float t3 = UnityEngine.Random.value.InPow(8f);
					float fatigue4 = Mathf.Lerp(0f, npcFatigeInJob, t3);
					MemoriaDeSMAModelosFemeninas.SetNpcFatigeInJob(jobsDisponible.Key, npcID, fatigue4);
				}
			}
			Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
			Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType);
		}

		private void OnUpdradeOffice()
		{
			int officeLvl = MemoriaDeSMAGamePlay.GetCurrentOfficeLvl() + 1;
			if (Singleton<OficinaManager>.instance.GetOficinaData(officeLvl) == null)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("New Office", "There are no more offices available for rent.", 1f, waitInFront: true);
			}
			else
			{
				if (DialogueManager.IsConversationActive)
				{
					return;
				}
				CurrentAvailableOfficesPortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarCurrentAvailableOfficesPortraitsDialog();
				diag.GetComponentNotNull<CurrentAvailableOfficesPortraitsGetter>();
				diag.panelDePortraits.portraitsModel.canceling += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
				};
				diag.panelDePortraits.portraitsModel.staring += delegate(PortraitsModelBase<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>> model)
				{
					int selectedOfficeLvl;
					if (!model.protraitsDisponibles.ContieneIndex(model.currentSelected))
					{
						Singleton<ModalWindow>.instance.Clear(diag);
					}
					else if (!int.TryParse(model.protraitsDisponibles[model.currentSelected].item1, out selectedOfficeLvl))
					{
						Singleton<ModalWindow>.instance.Clear(diag);
					}
					else
					{
						Singleton<ModalWindow>.instance.Clear(diag);
						ConfirmacionMiembros dialog = Singleton<ModalWindow>.instance.MostrarConfirmacion();
						dialog.SetPreguntaText("Do you want to transfer operations to this new office space?".GetLocalizedText());
						dialog.noMostrarOtraVezToggle.interactable = false;
						dialog.cancelar.onClick.AddListener(delegate
						{
							Singleton<ModalWindow>.instance.Clear(dialog);
						});
						dialog.aceptar.onClick.AddListener(delegate
						{
							Singleton<ModalWindow>.instance.Clear(dialog);
							MemoriaDeSMAGamePlay.SetCurrentOfficeLvl(selectedOfficeLvl);
							string personajeID = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
							MaleCharRopaMemory.Borrar(personajeID);
							MaleCharAparienciaMemory.BorrarBuildInOutfit(personajeID);
							IConjuntoDeRopa conjunto = PanelNewGameMenu.GetConjunto(selectedOfficeLvl);
							MaleCharAparienciaMemory.RegistrarBuildInOutfit(personajeID, selectedOfficeLvl);
							MaleCharRopaMemory.Registrar(personajeID, conjunto);
							Singleton<ActividadesManager>.instance.FlagForceNoReciclarScenas();
							Singleton<MainCanvas>.instance.MostrartMsg("New Office", "You’ve successfully moved to your new office location.", 5f, waitInFront: true);
						});
					}
				};
			}
		}

		private void OnPagarRutineEnded(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			m_playerInputEnabled.valor.valor = true;
			this.pagado?.Invoke(this);
			m_PagarCorrutina = null;
			Debug.Log("****Saturday Event Ended", this);
		}
	}
}
