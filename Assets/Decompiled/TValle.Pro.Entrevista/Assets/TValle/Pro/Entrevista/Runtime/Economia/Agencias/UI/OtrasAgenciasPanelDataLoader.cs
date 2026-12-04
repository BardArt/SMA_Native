using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas;
using Assets.TValle.UI.Runtime.Drawing.ItemsYDetallesDeItems.Paneles;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.UI
{
	[RequireComponent(typeof(PanelDeItemsYDetallesDeItems))]
	public class OtrasAgenciasPanelDataLoader : CustomMonobehaviour
	{
		private PanelDeItemsYDetallesDeItems m_panel;

		[SerializeField]
		private List<string> m_historialSeleccionados = new List<string>();

		private string Accion1US = "Dispatch her";

		private string Accion1ConfirmacionMsgUS = "Are you sure you want to dispatch her to this other agency?";

		private string positiveUS = "Beneficial";

		private string negativeUS = "Unproductive";

		private string requeridoPositivoUS = "Make sure she has these qualities before sending her to this agency.";

		private string requeridoNegativoUS = "Ensure that she does not have these flaws at all.";

		private string bonusPositivoUS = "Bonus <color=green>++</color>";

		private string bonusNigativoUS = "Bonus <color=red>--</color>";

		private string requerimientosUS = "Requirements";

		private string subTitleUS = "Default Payment: {0} Relationship Bonuses: <color=#{1}>{2}</color>";

		[Obsolete]
		private static List<MemberInfo> acendenciaTemp = new List<MemberInfo>();

		private static readonly Color tier1 = Color.Lerp(Color.black, Color.white, 0.2f);

		private static readonly Color tier2 = Color.Lerp(Color.black, Color.green, 0.2f);

		private static readonly Color tier3 = Color.Lerp(Color.black, Color.magenta, 0.2f);

		private static readonly Color tier4 = Color.Lerp(Color.black, Color.Lerp(Color.red, Color.yellow, 0.5f), 0.2f);

		public PanelDeItemsYDetallesDeItems panel => m_panel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Accion1US = Accion1US.GetLocalizedText();
			Accion1ConfirmacionMsgUS = Accion1ConfirmacionMsgUS.GetLocalizedText();
			positiveUS = positiveUS.GetLocalizedText();
			negativeUS = negativeUS.GetLocalizedText();
			requeridoPositivoUS = requeridoPositivoUS.GetLocalizedText();
			requeridoNegativoUS = requeridoNegativoUS.GetLocalizedText();
			requerimientosUS = requerimientosUS.GetLocalizedText();
			subTitleUS = subTitleUS.GetLocalizedText();
			m_panel = GetComponent<PanelDeItemsYDetallesDeItems>();
			m_panel.loading += M_panel_loading;
			m_panel.loadingItems += M_panel_loadingItems;
			m_panel.loadingDetalles += M_panel_loadingDetalles;
			m_panel.itemsFavoriteStateChanged += M_panel_itemsFavoriteStateChanged;
			m_panel.itemsClicked += M_panel_itemsClicked;
			m_panel.accion1Clicked += M_panel_accion1Clicked;
		}

		private void M_panel_loading(ref InformacionDetalladaDeItemsModelo modelo, PanelDeItemsYDetallesDeItems sender)
		{
			modelo.detalles = new DetallesDeItemModelo();
			modelo.detalles.accion1Label = Accion1US;
			modelo.detalles.accion1ConfirmacionPregunta = Accion1ConfirmacionMsgUS;
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias", crear: true);
			modelo.agenciasListaModelo.soloFavoritos = node.FindDataBool("soloFavoritos", defaultValue: false);
			((ISerializedDataContainer)node).TryFindDataArrayEmpty<string>("m_historialSeleccionados", out m_historialSeleccionados);
		}

		private void M_panel_loadingItems(bool soloFavoritos, string buscando, ref InformacionDetalladaDeItemsModelo modelo, PanelDeItemsYDetallesDeItems sender)
		{
			IReadOnlyList<Agencia> agencias = Singleton<OtrasAgencias>.instance.agencias;
			IEnumerable<Agencia> source = (from a in m_historialSeleccionados.Select((string id) => agencias.FirstOrDefault((Agencia a) => a.ID == id)).Distinct()
				where a != null
				select a).Concat(agencias).Distinct();
			IJsonMemoryNode memAgencias = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias", crear: true);
			memAgencias.AddData("soloFavoritos", soloFavoritos);
			IEnumerable<Agencia> enumerable = source.Where(delegate(Agencia ag)
			{
				IJsonMemoryNode node = memAgencias.FindChildNotNull<IJsonMemoryNode>(ag.ID);
				bool flag = node.FindDataBool("EsFav", defaultValue: false);
				if (soloFavoritos && !flag)
				{
					return false;
				}
				return !ag.nombre.Filtrado(buscando) && (!ag.blockeada || node.FindDataBool("EsUnlocked", defaultValue: false));
			});
			enumerable = enumerable.Where((Agencia ag) => !memAgencias.FindChildNotNull<IJsonMemoryNode>(ag.ID).FindDataBool("Used", defaultValue: false)).Concat(enumerable).Distinct();
			IEnumerable<ItemsListaModelo.Item> collection = enumerable.Select(delegate(Agencia ag)
			{
				IJsonMemoryNode node = memAgencias.FindChildNotNull<IJsonMemoryNode>(ag.ID);
				return new ItemsListaModelo.Item(ag.ID, ag.nombre, node.FindDataBool("EsFav", defaultValue: false), CalcularColorReward(ag.incomeConfig.incomePercentage), (!node.FindDataBool("Used", defaultValue: false)) ? "New!" : null);
			});
			modelo.agenciasListaModelo.items.Clear();
			modelo.agenciasListaModelo.items.AddRange(collection);
		}

		private void M_panel_loadingDetalles(ItemsListaModelo.Item item, int index, ref DetallesDeItemModelo modelo, PanelDeItemsYDetallesDeItems sender)
		{
			Agencia agencia = Singleton<OtrasAgencias>.instance.ObtenerAgencia(item.ID);
			modelo.nombre = agencia.nombre;
			float num = 1f;
			ModificadorDeIngresosDeAgenciasDeCharacter modificadorDeIngresosDeAgenciasDeCharacter = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<ModificadorDeIngresosDeAgenciasDeCharacter>();
			if (modificadorDeIngresosDeAgenciasDeCharacter != null && !string.IsNullOrWhiteSpace(agencia?.ID))
			{
				num = modificadorDeIngresosDeAgenciasDeCharacter.GetModifiacableDeAgencia(agencia.ID)?.ModificarValor(1f) ?? 1f;
			}
			float f = num * 100f - 100f;
			if (num > 1f)
			{
				modelo.subTitle = string.Format(subTitleUS, agencia.incomeConfig.defaultIncome.ToString("C2"), ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.green, Color.white, 0.2f)), "+" + f + " %");
			}
			else if (num < 1f)
			{
				modelo.subTitle = string.Format(subTitleUS, agencia.incomeConfig.defaultIncome.ToString("C2"), ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.red, Color.white, 0.2f)), "-" + Mathf.Abs(f) + " %");
			}
			else
			{
				modelo.subTitle = string.Format(subTitleUS, agencia.incomeConfig.defaultIncome.ToString("C2"), ColorUtility.ToHtmlStringRGB(Color.white), f + " %");
			}
			modelo.descripcion = agencia.descripcion.GetLocalizedText();
			modelo.subDetallesDeItemModelo.nombre = requerimientosUS;
			modelo.subDetallesDeItemModelo.subDetallesIzq.nombre = positiveUS;
			modelo.subDetallesDeItemModelo.subDetallesDer.nombre = negativeUS;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias/" + item.ID, crear: true);
			modelo.subDetallesDeItemModelo.subDetallesIzq.subDetalles.Clear();
			foreach (Agencia.Requerimiento requerimiento in agencia.requerimientos)
			{
				listaDeSubDetallesDeItemModelo.Par item2 = ProducirParV2(requerimiento, requeridoPositivoUS, unlocked: true);
				modelo.subDetallesDeItemModelo.subDetallesIzq.subDetalles.Add(item2);
			}
			foreach (Agencia.Bonus bonuse in agencia.bonuses)
			{
				bool unlocked = jsonMemoryNode.FindChildNotNull<IJsonMemoryNode>(bonuse.rutaV2).FindDataBool("EsUnlocked", defaultValue: false);
				listaDeSubDetallesDeItemModelo.Par par = ProducirParV2(bonuse, bonusPositivoUS, unlocked);
				par.label1 = "<color=green>" + par.label1 + "</color>";
				par.label2 = "<size=12>" + par.label2 + "</size>";
				modelo.subDetallesDeItemModelo.subDetallesIzq.subDetalles.Add(par);
			}
			modelo.subDetallesDeItemModelo.subDetallesDer.subDetalles.Clear();
			foreach (Agencia.AntiRequerimiento antiRequerimiento in agencia.antiRequerimientos)
			{
				listaDeSubDetallesDeItemModelo.Par item3 = ProducirParV2(antiRequerimiento, requeridoNegativoUS, unlocked: true);
				modelo.subDetallesDeItemModelo.subDetallesDer.subDetalles.Add(item3);
			}
			foreach (Agencia.Bonus antiBonuse in agencia.antiBonuses)
			{
				bool unlocked2 = jsonMemoryNode.FindChildNotNull<IJsonMemoryNode>(antiBonuse.rutaV2).FindDataBool("EsUnlocked", defaultValue: false);
				listaDeSubDetallesDeItemModelo.Par par2 = ProducirParV2(antiBonuse, bonusNigativoUS, unlocked2);
				par2.label1 = "<color=red>" + par2.label1 + "</color>";
				par2.label2 = "<size=12>" + par2.label2 + "</size>";
				modelo.subDetallesDeItemModelo.subDetallesDer.subDetalles.Add(par2);
			}
		}

		private void M_panel_itemsFavoriteStateChanged(bool newValue, ItemsListaModelo.Item item, PanelDeItemsYDetallesDeItems sender)
		{
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias/" + item.ID, crear: true).AddData("EsFav", newValue);
		}

		private void M_panel_itemsClicked(ItemsListaModelo.Item item, PanelDeItemsYDetallesDeItems sender)
		{
		}

		private void M_panel_accion1Clicked(string itemID, DetallesDeItemModelo detalles, PanelDeItemsYDetallesDeItems sender)
		{
			for (int num = m_historialSeleccionados.Count - 1; num >= 0; num--)
			{
				if (m_historialSeleccionados[num] == itemID)
				{
					m_historialSeleccionados.RemoveAt(num);
				}
			}
			m_historialSeleccionados.Insert(0, itemID);
			try
			{
				while (m_historialSeleccionados.Count > 3)
				{
					m_historialSeleccionados.RemoveAt(3);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias", crear: true).AddData("m_historialSeleccionados", m_historialSeleccionados);
		}

		private listaDeSubDetallesDeItemModelo.Par ProducirParV2(Agencia.RequerimientoBase req, string label3, bool unlocked)
		{
			if (!unlocked)
			{
				return new listaDeSubDetallesDeItemModelo.Par("??????????", "????", label3);
			}
			OtrasAgencias.GetMsgDeRequerimientoV2(req, out var label4, out var value);
			return new listaDeSubDetallesDeItemModelo.Par(label4.ToString(), value.ToString(), label3);
		}

		[Obsolete]
		private listaDeSubDetallesDeItemModelo.Par ProducirPar(Agencia.RequerimientoBase req, string label3, bool unlocked)
		{
			try
			{
				if (!unlocked)
				{
					return new listaDeSubDetallesDeItemModelo.Par("????", "????", label3);
				}
				PropertyInfo memberNestedOptimizado = typeof(InterpretacionCompletaDeFemale).GetMemberNestedOptimizado<PropertyInfo>(BindingFlags.Instance | BindingFlags.Public, req.rutaSeparada, acendenciaTemp);
				Enum enumValue = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, req.valorPrimario);
				Enum enumValue2 = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, req.valorSegundario);
				Enum enumValue3 = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, req.valorTerciario);
				string text = (Attribute.GetCustomAttribute(memberNestedOptimizado, typeof(LabelLocalizadoAttribute)) as LabelLocalizadoAttribute).text;
				for (int num = acendenciaTemp.Count - 1; num >= 0; num--)
				{
					string text2 = (Attribute.GetCustomAttribute(acendenciaTemp[num], typeof(LabelLocalizadoAttribute)) as LabelLocalizadoAttribute).text;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						text = text2 + "->" + text;
					}
				}
				string text3 = TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue, "US").FirstLetterToUpperCaseOthersToLower();
				if (req.usarValorSegundario)
				{
					text3 = text3 + ", " + TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue2, "US").FirstLetterToUpperCaseOthersToLower();
				}
				if (req.usarValorTerciario)
				{
					text3 = text3 + ", " + TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue3, "US").FirstLetterToUpperCaseOthersToLower();
				}
				return new listaDeSubDetallesDeItemModelo.Par(text, text3, label3);
			}
			finally
			{
				acendenciaTemp.Clear();
			}
		}

		private Color CalcularColorReward(float percentage)
		{
			percentage = Mathf.Clamp(percentage, 0f, 100f);
			float num = Mathf.InverseLerp(0f, 100f, percentage).OutPow(6f);
			if (num < 0.3333f)
			{
				return Color.Lerp(tier1, tier2, Mathf.InverseLerp(0f, 0.3333f, num));
			}
			if (num < 0.66666f)
			{
				return Color.Lerp(tier2, tier3, Mathf.InverseLerp(0.3333f, 0.66666f, num));
			}
			return Color.Lerp(tier3, tier4, Mathf.InverseLerp(0.66666f, 1f, num));
		}

		private string CalcularHtmlColorRisk(Interpretacion.Capacidad risk)
		{
			return ColorUtility.ToHtmlStringRGB(CalcularColorRisk(risk));
		}

		private Color CalcularColorRisk(Interpretacion.Capacidad risk)
		{
			return risk switch
			{
				Interpretacion.Capacidad.veryLow => Color.green, 
				Interpretacion.Capacidad.low => Color.green * 0.5f + Color.white * 0.5f, 
				Interpretacion.Capacidad.medium => Color.white, 
				Interpretacion.Capacidad.high => Color.red * 0.5f + Color.white * 0.5f, 
				Interpretacion.Capacidad.veryHigh => Color.red, 
				_ => throw new ArgumentOutOfRangeException(risk.ToString()), 
			};
		}
	}
}
