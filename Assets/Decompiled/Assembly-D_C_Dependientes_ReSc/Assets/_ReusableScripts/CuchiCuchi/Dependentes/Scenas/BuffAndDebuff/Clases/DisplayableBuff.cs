using System;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff.Mapas;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class DisplayableBuff : BuffEvento, IDisplayableBuffCategorable, IDisplayableCustomToolTip
	{
		public bool showSmallMsgOnStart;

		public bool showSmallMsgOnApplied;

		public float msgDuration = 5f;

		public bool showSmallMsgOnEnd;

		[TextArea(4, 6)]
		public string localizedText;

		public string customLocalizedTooltip;

		public bool hideFromUI;

		public string nombresPorID;

		public DisplayableBuffCategory displayableBuffType => ((efectoArgumento as IDisplayableArgCategorable)?.displayableBuffType).GetValueOrDefault();

		string IDisplayableCustomToolTip.tooltip
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(customLocalizedTooltip))
				{
					return customLocalizedTooltip;
				}
				return (m_buff as DisplayableBuffMap)?.tooltipLocalizada?.ObtenerDeCurrentLocalization()?.original;
			}
		}

		public string LocalizedText()
		{
			if (string.IsNullOrWhiteSpace(localizedText) || (efectoArgumento as IDisplayableArgumentoDeEfecto)?.flagUpdateNonLocalizedTextV2 == true || (efectoArgumento as IDisplayableArgumentoDeEfecto)?.AlwaysUpdateNonLocalizedText == true)
			{
				localizedText = GenerateLocalizedText();
			}
			return localizedText;
		}

		public void ForceUpdateLocalizedText()
		{
			localizedText = null;
		}

		protected virtual string GenerateLocalizedText()
		{
			if (m_buff == null)
			{
				throw new ArgumentNullException("m_buff", "m_buff null reference.");
			}
			DisplayableBuffMap displayableBuffMap = m_buff as DisplayableBuffMap;
			Nombrable.SimpleClass simpleClass = displayableBuffMap?.nombreLocalizado;
			Nombrable.SimpleClass simpleClass2 = displayableBuffMap?.postNombreLocalizado;
			Nombrable.SimpleClass simpleClass3 = null;
			Nombrable.SimpleClass simpleClass4 = null;
			if (!string.IsNullOrEmpty(this.nombresPorID))
			{
				DisplayableBuffMap.NombresPorID nombresPorID = displayableBuffMap?.nombresPorID.FirstOrDefault((DisplayableBuffMap.NombresPorID it) => it.id == this.nombresPorID);
				if (nombresPorID != null)
				{
					simpleClass3 = nombresPorID.nombreLocalizado;
					simpleClass4 = nombresPorID.postNombreLocalizado;
				}
			}
			Nombrable.ItemSimple obj = simpleClass3?.ObtenerDeCurrentLocalization() ?? simpleClass?.ObtenerDeCurrentLocalization();
			Nombrable.ItemSimple itemSimple = simpleClass4?.ObtenerDeCurrentLocalization() ?? simpleClass2?.ObtenerDeCurrentLocalization();
			string text = base.owner?.GetComponentEnRoot<ICharacter>()?.nombreCompleto;
			string text2 = ((text == null) ? string.Empty : (text + "\n"));
			string text3 = obj?.original;
			string text4 = (efectoArgumento as IDisplayableArgumentoDeEfecto)?.NonLocalizedText(this);
			string text5 = itemSimple?.original;
			return text2 + (text3 ?? string.Empty) + ((text4 != null) ? "\n\n" : string.Empty) + (text4 ?? string.Empty) + ((text5 != null) ? " " : string.Empty) + (text5 ?? string.Empty);
		}

		protected override void NoVolatilStared()
		{
			base.NoVolatilStared();
			if (showSmallMsgOnApplied)
			{
				ShowBuffAppliedMsg();
			}
			if (showSmallMsgOnStart && !base.wasStarted)
			{
				ShowBuffStaredMsg();
			}
		}

		public void ShowBuffStaredMsg()
		{
			Singleton<MainCanvas>.instance.MostrartMsg("Buff Added", LocalizedText(), msgDuration, waitInFront: true, null, 16f);
		}

		public void ShowBuffAppliedMsg()
		{
			Singleton<MainCanvas>.instance.MostrartMsg("Buff Applied", LocalizedText(), msgDuration, waitInFront: true, null, 16f);
		}

		protected override void NoVolatilEnded()
		{
			base.NoVolatilEnded();
			if (!base.wasEnded && showSmallMsgOnEnd)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Buff Removed", LocalizedText(), 5f, waitInFront: true, null, 16f);
			}
		}

		protected override void GuardarEventoAMemoria(IJsonMemoryNode eventoMem)
		{
			base.GuardarEventoAMemoria(eventoMem);
			eventoMem.AddData("showSmallMsgOnStart", showSmallMsgOnStart);
			eventoMem.AddData("showSmallMsgOnEnd", showSmallMsgOnEnd);
			eventoMem.AddData("showSmallMsgOnApplied", showSmallMsgOnApplied);
			eventoMem.AddData("msgDuration", msgDuration);
			eventoMem.AddData("localizedText", localizedText);
		}

		protected override void CargarEventoDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			base.CargarEventoDesdeMemoria(eventoMem, eventoID);
			showSmallMsgOnStart = eventoMem.FindDataBool("showSmallMsgOnStart", defaultValue: false);
			showSmallMsgOnEnd = eventoMem.FindDataBool("showSmallMsgOnEnd", defaultValue: false);
			showSmallMsgOnApplied = eventoMem.FindDataBool("showSmallMsgOnApplied", defaultValue: false);
			msgDuration = eventoMem.FindDataFloat("msgDuration", 5f);
			localizedText = eventoMem.FindData("localizedText");
		}

		public void UpdateQualityAndVisibility(float min, float med, float max, float value, float outPower, bool notInverted)
		{
			UpdateQuality(min, med, max, value, outPower, notInverted, out var weight);
			if (MathfExtension.AlmostEqual(med, 1f, 0.001f))
			{
				hideFromUI = value > 0.99f && value < 1.01f;
			}
			else if (MathfExtension.AlmostEqual(med, 0f, 0.001f))
			{
				hideFromUI = value > -0.01f && value < 0.01f;
			}
			else
			{
				hideFromUI = (double)Mathf.Abs(weight - 0.5f) < 0.000567;
			}
		}
	}
}
