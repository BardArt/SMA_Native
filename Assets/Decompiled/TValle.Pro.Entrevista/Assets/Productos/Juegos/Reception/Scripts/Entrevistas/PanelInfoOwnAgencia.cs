using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	public class PanelInfoOwnAgencia : PanelBaseSingleModel<InformacionDeAgenciaModelo>
	{
		private static Color colorCefault = new Color(0.8901961f, 0.8901961f, 0.8901961f);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void OnBinding()
		{
			base.OnBinding();
			LoadEmails();
			m_model.acount.availableModelSlots.vacantes = Singleton<SMAGameplayController>.instance.VacantesDisponibles().ToString();
			m_model.acount.transactions.items = new List<TransactionsModel.Item>();
			m_model.acount.balance.balance = 0.ToString("C2");
			CharacterWallet characterWallet = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<CharacterWallet>();
			if (!(characterWallet != null))
			{
				return;
			}
			m_model.acount.balance.balance = characterWallet.Current("fiat").ToString("C2");
			for (int i = 0; i < characterWallet.historial.Count; i++)
			{
				CharacterWallet.Transacion transacion = characterWallet.historial[i];
				Color value;
				string text;
				if (transacion.value < 0f)
				{
					value = Color.Lerp(Color.red, colorCefault, 0.66f);
					text = "-";
				}
				else if (transacion.value > 0f)
				{
					value = Color.Lerp(Color.green, colorCefault, 0.66f);
					text = "+";
				}
				else
				{
					value = colorCefault;
					text = string.Empty;
				}
				m_model.acount.transactions.items.Add(new TransactionsModel.Item(i.ToString(), transacion.senderNameLocalized, text + transacion.value.ToString("C2"), value, ((DateTime)transacion.date).ToString("dd/MM/yy")));
			}
		}

		private void LoadEmails()
		{
			m_model.emails.items = new List<EmailsModel.Item>();
			EmailsInbox emailsInbox = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<EmailsInbox>();
			if (!(emailsInbox != null))
			{
				return;
			}
			for (int num = emailsInbox.acontiecionedo.eventos.Count - 1; num >= 0; num--)
			{
				EmailRecivedEvento emailRecivedEvento = emailsInbox.acontiecionedo.eventos[num];
				Color value;
				if (emailRecivedEvento is EmailModelResponseFromAgencyEvento)
				{
					EmailModelResponseFromAgencyEvento emailModelResponseFromAgencyEvento = (EmailModelResponseFromAgencyEvento)emailRecivedEvento;
					Color a = ((emailModelResponseFromAgencyEvento.bonusDesblokeados.Count <= 0) ? Color.Lerp(Color.yellow, Color.green, 0.75f) : Color.green);
					value = (emailModelResponseFromAgencyEvento.acepted ? Color.Lerp(a, colorCefault, Mathf.Lerp(0.8f, 0.5f, Mathf.InverseLerp(0f, 3f, emailModelResponseFromAgencyEvento.agencyEarningsArg.bonuses - emailModelResponseFromAgencyEvento.agencyEarningsArg.antiBonuses))) : Color.Lerp(Color.red, colorCefault, 0.8f));
				}
				else
				{
					value = ((!(emailRecivedEvento is EmailModelLvlIncreased)) ? colorCefault : Color.Lerp(colorCefault, Color.green, 0.85f));
				}
				m_model.emails.items.Add(new EmailsModel.Item(emailRecivedEvento.id, emailRecivedEvento.nombre, emailRecivedEvento.msg.Substring(0, 75) + "...", value, emailRecivedEvento.StartDateTime.ToString("dd/MM/yy")));
			}
		}

		protected override void OnBinded()
		{
			base.OnBinded();
			m_model.emails.itemClicked += Emails_itemClicked;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_model.emails.itemClicked -= Emails_itemClicked;
		}

		private void Emails_itemClicked(EmailsModel.Item arg1, int arg2, EmailsModel arg3)
		{
			EmailsInbox emailsFromAgencies = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<EmailsInbox>();
			if (emailsFromAgencies == null)
			{
				return;
			}
			EmailRecivedEvento evento = emailsFromAgencies.eventos.eventos.FirstOrDefault((EmailRecivedEvento ev) => ev.id == arg1.ID);
			if (evento == null)
			{
				return;
			}
			UnityAction unityAction = delegate
			{
				if (Singleton<ModalWindow>.IsInScene)
				{
					Singleton<ModalWindow>.instance.ClearAll();
				}
				emailsFromAgencies.eventos.Remover(evento);
				LoadEmails();
				IUIPanel panelDeSubModelo = null;
				string text = "emails";
				if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
				{
					panelDeSubModelo = value as IUIPanel;
				}
				ReDrawSubModelo(m_model.emails, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(0));
			};
			try
			{
				InfoDialog infoDialog = Singleton<ModalWindow>.instance.MostrarBigInfoDialog();
				infoDialog.pregunta.text = "<I>from</I>: <B><size=20>" + evento.nombre.GetLocalizedText() + "</size></B>\n\n\n<size=15>" + evento.msg.GetLocalizedText() + "</size>";
				infoDialog.aceptar.onClick.AddListener(unityAction);
			}
			catch (Exception exception)
			{
				unityAction();
				Debug.LogException(exception, this);
			}
		}
	}
}
