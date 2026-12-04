using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos;
using Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos;
using Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Paneles;
using Assets.TValle.Pro.Entrevista.Runtime.General.UI;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos;
using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.UI;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	[RequireComponent(typeof(PanelLateralTabsWithCustomInfo))]
	public class PanelCharacterCompleteInfoLoader : AplicableBehaviour, IPanelOfModel
	{
		private enum TiempoRestanteLabel
		{
			[LabelLocalizado("Permanent", "US")]
			permanent,
			[LabelLocalizado("Time remaining", "US")]
			timeRemaining,
			[LabelLocalizado("Expiring", "US")]
			expiring
		}

		private enum TiempoRestantePrural
		{
			None,
			[LabelLocalizado("Minutes", "US")]
			minutos,
			[LabelLocalizado("Hours", "US")]
			horas,
			[LabelLocalizado("Days", "US")]
			dias,
			[LabelLocalizado("Weeks", "US")]
			semanas,
			[LabelLocalizado("Years", "US")]
			years
		}

		private enum TiempoRestanteSingular
		{
			None,
			[LabelLocalizado("Minute", "US")]
			minuto,
			[LabelLocalizado("Hour", "US")]
			hora,
			[LabelLocalizado("Day", "US")]
			dia,
			[LabelLocalizado("Week", "US")]
			semana,
			[LabelLocalizado("Year", "US")]
			year
		}

		private PanelLateralTabsWithCustomInfo m_PanelToDraw;

		[SerializeField]
		[ReadOnlyUI]
		private FemaleChar m_femaleTaget;

		[SerializeField]
		[ReadOnlyUI]
		private MaleChar m_maleTaget;

		private CurriculumVitaeModelo m_FemaleCurriculum = new CurriculumVitaeModelo();

		private MaleInfoModelo m_MaleCurriculum = new MaleInfoModelo();

		private BuffAndDebuffModelo FavorabilityModelo = new BuffAndDebuffModelo();

		private BuffAndDebuffModelo PleasureModelo = new BuffAndDebuffModelo();

		private BuffAndDebuffModelo DesiresModelo = new BuffAndDebuffModelo();

		private BuffAndDebuffModelo RageModelo = new BuffAndDebuffModelo();

		private BuffAndDebuffModelo PainModelo = new BuffAndDebuffModelo();

		private BuffAndDebuffModelo FearModelo = new BuffAndDebuffModelo();

		private BuffAndDebuffModelo DecepModelo = new BuffAndDebuffModelo();

		private BuffAndDebuffModelo OtherModelo = new BuffAndDebuffModelo();

		private TrasnformCopier m_follower;

		public PanelLateralTabsWithCustomInfo panel => m_PanelToDraw;

		public bool isShowing => ((IPanelOfModel)m_PanelToDraw).isShowing;

		public bool isBinded => ((IPanelOfModel)m_PanelToDraw).isBinded;

		[Obsolete("Mal hecho", true)]
		public GenericUserPanelBase genericUserPanel => ((IPanelOfModel)m_PanelToDraw).genericUserPanel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PanelToDraw = GetComponent<PanelLateralTabsWithCustomInfo>();
		}

		public void SetTarget(FemaleChar target)
		{
			m_maleTaget = null;
			m_femaleTaget = target;
		}

		public void SetTarget(MaleChar target)
		{
			m_femaleTaget = null;
			m_maleTaget = target;
		}

		private void SetFollower(AnimatorCharacter m_target)
		{
			DatosDeHumanBone head = m_target.bones.head;
			base.transform.SetPositionAndRotation(head.posicionFinal, head.rotacionFinal * head.offSetToForward);
			m_follower = base.gameObject.AddComponent<TrasnformCopier>();
			m_follower.Init(copyScale: false, base.transform, m_target.bones.head.transform, head.offSetToForward.eulerAngles);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_PanelToDraw.loading += m_PanelToDraw_loading;
			m_PanelToDraw.loadingItems += m_PanelToDraw_loadingItems;
			m_PanelToDraw.loadingInformacionGenera += m_PanelToDraw_loadingInformacionGenera;
			m_PanelToDraw.onCleared += m_PanelToDraw_onCleared;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_PanelToDraw != null)
			{
				m_PanelToDraw.loading -= m_PanelToDraw_loading;
				m_PanelToDraw.loadingItems -= m_PanelToDraw_loadingItems;
				m_PanelToDraw.loadingInformacionGenera -= m_PanelToDraw_loadingInformacionGenera;
				m_PanelToDraw.onCleared -= m_PanelToDraw_onCleared;
			}
		}

		private void m_PanelToDraw_loading(ref TabsWithCustomInfoModelo modelo, PanelLateralTabsWithCustomInfo sender)
		{
			PanelAttribute panelAttribute = new PanelAttribute();
			modelo.layout = panelAttribute;
			panelAttribute.tipo = TipoDePanel.panel1by3;
			panelAttribute.width = 1100;
			panelAttribute.height = 810;
			bool childForceExpandHeight = (panelAttribute.controlChildHeight = true);
			panelAttribute.childForceExpandHeight = childForceExpandHeight;
			childForceExpandHeight = (panelAttribute.controlChildWidth = true);
			panelAttribute.childForceExpandWidth = childForceExpandHeight;
			float flexibleHeight = (panelAttribute.flexibleWidth = 1f);
			panelAttribute.flexibleHeight = flexibleHeight;
			childForceExpandHeight = (panelAttribute.unlockParentFlexibleIfWidthWasSet = true);
			panelAttribute.unlockFlexibleIfWidthWasSet = childForceExpandHeight;
			PanelAttribute panelAttribute2 = new PanelAttribute();
			modelo.tabsList.layout = panelAttribute2;
			panelAttribute2.tipo = TipoDePanel.scrollableFlotante;
			panelAttribute2.width = 400;
			childForceExpandHeight = (panelAttribute2.controlChildWidth = true);
			panelAttribute2.childForceExpandWidth = childForceExpandHeight;
			childForceExpandHeight = (panelAttribute2.unlockParentFlexibleIfWidthWasSet = true);
			panelAttribute2.unlockFlexibleIfWidthWasSet = childForceExpandHeight;
			if (m_femaleTaget != null)
			{
				SetFollower(m_femaleTaget);
				modelo.informacionGeneral = m_FemaleCurriculum;
				LoadFemaleCurriculum();
				modelo.title = "Talent Development";
				return;
			}
			if (m_maleTaget != null)
			{
				SetFollower(m_maleTaget);
				modelo.informacionGeneral = m_MaleCurriculum;
				LoadMaleCurriculum();
				modelo.title = "Playable Character Info";
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		private void m_PanelToDraw_loadingItems(ref TabsWithCustomInfoModelo modelo, PanelLateralTabsWithCustomInfo sender)
		{
			List<LabelData> list = new List<LabelData>();
			LabelData item = new LabelData("Curriculum", "Basic Details", null);
			list.Add(item);
			LabelData item2 = new LabelData("Favorability", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.favorability, SmaLanguage.en), null);
			list.Add(item2);
			LabelData item3 = new LabelData("Pleasure Buff", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.pleasure, SmaLanguage.en), null);
			list.Add(item3);
			LabelData item4 = new LabelData("Desires Buff", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.desires, SmaLanguage.en), null);
			list.Add(item4);
			LabelData item5 = new LabelData("Rage Buff", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.rage, SmaLanguage.en), null);
			list.Add(item5);
			LabelData item6 = new LabelData("Pain Buff", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.pain, SmaLanguage.en), null);
			list.Add(item6);
			LabelData item7 = new LabelData("Fear Buff", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.fear, SmaLanguage.en), null);
			list.Add(item7);
			LabelData item8 = new LabelData("Decep Buff", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.decep, SmaLanguage.en), null);
			list.Add(item8);
			LabelData item9 = new LabelData("Other Buff", TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(DisplayableBuffCategory.other, SmaLanguage.en), null);
			list.Add(item9);
			modelo.tabsList.items.Clear();
			modelo.tabsList.items.AddRange(list);
		}

		private void m_PanelToDraw_loadingInformacionGenera(LabelData itemData, int index, ref object subModeloInformacionGeneral, PanelLateralTabsWithCustomInfo sender)
		{
			Character character = (Character)(((object)m_femaleTaget) ?? ((object)m_maleTaget));
			switch (itemData.ID)
			{
			case "Curriculum":
				if (character is FemaleChar)
				{
					LoadFemaleCurriculum();
					subModeloInformacionGeneral = m_FemaleCurriculum;
					break;
				}
				if (character is MaleChar)
				{
					LoadMaleCurriculum();
					subModeloInformacionGeneral = m_MaleCurriculum;
					break;
				}
				throw new ArgumentOutOfRangeException();
			case "Favorability":
				LoadBuff(character, FavorabilityModelo, DisplayableBuffCategory.favorability, ref subModeloInformacionGeneral);
				FavorabilityModelo.title = itemData.label;
				break;
			case "Pleasure Buff":
				LoadBuff(character, PleasureModelo, DisplayableBuffCategory.pleasure, ref subModeloInformacionGeneral);
				PleasureModelo.title = itemData.label;
				break;
			case "Desires Buff":
				LoadBuff(character, DesiresModelo, DisplayableBuffCategory.desires, ref subModeloInformacionGeneral);
				DesiresModelo.title = itemData.label;
				break;
			case "Rage Buff":
				LoadBuff(character, RageModelo, DisplayableBuffCategory.rage, ref subModeloInformacionGeneral);
				RageModelo.title = itemData.label;
				break;
			case "Pain Buff":
				LoadBuff(character, PainModelo, DisplayableBuffCategory.pain, ref subModeloInformacionGeneral);
				PainModelo.title = itemData.label;
				break;
			case "Fear Buff":
				LoadBuff(character, FearModelo, DisplayableBuffCategory.fear, ref subModeloInformacionGeneral);
				FearModelo.title = itemData.label;
				break;
			case "Decep Buff":
				LoadBuff(character, DecepModelo, DisplayableBuffCategory.decep, ref subModeloInformacionGeneral);
				DecepModelo.title = itemData.label;
				break;
			case "Other Buff":
				LoadBuff(character, OtherModelo, DisplayableBuffCategory.other, ref subModeloInformacionGeneral);
				OtherModelo.title = itemData.label;
				break;
			default:
				throw new ArgumentOutOfRangeException(itemData.ID.ToString());
			}
		}

		private void LoadFemaleCurriculum()
		{
			SMACurriculumVitaePanelDataLoader.LoadInfoToPanel(m_femaleTaget, m_FemaleCurriculum, puedeUpdatePortrait: false, out var _);
		}

		private void LoadMaleCurriculum()
		{
			SMAMaleInfoPanelDataLoader.LoadInfoToPanel(m_maleTaget, m_MaleCurriculum);
		}

		private static void LoadBuff(Character target, BuffAndDebuffModelo buffModelo, DisplayableBuffCategory type, ref object subModeloInformacionGeneral)
		{
			string modelName = target.nombreCompleto;
			BuffDeCharacter componentEnRoot = target.GetComponentEnRoot<BuffDeCharacter>();
			buffModelo.items.Clear();
			buffModelo.items = (from b in componentEnRoot.acontiecionedo.eventos
				where b is IDisplayableBuffCategorable
				select b as DisplayableBuff into buff
				where !buff.hideFromUI && !buff.buffMapIsHidden && buff.displayableBuffType == type
				orderby buff.displayFirst descending, Mathf.Abs((int)(buff.quality - 7)) descending, buff.priority descending
				select new LabelData2(buff.id, buff.LocalizedText().Replace("\n", " ").Replace(modelName, "")
					.Trim(), ((buff.EndDateTime.Year >= DateTime.MaxValue.Year) ? TextoLocalizadoAttribute.Localizado(TiempoRestanteLabel.permanent, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura) : ObtenerTiepoRestanteLocalizado(buff.EndDateTime)) + ((buff != null && !string.IsNullOrWhiteSpace(((IDisplayableCustomToolTip)buff).tooltip)) ? ("\n" + ((IDisplayableCustomToolTip)buff).tooltip) : string.Empty), buff.quality.GetColor())).ToList();
			subModeloInformacionGeneral = buffModelo;
		}

		private static string ObtenerTiepoRestanteLocalizado(DateTime endDate)
		{
			DateTime now = Singleton<TiempoDeJuego>.instance.now;
			_ = endDate - now;
			int num = endDate.Year - now.Year;
			if (endDate < now.AddYears(num))
			{
				num--;
			}
			DateTime dateTime = now.AddYears(num);
			TimeSpan timeSpan = endDate - dateTime;
			int num2 = timeSpan.Days / 7;
			int num3 = timeSpan.Days % 7;
			int hours = timeSpan.Hours;
			StringBuilder stringBuilder = new StringBuilder();
			if (num == 0 && num2 == 0 && num3 == 0 && hours == 0)
			{
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestanteLabel.expiring, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
			}
			else
			{
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestanteLabel.timeRemaining, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
				stringBuilder.Append(' ');
				if (num > 0)
				{
					stringBuilder.Append(num);
					stringBuilder.Append(' ');
					if (num > 1)
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestantePrural.years, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					else
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestanteSingular.year, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					stringBuilder.Append(',');
					stringBuilder.Append(' ');
				}
				if (num2 > 0)
				{
					stringBuilder.Append(num2);
					stringBuilder.Append(' ');
					if (num2 > 1)
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestantePrural.semanas, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					else
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestanteSingular.semana, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					stringBuilder.Append(',');
					stringBuilder.Append(' ');
				}
				if (num3 > 0)
				{
					stringBuilder.Append(num3);
					stringBuilder.Append(' ');
					if (num3 > 1)
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestantePrural.dias, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					else
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestanteSingular.dia, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					stringBuilder.Append(',');
					stringBuilder.Append(' ');
				}
				if (hours > 0)
				{
					stringBuilder.Append(hours);
					stringBuilder.Append(' ');
					if (hours > 1)
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestantePrural.horas, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					else
					{
						stringBuilder.Append(TextoLocalizadoAttribute.Localizado(TiempoRestanteSingular.hora, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura));
					}
					stringBuilder.Append(',');
					stringBuilder.Append(' ');
				}
			}
			return stringBuilder.ToString();
		}

		private void m_PanelToDraw_onCleared()
		{
			if (m_FemaleCurriculum.portrait.imagen != null)
			{
				UnityEngine.Object.Destroy(m_FemaleCurriculum.portrait.imagen);
				m_FemaleCurriculum.portrait.imagen = null;
			}
			m_femaleTaget = null;
			m_maleTaget = null;
			if (m_follower != null)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			m_follower = null;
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
