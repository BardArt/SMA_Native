using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.UI;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	public class PanelSessionEnd : PanelBaseSingleModel<SessionEndInfoModelo>
	{
		public SessionEndInfoModelo modelo => m_model;

		public event Action onLeaveClicked;

		protected override void OnBinded()
		{
			base.OnBinded();
			m_model.onNextClick += M_model_onNextClick;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_model.onNextClick -= M_model_onNextClick;
		}

		private void M_model_onNextClick()
		{
			this.onLeaveClicked?.Invoke();
		}

		public void ClearLeaveCallBack()
		{
			this.onLeaveClicked = null;
		}

		public static void LoadDataToModel(bool aborted, bool isActivity, float income, string modelFullName, string managerFullName, float activityExpGain, float activityExpTotal, float modelingExpGain, float modelingExpTotal, float managerExpGain, float managerExpTotal, float modelFatigueGain, float modelFatigueTotal, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnFrom, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnTo, SessionEndInfoModelo modelo)
		{
			modelo.title = (aborted ? "Session Failed".GetLocalizedText() : "Session Succeeded".GetLocalizedText());
			modelo.info.player.title = managerFullName;
			modelo.info.player.managerExp = new LabelData2(string.Empty, GetFieldText("Management Exp", managerExpGain, managerExpTotal), string.Empty, null);
			modelo.info.player.income = new LabelData2(string.Empty, "Total Income".GetLocalizedText() + " " + income.ToString("C0"), string.Empty, Color.green);
			modelo.info.nonPlayer.title = modelFullName;
			modelo.info.nonPlayer.activityExp = new LabelData2(string.Empty, GetFieldText2("Activity Exp", activityExpGain, activityExpTotal), string.Empty, null);
			modelo.info.nonPlayer.modelingExp = new LabelData2(string.Empty, GetFieldText2("Modeling Exp", modelingExpGain, modelingExpTotal), string.Empty, null);
			modelo.info.nonPlayer.fatigue = new LabelData2(string.Empty, GetFieldTextPorcent("Fatigue", modelFatigueGain, modelFatigueTotal), string.Empty, null);
			if (BuffAndDebuffOnTo != null)
			{
				IEnumerable<IGrouping<DisplayableBuffCategory, IPrintableBuff>> source = from printable in BuffAndDebuffOnTo.GetAllPrintables()
					group printable by printable.category;
				modelo.buff.nonPlayer.title = BuffAndDebuffOnTo.character.fullName;
				modelo.buff.nonPlayer.buffGains = source.Select((IGrouping<DisplayableBuffCategory, IPrintableBuff> g) => new SessionEndBuffGainCategoria
				{
					title = TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(g.Key, ModdingParser.GetLanguage()),
					items = (from buff in g
						where ((IFloatValuableBuff)buff).ValueIsDisplayable()
						orderby Mathf.Abs(((IFloatValuableBuff)buff).ValuePriorty()) descending
						select new LabelData2(((IIdentifiableBuff)buff).stringId, buff.RichPrintStandAlone(delegate(string id)
						{
							MemoriaDeNpc.GetNombres(GlobalSingletonV2<MemoriaJson>.instance, id, out var _, out var _, out var nombreCompleto);
							return nombreCompleto;
						}, ModdingParser.GetLanguage()), string.Empty, ((IFloatValuableBuff)buff).ValuePriorty().DesPolarize().GetColorParaFondoNegro())).ToList()
				}).ToList();
				modelo.buff.nonPlayer.buffGains = modelo.buff.nonPlayer.buffGains.Where((SessionEndBuffGainCategoria s) => s.items.Count > 0).ToList();
			}
			else
			{
				modelo.buff.nonPlayer.title = "---";
				modelo.buff.nonPlayer.buffGains = new List<SessionEndBuffGainCategoria>();
			}
			if (BuffAndDebuffOnFrom != null)
			{
				IEnumerable<IGrouping<DisplayableBuffCategory, IPrintableBuff>> source2 = from printable in BuffAndDebuffOnFrom.GetAllPrintables()
					group printable by printable.category;
				modelo.buff.player.title = BuffAndDebuffOnFrom.character.fullName;
				modelo.buff.player.buffGains = source2.Select((IGrouping<DisplayableBuffCategory, IPrintableBuff> g) => new SessionEndBuffGainCategoria
				{
					title = TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(g.Key, ModdingParser.GetLanguage()),
					items = (from buff in g
						where ((IFloatValuableBuff)buff).ValueIsDisplayable()
						orderby Mathf.Abs(((IFloatValuableBuff)buff).ValuePriorty()) descending
						select new LabelData2(((IIdentifiableBuff)buff).stringId, buff.RichPrintStandAlone(delegate(string id)
						{
							MemoriaDeNpc.GetNombres(GlobalSingletonV2<MemoriaJson>.instance, id, out var _, out var _, out var nombreCompleto);
							return nombreCompleto;
						}, ModdingParser.GetLanguage()), string.Empty, ((IFloatValuableBuff)buff).ValuePriorty().DesPolarize().GetColorParaFondoNegro())).ToList()
				}).ToList();
				modelo.buff.player.buffGains = modelo.buff.player.buffGains.Where((SessionEndBuffGainCategoria s) => s.items.Count > 0).ToList();
			}
			else
			{
				modelo.buff.player.title = "---";
				modelo.buff.player.buffGains = new List<SessionEndBuffGainCategoria>();
			}
			static string GetFieldText(string label, float gain, float total)
			{
				return label.GetLocalizedText() + " <color=#FF0000>" + (total - gain).ToString("0.000") + "</color> → <color=#00FF00>" + total.ToString("0.000") + "</color>";
			}
			static string GetFieldText2(string label, float gain, float total)
			{
				return label.GetLocalizedText() + " <color=#FF0000>" + (total - gain).ToString("0.00") + "</color> → <color=#00FF00>" + total.ToString("0.00") + "</color>";
			}
			static string GetFieldTextPorcent(string label, float gain, float total)
			{
				return label.GetLocalizedText() + " <color=#FF0000>" + ((total - gain) / 100f).ToString("P2") + "</color> → <color=#660000>" + (total / 100f).ToString("P2") + "</color>";
			}
		}
	}
}
