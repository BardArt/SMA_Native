using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.InIc;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.UI;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Modales;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Reflecciones
{
	public class DibujadorDynamico
	{
		public class ExtraData
		{
			public OverridesParaMienbros overrides = new OverridesParaMienbros();

			public ExtraDataParaModel paraModel = new ExtraDataParaModel();

			public ExtraDataParaType paraType = new ExtraDataParaType();

			public HashSet<IUIElemento> todosLosDibujados = new HashSet<IUIElemento>();
		}

		public class OverridesParaMienbros
		{
			public Dictionary<(Type, string, int), OverridesParaMienbro> overrides = new Dictionary<(Type, string, int), OverridesParaMienbro>();

			public void AddTo(object model, string memberName, Attribute @override, int index = -1)
			{
				GetNotNull(model, memberName, index).attributes.Add(@override);
			}

			public IEnumerable<Attribute> Concat(IEnumerable<Attribute> original, Type modelType, string memberName, int index = -1)
			{
				(Type, string, int) key = (modelType, memberName, index);
				if (overrides.TryGetValue(key, out var value))
				{
					return original.Concat(value.attributes);
				}
				return original;
			}

			public IEnumerable<Attribute> Concat(IEnumerable<Attribute> original, object model, string memberName, int index = -1)
			{
				Type type = model.GetType();
				return Concat(original, type, memberName, index);
			}

			public OverridesParaMienbro GetNotNull(object model, string memberName, int index = -1)
			{
				Type type = model.GetType();
				return GetNotNull(type, memberName, index);
			}

			public OverridesParaMienbro GetNotNull(Type modelType, string memberName, int index = -1)
			{
				(Type, string, int) key = (modelType, memberName, index);
				if (!overrides.TryGetValue(key, out var value))
				{
					value = new OverridesParaMienbro();
					overrides.Add(key, value);
				}
				return value;
			}
		}

		public class OverridesParaMienbro
		{
			public List<Attribute> attributes = new List<Attribute>();
		}

		public class ExtraDataParaModel
		{
			public HashSet<object> modelAdded = new HashSet<object>();

			public Dictionary<(object, string), List<Func<object>>> dataDelegates = new Dictionary<(object, string), List<Func<object>>>();
		}

		public class ExtraDataParaType
		{
			public List<MemberInfo> miembrosV2 = new List<MemberInfo>();

			public Dictionary<(Type, string), MemberInfo> miembrosDiccV2 = new Dictionary<(Type, string), MemberInfo>();

			public HashSet<Type> typesAdded = new HashSet<Type>();

			public Dictionary<(Type, string), List<Func<bool>>> activatedDelegates = new Dictionary<(Type, string), List<Func<bool>>>();

			public Dictionary<(Type, string), ConfirmacionHandler> confirmables = new Dictionary<(Type, string), ConfirmacionHandler>();

			public Dictionary<(Type, string), MethodInfo> secondaryActions = new Dictionary<(Type, string), MethodInfo>();

			public Dictionary<(Type, string), MethodInfo> voidMethodInfo = new Dictionary<(Type, string), MethodInfo>();

			public Dictionary<(Type, string), Func<bool>> ignoreIf = new Dictionary<(Type, string), Func<bool>>();

			public Dictionary<(Type, string), LabelDinamicoAttribute.LabelDinamicaHandler> labelDinamicos = new Dictionary<(Type, string), LabelDinamicoAttribute.LabelDinamicaHandler>();

			public Dictionary<(Type, string), List<DescripcionDinamicaAttribute.DescripcionDinamicaHandler>> descripcionesDinamicas = new Dictionary<(Type, string), List<DescripcionDinamicaAttribute.DescripcionDinamicaHandler>>();

			public Dictionary<(Type, string), Func<IUIPanel, IList<IUIElemento>>> selfDrawingListMetodo = new Dictionary<(Type, string), Func<IUIPanel, IList<IUIElemento>>>();

			public Dictionary<(Type, string), Func<IUIPanel, IUIElemento>> selfDrawingMetodo = new Dictionary<(Type, string), Func<IUIPanel, IUIElemento>>();

			public HashSet<(Type, string)> selfDrawingSetConfigByDibujador = new HashSet<(Type, string)>();
		}

		public class ModelEstructura
		{
			public object modelParent;

			public object modelCurrent;

			public int index = -1;

			public MemberInfo currentInfoInModel;

			public IEnumerable<Attribute> attributes;

			public List<ModelEstructura> children = new List<ModelEstructura>();

			public void SetValue(object value)
			{
				FieldInfo fieldInfo = currentInfoInModel as FieldInfo;
				if (fieldInfo != null)
				{
					Type fieldType = fieldInfo.FieldType;
					if (fieldType != value.GetType())
					{
						value = Convert.ChangeType(value, fieldType);
					}
					fieldInfo.SetValue(modelParent, value);
					return;
				}
				PropertyInfo propertyInfo = currentInfoInModel as PropertyInfo;
				if (propertyInfo != null)
				{
					Type propertyType = propertyInfo.PropertyType;
					if (propertyType != value.GetType())
					{
						value = Convert.ChangeType(value, propertyType);
					}
					propertyInfo.SetValue(modelParent, value);
					return;
				}
				throw new ArgumentOutOfRangeException();
			}

			public object GetValue()
			{
				FieldInfo fieldInfo = currentInfoInModel as FieldInfo;
				if (fieldInfo != null)
				{
					return fieldInfo.GetValue(modelParent);
				}
				PropertyInfo propertyInfo = currentInfoInModel as PropertyInfo;
				if (propertyInfo != null)
				{
					return propertyInfo.GetValue(modelParent);
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		private static DibujadorDynamico m_instance;

		private List<TextoLocalizadoAttribute> m_TempTEXTLOCAL = new List<TextoLocalizadoAttribute>();

		private List<TValleUILocalTextAttribute> m_TempTEXTLOCAL_Modding = new List<TValleUILocalTextAttribute>();

		private const string TodosKey = "TODOS*TODOS*TODOS";

		private static HashSet<IUIElemento> m_elementosTEMP = new HashSet<IUIElemento>();

		private static ConditionalWeakTable<object, Coroutine> m_CoroutineDePedido = new ConditionalWeakTable<object, Coroutine>();

		public static DibujadorDynamico instance
		{
			get
			{
				if (m_instance == null)
				{
					m_instance = new DibujadorDynamico();
				}
				return m_instance;
			}
		}

		private T_Buscando GetAttribute<T_Buscando>(IEnumerable<Attribute> atributes) where T_Buscando : class
		{
			if (atributes == null)
			{
				return null;
			}
			foreach (Attribute atribute in atributes)
			{
				if (atribute is T_Buscando result)
				{
					return result;
				}
			}
			return null;
		}

		private T_Buscando TryGetAttributeAt<T_Buscando>(IEnumerable<Attribute> atributes, int index) where T_Buscando : class
		{
			if (atributes == null)
			{
				return null;
			}
			IEnumerable<Attribute> source = atributes.Where((Attribute i) => i is T_Buscando);
			int num = source.Count();
			if (num == 0 || index < 0)
			{
				return null;
			}
			int index2 = index % num;
			try
			{
				return source.ElementAt(index2) as T_Buscando;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private T_Buscando TryGetAttributeFirst<T_Buscando>(IEnumerable<Attribute> atributes) where T_Buscando : class
		{
			if (atributes == null)
			{
				return null;
			}
			return atributes.Where((Attribute i) => i is T_Buscando).FirstOrDefault() as T_Buscando;
		}

		private T_Buscando TryGetAttributeLast<T_Buscando>(IEnumerable<Attribute> atributes) where T_Buscando : class
		{
			if (atributes == null)
			{
				return null;
			}
			IEnumerable<Attribute> source = atributes.Where((Attribute i) => i is T_Buscando);
			int num = source.Count();
			if (num == 0)
			{
				return null;
			}
			int index = (num - 1) % num;
			try
			{
				return source.ElementAt(index) as T_Buscando;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private IList<TextoLocalizadoAttribute> GetCurrentLocalizationsOrDefault<T_Buscando>(IEnumerable<Attribute> atributes, string defaultText, string defaultLocal) where T_Buscando : TextoLocalizadoAttribute, new()
		{
			try
			{
				List<TextoLocalizadoAttribute> list = new List<TextoLocalizadoAttribute>();
				foreach (Attribute atribute in atributes)
				{
					if (atribute is T_Buscando)
					{
						m_TempTEXTLOCAL.Add((T_Buscando)atribute);
					}
				}
				if (m_TempTEXTLOCAL.Count == 0)
				{
					list.Add(new T_Buscando
					{
						text = defaultText.GetLocalizedText(),
						localizationID = defaultLocal
					});
					return list;
				}
				if (m_TempTEXTLOCAL.Count == 1)
				{
					list.Add(m_TempTEXTLOCAL[0]);
					return list;
				}
				string cultura = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura;
				foreach (TextoLocalizadoAttribute item in m_TempTEXTLOCAL)
				{
					if (string.Equals(cultura, item.localizationID, StringComparison.InvariantCultureIgnoreCase))
					{
						list.Add(item);
					}
				}
				if (list.Count == 0)
				{
					list.Add(new T_Buscando
					{
						text = defaultText.GetLocalizedText(),
						localizationID = defaultLocal
					});
					return list;
				}
				return list;
			}
			finally
			{
				m_TempTEXTLOCAL.Clear();
			}
		}

		private IList<TextoLocalizadoAttribute> GetCurrentLocalizations<T_Buscando>(IEnumerable<Attribute> atributes) where T_Buscando : TextoLocalizadoAttribute
		{
			try
			{
				List<TextoLocalizadoAttribute> list = new List<TextoLocalizadoAttribute>();
				foreach (Attribute atribute in atributes)
				{
					if (atribute is T_Buscando)
					{
						m_TempTEXTLOCAL.Add((T_Buscando)atribute);
					}
				}
				if (m_TempTEXTLOCAL.Count == 0)
				{
					return null;
				}
				if (m_TempTEXTLOCAL.Count == 1)
				{
					list.Add(m_TempTEXTLOCAL[0]);
					return list;
				}
				string cultura = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura;
				foreach (TextoLocalizadoAttribute item in m_TempTEXTLOCAL)
				{
					if (string.Equals(cultura, item.localizationID, StringComparison.InvariantCultureIgnoreCase))
					{
						list.Add(item);
					}
				}
				if (list.Count == 0)
				{
					return null;
				}
				return list;
			}
			finally
			{
				m_TempTEXTLOCAL.Clear();
			}
		}

		private IList<TextoLocalizadoAttribute> GetCurrentLocalizationsOrDefault<T_Buscando>(MemberInfo fieldInfo, string defaultText, string defaultLocal) where T_Buscando : TextoLocalizadoAttribute, new()
		{
			return GetCurrentLocalizationsOrDefault<T_Buscando>(fieldInfo.GetCustomAttributes(), defaultText, defaultLocal);
		}

		private IList<TextoLocalizadoAttribute> GetCurrentLocalizations<T_Buscando>(MemberInfo fieldInfo) where T_Buscando : TextoLocalizadoAttribute
		{
			return GetCurrentLocalizations<T_Buscando>(fieldInfo.GetCustomAttributes());
		}

		private TextoLocalizadoAttribute GetCurrentLocalizationOrDefault<T_Buscando>(IEnumerable<Attribute> atributes, string defaultText, string defaultLocal) where T_Buscando : TextoLocalizadoAttribute, new()
		{
			try
			{
				foreach (Attribute atribute in atributes)
				{
					if (atribute is T_Buscando)
					{
						m_TempTEXTLOCAL.Add((T_Buscando)atribute);
					}
				}
				if (m_TempTEXTLOCAL.Count == 0)
				{
					return new T_Buscando
					{
						text = defaultText.GetLocalizedText(),
						localizationID = defaultLocal
					};
				}
				if (m_TempTEXTLOCAL.Count == 1)
				{
					return m_TempTEXTLOCAL[0];
				}
				string cultura = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura;
				foreach (TextoLocalizadoAttribute item in m_TempTEXTLOCAL)
				{
					if (string.Equals(cultura, item.localizationID, StringComparison.InvariantCultureIgnoreCase))
					{
						return item;
					}
				}
				return m_TempTEXTLOCAL[0];
			}
			finally
			{
				m_TempTEXTLOCAL.Clear();
			}
		}

		public string GetCurrentLabelOrDefaul<T_Buscando>(Type type) where T_Buscando : TextoLocalizadoAttribute
		{
			TextoLocalizadoAttribute currentLocalization = GetCurrentLocalization<T_Buscando>(type);
			if (currentLocalization == null)
			{
				return type.Name;
			}
			return currentLocalization.text.GetLocalizedText();
		}

		public TextoLocalizadoAttribute GetCurrentLocalization<T_Buscando>(Type type) where T_Buscando : TextoLocalizadoAttribute
		{
			IEnumerable<T_Buscando> customAttributes = type.GetCustomAttributes<T_Buscando>();
			return GetCurrentLocalization<T_Buscando>(customAttributes);
		}

		private TextoLocalizadoAttribute GetCurrentLocalization<T_Buscando>(IEnumerable<Attribute> atributes) where T_Buscando : TextoLocalizadoAttribute
		{
			try
			{
				foreach (Attribute atribute in atributes)
				{
					if (atribute is T_Buscando)
					{
						m_TempTEXTLOCAL.Add((T_Buscando)atribute);
					}
				}
				if (m_TempTEXTLOCAL.Count == 0)
				{
					return null;
				}
				if (m_TempTEXTLOCAL.Count == 1)
				{
					return m_TempTEXTLOCAL[0];
				}
				string cultura = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura;
				foreach (TextoLocalizadoAttribute item in m_TempTEXTLOCAL)
				{
					if (string.Equals(cultura, item.localizationID, StringComparison.InvariantCultureIgnoreCase))
					{
						return item;
					}
				}
				return m_TempTEXTLOCAL[0];
			}
			finally
			{
				m_TempTEXTLOCAL.Clear();
			}
		}

		public TextoLocalizadoAttribute GetCurrentLocalization<T_Buscando>(MemberInfo fieldInfo) where T_Buscando : TextoLocalizadoAttribute
		{
			return GetCurrentLocalization<T_Buscando>(fieldInfo.GetCustomAttributes());
		}

		private TextoLocalizadoAttribute GetCurrentLocalizationOrDefault<T_Buscando>(MemberInfo fieldInfo, string defaultText, string defaultLocal) where T_Buscando : TextoLocalizadoAttribute, new()
		{
			return GetCurrentLocalizationOrDefault<T_Buscando>(fieldInfo.GetCustomAttributes(), defaultText, defaultLocal);
		}

		private TValleUILocalTextAttribute GetCurrentLocalizationModding<T_Buscando>(IEnumerable<Attribute> atributes) where T_Buscando : TValleUILocalTextAttribute
		{
			try
			{
				foreach (Attribute atribute in atributes)
				{
					if (atribute is T_Buscando)
					{
						m_TempTEXTLOCAL_Modding.Add((T_Buscando)atribute);
					}
				}
				if (m_TempTEXTLOCAL_Modding.Count == 0)
				{
					return null;
				}
				if (m_TempTEXTLOCAL_Modding.Count == 1)
				{
					return m_TempTEXTLOCAL_Modding[0];
				}
				SmaLanguage language = ParseLocal(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
				foreach (TValleUILocalTextAttribute item in m_TempTEXTLOCAL_Modding)
				{
					if (language == item.localizationID)
					{
						return item;
					}
				}
				return m_TempTEXTLOCAL_Modding[0];
			}
			finally
			{
				m_TempTEXTLOCAL_Modding.Clear();
			}
		}

		private IList<TValleUILocalTextAttribute> GetCurrentLocalizationsModding<T_Buscando>(IEnumerable<Attribute> atributes) where T_Buscando : TValleUILocalTextAttribute
		{
			try
			{
				List<TValleUILocalTextAttribute> list = new List<TValleUILocalTextAttribute>();
				foreach (Attribute atribute in atributes)
				{
					if (atribute is T_Buscando)
					{
						m_TempTEXTLOCAL_Modding.Add((T_Buscando)atribute);
					}
				}
				if (m_TempTEXTLOCAL_Modding.Count == 0)
				{
					return null;
				}
				if (m_TempTEXTLOCAL_Modding.Count == 1)
				{
					list.Add(m_TempTEXTLOCAL_Modding[0]);
					return list;
				}
				SmaLanguage language = ParseLocal(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
				foreach (TValleUILocalTextAttribute item in m_TempTEXTLOCAL_Modding)
				{
					if (language == item.localizationID)
					{
						list.Add(item);
					}
				}
				if (list.Count == 0)
				{
					return null;
				}
				return list;
			}
			finally
			{
				m_TempTEXTLOCAL_Modding.Clear();
			}
		}

		[Obsolete("ahora no se cambia a Localizacion si no a DisplayLocalizacion", true)]
		private SmaLanguage ParseLocal(Localizacion gameLocal)
		{
			return gameLocal switch
			{
				Localizacion.None => SmaLanguage.None, 
				Localizacion.US => SmaLanguage.en, 
				Localizacion.ES => throw new NotImplementedException(), 
				_ => throw new ArgumentOutOfRangeException(gameLocal.ToString()), 
			};
		}

		private SmaLanguage ParseLocal(DisplayLocalizacion gameLocal)
		{
			switch (gameLocal)
			{
			case DisplayLocalizacion.None:
			case DisplayLocalizacion.US:
				return SmaLanguage.en;
			case DisplayLocalizacion.ES:
				return SmaLanguage.es;
			case DisplayLocalizacion.CH:
				return SmaLanguage.ch;
			case DisplayLocalizacion.TW:
				return SmaLanguage.tw;
			case DisplayLocalizacion.RU:
				return SmaLanguage.ru;
			case DisplayLocalizacion.PT:
				return SmaLanguage.pt;
			case DisplayLocalizacion.KO:
				return SmaLanguage.ko;
			default:
				throw new ArgumentOutOfRangeException(gameLocal.ToString());
			}
		}

		private IUIPanel InstanciarPanel(object model, FieldInfo fieldInfoInParentModel, int index, IEnumerable<Attribute> panelAtributes, ExtraData extraData, IUIPanel parentPanel)
		{
			TipoDePanel tipoDePanel = (GetAttribute<PanelAttribute>(panelAtributes)?.tipo).GetValueOrDefault();
			if (tipoDePanel == TipoDePanel.None)
			{
				tipoDePanel = TipoDePanel.scrollableFlotante;
			}
			IUIPanel iUIPanel = tipoDePanel switch
			{
				TipoDePanel.scrollableFlotante => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollablePanel), 
				TipoDePanel.nestedContainer => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.nestedContainer), 
				TipoDePanel.nestedContainerConTitulo => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.nestedContainerConTitulo), 
				TipoDePanel.panel1by1 => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.panel1by1), 
				TipoDePanel.panel1by3 => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.panel1by3), 
				TipoDePanel.panel1by3Detalles => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.panel1by3Detalles), 
				TipoDePanel.scrollableDePortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollablePortraitPanel), 
				TipoDePanel.scrollableFlotanteBuscable => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollablePanelDeItemsConBuscador), 
				TipoDePanel.scrollableFlotanteBuscableDePortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollablePanelDePortraitsConBuscador), 
				TipoDePanel.scrollableDePosePortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollablePosePortraitPanel), 
				TipoDePanel.scrollableDeGesturePortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollableGesturePortraitPanel), 
				TipoDePanel.scrollableDeMakeoverPortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollableMakeoverPortraitPanel), 
				TipoDePanel.scrollableDeOutfitPortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollableOutfitPortraitPanel), 
				TipoDePanel.scrollableWorkingModelsPortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollableWorkingModelsPortraitsPanel), 
				TipoDePanel.scrollableDeInterpretationProfilePortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollableProfilePortraitPanel), 
				TipoDePanel.scrollableJobPortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollableJobPortraitPanel), 
				TipoDePanel.scrollableOfficePortraits => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.scrollableOfficePortraitPanel), 
				TipoDePanel.autoRatingPortraitEditor => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.autoRatingProfilesEditor), 
				TipoDePanel.autoRatingProfilesDeGrupos => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.autoRatingProfilesDeGruposPanel), 
				TipoDePanel.hueContraintPanel => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.colorContainer), 
				TipoDePanel.thanks => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.thanksPanel), 
				TipoDePanel.objectivesPanel => UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.objectivesPanel), 
				_ => throw new ArgumentOutOfRangeException(tipoDePanel.ToString()), 
			};
			IPanelLayoutAttribute overrideingLayout = null;
			PanelAttribute attribute = GetAttribute<PanelAttribute>(panelAtributes);
			if (attribute != null)
			{
				string panelLayoutDynamicMethodTarget = attribute.panelLayoutDynamicMethodTarget;
				MethodInfo methodInfo = extraData.paraType.miembrosDiccV2.GetValueOrDefault((model.GetType(), panelLayoutDynamicMethodTarget), null) as MethodInfo;
				if (methodInfo != null)
				{
					if (methodInfo.GetParameters().Length != 0)
					{
						Debug.LogException(new NotSupportedException("metodo debe tener zero parametros. en metodo: " + methodInfo.Name + " de modelo: " + fieldInfoInParentModel.Name));
					}
					if (methodInfo.ReturnType != typeof(IPanelLayoutAttribute))
					{
						Debug.LogException(new NotSupportedException("Se necesita Return type tipo :" + typeof(IPanelLayoutAttribute).Name + ". en metodo: " + methodInfo.Name + " de modelo: " + fieldInfoInParentModel.Name));
					}
					PanelLayoutDinamicaHandler panelLayoutDinamicaHandler;
					try
					{
						panelLayoutDinamicaHandler = (PanelLayoutDinamicaHandler)methodInfo.CreateDelegate(typeof(PanelLayoutDinamicaHandler), model);
					}
					catch (Exception ex)
					{
						Debug.LogException(new NotSupportedException(ex.Message, ex));
						panelLayoutDinamicaHandler = null;
					}
					if (panelLayoutDinamicaHandler != null)
					{
						overrideingLayout = panelLayoutDinamicaHandler();
					}
				}
			}
			if (parentPanel != null)
			{
				addUIElementoAPanel(parentPanel, iUIPanel, panelAtributes, overrideingLayout);
			}
			setPanelAlyoutGroupAttributes(model, iUIPanel, panelAtributes, extraData.paraType.miembrosV2, overrideingLayout);
			setPanelAttributes(model, iUIPanel, panelAtributes, extraData.paraType.miembrosV2);
			setSize(model, (UIElemento)iUIPanel, panelAtributes, extraData.paraType.miembrosV2, overrideingLayout);
			return iUIPanel;
		}

		private IUIElemento dibujarUIElemento(IUIPanel panel, MemberInfo memberInfo, object modelOwner, IEnumerable<Attribute> attr, ExtraData extradata, int indexOverrider = -1)
		{
			if (modelOwner == null || memberInfo == null)
			{
				return null;
			}
			attr = extradata.overrides.Concat(attr, modelOwner, memberInfo.Name, indexOverrider);
			SelfDrawingAttribute customAttribute = memberInfo.GetCustomAttribute<SelfDrawingAttribute>();
			if (customAttribute != null && extradata.paraType.selfDrawingMetodo.TryGetValue((modelOwner.GetType(), customAttribute.metodo), out var value) && value != null)
			{
				IUIElemento iUIElemento = value(panel);
				if (customAttribute.setConfig)
				{
					PostDibujarElemento1(panel, (UIElemento)iUIElemento, memberInfo, attr, modelOwner, indexOverrider, useElementDespAsDefault: false, extradata);
					PostDibujarElemento2(panel, (UIElemento)iUIElemento, memberInfo, attr, modelOwner, extradata);
				}
				return iUIElemento;
			}
			DynamicUIElementAttribute customAttribute2 = memberInfo.GetCustomAttribute<DynamicUIElementAttribute>();
			if (customAttribute2 == null)
			{
				Type underlyingType = memberInfo.GetUnderlyingType();
				if (underlyingType.IsEnum)
				{
					return dibujarDesplegableConToolTip(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
				}
				if (memberInfo is FieldInfo && underlyingType == typeof(string))
				{
					return dibujarElementAny(panel, () => MapaSingleton<MapaSingletonDeUIPrefabs>.instance.label, memberInfo, modelOwner, indexOverrider, attr, extradata);
				}
				bool num = memberInfo is MethodInfo;
				bool flag = attr.FirstOrDefault((Attribute att) => att is Assets.TValle.Tools.Runtime.UI.LabelAttribute) != null;
				bool flag2 = attr.FirstOrDefault((Attribute att) => att is DescriptionAttribute) != null;
				if (num && flag && flag2)
				{
					return dibujarClickableDescriptableLabelModding(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
				}
				return null;
			}
			return InstanciarUIElemento(customAttribute2, panel, memberInfo, modelOwner, attr, extradata);
		}

		private IUIElemento InstanciarUIElemento(DynamicUIElementAttribute dina, IUIPanel panel, MemberInfo memberInfo, object modelOwner, IEnumerable<Attribute> attr, ExtraData extradata, int indexOverrider = -1)
		{
			switch (dina.tipo)
			{
			case UIElementoDinamico.texto:
				return dibujarElementAny(panel, () => MapaSingleton<MapaSingletonDeUIPrefabs>.instance.label, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.desplegable:
				return dibujarDesplegable(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.desplegableHelpBoton:
				return dibujarDesplegableHelp(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.desplegableConToolTip:
				return dibujarDesplegableConToolTip(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.desplegableCompacto:
				return dibujarDesplegableCompacto(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.desplegableLabelCorto:
				return dibujarDesplegableLabelCorto(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.deslizable:
				return dibujarDeslizable(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.deslizableConToolTip:
				return dibujarDeslizableConToolTip(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.deslizableHelpBoton:
				return dibujarDeslizableHelpButt(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.deslizableLabelCorto:
				return dibujarDeslizableLabelCorto(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.inputConToolTip:
				return dibujarInputToolTip(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.clickableLabelDescriptable:
				return dibujarClickableDescriptableLabel(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.clickableLabelDescriptableCompacto:
				return dibujarClickableDescriptableLabelCompacto(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.clickableLabel:
				return dibujarClickableLabel(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.clickableLabelConValor:
				return dibujarClickableLabelConValor(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.clickableFavoritableLabel:
				return dibujarClickableLabelFav(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.botonDePanel:
			case UIElementoDinamico.botonDePanelConfirmable:
				return null;
			case UIElementoDinamico.toggle:
				return dibujaToggle(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.colorToggle:
				return dibujaColorToggle(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.analogueCal:
				return dibujarAnalogueCal(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.patreonPanelButton:
				return dibujarElement<PatreonPanelButtonAttribute>(panel, () => MapaSingleton<MapaSingletonDeUIPrefabs>.instance.pareonPanelButton, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.discordPanelButton:
				return dibujarElement<DiscordPanelButtonAttribute>(panel, () => MapaSingleton<MapaSingletonDeUIPrefabs>.instance.discordPanelButton, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.labelDescriptable:
				return dibujarElement<GenericUIElementAttribute>(panel, () => MapaSingleton<MapaSingletonDeUIPrefabs>.instance.labelYDesciption, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.hairTroubleshooting:
				return dibujarElement<GenericUIElementAttribute>(panel, () => MapaSingleton<MapaSingletonDeUIPrefabs>.instance.hairTroubleshooting, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.portrait:
				return dibujarSelectablePortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.posePortrait:
				return dibujarSelectablePosePortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.gesturePortrait:
				return dibujarSelectableGesturePortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.makeoverPortrait:
				return dibujarSelectableMakeoverPortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.outfitPortrait:
				return dibujarSelectableOutfitPortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.workingModelPortrait:
				return dibujarSelectableWorkingModelPortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.favoritableGenericPortrait:
				return dibujarSelectableFavoritableGenericPortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.interpretationProfilePortrait:
				return dibujarSelectableProfilePortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.jobPortrait:
				return dibujarSelectableJobPortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.officePortrait:
				return dibujarSelectableOfficePortrait(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.labelPar:
				return dibujaLabelPar(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.labelCortoLabelLargoPar:
				return dibujaLabelCortoLabelLargoPar(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.levelLabelCorto:
				return dibujaLabelCortoLevel(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.infoLevel:
				return dibujaInfoLevel(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.repInfo:
				return dibujaRepInfo(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.infoLabel:
				return dibujaInfoLabel(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.imagen:
				return dibujaImagen(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.gameplayObjective:
				return dibujarGameplayObjective(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.tittleLabel:
				return dibujaTitleLabel(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.inIcSingle:
				return dibujarInIcSingle(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.inIcMulti:
				return dibujarInIcMultiple(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			case UIElementoDinamico.inIcCombo1:
				return dibujarInIcCombo1(panel, memberInfo, modelOwner, indexOverrider, attr, extradata);
			default:
				throw new ArgumentOutOfRangeException(dina.tipo.ToString());
			}
		}

		private void dibujarUIElementos(IUIPanel panel, IList<IUIElemento> resultado, MemberInfo fieldInfo, object modelOwner, IEnumerable<Attribute> attr, ExtraData extradata, List<IUIElemento> todosLosElementosResultado = null)
		{
			if (modelOwner == null || fieldInfo == null)
			{
				return;
			}
			attr = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name);
			SelfDrawingAttribute customAttribute = fieldInfo.GetCustomAttribute<SelfDrawingAttribute>();
			if (customAttribute != null && extradata.paraType.selfDrawingListMetodo.TryGetValue((modelOwner.GetType(), customAttribute.metodo), out var value) && value != null)
			{
				resultado = value(panel);
				if (customAttribute.setConfig)
				{
					resultado.ForEach(delegate(IUIElemento e, int i)
					{
						IEnumerable<Attribute> attr22 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, i);
						PostDibujarElemento1(panel, (UIElemento)e, fieldInfo, attr22, modelOwner, i, useElementDespAsDefault: false, extradata);
						PostDibujarElemento2(panel, (UIElemento)e, fieldInfo, attr22, modelOwner, extradata);
					});
				}
				return;
			}
			DynamicUIElementAttribute customAttribute2 = fieldInfo.GetCustomAttribute<DynamicUIElementAttribute>();
			if (customAttribute2 == null)
			{
				return;
			}
			if (fieldInfo.GetCustomAttribute<AsyncDrawedAttribute>() != null)
			{
				IEnumerable items = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				if (m_CoroutineDePedido.TryGetValue(modelOwner, out var value2))
				{
					if (value2 != null)
					{
						Singleton<ConfiguracionGeneralDeGraficos>.instance.StopCoroutine(value2);
					}
					m_CoroutineDePedido.Remove(modelOwner);
				}
				value2 = Singleton<ConfiguracionGeneralDeGraficos>.instance.StartCoroutine(AsynDrawer(panel, items, customAttribute2, fieldInfo, modelOwner, attr, extradata, (todosLosElementosResultado == null) ? new List<IUIElemento>() : new List<IUIElemento>(todosLosElementosResultado)));
				m_CoroutineDePedido.Add(modelOwner, value2);
				return;
			}
			switch (customAttribute2.tipo)
			{
			case UIElementoDinamico.deslizable:
			{
				IEnumerable obj26 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num26 = -1;
				{
					foreach (object item27 in obj26)
					{
						_ = item27;
						num26++;
						IEnumerable<Attribute> attr21 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num26);
						IUIElemento item26 = dibujarDeslizable(panel, fieldInfo, modelOwner, num26, attr21, extradata);
						resultado.Add(item26);
					}
					break;
				}
			}
			case UIElementoDinamico.deslizableConToolTip:
			{
				IEnumerable obj25 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num25 = -1;
				{
					foreach (object item28 in obj25)
					{
						_ = item28;
						num25++;
						IEnumerable<Attribute> attr20 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num25);
						IUIElemento item25 = dibujarDeslizableConToolTip(panel, fieldInfo, modelOwner, num25, attr20, extradata);
						resultado.Add(item25);
					}
					break;
				}
			}
			case UIElementoDinamico.deslizableLabelCorto:
			{
				IEnumerable obj24 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num24 = -1;
				{
					foreach (object item29 in obj24)
					{
						_ = item29;
						num24++;
						IEnumerable<Attribute> attr19 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num24);
						IUIElemento item24 = dibujarDeslizableLabelCorto(panel, fieldInfo, modelOwner, num24, attr19, extradata);
						resultado.Add(item24);
					}
					break;
				}
			}
			case UIElementoDinamico.inputConToolTip:
			{
				IEnumerable obj23 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num23 = -1;
				{
					foreach (object item30 in obj23)
					{
						_ = item30;
						num23++;
						IEnumerable<Attribute> attr18 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num23);
						IUIElemento item23 = dibujarInputToolTip(panel, fieldInfo, modelOwner, num23, attr18, extradata);
						resultado.Add(item23);
					}
					break;
				}
			}
			case UIElementoDinamico.portrait:
			{
				IEnumerable obj22 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num22 = -1;
				{
					foreach (object item31 in obj22)
					{
						_ = item31;
						num22++;
						IEnumerable<Attribute> attr17 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num22);
						IUIElemento item22 = dibujarSelectablePortrait(panel, fieldInfo, modelOwner, num22, attr17, extradata);
						resultado.Add(item22);
					}
					break;
				}
			}
			case UIElementoDinamico.posePortrait:
			{
				IEnumerable obj21 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num21 = -1;
				{
					foreach (object item32 in obj21)
					{
						_ = item32;
						num21++;
						IEnumerable<Attribute> attr16 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num21);
						IUIElemento item21 = dibujarSelectablePosePortrait(panel, fieldInfo, modelOwner, num21, attr16, extradata);
						resultado.Add(item21);
					}
					break;
				}
			}
			case UIElementoDinamico.gesturePortrait:
			{
				IEnumerable obj20 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num20 = -1;
				{
					foreach (object item33 in obj20)
					{
						_ = item33;
						num20++;
						IEnumerable<Attribute> attr15 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num20);
						IUIElemento item20 = dibujarSelectableGesturePortrait(panel, fieldInfo, modelOwner, num20, attr15, extradata);
						resultado.Add(item20);
					}
					break;
				}
			}
			case UIElementoDinamico.makeoverPortrait:
			{
				IEnumerable obj19 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num19 = -1;
				{
					foreach (object item34 in obj19)
					{
						_ = item34;
						num19++;
						IEnumerable<Attribute> attr14 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num19);
						IUIElemento item19 = dibujarSelectableMakeoverPortrait(panel, fieldInfo, modelOwner, num19, attr14, extradata);
						resultado.Add(item19);
					}
					break;
				}
			}
			case UIElementoDinamico.outfitPortrait:
			{
				IEnumerable obj18 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num18 = -1;
				{
					foreach (object item35 in obj18)
					{
						_ = item35;
						num18++;
						IEnumerable<Attribute> attr13 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num18);
						IUIElemento item18 = dibujarSelectableOutfitPortrait(panel, fieldInfo, modelOwner, num18, attr13, extradata);
						resultado.Add(item18);
					}
					break;
				}
			}
			case UIElementoDinamico.gameplayObjective:
			{
				IEnumerable obj17 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num17 = -1;
				{
					foreach (object item36 in obj17)
					{
						_ = item36;
						num17++;
						IEnumerable<Attribute> attr12 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num17);
						IUIElemento item17 = dibujarGameplayObjective(panel, fieldInfo, modelOwner, num17, attr12, extradata);
						resultado.Add(item17);
					}
					break;
				}
			}
			case UIElementoDinamico.workingModelPortrait:
			{
				IEnumerable obj16 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num16 = -1;
				{
					foreach (object item37 in obj16)
					{
						_ = item37;
						num16++;
						IEnumerable<Attribute> attr11 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num16);
						IUIElemento item16 = dibujarSelectableWorkingModelPortrait(panel, fieldInfo, modelOwner, num16, attr11, extradata);
						resultado.Add(item16);
					}
					break;
				}
			}
			case UIElementoDinamico.favoritableGenericPortrait:
			{
				IEnumerable obj15 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num15 = -1;
				{
					foreach (object item38 in obj15)
					{
						_ = item38;
						num15++;
						IEnumerable<Attribute> attr10 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num15);
						IUIElemento item15 = dibujarSelectableFavoritableGenericPortrait(panel, fieldInfo, modelOwner, num15, attr10, extradata);
						resultado.Add(item15);
					}
					break;
				}
			}
			case UIElementoDinamico.interpretationProfilePortrait:
			{
				IEnumerable obj14 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num14 = -1;
				{
					foreach (object item39 in obj14)
					{
						_ = item39;
						num14++;
						IEnumerable<Attribute> attr9 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num14);
						IUIElemento item14 = dibujarSelectableProfilePortrait(panel, fieldInfo, modelOwner, num14, attr9, extradata);
						resultado.Add(item14);
					}
					break;
				}
			}
			case UIElementoDinamico.jobPortrait:
			{
				IEnumerable obj13 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num13 = -1;
				{
					foreach (object item40 in obj13)
					{
						_ = item40;
						num13++;
						IEnumerable<Attribute> attr8 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num13);
						IUIElemento item13 = dibujarSelectableJobPortrait(panel, fieldInfo, modelOwner, num13, attr8, extradata);
						resultado.Add(item13);
					}
					break;
				}
			}
			case UIElementoDinamico.officePortrait:
			{
				IEnumerable obj12 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num12 = -1;
				{
					foreach (object item41 in obj12)
					{
						_ = item41;
						num12++;
						IEnumerable<Attribute> attr7 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num12);
						IUIElemento item12 = dibujarSelectableOfficePortrait(panel, fieldInfo, modelOwner, num12, attr7, extradata);
						resultado.Add(item12);
					}
					break;
				}
			}
			case UIElementoDinamico.clickableLabel:
			{
				IEnumerable obj11 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num11 = -1;
				{
					foreach (object item42 in obj11)
					{
						_ = item42;
						num11++;
						IEnumerable<Attribute> attr6 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num11);
						IUIElemento item11 = dibujarClickableLabel(panel, fieldInfo, modelOwner, num11, attr6, extradata);
						resultado.Add(item11);
					}
					break;
				}
			}
			case UIElementoDinamico.clickableLabelConValor:
			{
				IEnumerable obj10 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num10 = -1;
				{
					foreach (object item43 in obj10)
					{
						_ = item43;
						num10++;
						IEnumerable<Attribute> attr5 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num10);
						IUIElemento item10 = dibujarClickableLabelConValor(panel, fieldInfo, modelOwner, num10, attr5, extradata);
						resultado.Add(item10);
					}
					break;
				}
			}
			case UIElementoDinamico.clickableFavoritableLabel:
			{
				IEnumerable obj9 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num9 = -1;
				{
					foreach (object item44 in obj9)
					{
						_ = item44;
						num9++;
						IEnumerable<Attribute> attr4 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num9);
						IUIElemento item9 = dibujarClickableLabelFav(panel, fieldInfo, modelOwner, num9, attr4, extradata);
						resultado.Add(item9);
					}
					break;
				}
			}
			case UIElementoDinamico.labelPar:
			{
				IEnumerable obj8 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num8 = -1;
				{
					foreach (object item45 in obj8)
					{
						_ = item45;
						num8++;
						IEnumerable<Attribute> attibutos6 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num8);
						IUIElemento item8 = dibujaLabelPar(panel, fieldInfo, modelOwner, num8, attibutos6, extradata);
						resultado.Add(item8);
					}
					break;
				}
			}
			case UIElementoDinamico.labelCortoLabelLargoPar:
			{
				IEnumerable obj7 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num7 = -1;
				{
					foreach (object item46 in obj7)
					{
						_ = item46;
						num7++;
						IEnumerable<Attribute> attibutos5 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num7);
						IUIElemento item7 = dibujaLabelCortoLabelLargoPar(panel, fieldInfo, modelOwner, num7, attibutos5, extradata);
						resultado.Add(item7);
					}
					break;
				}
			}
			case UIElementoDinamico.levelLabelCorto:
			{
				IEnumerable obj6 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num6 = -1;
				{
					foreach (object item47 in obj6)
					{
						_ = item47;
						num6++;
						IEnumerable<Attribute> attibutos4 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num6);
						IUIElemento item6 = dibujaLabelCortoLevel(panel, fieldInfo, modelOwner, num6, attibutos4, extradata);
						resultado.Add(item6);
					}
					break;
				}
			}
			case UIElementoDinamico.infoLevel:
			{
				IEnumerable obj5 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num5 = -1;
				{
					foreach (object item48 in obj5)
					{
						_ = item48;
						num5++;
						IEnumerable<Attribute> attibutos3 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num5);
						IUIElemento item5 = dibujaInfoLevel(panel, fieldInfo, modelOwner, num5, attibutos3, extradata);
						resultado.Add(item5);
					}
					break;
				}
			}
			case UIElementoDinamico.repInfo:
			{
				IEnumerable obj4 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num4 = -1;
				{
					foreach (object item49 in obj4)
					{
						_ = item49;
						num4++;
						IEnumerable<Attribute> attibutos2 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num4);
						IUIElemento item4 = dibujaRepInfo(panel, fieldInfo, modelOwner, num4, attibutos2, extradata);
						resultado.Add(item4);
					}
					break;
				}
			}
			case UIElementoDinamico.clickableLabelDescriptable:
			{
				IEnumerable obj3 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num3 = -1;
				{
					foreach (object item50 in obj3)
					{
						_ = item50;
						num3++;
						IEnumerable<Attribute> attr3 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num3);
						IUIElemento item3 = dibujarClickableDescriptableLabel(panel, fieldInfo, modelOwner, num3, attr3, extradata);
						resultado.Add(item3);
					}
					break;
				}
			}
			case UIElementoDinamico.clickableLabelDescriptableCompacto:
			{
				IEnumerable obj2 = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num2 = -1;
				{
					foreach (object item51 in obj2)
					{
						_ = item51;
						num2++;
						IEnumerable<Attribute> attr2 = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num2);
						IUIElemento item2 = dibujarClickableDescriptableLabelCompacto(panel, fieldInfo, modelOwner, num2, attr2, extradata);
						resultado.Add(item2);
					}
					break;
				}
			}
			case UIElementoDinamico.tittleLabel:
			{
				IEnumerable obj = (fieldInfo as FieldInfo).GetValue(modelOwner) as IEnumerable;
				int num = -1;
				{
					foreach (object item52 in obj)
					{
						_ = item52;
						num++;
						IEnumerable<Attribute> attibutos = extradata.overrides.Concat(attr, modelOwner, fieldInfo.Name, num);
						IUIElemento item = dibujaTitleLabel(panel, fieldInfo, modelOwner, num, attibutos, extradata);
						resultado.Add(item);
					}
					break;
				}
			}
			default:
				throw new ArgumentOutOfRangeException(customAttribute2.tipo.ToString());
			}
		}

		public void BindPanel(IUIPanel panel, object instance)
		{
			if (panel.isBinded)
			{
				throw new InvalidOperationException();
			}
			panel.Bind("Root", instance.GetType(), isListItem: false);
		}

		public void BindSubPanel(IUIPanel panel, IUIPanel parentPanel, string subPanelFieldName)
		{
			if (!parentPanel.isBinded)
			{
				throw new InvalidOperationException();
			}
			MemberInfo memberInfo = parentPanel.modelType.GetMember(subPanelFieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault();
			Attribute[] customAttributes = Attribute.GetCustomAttributes(parentPanel.modelType, inherit: true);
			BindSubPanel(panel, memberInfo, memberInfo.Name, isListItem: false, customAttributes);
		}

		private void BindSubPanel(IUIPanel panel, MemberInfo info, string modelName, bool isListItem, IEnumerable<Attribute> attr)
		{
			if (panel.isBinded)
			{
				throw new InvalidOperationException();
			}
			panel.Bind(modelName, info.GetUnderlyingType(), isListItem);
			SecAddModel(panel, info, attr);
		}

		public IUIPanel DibujarPanel(object model, Transform target, ref ExtraData extraData, FieldInfo ownInfoAsField = null, IEnumerable<Attribute> aditinalPanelAttributes = null, int? index = null)
		{
			IUIPanel iUIPanel = dibujarPanel(model, ownInfoAsField, (!index.HasValue) ? (-1) : index.Value, null, null, ref extraData, null, aditinalPanelAttributes);
			if (iUIPanel != null)
			{
				iUIPanel.transform.SetParent(target, worldPositionStays: false);
				if (index.HasValue)
				{
					iUIPanel.transform.SetSiblingIndex(index.Value);
				}
			}
			return iUIPanel;
		}

		public ModelEstructura GetModelEstructura(object model)
		{
			ExtraData extraData = null;
			return getModelEstructura(model, null, null, ref extraData);
		}

		private ModelEstructura getModelEstructura(object model, FieldInfo fieldInfoInParentModel, object modelParent, ref ExtraData extraData, int indexInParentModel = -1)
		{
			if (model == null)
			{
				return null;
			}
			Type type = model.GetType();
			IEnumerable<Attribute> enumerable = null;
			enumerable = ((!(fieldInfoInParentModel != null)) ? type.GetCustomAttributes() : fieldInfoInParentModel.GetCustomAttributes().Concat(type.GetCustomAttributes()));
			if (enumerable.FirstOrDefault((Attribute a) => a is ModeloAttribute) == null)
			{
				return null;
			}
			MemberInfo[] modelMembers = GetModelMembers(type);
			LoadExtraData(modelMembers, model, ref extraData);
			ModelEstructura modelEstructura = new ModelEstructura();
			modelEstructura.modelParent = modelParent;
			modelEstructura.modelCurrent = model;
			modelEstructura.currentInfoInModel = fieldInfoInParentModel;
			modelEstructura.index = indexInParentModel;
			modelEstructura.attributes = enumerable;
			MemberInfo[] array = modelMembers;
			foreach (MemberInfo memberInfo in array)
			{
				if (Attribute.IsDefined(memberInfo, typeof(Assets.Base.Plugins.Runtime.UI.IgnoreAttribute), inherit: true) || Attribute.IsDefined(memberInfo, typeof(Assets.TValle.Tools.Runtime.UI.IgnoreAttribute), inherit: true) || (extraData.paraType.ignoreIf.TryGetValue((type, memberInfo.Name), out var value) && value?.Invoke() == true) || (!memberInfo.IsDefined(typeof(OrderAttribute), inherit: true) && !memberInfo.IsDefined(typeof(TValleUIAttribute), inherit: true)))
				{
					continue;
				}
				FieldInfo fieldInfo = memberInfo as FieldInfo;
				IEnumerable<Attribute> customAttributes = memberInfo.GetCustomAttributes();
				if (IsList(memberInfo))
				{
					if (memberInfo.IsDefined(typeof(ModeloAttribute), inherit: true) || (fieldInfo != null && fieldInfo.FieldType.IsDefined(typeof(ModeloAttribute), inherit: true) && fieldInfo != null))
					{
						IEnumerable obj = fieldInfo.GetValue(model) as IEnumerable;
						int num2 = 0;
						foreach (object item3 in obj)
						{
							ModelEstructura modelEstructura2 = getModelEstructura(item3, fieldInfo, model, ref extraData, num2);
							modelEstructura.children.Add(modelEstructura2);
							num2++;
						}
						continue;
					}
					IEnumerable obj2 = fieldInfo?.GetValue(model) as IEnumerable;
					int num3 = -1;
					foreach (object item4 in obj2)
					{
						_ = item4;
						num3++;
						ModelEstructura item = new ModelEstructura
						{
							currentInfoInModel = memberInfo,
							index = num3,
							modelCurrent = null,
							modelParent = model,
							attributes = customAttributes
						};
						modelEstructura.children.Add(item);
					}
				}
				else if (memberInfo.IsDefined(typeof(ModeloAttribute), inherit: true) || (fieldInfo != null && fieldInfo.FieldType.IsDefined(typeof(ModeloAttribute), inherit: true) && fieldInfo != null))
				{
					object value2 = fieldInfo.GetValue(model);
					ModelEstructura modelEstructura3 = getModelEstructura(value2, fieldInfo, model, ref extraData);
					modelEstructura.children.Add(modelEstructura3);
				}
				else
				{
					ModelEstructura item2 = new ModelEstructura
					{
						currentInfoInModel = memberInfo,
						index = -1,
						modelCurrent = null,
						modelParent = model,
						attributes = customAttributes
					};
					modelEstructura.children.Add(item2);
				}
			}
			return modelEstructura;
		}

		private MemberInfo[] GetModelMembers(Type tipo)
		{
			IEnumerable<MemberInfo> source = from m in tipo.GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy)
				where m is FieldInfo || m is MethodInfo || m is PropertyInfo
				select m;
			IOrderedEnumerable<MemberInfo> miembrosConOrden = from m in source
				where Attribute.IsDefined(m, typeof(OrderAttribute), inherit: true)
				orderby m.GetCustomAttributes<OrderAttribute>(inherit: true).Aggregate((OrderAttribute a, OrderAttribute b) => (a.Order <= b.Order) ? b : a).Order
				select m;
			IOrderedEnumerable<MemberInfo> miembrosConOrdenModding = from m in source
				where Attribute.IsDefined(m, typeof(TValleUIAttribute), inherit: true)
				orderby m.GetCustomAttributes<TValleUIAttribute>(inherit: true).Aggregate((TValleUIAttribute a, TValleUIAttribute b) => (a.Order <= b.Order) ? b : a).Order
				select m;
			IEnumerable<MemberInfo> second = source.Where((MemberInfo m) => !miembrosConOrden.Contains(m) && !miembrosConOrdenModding.Contains(m));
			return miembrosConOrden.Concat(miembrosConOrdenModding).Concat(second).ToArray();
		}

		private IUIPanel dibujarPanel(object model, FieldInfo fieldInfoInParentModel, int index, IUIPanel parentPanel, object modelParent, ref ExtraData extraData, List<IUIElemento> todosLosElementosResultado = null, IEnumerable<Attribute> aditinalPanelAttributes = null)
		{
			if (model == null)
			{
				return null;
			}
			Type type = model.GetType();
			IEnumerable<Attribute> enumerable = null;
			enumerable = ((!(fieldInfoInParentModel != null)) ? type.GetCustomAttributes() : fieldInfoInParentModel.GetCustomAttributes().Concat(type.GetCustomAttributes()));
			if (aditinalPanelAttributes != null)
			{
				enumerable = enumerable.Concat(aditinalPanelAttributes);
			}
			if (extraData?.overrides != null)
			{
				enumerable = extraData.overrides.Concat(enumerable, model, fieldInfoInParentModel?.Name, index);
			}
			if (enumerable.FirstOrDefault((Attribute a) => a is ModeloAttribute) == null && enumerable.FirstOrDefault((Attribute a) => a is ModelAttribute) == null)
			{
				return null;
			}
			MemberInfo[] modelMembers = GetModelMembers(type);
			LoadExtraData(modelMembers, model, ref extraData);
			IUIPanel panel = InstanciarPanel(model, fieldInfoInParentModel, index, enumerable, extraData, parentPanel);
			(panel as IUIPanelConBotones)?.padreParaBotones?.gameObject.SetActive(value: false);
			setAtributosAPanel(panel, enumerable);
			if (!addDynamicTitle(model, panel, type, fieldInfoInParentModel, modelParent, enumerable, modelMembers, extraData) && !addTitle(panel, type, fieldInfoInParentModel, modelParent, enumerable, extraData) && !addTitleOld(panel, type, fieldInfoInParentModel, modelParent, enumerable, extraData))
			{
				Transform transform = (panel as IUIPanelConTitulo)?.padreParaTitulos;
				if (transform != null && panel.GetParentPara(0) != transform)
				{
					transform?.gameObject.SetActive(value: false);
				}
			}
			if (todosLosElementosResultado == null)
			{
				todosLosElementosResultado = new List<IUIElemento>();
			}
			Dictionary<string, IUIElemento> dictionary = new Dictionary<string, IUIElemento>();
			List<IUIElemento> list = new List<IUIElemento>();
			Dictionary<string, IUIElemento> dictionary2 = new Dictionary<string, IUIElemento>();
			MemberInfo[] array = modelMembers;
			foreach (MemberInfo memberInfo in array)
			{
				if (Attribute.IsDefined(memberInfo, typeof(Assets.Base.Plugins.Runtime.UI.IgnoreAttribute), inherit: true) || Attribute.IsDefined(memberInfo, typeof(Assets.TValle.Tools.Runtime.UI.IgnoreAttribute), inherit: true) || (extraData.paraType.ignoreIf.TryGetValue((type, memberInfo.Name), out var value) && value?.Invoke() == true) || (!memberInfo.IsDefined(typeof(OrderAttribute), inherit: true) && !memberInfo.IsDefined(typeof(TValleUIAttribute), inherit: true)))
				{
					continue;
				}
				FieldInfo fieldInfo = memberInfo as FieldInfo;
				IEnumerable<Attribute> customAttributes = memberInfo.GetCustomAttributes();
				if (IsList(memberInfo))
				{
					if (memberInfo.IsDefined(typeof(ModeloAttribute), inherit: true) || (fieldInfo != null && fieldInfo.FieldType.IsDefined(typeof(ModeloAttribute), inherit: true) && fieldInfo != null))
					{
						IEnumerable obj = fieldInfo.GetValue(model) as IEnumerable;
						int num2 = 0;
						foreach (object item in obj)
						{
							IUIPanel iUIPanel = dibujarPanel(item, fieldInfo, num2, panel, model, ref extraData, todosLosElementosResultado);
							if (iUIPanel != null)
							{
								string text = JsonUtility.ToJson(new ModeloConIndex
								{
									index = num2,
									modeloName = memberInfo.Name
								});
								list.Add(iUIPanel);
								dictionary2.Add(text, iUIPanel);
								BindSubPanel(iUIPanel, memberInfo, text, isListItem: true, customAttributes);
							}
							num2++;
						}
						continue;
					}
					List<IUIElemento> list2 = new List<IUIElemento>();
					dibujarUIElementos(panel, list2, memberInfo, model, customAttributes, extraData, todosLosElementosResultado);
					for (int num3 = 0; num3 < list2.Count; num3++)
					{
						if (list2[num3] != null)
						{
							dictionary.Add(JsonUtility.ToJson(new ModeloConIndex
							{
								index = num3,
								modeloName = memberInfo.Name
							}), list2[num3]);
						}
					}
				}
				else if (memberInfo.IsDefined(typeof(ModeloAttribute), inherit: true) || (fieldInfo != null && fieldInfo.FieldType.IsDefined(typeof(ModeloAttribute), inherit: true) && fieldInfo != null))
				{
					object value2 = fieldInfo.GetValue(model);
					IUIPanel iUIPanel2 = dibujarPanel(value2, fieldInfo, -1, panel, model, ref extraData, todosLosElementosResultado);
					if (iUIPanel2 != null)
					{
						list.Add(iUIPanel2);
						dictionary2.Add(memberInfo.Name, iUIPanel2);
						BindSubPanel(iUIPanel2, memberInfo, memberInfo.Name, isListItem: false, customAttributes);
					}
				}
				else
				{
					IUIElemento iUIElemento = dibujarUIElemento(panel, memberInfo, model, customAttributes, extraData);
					if (iUIElemento != null)
					{
						dictionary.Add(memberInfo.Name, iUIElemento);
					}
				}
			}
			Dictionary<IUIElemento, List<IUIElemento>> dictionary3 = new Dictionary<IUIElemento, List<IUIElemento>>();
			array = modelMembers;
			foreach (MemberInfo memberInfo2 in array)
			{
				if (dictionary.TryGetValue(memberInfo2.Name, out var value3) && memberInfo2.GetCustomAttributes(typeof(LinkedAttribute), inherit: true).FirstOrDefault() is LinkedAttribute { to: var to } && dictionary.TryGetValue(to, out var value4))
				{
					if (!dictionary3.TryGetValue(value4, out var value5))
					{
						value5 = new List<IUIElemento>();
						dictionary3.Add(value4, value5);
					}
					value5.Add(value3);
				}
			}
			array = modelMembers;
			foreach (MemberInfo memberInfo3 in array)
			{
				if (Attribute.IsDefined(memberInfo3, typeof(Assets.Base.Plugins.Runtime.UI.IgnoreAttribute), inherit: true) || Attribute.IsDefined(memberInfo3, typeof(Assets.TValle.Tools.Runtime.UI.IgnoreAttribute), inherit: true) || (extraData.paraType.ignoreIf.TryGetValue((type, memberInfo3.Name), out var value6) && value6?.Invoke() == true))
				{
					continue;
				}
				bool flag = memberInfo3.IsDefined(typeof(IgnoreValueAttribute));
				IEnumerable<Attribute> customAttributes2 = memberInfo3.GetCustomAttributes();
				if (IsList(memberInfo3))
				{
					FieldInfo fieldInfo2 = memberInfo3 as FieldInfo;
					object obj2 = ((!(fieldInfo2 != null)) ? null : fieldInfo2.GetValue(model));
					if (obj2 == null)
					{
						continue;
					}
					IList list3 = (IList)obj2;
					for (int num4 = 0; num4 < list3.Count; num4++)
					{
						string text2 = JsonUtility.ToJson(new ModeloConIndex
						{
							index = num4,
							modeloName = memberInfo3.Name
						});
						if (dictionary.TryGetValue(text2, out var value7))
						{
							object valor = (flag ? null : list3[num4]);
							SetLinkedElements(dictionary3, value7);
							BindElemento(panel, value7, memberInfo3, text2, valor, model, flag, isListItem: true, customAttributes2);
							list.Add(value7);
							dictionary2.Add(text2, value7);
						}
					}
				}
				else
				{
					object valor2;
					if (flag)
					{
						valor2 = null;
					}
					else
					{
						FieldInfo fieldInfo3 = memberInfo3 as FieldInfo;
						PropertyInfo propertyInfo = memberInfo3 as PropertyInfo;
						valor2 = ((fieldInfo3 != null) ? fieldInfo3.GetValue(model) : ((!(propertyInfo != null)) ? null : propertyInfo.GetValue(model)));
					}
					if (dictionary.TryGetValue(memberInfo3.Name, out var value8))
					{
						SetLinkedElements(dictionary3, value8);
						BindElemento(panel, value8, memberInfo3, memberInfo3.Name, valor2, model, flag, isListItem: false, customAttributes2);
						list.Add(value8);
						dictionary2.Add(memberInfo3.Name, value8);
					}
				}
			}
			panel.AddElementos(dictionary2);
			dictionary2.ForEach(delegate(KeyValuePair<string, IUIElemento> par)
			{
				par.Value.AddedTo(panel.transform);
			});
			addListinersToPanel(panel, model, modelMembers, list, todosLosElementosResultado);
			addExtraDataToPanel(panel, model, extraData);
			todosLosElementosResultado.AddRange(list);
			extraData.todosLosDibujados.UnionWith(todosLosElementosResultado);
			return panel;
		}

		private static void addExtraDataToPanel(IUIPanel panel, object model, ExtraData extraData)
		{
			if (extraData == null || extraData.paraModel.dataDelegates == null || !(panel is IUIPanelConExtraData iUIPanelConExtraData))
			{
				return;
			}
			Dictionary<string, Func<object>> dictionary = new Dictionary<string, Func<object>>();
			foreach (KeyValuePair<(object, string), List<Func<object>>> dataDelegate in extraData.paraModel.dataDelegates)
			{
				if (model == dataDelegate.Key.Item1)
				{
					if (dataDelegate.Value.Count > 1)
					{
						Debug.LogError("Data Para Modelo Panel NO es conpatible con varios data extra en el mismo modelID");
					}
					Func<object> value = dataDelegate.Value.FirstOrDefault();
					dictionary.Add(dataDelegate.Key.Item2, value);
				}
			}
			iUIPanelConExtraData.SetExtraData(dictionary);
		}

		private static void addListinersToPanel(IUIPanel panel, object model, IList<MemberInfo> miembros, IEnumerable<IUIElemento> toListen, IEnumerable<IUIElemento> todosLosElementosAnteriores = null)
		{
			IUIPanelConEventos iUIPanelConEventos = panel as IUIPanelConEventos;
			foreach (MemberInfo miembro in miembros)
			{
				MethodInfo methodInfo = miembro as MethodInfo;
				if (!(methodInfo != null))
				{
					continue;
				}
				ModelValueChangedListenerAttribute customAttribute = miembro.GetCustomAttribute<ModelValueChangedListenerAttribute>(inherit: true);
				if (customAttribute != null)
				{
					SetDelegadoAModelChanged(extraElements: (todosLosElementosAnteriores != null && customAttribute.escucharTodosLosElementosAnteriores) ? todosLosElementosAnteriores : ((todosLosElementosAnteriores == null || !customAttribute.escucharSubElementosDeEsteModel) ? null : todosLosElementosAnteriores.Where((IUIElemento ele) => panel.EsPadreDe(ele)).ToArray()), elementos: toListen, info: methodInfo, panel: panel, modelOwner: model);
					continue;
				}
				object[] customAttributes = miembro.GetCustomAttributes(typeof(MemberValueChangedListenerAttribute), inherit: true);
				for (int num = 0; num < customAttributes.Length; num++)
				{
					MemberValueChangedListenerAttribute memberListiner = (MemberValueChangedListenerAttribute)customAttributes[num];
					IEnumerable<IUIElemento> enumerable = from e in toListen
						where e.modelName == memberListiner.member
						where e is IUIElementoConValor
						select e;
					if (enumerable == null || enumerable.Count() == 0)
					{
						if (Application.isEditor)
						{
							Debug.LogWarning("No se pudo definir listener para miembro: " + memberListiner.member, panel as UnityEngine.Object);
						}
						continue;
					}
					foreach (IUIElemento item in enumerable)
					{
						SetDelegadoAElementoConValor(item, methodInfo, panel, model);
					}
				}
				customAttributes = miembro.GetCustomAttributes(typeof(MemberBotonClickedListenerAttribute), inherit: true);
				for (int num = 0; num < customAttributes.Length; num++)
				{
					MemberBotonClickedListenerAttribute memberListiner2 = (MemberBotonClickedListenerAttribute)customAttributes[num];
					IEnumerable<IUIElemento> enumerable2 = from e in toListen
						where e.modelName == memberListiner2.member
						where e is IUIBoton
						select e;
					if (enumerable2 == null || enumerable2.Count() == 0)
					{
						continue;
					}
					foreach (IUIElemento item2 in enumerable2)
					{
						SetDelegadoAConfirmableConElemento(item2, methodInfo, panel, model);
					}
				}
				customAttributes = miembro.GetCustomAttributes(typeof(MemberClickedListenerAttribute), inherit: true);
				for (int num = 0; num < customAttributes.Length; num++)
				{
					MemberClickedListenerAttribute memberListiner3 = (MemberClickedListenerAttribute)customAttributes[num];
					IEnumerable<IUIElemento> enumerable3 = from e in toListen
						where e.modelName == memberListiner3.member
						where e is IUIElementoClickable
						select e;
					if (enumerable3 == null || enumerable3.Count() == 0)
					{
						continue;
					}
					foreach (IUIElemento item3 in enumerable3)
					{
						SetDelegadoAClickableConElemento(item3, methodInfo, panel, model);
					}
				}
				if (iUIPanelConEventos != null && miembro.GetCustomAttribute(typeof(PanelEventListenerAttribute), inherit: true) != null)
				{
					SetDelegadoAPanel(methodInfo, iUIPanelConEventos, model);
				}
			}
		}

		public void AddListinersToPanel(IUIPanel panel, object model, IEnumerable<IUIElemento> toListen, IEnumerable<IUIElemento> toListenExtra = null)
		{
			if (model != null && panel != null && panel.isBinded)
			{
				MethodInfo[] methods = model.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				addListinersToPanel(panel, model, methods, toListen, toListenExtra);
			}
		}

		private void AddListinersToPanelAsync(IUIPanel panel, object model, IEnumerable<IUIElemento> toListen, MethodInfo[] modelMembers, IEnumerable<IUIElemento> toListenExtra = null)
		{
			if (model != null && panel != null)
			{
				addListinersToPanel(panel, model, modelMembers, toListen, toListenExtra);
			}
		}

		public static bool IsList(MemberInfo memberInfo)
		{
			if (memberInfo is FieldInfo)
			{
				return IsList((FieldInfo)memberInfo);
			}
			if (memberInfo is PropertyInfo)
			{
				return IsList((PropertyInfo)memberInfo);
			}
			return false;
		}

		public static bool IsList(FieldInfo fieldInfo)
		{
			return IsList(fieldInfo.FieldType);
		}

		public static bool IsList(PropertyInfo propertyInfo)
		{
			return IsList(propertyInfo.PropertyType);
		}

		public static bool IsList(Type type)
		{
			if (!type.IsArray)
			{
				if (type.IsGenericType)
				{
					return type.GetGenericTypeDefinition() == typeof(List<>);
				}
				return false;
			}
			return true;
		}

		private void LoadExtraData(IReadOnlyList<MemberInfo> miembros, object model, ref ExtraData extraData)
		{
			if (extraData == null)
			{
				extraData = new ExtraData();
			}
			List<MemberInfo> list = extraData.paraType.miembrosV2;
			Dictionary<(Type, string), MemberInfo> dic = extraData.paraType.miembrosDiccV2;
			miembros.ForEach(delegate(MemberInfo m)
			{
				try
				{
					if (dic.TryAdd((model.GetType(), m.Name), m))
					{
						list.Add(m);
					}
				}
				catch (Exception)
				{
					throw;
				}
			});
			if (extraData.paraType.typesAdded.Add(model.GetType()))
			{
				Type type = model.GetType();
				foreach (MemberInfo miembro in miembros)
				{
					IEnumerable<Attribute> customAttributes = miembro.GetCustomAttributes();
					customAttributes = extraData.overrides.Concat(customAttributes, model, miembro.Name);
					MethodInfo methodInfo = miembro as MethodInfo;
					if (methodInfo != null)
					{
						ParameterInfo[] parameters = methodInfo.GetParameters();
						Type returnType = methodInfo.ReturnType;
						if (parameters.Length == 1)
						{
							if (returnType == typeof(IList<IUIElemento>))
							{
								Func<IUIPanel, IList<IUIElemento>> value;
								try
								{
									value = (Func<IUIPanel, IList<IUIElemento>>)methodInfo.CreateDelegate(typeof(Func<IUIPanel, IList<IUIElemento>>), model);
								}
								catch (Exception ex)
								{
									Debug.LogException(new NotSupportedException(ex.Message, ex));
									value = null;
								}
								extraData.paraType.selfDrawingListMetodo.AddOrReplase((type, miembro.Name), value);
							}
							if (returnType == typeof(IUIElemento))
							{
								Func<IUIPanel, IUIElemento> value2;
								try
								{
									value2 = (Func<IUIPanel, IUIElemento>)methodInfo.CreateDelegate(typeof(Func<IUIPanel, IUIElemento>), model);
								}
								catch (Exception ex2)
								{
									Debug.LogException(new NotSupportedException(ex2.Message, ex2));
									value2 = null;
								}
								extraData.paraType.selfDrawingMetodo.AddOrReplase((type, miembro.Name), value2);
							}
						}
					}
					MethodInfo methodInfo2 = miembro as MethodInfo;
					if (methodInfo2 != null)
					{
						ParameterInfo[] parameters2 = methodInfo2.GetParameters();
						Type returnType2 = methodInfo2.ReturnType;
						if (parameters2.Length == 0 && returnType2 == typeof(void))
						{
							extraData.paraType.voidMethodInfo.Add((type, miembro.Name), methodInfo2);
						}
					}
					Attribute[] array = customAttributes.Where((Attribute a) => a is SecondaryActionDelegateAttribute).ToArray();
					for (int num = 0; num < array.Length; num++)
					{
						if (array[num] is SecondaryActionDelegateAttribute secondaryActionDelegateAttribute)
						{
							string para = secondaryActionDelegateAttribute.method;
							MethodInfo methodInfo3 = miembros.FirstOrDefault((MemberInfo m) => m.Name == para) as MethodInfo;
							if (methodInfo3 != null)
							{
								extraData.paraType.secondaryActions.Add((type, miembro.Name), methodInfo3);
							}
						}
					}
					Attribute[] array2 = customAttributes.Where((Attribute a) => a is IgnoreIfAttribute).ToArray();
					for (int num2 = 0; num2 < array2.Length; num2++)
					{
						if (array2[num2] is IgnoreIfAttribute ignoreIfAttribute)
						{
							string para2 = ignoreIfAttribute.method;
							MethodInfo methodInfo4 = miembros.FirstOrDefault((MemberInfo m) => m.Name == para2) as MethodInfo;
							if (methodInfo4.GetParameters().Length != 0)
							{
								Debug.LogException(new NotSupportedException("metodo debe tener zero parametros. en metodo: " + methodInfo4.Name + " de modelo: " + model.GetType().Name));
							}
							if (methodInfo4.ReturnType != typeof(bool))
							{
								Debug.LogException(new NotSupportedException("Se necesita Return type tipo :" + typeof(bool).Name + ". en metodo: " + methodInfo4.Name + " de modelo: " + model.GetType().Name));
							}
							Func<bool> value3;
							try
							{
								value3 = (Func<bool>)methodInfo4.CreateDelegate(typeof(Func<bool>), model);
							}
							catch (Exception ex3)
							{
								Debug.LogException(new NotSupportedException(ex3.Message, ex3));
								value3 = null;
							}
							if (methodInfo4 != null)
							{
								extraData.paraType.ignoreIf.Add((type, miembro.Name), value3);
							}
						}
					}
					LabelDinamicoAttribute attribute = GetAttribute<LabelDinamicoAttribute>(customAttributes);
					if (attribute != null)
					{
						string para3 = attribute.dinamicoMethodTarget;
						MethodInfo methodInfo5 = miembros.FirstOrDefault((MemberInfo m) => m.Name == para3) as MethodInfo;
						if (methodInfo5 != null)
						{
							if (methodInfo5.GetParameters().Length != 0)
							{
								Debug.LogException(new NotSupportedException("metodo debe tener zero parametros. en metodo: " + methodInfo5.Name + " de modelo: " + model.GetType().Name));
							}
							if (methodInfo5.ReturnType != typeof(string))
							{
								Debug.LogException(new NotSupportedException("Se necesita Return type tipo :" + typeof(string).Name + ". en metodo: " + methodInfo5.Name + " de modelo: " + model.GetType().Name));
							}
							LabelDinamicoAttribute.LabelDinamicaHandler value4;
							try
							{
								value4 = (LabelDinamicoAttribute.LabelDinamicaHandler)methodInfo5.CreateDelegate(typeof(LabelDinamicoAttribute.LabelDinamicaHandler), model);
							}
							catch (Exception ex4)
							{
								Debug.LogException(new NotSupportedException(ex4.Message, ex4));
								value4 = null;
							}
							(Type, string) key = (type, miembro.Name);
							extraData.paraType.labelDinamicos.Add(key, value4);
						}
					}
					Attribute[] array3 = customAttributes.Where((Attribute a) => a is DescripcionDinamicaAttribute).ToArray();
					for (int num3 = 0; num3 < array3.Length; num3++)
					{
						if (!(array3[num3] is DescripcionDinamicaAttribute descripcionDinamicaAttribute))
						{
							continue;
						}
						string para4 = descripcionDinamicaAttribute.dinamicoMethodTarget;
						MethodInfo methodInfo6 = miembros.FirstOrDefault((MemberInfo m) => m.Name == para4) as MethodInfo;
						if (methodInfo6 != null)
						{
							if (methodInfo6.GetParameters().Length != 2)
							{
								Debug.LogException(new NotSupportedException("metodo debe tener out de ancho mod y un index. en metodo: " + methodInfo6.Name + " de modelo: " + model.GetType().Name));
							}
							if (methodInfo6.ReturnType != typeof(string))
							{
								Debug.LogException(new NotSupportedException("Se necesita Return type tipo :" + typeof(string).Name + ". en metodo: " + methodInfo6.Name + " de modelo: " + model.GetType().Name));
							}
							DescripcionDinamicaAttribute.DescripcionDinamicaHandler item;
							try
							{
								item = (DescripcionDinamicaAttribute.DescripcionDinamicaHandler)methodInfo6.CreateDelegate(typeof(DescripcionDinamicaAttribute.DescripcionDinamicaHandler), model);
							}
							catch (Exception ex5)
							{
								Debug.LogException(new NotSupportedException(ex5.Message, ex5));
								item = null;
							}
							(Type, string) key2 = (type, miembro.Name);
							if (!extraData.paraType.descripcionesDinamicas.TryGetValue(key2, out var value5))
							{
								value5 = new List<DescripcionDinamicaAttribute.DescripcionDinamicaHandler>();
								extraData.paraType.descripcionesDinamicas.Add(key2, value5);
							}
							value5.Add(item);
						}
					}
					Attribute[] array4 = customAttributes.Where((Attribute a) => a is ActivatedDelegatesAttribute).ToArray();
					for (int num4 = 0; num4 < array4.Length; num4++)
					{
						if (array4[num4] is ActivatedDelegatesAttribute activatedDelegatesAttribute)
						{
							string item2 = ((!activatedDelegatesAttribute.paraTodos) ? activatedDelegatesAttribute.para : "TODOS*TODOS*TODOS");
							if (!extraData.paraType.activatedDelegates.TryGetValue((type, item2), out var value6))
							{
								value6 = new List<Func<bool>>();
								extraData.paraType.activatedDelegates.Add((type, item2), value6);
							}
							Func<bool> func;
							if (miembro is PropertyInfo)
							{
								PropertyInfo propertyInfo = miembro as PropertyInfo;
								func = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), model, propertyInfo.GetMethod);
							}
							else if (miembro is MethodInfo)
							{
								MethodInfo method = miembro as MethodInfo;
								func = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), model, method);
							}
							else
							{
								func = null;
							}
							if (func != null)
							{
								value6.Add(func);
							}
						}
					}
					MethodInfo methodInfo7 = miembro as MethodInfo;
					if (!(methodInfo7 != null))
					{
						continue;
					}
					ConfirmableListenerAttribute attribute2 = GetAttribute<ConfirmableListenerAttribute>(customAttributes);
					if (attribute2 == null)
					{
						continue;
					}
					if (methodInfo7.GetParameters().Length != 1)
					{
						Debug.LogException(new NotSupportedException("Se necesita string out parametro de Tipo:" + typeof(string).Name + " para Confirmar Listiner. en metodo: " + methodInfo7.Name + " de modelo: " + model.GetType().Name));
					}
					else if (methodInfo7.ReturnType != typeof(bool))
					{
						Debug.LogException(new NotSupportedException("Se necesita Return type tipo :" + typeof(bool).Name + " para Confirmar Listiner. en metodo: " + methodInfo7.Name + " de modelo: " + model.GetType().Name));
					}
					else
					{
						ConfirmacionHandler value7;
						try
						{
							value7 = (ConfirmacionHandler)methodInfo7.CreateDelegate(typeof(ConfirmacionHandler), model);
						}
						catch (Exception ex6)
						{
							Debug.LogException(new NotSupportedException(ex6.Message, ex6));
							value7 = null;
						}
						extraData.paraType.confirmables.AddOrReplase((type, attribute2.member), value7);
					}
				}
			}
			if (!extraData.paraModel.modelAdded.Add(model))
			{
				return;
			}
			foreach (MemberInfo miembro2 in miembros)
			{
				IEnumerable<Attribute> customAttributes2 = miembro2.GetCustomAttributes();
				customAttributes2 = extraData.overrides.Concat(customAttributes2, model, miembro2.Name);
				Attribute[] array5 = customAttributes2.Where((Attribute a) => a is ModeloExtraDataAttribute).ToArray();
				for (int num5 = 0; num5 < array5.Length; num5++)
				{
					if (!(array5[num5] is ModeloExtraDataAttribute modeloExtraDataAttribute))
					{
						continue;
					}
					string item3 = ((!modeloExtraDataAttribute.paraTodos) ? modeloExtraDataAttribute.para : "TODOS*TODOS*TODOS");
					if (!extraData.paraModel.dataDelegates.TryGetValue((model, item3), out var value8))
					{
						value8 = new List<Func<object>>();
						extraData.paraModel.dataDelegates.Add((model, item3), value8);
					}
					PropertyInfo propertyInfo2 = miembro2 as PropertyInfo;
					Func<object> func2;
					if (propertyInfo2 != null)
					{
						if (propertyInfo2.PropertyType == typeof(string))
						{
							Func<string> getter = (Func<string>)Delegate.CreateDelegate(typeof(Func<string>), model, propertyInfo2.GetMethod);
							func2 = () => getter();
						}
						if (propertyInfo2.PropertyType == typeof(int))
						{
							Func<int> getter2 = (Func<int>)Delegate.CreateDelegate(typeof(Func<int>), model, propertyInfo2.GetMethod);
							func2 = () => getter2();
						}
						if (propertyInfo2.PropertyType == typeof(bool))
						{
							Func<bool> getter3 = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), model, propertyInfo2.GetMethod);
							func2 = () => getter3();
						}
						else
						{
							func2 = (Func<object>)Delegate.CreateDelegate(typeof(Func<object>), model, propertyInfo2.GetMethod);
						}
					}
					else
					{
						func2 = null;
					}
					if (func2 != null)
					{
						value8.Add(func2);
					}
				}
			}
		}

		private void setAtributosAPanel(IUIPanel panel, IEnumerable<Attribute> atributes)
		{
			PanelLayoutAttribute panelLayoutAttribute = (PanelLayoutAttribute)atributes.FirstOrDefault((Attribute a) => a is PanelLayoutAttribute);
			if (panelLayoutAttribute != null)
			{
				LayoutElement componentNotNull = panel.transform.GetComponentNotNull<LayoutElement>();
				if (panelLayoutAttribute.alturaMinimaUsing)
				{
					componentNotNull.minHeight = panelLayoutAttribute.alturaMinima;
				}
				if (panelLayoutAttribute.alturaPreferidaUsing)
				{
					componentNotNull.preferredHeight = panelLayoutAttribute.alturaPreferida;
				}
			}
		}

		private bool addTitleOld(IUIPanel instanciado, Type tipoModel, FieldInfo fieldInfoInParentModel, object modelOwner, IEnumerable<Attribute> atributes, ExtraData extradata)
		{
			if (!(instanciado is IUIPanelConTitulo iUIPanelConTitulo) || iUIPanelConTitulo.padreParaTitulos == null)
			{
				return false;
			}
			if (GetAttribute<UnTittleAttribute>(atributes) != null)
			{
				return false;
			}
			TextoLocalizadoAttribute currentLocalizationOrDefault = GetCurrentLocalizationOrDefault<LabelAttribute>(atributes, tipoModel.Name, "US");
			if (currentLocalizationOrDefault != null && !string.IsNullOrWhiteSpace(currentLocalizationOrDefault.text))
			{
				TituloElement tituloElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.titulo);
				IFontAttribute font = TryGetAttributeFirst<IFontAttribute>(atributes);
				IBaseLayoutAttribute layoutParaText = TryGetAttributeLast<IBaseLayoutAttribute>(atributes);
				addUIElementoAPanel(iUIPanelConTitulo.padreParaTitulos, tituloElement);
				SetUIText(tituloElement.text, currentLocalizationOrDefault);
				SetUILabelAtributosToFont(tituloElement, tituloElement.text, font, layoutParaText);
				addDescripcionSimple(tituloElement, fieldInfoInParentModel, modelOwner, -1, atributes, extradata);
				return true;
			}
			return false;
		}

		private bool addDynamicTitle(object model, IUIPanel instanciado, Type tipoModel, FieldInfo fieldInfoInParentModel, object modelOwner, IEnumerable<Attribute> atributes, IReadOnlyList<MemberInfo> miembros, ExtraData extradata)
		{
			if (!(instanciado is IUIPanelConTitulo iUIPanelConTitulo) || iUIPanelConTitulo.padreParaTitulos == null)
			{
				return false;
			}
			if (GetAttribute<UnTittleAttribute>(atributes) != null)
			{
				return false;
			}
			LabelDinamicoAttribute attribute = GetAttribute<LabelDinamicoAttribute>(atributes);
			if (attribute != null)
			{
				string para = attribute.dinamicoMethodTarget;
				MethodInfo methodInfo = miembros.FirstOrDefault((MemberInfo m) => m.Name == para) as MethodInfo;
				if (methodInfo != null)
				{
					if (methodInfo.GetParameters().Length != 0)
					{
						Debug.LogException(new NotSupportedException("metodo debe tener zero parametros. en metodo: " + methodInfo.Name + " de modelo: " + tipoModel.Name));
					}
					if (methodInfo.ReturnType != typeof(string))
					{
						Debug.LogException(new NotSupportedException("Se necesita Return type tipo :" + typeof(string).Name + ". en metodo: " + methodInfo.Name + " de modelo: " + tipoModel.Name));
					}
					LabelDinamicoAttribute.LabelDinamicaHandler labelDinamicaHandler;
					try
					{
						labelDinamicaHandler = (LabelDinamicoAttribute.LabelDinamicaHandler)methodInfo.CreateDelegate(typeof(LabelDinamicoAttribute.LabelDinamicaHandler), model);
					}
					catch (Exception ex)
					{
						Debug.LogException(new NotSupportedException(ex.Message, ex));
						labelDinamicaHandler = null;
						return false;
					}
					string text = labelDinamicaHandler();
					if (!string.IsNullOrWhiteSpace(text))
					{
						TituloElement tituloElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.titulo);
						IFontAttribute font = TryGetAttributeFirst<IFontAttribute>(atributes);
						IBaseLayoutAttribute layoutParaText = TryGetAttributeLast<IBaseLayoutAttribute>(atributes);
						addUIElementoAPanel(iUIPanelConTitulo.padreParaTitulos, tituloElement);
						tituloElement.text.text = text;
						SetUILabelAtributosToFont(tituloElement, tituloElement.text, font, layoutParaText);
						addDescripcionSimple(tituloElement, fieldInfoInParentModel, modelOwner, -1, atributes, extradata);
						if (instanciado is IUIPanelConTituloDinamico)
						{
							((IUIPanelConTituloDinamico)instanciado).SetTitleElemento(tituloElement);
						}
						return true;
					}
				}
			}
			return false;
		}

		private bool addTitle(IUIPanel instanciado, Type tipoModel, FieldInfo fieldInfoInParentModel, object modelOwner, IEnumerable<Attribute> atributes, ExtraData extradata)
		{
			if (!(instanciado is IUIPanelConTitulo iUIPanelConTitulo) || iUIPanelConTitulo.padreParaTitulos == null)
			{
				return false;
			}
			if (GetAttribute<UnTittleAttribute>(atributes) != null)
			{
				return false;
			}
			TextoLocalizadoAttribute currentLocalization = GetCurrentLocalization<LabelLocalizadoAttribute>(atributes);
			if (currentLocalization != null && !string.IsNullOrWhiteSpace(currentLocalization.text))
			{
				TituloElement tituloElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.titulo);
				IFontAttribute font = TryGetAttributeFirst<IFontAttribute>(atributes);
				IBaseLayoutAttribute layoutParaText = TryGetAttributeLast<IBaseLayoutAttribute>(atributes);
				addUIElementoAPanel(iUIPanelConTitulo.padreParaTitulos, tituloElement);
				SetUIText(tituloElement.text, currentLocalization);
				SetUILabelAtributosToFont(tituloElement, tituloElement.text, font, layoutParaText);
				addDescripcionSimple(tituloElement, fieldInfoInParentModel, modelOwner, -1, atributes, extradata);
				return true;
			}
			return false;
		}

		private void addUIElementoAPanel(IUIPanel panel, IUIElemento elemento, IEnumerable<Attribute> atributesDeElemento, IElementLayoutAttribute overrideingLayout, bool insert = false)
		{
			IElementLayoutAttribute sisable = overrideingLayout ?? GetAttribute<IElementLayoutAttribute>(atributesDeElemento);
			int valueOrDefault = (GetAttribute<ParentPanelTargetAttribute>(atributesDeElemento)?.index).GetValueOrDefault();
			Transform parentPara = panel.GetParentPara(valueOrDefault);
			SeparadorAttribute attribute = GetAttribute<SeparadorAttribute>(atributesDeElemento);
			if (attribute != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.separador);
				if (attribute.heightByUser)
				{
					LayoutElement component = gameObject.GetComponent<LayoutElement>();
					if (component != null)
					{
						component.preferredHeight = attribute.height;
						component.minHeight = attribute.height;
					}
				}
				gameObject.transform.SetParent(parentPara, worldPositionStays: false);
			}
			EspacioAttribute attribute2 = GetAttribute<EspacioAttribute>(atributesDeElemento);
			if (attribute2 != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.espacio);
				if (attribute2.heightByUser)
				{
					LayoutElement component2 = gameObject2.GetComponent<LayoutElement>();
					if (component2 != null)
					{
						component2.preferredHeight = attribute2.height;
					}
				}
				gameObject2.transform.SetParent(parentPara, worldPositionStays: false);
			}
			addUIElementoAPanel(parentPara, elemento, insert);
			setSize(sisable, parentPara, null, null, null);
			ScrollRect componentInParent = parentPara.GetComponentInParent<ScrollRect>();
			if (componentInParent != null)
			{
				componentInParent.enabled = true;
			}
		}

		private void addUIElementoAPanel(Transform panel, IUIElemento elemento, bool insert = false)
		{
			elemento.transform.SetParent(panel, worldPositionStays: false);
			if (insert)
			{
				elemento.transform.SetSiblingIndex(0);
			}
		}

		public void SetControlesAPanel(IUIPanel panel, object model, ExtraData extradata, UnityAction destruir = null, UnityAction hide = null)
		{
			if (model == null)
			{
				return;
			}
			Type type = model.GetType();
			bool flag = false;
			IEnumerable<Attribute> enumerable = type.GetCustomAttributes();
			if (extradata != null)
			{
				enumerable = extradata.overrides.Concat(enumerable, model, null);
			}
			if (panel is IUIPanelConControles iUIPanelConControles)
			{
				HelpPanelControlAttribute attribute = GetAttribute<HelpPanelControlAttribute>(enumerable);
				if (attribute != null && extradata.paraType.voidMethodInfo.TryGetValue((type, attribute.listiner), out var value))
				{
					flag = true;
					BotonElement botonElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.controlBoton);
					addUIElementoAPanel(iUIPanelConControles.padreParaControles, botonElement);
					botonElement.label.text = "?";
					UnityAction call;
					try
					{
						call = (UnityAction)value.CreateDelegate(typeof(UnityAction), model);
					}
					catch (Exception ex)
					{
						Debug.LogException(new NotSupportedException(ex.Message, ex));
						call = null;
					}
					botonElement.onClicked.AddListener(call);
				}
				IconPanelControlAttribute attribute2 = GetAttribute<IconPanelControlAttribute>(enumerable);
				if (attribute2 != null && extradata.paraType.voidMethodInfo.TryGetValue((type, attribute2.listiner), out var value2))
				{
					flag = true;
					BotonIconElementConToolTip botonIconElementConToolTip = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.controlBotonIconToolTip);
					addUIElementoAPanel(iUIPanelConControles.padreParaControles, botonIconElementConToolTip);
					botonIconElementConToolTip.tooltip.infoLeft = attribute2.toolTip.GetLocalizedText();
					UnityAction call2;
					try
					{
						call2 = (UnityAction)value2.CreateDelegate(typeof(UnityAction), model);
					}
					catch (Exception ex2)
					{
						Debug.LogException(new NotSupportedException(ex2.Message, ex2));
						call2 = null;
					}
					botonIconElementConToolTip.onClicked.AddListener(call2);
				}
				CerrableAttribute attribute3 = GetAttribute<CerrableAttribute>(enumerable);
				if (attribute3 != null && hide != null && destruir != null)
				{
					flag = true;
					BotonElement botonElement2 = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.controlBoton);
					addUIElementoAPanel(iUIPanelConControles.padreParaControles, botonElement2);
					botonElement2.label.text = "X";
					switch (attribute3.accion)
					{
					case CerrableAttribute.Accion.destruir:
						botonElement2.onClicked.AddListener(destruir);
						break;
					case CerrableAttribute.Accion.ocultar:
						botonElement2.onClicked.AddListener(hide);
						break;
					default:
						throw new ArgumentOutOfRangeException(attribute3.accion.ToString());
					}
				}
				if (!flag)
				{
					iUIPanelConControles.padreParaControles.gameObject.SetActive(value: false);
				}
				else
				{
					iUIPanelConControles.padreParaControles.gameObject.SetActive(value: true);
				}
				(panel as IUIPanelConSuperiorPanel)?.CheckIsVisible();
			}
			foreach (IUIElemento item in panel.elementoPorModelo.Values.Where((IUIElemento el) => el is IUIPanel))
			{
				MemberInfo memberInfo = type.GetMember(item.modelName).FirstOrDefault();
				if (memberInfo == null)
				{
					continue;
				}
				object obj = ((memberInfo is FieldInfo) ? ((FieldInfo)memberInfo).GetValue(model) : ((!(memberInfo is PropertyInfo)) ? null : ((PropertyInfo)memberInfo).GetValue(model)));
				if (obj == null)
				{
					continue;
				}
				if (IsList(memberInfo))
				{
					if (!(obj is IList list))
					{
						continue;
					}
					if (list.ContieneIndexBase(item.modelItemIndex))
					{
						obj = list[item.modelItemIndex];
					}
				}
				SetControlesAPanel((IUIPanel)item, obj, extradata);
			}
		}

		public void SetValoresAPanel(IUIPanel panel, object model, bool silenced)
		{
			setValoresAPanel(panel, model, silenced);
		}

		public object SetValoresAModelo(object model, IUIPanel panel)
		{
			return setValoresAModelo(model, panel);
		}

		private void setValoresAPanel(IUIPanel panel, object model, bool silenced)
		{
			if (model == null || panel == null || !panel.isBinded)
			{
				return;
			}
			List<IUIElementoConValor> list = new List<IUIElementoConValor>();
			List<IUIPanel> list2 = new List<IUIPanel>();
			foreach (Transform item in panel.GetParentPara(0))
			{
				IUIElementoConValor component = item.GetComponent<IUIElementoConValor>();
				if (component != null)
				{
					list.Add(component);
				}
				IUIPanel component2 = item.GetComponent<IUIPanel>();
				if (component2 != null)
				{
					list2.Add(component2);
				}
			}
			foreach (IUIElementoConValor item2 in list)
			{
				SetValueAElementoDesdeModelo(item2, model, silenced);
			}
			foreach (IUIPanel item3 in list2)
			{
				FieldInfo fieldInfo = model?.GetType()?.GetField(item3.modelName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
				if (!(fieldInfo == null))
				{
					object obj2 = fieldInfo.GetValue(model);
					if (obj2 == null)
					{
						obj2 = Activator.CreateInstance(item3.modelType);
						fieldInfo.SetValue(model, obj2);
					}
					setValoresAPanel(item3, obj2, silenced);
				}
			}
		}

		private object setValoresAModelo(object model, IUIPanel panel)
		{
			if (model == null)
			{
				return null;
			}
			if (panel == null)
			{
				return null;
			}
			if (!panel.isBinded)
			{
				return null;
			}
			List<IUIElementoConValor> list = new List<IUIElementoConValor>();
			List<IUIPanel> list2 = new List<IUIPanel>();
			foreach (Transform item in panel.GetParentPara(0))
			{
				IUIElementoConValor component = item.GetComponent<IUIElementoConValor>();
				if (component != null)
				{
					list.Add(component);
				}
				IUIPanel component2 = item.GetComponent<IUIPanel>();
				if (component2 != null)
				{
					list2.Add(component2);
				}
			}
			foreach (IUIElementoConValor item2 in list)
			{
				SetValueAModeloDesdeElemento(model, item2);
			}
			foreach (IUIPanel item3 in list2)
			{
				FieldInfo fieldInfo = model?.GetType()?.GetField(item3.modelName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
				if (!(fieldInfo == null))
				{
					object obj2 = fieldInfo.GetValue(model);
					if (obj2 == null)
					{
						obj2 = Activator.CreateInstance(item3.modelType);
					}
					object value = setValoresAModelo(obj2, item3);
					fieldInfo.SetValue(model, value);
				}
			}
			return model;
		}

		public List<BotonElementBase> AddBotones(object buttonModel, IUIPanel panel, ref ExtraData extraData)
		{
			IUIPanelConBotones iUIPanelConBotones = panel as IUIPanelConBotones;
			List<BotonElementBase> list = new List<BotonElementBase>();
			Type type = buttonModel.GetType();
			if (iUIPanelConBotones != null)
			{
				if (iUIPanelConBotones.padreParaBotones == null)
				{
					throw new ArgumentNullException("target.panelParaBotones", "target.panelParaBotones null reference.");
				}
				if (buttonModel == null)
				{
					return null;
				}
				Dictionary<string, IUIElemento> dictionary = new Dictionary<string, IUIElemento>();
				MemberInfo[] array = (from m in type.GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy)
					where m is MethodInfo || m is PropertyInfo
					select m).ToArray();
				LoadExtraData(array, buttonModel, ref extraData);
				MemberInfo[] array2 = array;
				foreach (MemberInfo memberInfo in array2)
				{
					MethodInfo methodInfo = memberInfo as MethodInfo;
					if (!(methodInfo == null) && (!extraData.paraType.ignoreIf.TryGetValue((type, memberInfo.Name), out var value) || value?.Invoke() != true))
					{
						BotonElementBase botonElementBase = null;
						if (memberInfo.IsDefined(typeof(BotonDePanelAttribute), inherit: true))
						{
							IEnumerable<Attribute> customAttributes = memberInfo.GetCustomAttributes();
							botonElementBase = DibujarBotonDePanel(methodInfo, buttonModel, iUIPanelConBotones, iUIPanelConBotones.padreParaBotones, customAttributes, extraData);
						}
						if (memberInfo.IsDefined(typeof(BotonDePanelConfirmableAttribute), inherit: true))
						{
							IEnumerable<Attribute> customAttributes2 = memberInfo.GetCustomAttributes();
							botonElementBase = DibujarBotonDePanelConfirmable(methodInfo, buttonModel, iUIPanelConBotones, iUIPanelConBotones.padreParaBotones, customAttributes2, extraData);
						}
						if (botonElementBase != null)
						{
							list.Add(botonElementBase);
							dictionary.Add(memberInfo.Name, botonElementBase);
						}
					}
				}
				array2 = array;
				foreach (MemberInfo memberInfo2 in array2)
				{
					if (dictionary.TryGetValue(memberInfo2.Name, out var value2))
					{
						IEnumerable<Attribute> customAttributes3 = memberInfo2.GetCustomAttributes();
						bool ignoreValue = memberInfo2.IsDefined(typeof(IgnoreValueAttribute));
						BindElemento(iUIPanelConBotones, value2, memberInfo2, memberInfo2.Name, null, buttonModel, ignoreValue, isListItem: false, customAttributes3);
					}
				}
				if (list.Count == 0)
				{
					iUIPanelConBotones.padreParaBotones.gameObject.SetActive(value: false);
				}
				else
				{
					iUIPanelConBotones.padreParaBotones.gameObject.SetActive(value: true);
					iUIPanelConBotones.AddBotones(dictionary);
					dictionary.ForEach(delegate(KeyValuePair<string, IUIElemento> par)
					{
						par.Value.AddedTo(panel.transform);
					});
				}
			}
			foreach (IUIElemento item in panel.elementoPorModelo.Values.Where((IUIElemento el) => el is IUIPanel))
			{
				MemberInfo memberInfo3 = type.GetMember(item.modelName).FirstOrDefault();
				if (!(memberInfo3 == null))
				{
					object obj = ((memberInfo3 is FieldInfo) ? ((FieldInfo)memberInfo3).GetValue(buttonModel) : ((!(memberInfo3 is PropertyInfo)) ? null : ((PropertyInfo)memberInfo3).GetValue(buttonModel)));
					if (obj != null)
					{
						AddBotones(obj, (IUIPanel)item, ref extraData);
					}
				}
			}
			return list;
		}

		public void HideBotonesDePanel(IUIPanel target)
		{
			if (target is IUIPanelConBotones iUIPanelConBotones)
			{
				iUIPanelConBotones.padreParaBotones.gameObject.SetActive(value: false);
			}
		}

		public void HideControlesDePanel(IUIPanel target)
		{
			if (target is IUIPanelConControles iUIPanelConControles)
			{
				iUIPanelConControles.padreParaControles.gameObject.SetActive(value: false);
			}
		}

		private static void SetDelegadoAModelChanged(IEnumerable<IUIElemento> elementos, MethodInfo info, IUIPanel panel, object modelOwner, IEnumerable<IUIElemento> extraElements = null)
		{
			try
			{
				if (elementos != null)
				{
					foreach (IUIElemento elemento in elementos)
					{
						if (elemento != null && m_elementosTEMP.Add(elemento))
						{
							SetDelegadoAElementoConValor(elemento, info, panel, modelOwner);
						}
					}
				}
				if (extraElements == null)
				{
					return;
				}
				foreach (IUIElemento extraElement in extraElements)
				{
					if (extraElement != null && m_elementosTEMP.Add(extraElement))
					{
						SetDelegadoAElementoConValor(extraElement, info, panel, modelOwner);
					}
				}
			}
			finally
			{
				m_elementosTEMP.Clear();
			}
		}

		private static void SetDelegadoAElementoConValor(IUIElemento elemento, MethodInfo info, IUIPanel panel, object modelOwner)
		{
			if (!(elemento is IUIElementoConValor iUIElementoConValor))
			{
				return;
			}
			ParameterInfo[] parameters = info.GetParameters();
			if (parameters.Length != 1)
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de Tipo:" + typeof(IUIElementoConValor).Name + " para OnValueChanged Listiner. en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			ParameterInfo parameterInfo = parameters.FirstOrDefault();
			if (parameterInfo == null || parameterInfo.ParameterType != typeof(IUIElementoConValor))
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de tipo: " + typeof(IUIElementoConValor).Name + ". en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			UnityAction<IUIElementoConValor> call;
			try
			{
				call = (UnityAction<IUIElementoConValor>)info.CreateDelegate(typeof(UnityAction<IUIElementoConValor>), modelOwner);
			}
			catch (Exception ex)
			{
				Debug.LogException(new NotSupportedException(ex.Message, ex), panel as UnityEngine.Object);
				return;
			}
			if (iUIElementoConValor.onValueChanged != null)
			{
				iUIElementoConValor.onValueChanged.AddListener(call);
			}
		}

		private void SetDelegadoAElementoConfirmable(IUIElemento elemento, MethodInfo info, IUIPanel panel, object modelOwner)
		{
			throw new NotImplementedException();
		}

		private static void SetDelegadoAClickable(IUIBoton clickable, MethodInfo info, IUIPanel panel, object modelOwner)
		{
			if (info == null)
			{
				return;
			}
			if (info.GetParameters().Length != 0)
			{
				Debug.LogException(new NotSupportedException("No debe tener parametros. en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			if (info.ReturnType != typeof(void))
			{
				Debug.LogException(new NotSupportedException("No debe tener return type diferente a void"), panel as UnityEngine.Object);
				return;
			}
			UnityAction call;
			try
			{
				call = (UnityAction)info.CreateDelegate(typeof(UnityAction), modelOwner);
			}
			catch (Exception ex)
			{
				Debug.LogException(new NotSupportedException(ex.Message, ex), panel as UnityEngine.Object);
				return;
			}
			clickable.onClicked.AddListener(call);
		}

		private static void SetDelegadoAConfirmableConElemento(IUIElemento elemento, MethodInfo info, IUIPanel panel, object modelOwner)
		{
			if (!(elemento is IUIBoton iUIBoton) || info == null)
			{
				return;
			}
			ParameterInfo[] parameters = info.GetParameters();
			if (parameters.Length != 1)
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de Tipo:" + typeof(IUIBoton).Name + " para OnClicked Listiner. en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			if (info.ReturnType != typeof(void))
			{
				Debug.LogException(new NotSupportedException("No debe tener return type diferente a void"), panel as UnityEngine.Object);
				return;
			}
			ParameterInfo parameterInfo = parameters.FirstOrDefault();
			if (parameterInfo == null || parameterInfo.ParameterType != typeof(IUIBoton))
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de tipo: " + typeof(IUIBoton).Name + ". en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
			}
			else
			{
				UnityAction<IUIBoton> call;
				try
				{
					call = (UnityAction<IUIBoton>)info.CreateDelegate(typeof(UnityAction<IUIBoton>), modelOwner);
				}
				catch (Exception ex)
				{
					Debug.LogException(new NotSupportedException(ex.Message, ex), panel as UnityEngine.Object);
					return;
				}
				iUIBoton.onClickedElement.AddListener(call);
			}
		}

		private static void SetDelegadoAClickableConElemento(IUIElemento elemento, MethodInfo info, IUIPanel panel, object modelOwner)
		{
			if (!(elemento is IUIElementoClickable iUIElementoClickable) || info == null)
			{
				return;
			}
			ParameterInfo[] parameters = info.GetParameters();
			if (parameters.Length != 1)
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de Tipo:" + typeof(IUIElementoClickable).Name + " para OnClicked Listiner. en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			if (info.ReturnType != typeof(void))
			{
				Debug.LogException(new NotSupportedException("No debe tener return type diferente a void"), panel as UnityEngine.Object);
				return;
			}
			ParameterInfo parameterInfo = parameters.FirstOrDefault();
			if (parameterInfo == null || parameterInfo.ParameterType != typeof(IUIElementoClickable))
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de tipo: " + typeof(IUIElementoClickable).Name + ". en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
			}
			else
			{
				UnityAction<IUIElementoClickable> call;
				try
				{
					call = (UnityAction<IUIElementoClickable>)info.CreateDelegate(typeof(UnityAction<IUIElementoClickable>), modelOwner);
				}
				catch (Exception ex)
				{
					Debug.LogException(new NotSupportedException(ex.Message, ex), panel as UnityEngine.Object);
					return;
				}
				iUIElementoClickable.onElementoClicked.AddListener(call);
			}
		}

		private static void SetDelegadoAPanel(MethodInfo info, IUIPanel panel, object modelOwner)
		{
			if (!(panel is IUIPanelConEventos iUIPanelConEventos) || info == null)
			{
				return;
			}
			ParameterInfo[] parameters = info.GetParameters();
			if (parameters.Length != 3)
			{
				Debug.LogException(new NotSupportedException("Se necesitan 3 parametros de Tipo:" + typeof(string).Name + " " + typeof(object).Name + " " + typeof(IUIPanelConEventos).Name + " para Panel Listiner. en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			if (info.ReturnType != typeof(void))
			{
				Debug.LogException(new NotSupportedException("No debe tener return type diferente a void"), panel as UnityEngine.Object);
				return;
			}
			ParameterInfo parameterInfo = parameters.FirstOrDefault();
			if (parameterInfo == null || parameterInfo.ParameterType != typeof(string))
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de tipo: " + typeof(string).Name + " de primero en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			ParameterInfo parameterInfo2 = parameters.ElementAtOrDefault(1);
			if (parameterInfo2 == null || parameterInfo2.ParameterType != typeof(object))
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de tipo: " + typeof(object).Name + " de primero en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
				return;
			}
			ParameterInfo parameterInfo3 = parameters.ElementAtOrDefault(2);
			if (parameterInfo3 == null || parameterInfo3.ParameterType != typeof(IUIPanelConEventos))
			{
				Debug.LogException(new NotSupportedException("Se necesita un parametro de tipo: " + typeof(IUIPanelConEventos).Name + " de primero en metodo: " + info.Name + " de modelo: " + modelOwner.GetType().Name), panel as UnityEngine.Object);
			}
			else
			{
				UnityAction<string, object, IUIPanelConEventos> call;
				try
				{
					call = (UnityAction<string, object, IUIPanelConEventos>)info.CreateDelegate(typeof(UnityAction<string, object, IUIPanelConEventos>), modelOwner);
				}
				catch (Exception ex)
				{
					Debug.LogException(new NotSupportedException(ex.Message, ex), panel as UnityEngine.Object);
					return;
				}
				iUIPanelConEventos.onEvent.AddListener(call);
			}
		}

		public static bool IsDefinedAttributeOnEnumValue<T>(Enum enumVal) where T : Attribute
		{
			Type type = enumVal.GetType();
			string name = Enum.GetName(type, enumVal);
			return Attribute.IsDefined(type.GetMember(name)[0], typeof(T), inherit: false);
		}

		public static T GetAttributeOfEnumValue<T>(Enum enumVal, out string enumName) where T : Attribute
		{
			Type type = enumVal.GetType();
			enumName = Enum.GetName(type, enumVal);
			return (T)Attribute.GetCustomAttribute(type.GetMember(enumName)[0], typeof(T), inherit: false);
		}

		public static T GetAttributeOfType<T>(Enum enumVal) where T : Attribute
		{
			string enumName;
			return GetAttributeOfEnumValue<T>(enumVal, out enumName);
		}

		public static void SetUILabelAtributosToFont(IUIElemento elemento, TextMeshProUGUI labelText, IFontAttribute font, IBaseLayoutAttribute layoutParaText)
		{
			if (font != null)
			{
				if (font.fontSizeByUser)
				{
					labelText.fontSize = font.fontSize;
				}
				if (font.fontStyleByUser)
				{
					labelText.fontStyle = font.fontStyle;
				}
				if (font.fontSizeModByUser)
				{
					labelText.fontSize = (int)(labelText.fontSize * font.fontSizeMod);
				}
				if (font.alignmentByUser)
				{
					labelText.alignment = font.alignment;
				}
				if (font.colorByUser)
				{
					switch (font.color)
					{
					case ColorEnum.white:
						labelText.color = Color.white;
						break;
					case ColorEnum.black:
						labelText.color = Color.black;
						break;
					case ColorEnum.red:
						labelText.color = Color.red;
						break;
					case ColorEnum.gray:
						labelText.color = Color.gray;
						break;
					case ColorEnum.pink:
						labelText.color = Color.red * 0.5f + Color.white * 0.5f;
						break;
					default:
						throw new ArgumentOutOfRangeException(font.color.ToString());
					}
				}
			}
			if (layoutParaText != null && !(layoutParaText is IPanelLayoutAttribute))
			{
				if (elemento?.transform != null && layoutParaText.scaleModByUser)
				{
					elemento.transform.localScale *= layoutParaText.scaleMod;
				}
				LayoutElement layoutElement = elemento.transform.GetComponent<LayoutElement>();
				if (layoutElement == null)
				{
					layoutElement = elemento.transform.gameObject.AddComponent<LayoutElement>();
				}
				if (layoutParaText.heightByUser)
				{
					LayoutElement layoutElement2 = layoutElement;
					float preferredHeight = (layoutElement.minHeight = layoutParaText.height);
					layoutElement2.preferredHeight = preferredHeight;
				}
				if (layoutParaText.widthByUser)
				{
					LayoutElement layoutElement3 = layoutElement;
					float preferredHeight = (layoutElement.minWidth = layoutParaText.width);
					layoutElement3.preferredWidth = preferredHeight;
				}
				if (layoutParaText.heightModByUser)
				{
					layoutElement.preferredHeight *= layoutParaText.heightMod;
					layoutElement.minHeight *= layoutParaText.heightMod;
				}
				if (layoutParaText.widthModByUser)
				{
					layoutElement.preferredWidth *= layoutParaText.widthMod;
					layoutElement.minWidth *= layoutParaText.widthMod;
				}
			}
			if (layoutParaText != null && !(layoutParaText is IPanelLayoutAttribute))
			{
				LayoutElement component = labelText.transform.GetComponent<LayoutElement>();
				if (component != null)
				{
					if (layoutParaText.heightByUser)
					{
						float preferredHeight = (component.minHeight = layoutParaText.height);
						component.preferredHeight = preferredHeight;
					}
					if (layoutParaText.widthByUser)
					{
						float preferredHeight = (component.minWidth = layoutParaText.width);
						component.preferredWidth = preferredHeight;
					}
					if (layoutParaText.heightModByUser)
					{
						component.preferredHeight *= layoutParaText.heightMod;
						component.minHeight *= layoutParaText.heightMod;
					}
					if (layoutParaText.widthModByUser)
					{
						component.preferredWidth *= layoutParaText.widthMod;
						component.minWidth *= layoutParaText.widthMod;
					}
				}
			}
			if (layoutParaText == null)
			{
				return;
			}
			LayoutGroup component2 = elemento.transform.GetComponent<LayoutGroup>();
			if (component2 != null)
			{
				if (layoutParaText.leftPaddingByUser)
				{
					component2.padding.left = layoutParaText.leftPadding;
				}
				if (layoutParaText.rightPaddingByUser)
				{
					component2.padding.right = layoutParaText.rightPadding;
				}
				if (layoutParaText.topPaddingByUser)
				{
					component2.padding.top = layoutParaText.topPadding;
				}
				if (layoutParaText.bottomPaddingByUser)
				{
					component2.padding.bottom = layoutParaText.bottomPadding;
				}
			}
		}

		public static void SetUILabelAtributosToElement(IUIElemento elemento, IBaseLayoutAttribute layoutParaElemento)
		{
			if (layoutParaElemento != null && !(layoutParaElemento is IPanelLayoutAttribute))
			{
				if (elemento?.transform != null && layoutParaElemento.scaleModByUser)
				{
					elemento.transform.localScale *= layoutParaElemento.scaleMod;
				}
				LayoutElement layoutElement = elemento.transform.GetComponent<LayoutElement>();
				if (layoutElement == null)
				{
					layoutElement = elemento.transform.gameObject.AddComponent<LayoutElement>();
				}
				if (layoutParaElemento.heightByUser)
				{
					LayoutElement layoutElement2 = layoutElement;
					float preferredHeight = (layoutElement.minHeight = layoutParaElemento.height);
					layoutElement2.preferredHeight = preferredHeight;
					layoutElement.flexibleHeight = 0f;
				}
				if (layoutParaElemento.widthByUser)
				{
					LayoutElement layoutElement3 = layoutElement;
					float preferredHeight = (layoutElement.minWidth = layoutParaElemento.width);
					layoutElement3.preferredWidth = preferredHeight;
					layoutElement.flexibleWidth = 0f;
				}
				if (layoutParaElemento.heightModByUser)
				{
					layoutElement.preferredHeight *= layoutParaElemento.heightMod;
					layoutElement.minHeight *= layoutParaElemento.heightMod;
					layoutElement.flexibleHeight = 0f;
				}
				if (layoutParaElemento.widthModByUser)
				{
					layoutElement.preferredWidth *= layoutParaElemento.widthMod;
					layoutElement.minWidth *= layoutParaElemento.widthMod;
					layoutElement.flexibleWidth = 0f;
				}
			}
			if (layoutParaElemento == null)
			{
				return;
			}
			LayoutGroup component = elemento.transform.GetComponent<LayoutGroup>();
			if (component != null)
			{
				if (layoutParaElemento.leftPaddingByUser)
				{
					component.padding.left = layoutParaElemento.leftPadding;
				}
				if (layoutParaElemento.rightPaddingByUser)
				{
					component.padding.right = layoutParaElemento.rightPadding;
				}
				if (layoutParaElemento.topPaddingByUser)
				{
					component.padding.top = layoutParaElemento.topPadding;
				}
				if (layoutParaElemento.bottomPaddingByUser)
				{
					component.padding.bottom = layoutParaElemento.bottomPadding;
				}
			}
		}

		[Obsolete("", true)]
		public static void SetUILabelAtributos(IUIElemento elemento, TextMeshProUGUI labelText, IFontAttribute font, IBaseLayoutAttribute layoutParaElemento, IBaseLayoutAttribute layoutParaText)
		{
			if (font != null)
			{
				if (font.fontSizeByUser)
				{
					labelText.fontSize = font.fontSize;
				}
				if (font.fontStyleByUser)
				{
					labelText.fontStyle = font.fontStyle;
				}
				if (font.fontSizeModByUser)
				{
					labelText.fontSize = (int)(labelText.fontSize * font.fontSizeMod);
				}
				if (font.alignmentByUser)
				{
					labelText.alignment = font.alignment;
				}
				if (font.colorByUser)
				{
					switch (font.color)
					{
					case ColorEnum.white:
						labelText.color = Color.white;
						break;
					case ColorEnum.black:
						labelText.color = Color.black;
						break;
					case ColorEnum.red:
						labelText.color = Color.red;
						break;
					case ColorEnum.gray:
						labelText.color = Color.gray;
						break;
					case ColorEnum.pink:
						labelText.color = Color.red * 0.5f + Color.white * 0.5f;
						break;
					default:
						throw new ArgumentOutOfRangeException(font.color.ToString());
					}
				}
			}
			if (layoutParaElemento == null)
			{
				layoutParaElemento = layoutParaText;
			}
			if (layoutParaElemento != null && !(layoutParaElemento is IPanelLayoutAttribute))
			{
				if (elemento?.transform != null && layoutParaElemento.scaleModByUser)
				{
					elemento.transform.localScale *= layoutParaElemento.scaleMod;
				}
				LayoutElement layoutElement = elemento.transform.GetComponent<LayoutElement>();
				if (layoutElement == null)
				{
					layoutElement = elemento.transform.gameObject.AddComponent<LayoutElement>();
				}
				if (layoutParaElemento.heightByUser)
				{
					LayoutElement layoutElement2 = layoutElement;
					float preferredHeight = (layoutElement.minHeight = layoutParaElemento.height);
					layoutElement2.preferredHeight = preferredHeight;
				}
				if (layoutParaElemento.widthByUser)
				{
					LayoutElement layoutElement3 = layoutElement;
					float preferredHeight = (layoutElement.minWidth = layoutParaElemento.width);
					layoutElement3.preferredWidth = preferredHeight;
				}
				if (layoutParaElemento.heightModByUser)
				{
					layoutElement.preferredHeight *= layoutParaElemento.heightMod;
					layoutElement.minHeight *= layoutParaElemento.heightMod;
				}
				if (layoutParaElemento.widthModByUser)
				{
					layoutElement.preferredWidth *= layoutParaElemento.widthMod;
					layoutElement.minWidth *= layoutParaElemento.widthMod;
				}
			}
			if (layoutParaText != null && !(layoutParaText is IPanelLayoutAttribute))
			{
				LayoutElement component = labelText.transform.GetComponent<LayoutElement>();
				if (component != null)
				{
					if (layoutParaText.heightByUser)
					{
						float preferredHeight = (component.minHeight = layoutParaText.height);
						component.preferredHeight = preferredHeight;
					}
					if (layoutParaText.widthByUser)
					{
						float preferredHeight = (component.minWidth = layoutParaText.width);
						component.preferredWidth = preferredHeight;
					}
					if (layoutParaText.heightModByUser)
					{
						component.preferredHeight *= layoutParaText.heightMod;
						component.minHeight *= layoutParaText.heightMod;
					}
					if (layoutParaText.widthModByUser)
					{
						component.preferredWidth *= layoutParaText.widthMod;
						component.minWidth *= layoutParaText.widthMod;
					}
				}
			}
			if (layoutParaElemento == null)
			{
				return;
			}
			LayoutGroup component2 = elemento.transform.GetComponent<LayoutGroup>();
			if (component2 != null)
			{
				if (layoutParaElemento.leftPaddingByUser)
				{
					component2.padding.left = layoutParaElemento.leftPadding;
				}
				if (layoutParaElemento.rightPaddingByUser)
				{
					component2.padding.right = layoutParaElemento.rightPadding;
				}
				if (layoutParaElemento.topPaddingByUser)
				{
					component2.padding.top = layoutParaElemento.topPadding;
				}
				if (layoutParaElemento.bottomPaddingByUser)
				{
					component2.padding.bottom = layoutParaElemento.bottomPadding;
				}
			}
		}

		public static void SetUIText(TextMeshProUGUI labelText, TextoLocalizadoAttribute atributo)
		{
			labelText.text = atributo.text.GetLocalizedText();
		}

		private IUIElemento dibujarAnalogueCal(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is AnalogeCalibratorAttribute) is AnalogeCalibratorAttribute analogeCalibratorAttribute))
			{
				return null;
			}
			RangeAttribute rangeAttribute = attr.FirstOrDefault((Attribute a) => a is RangeAttribute) as RangeAttribute;
			if (rangeAttribute == null)
			{
				rangeAttribute = new RangeAttribute(0f, 1f);
			}
			AnalogueCalibrationElement analogueCalibrationElement = (AnalogueCalibrationElement)UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.analogueCalibration);
			analogueCalibrationElement.valueDrawerPositive.decimales = (analogueCalibrationElement.valueDrawerNegative.decimales = analogeCalibratorAttribute.decimalesDibujar);
			Slider sliderPositive = analogueCalibrationElement.sliderPositive;
			float minValue = (analogueCalibrationElement.sliderNegative.minValue = rangeAttribute.min);
			sliderPositive.minValue = minValue;
			Slider sliderPositive2 = analogueCalibrationElement.sliderPositive;
			minValue = (analogueCalibrationElement.sliderNegative.maxValue = rangeAttribute.max);
			sliderPositive2.maxValue = minValue;
			PostDibujarElemento1(panel, analogueCalibrationElement, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: true, extradata);
			PostDibujarElemento2(panel, analogueCalibrationElement, fieldInfo, attr, modelOwner, extradata);
			return analogueCalibrationElement;
		}

		private IUIElemento dibujarDeslizableHelpButt(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is DeslizableHelpBotonAttribute) is DeslizableHelpBotonAttribute deslizableHelpBotonAttribute))
			{
				return null;
			}
			RangeAttribute rangeAttribute = attr.FirstOrDefault((Attribute a) => a is RangeAttribute) as RangeAttribute;
			if (rangeAttribute == null)
			{
				rangeAttribute = new RangeAttribute(0f, 100f);
			}
			DeslizableElementHelpButton deslizableElementHelpButton = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.deslizableHelpBoton);
			deslizableElementHelpButton.valueDrawer.decimales = deslizableHelpBotonAttribute.decimalesDibujar;
			deslizableElementHelpButton.slider.minValue = rangeAttribute.min;
			deslizableElementHelpButton.slider.maxValue = rangeAttribute.max;
			deslizableElementHelpButton.slider.wholeNumbers = deslizableHelpBotonAttribute.wholeNumbers;
			if (extradata.paraType.secondaryActions.TryGetValue((modelOwner.GetType(), fieldInfo.Name), out var value))
			{
				SetDelegadoAClickable(deslizableElementHelpButton, value, panel, modelOwner);
			}
			PostDibujarElemento1(panel, deslizableElementHelpButton, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, deslizableElementHelpButton, fieldInfo, attr, modelOwner, extradata);
			return deslizableElementHelpButton;
		}

		private IUIElemento dibujarDeslizable(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is DeslizableAttribute) is DeslizableAttribute deslizableAttribute))
			{
				return null;
			}
			RangeAttribute rangeAttribute = attr.FirstOrDefault((Attribute a) => a is RangeAttribute) as RangeAttribute;
			if (rangeAttribute == null)
			{
				rangeAttribute = new RangeAttribute(0f, 100f);
			}
			DeslizableElement deslizableElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.deslizable);
			deslizableElement.valueDrawer.decimales = deslizableAttribute.decimalesDibujar;
			deslizableElement.slider.minValue = rangeAttribute.min;
			deslizableElement.slider.maxValue = rangeAttribute.max;
			deslizableElement.slider.wholeNumbers = deslizableAttribute.wholeNumbers;
			PostDibujarElemento1(panel, deslizableElement, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, deslizableElement, fieldInfo, attr, modelOwner, extradata);
			return deslizableElement;
		}

		private IUIElemento dibujarDeslizableConToolTip(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is DeslizableConToolTipAttribute) is DeslizableConToolTipAttribute deslizableConToolTipAttribute))
			{
				return null;
			}
			RangeAttribute rangeAttribute = attr.FirstOrDefault((Attribute a) => a is RangeAttribute) as RangeAttribute;
			if (rangeAttribute == null)
			{
				rangeAttribute = new RangeAttribute(0f, 100f);
			}
			DeslizableElementToolTip deslizableElementToolTip = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.deslizableConToolTip);
			deslizableElementToolTip.valueDrawer.decimales = deslizableConToolTipAttribute.decimalesDibujar;
			deslizableElementToolTip.slider.minValue = rangeAttribute.min;
			deslizableElementToolTip.slider.maxValue = rangeAttribute.max;
			deslizableElementToolTip.slider.wholeNumbers = deslizableConToolTipAttribute.wholeNumbers;
			PostDibujarElemento1(panel, deslizableElementToolTip, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, deslizableElementToolTip, fieldInfo, attr, modelOwner, extradata);
			return deslizableElementToolTip;
		}

		private IUIElemento dibujarInIcSingle(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is InIcSingleAttribute) is InIcSingleAttribute))
			{
				return null;
			}
			InIcSingleBindElement inIcSingleBindElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.inIcSingle);
			PostDibujarElemento1(panel, inIcSingleBindElement, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, inIcSingleBindElement, fieldInfo, attr, modelOwner, extradata);
			return inIcSingleBindElement;
		}

		private IUIElemento dibujarInIcMultiple(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is InIcMultiAttribute) is InIcMultiAttribute))
			{
				return null;
			}
			InIcMultipleBindElement inIcMultipleBindElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.inIcMultiple);
			PostDibujarElemento1(panel, inIcMultipleBindElement, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, inIcMultipleBindElement, fieldInfo, attr, modelOwner, extradata);
			return inIcMultipleBindElement;
		}

		private IUIElemento dibujarInIcCombo1(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is InIcCombo1Attribute) is InIcCombo1Attribute))
			{
				return null;
			}
			InIcCombo1BindElement inIcCombo1BindElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.inIcCombo1);
			PostDibujarElemento1(panel, inIcCombo1BindElement, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, inIcCombo1BindElement, fieldInfo, attr, modelOwner, extradata);
			return inIcCombo1BindElement;
		}

		private IUIElemento dibujarInputToolTip(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is InputConToolTipAttribute) is InputConToolTipAttribute inputConToolTipAttribute))
			{
				return null;
			}
			InputElementToolTip inputElementToolTip = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.inputToolTip);
			inputElementToolTip.inputField.contentType = (TMP_InputField.ContentType)inputConToolTipAttribute.contentType;
			PostDibujarElemento1(panel, inputElementToolTip, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, inputElementToolTip, fieldInfo, attr, modelOwner, extradata);
			return inputElementToolTip;
		}

		private IUIElemento dibujarDeslizableLabelCorto(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is DeslizableLabelCortoAttribute) is DeslizableLabelCortoAttribute deslizableLabelCortoAttribute))
			{
				return null;
			}
			RangeAttribute rangeAttribute = attr.FirstOrDefault((Attribute a) => a is RangeAttribute) as RangeAttribute;
			if (rangeAttribute == null)
			{
				rangeAttribute = new RangeAttribute(0f, 100f);
			}
			DeslizableElementToolTip deslizableElementToolTip = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.deslizableLabelCorto);
			deslizableElementToolTip.valueDrawer.decimales = deslizableLabelCortoAttribute.decimalesDibujar;
			deslizableElementToolTip.slider.minValue = rangeAttribute.min;
			deslizableElementToolTip.slider.maxValue = rangeAttribute.max;
			deslizableElementToolTip.slider.wholeNumbers = deslizableLabelCortoAttribute.wholeNumbers;
			PostDibujarElemento1(panel, deslizableElementToolTip, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, deslizableElementToolTip, fieldInfo, attr, modelOwner, extradata);
			return deslizableElementToolTip;
		}

		private IUIElemento dibujarElement<T_Attribute>(IUIPanel panel, Func<UIElemento> prefabGetter, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata) where T_Attribute : DynamicUIElementAttribute
		{
			if (attr.FirstOrDefault((Attribute a) => a is T_Attribute) as T_Attribute == null)
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(prefabGetter());
			if (uIElemento is IUIBoton)
			{
				SetDelegadoAClickable(uIElemento as IUIBoton, fieldInfo as MethodInfo, panel, modelOwner);
			}
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attr, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujarElementAny(IUIPanel panel, Func<UIElemento> prefabGetter, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			UIElemento uIElemento = UnityEngine.Object.Instantiate(prefabGetter());
			if (uIElemento is IUIBoton)
			{
				SetDelegadoAClickable(uIElemento as IUIBoton, fieldInfo as MethodInfo, panel, modelOwner);
			}
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attr, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujarClickableDescriptableLabel(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is ClickableLabelDescriptableAttribute) is ClickableLabelDescriptableAttribute))
			{
				return null;
			}
			BotonElementBase botonElementBase = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.clickableLabelDescriptable);
			SetDelegadoAClickable(botonElementBase, fieldInfo as MethodInfo, panel, modelOwner);
			PostDibujarElemento1(panel, botonElementBase, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, botonElementBase, fieldInfo, attr, modelOwner, extradata);
			return botonElementBase;
		}

		private IUIElemento dibujarClickableDescriptableLabelModding(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			BotonElementBase botonElementBase = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.clickableLabelDescriptable);
			SetDelegadoAClickable(botonElementBase, fieldInfo as MethodInfo, panel, modelOwner);
			PostDibujarElemento1(panel, botonElementBase, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, botonElementBase, fieldInfo, attr, modelOwner, extradata);
			return botonElementBase;
		}

		private IUIElemento dibujarClickableDescriptableLabelCompacto(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is ClickableLabelDescriptableCompactoAttribute) is ClickableLabelDescriptableCompactoAttribute))
			{
				return null;
			}
			BotonElementBase botonElementBase = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.clickableLabelDescriptableCompacto);
			SetDelegadoAClickable(botonElementBase, fieldInfo as MethodInfo, panel, modelOwner);
			PostDibujarElemento1(panel, botonElementBase, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, botonElementBase, fieldInfo, attr, modelOwner, extradata);
			return botonElementBase;
		}

		private IUIElemento dibujarSelectablePortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is PortraitAttribute) is PortraitAttribute))
			{
				return null;
			}
			SelectablePortrait selectablePortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectablePortrait);
			PostDibujarElemento1(panel, selectablePortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectablePortrait, fieldInfo, attr, modelOwner, extradata);
			return selectablePortrait;
		}

		private IUIElemento dibujarSelectableFavoritableGenericPortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is FavoritableGenericPortraitAttribute) is FavoritableGenericPortraitAttribute favoritableGenericPortraitAttribute))
			{
				return null;
			}
			SelectableFavoritableGenericPortrait selectableFavoritableGenericPortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableFavoritableGenericPortrait);
			selectableFavoritableGenericPortrait.imageIsDiskAsset = favoritableGenericPortraitAttribute.imageIsDiskAsset;
			PostDibujarElemento1(panel, selectableFavoritableGenericPortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableFavoritableGenericPortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableFavoritableGenericPortrait;
		}

		private IUIElemento dibujarSelectableWorkingModelPortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is WorkingModelPortraitAttribute) is WorkingModelPortraitAttribute))
			{
				return null;
			}
			SelectableWorkingModelPortrait selectableWorkingModelPortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableWorkingModelPortrait);
			PostDibujarElemento1(panel, selectableWorkingModelPortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableWorkingModelPortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableWorkingModelPortrait;
		}

		private IUIElemento dibujarSelectableOutfitPortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is OutfitPortraitAttribute) is OutfitPortraitAttribute))
			{
				return null;
			}
			SelectableOutfitPortrait selectableOutfitPortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableOutfitPortrait);
			PostDibujarElemento1(panel, selectableOutfitPortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableOutfitPortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableOutfitPortrait;
		}

		private IUIElemento dibujarSelectableGesturePortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is GesturePortraitAttribute) is GesturePortraitAttribute))
			{
				return null;
			}
			SelectableGesturePortrait selectableGesturePortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableGesturePortrait);
			PostDibujarElemento1(panel, selectableGesturePortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableGesturePortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableGesturePortrait;
		}

		private IUIElemento dibujarSelectableMakeoverPortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is MakeoverPortraitAttribute) is MakeoverPortraitAttribute))
			{
				return null;
			}
			SelectableMakeoverPortrait selectableMakeoverPortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableMakeoverPortrait);
			PostDibujarElemento1(panel, selectableMakeoverPortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableMakeoverPortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableMakeoverPortrait;
		}

		private IUIElemento dibujarSelectablePosePortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is PosePortraitAttribute) is PosePortraitAttribute))
			{
				return null;
			}
			SelectablePosePortrait selectablePosePortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectablePosePortrait);
			PostDibujarElemento1(panel, selectablePosePortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectablePosePortrait, fieldInfo, attr, modelOwner, extradata);
			return selectablePosePortrait;
		}

		private IUIElemento dibujarSelectableOfficePortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is OfficePortraitAttribute) is OfficePortraitAttribute officePortraitAttribute))
			{
				return null;
			}
			SelectableOfficePortrait selectableOfficePortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableOfficePortrait);
			selectableOfficePortrait.imageIsDiskAsset = officePortraitAttribute.imageIsDiskAsset;
			PostDibujarElemento1(panel, selectableOfficePortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableOfficePortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableOfficePortrait;
		}

		private IUIElemento dibujarSelectableJobPortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is JobPortraitAttribute) is JobPortraitAttribute jobPortraitAttribute))
			{
				return null;
			}
			SelectableJobPortrait selectableJobPortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableJobPortrait);
			selectableJobPortrait.imageIsDiskAsset = jobPortraitAttribute.imageIsDiskAsset;
			PostDibujarElemento1(panel, selectableJobPortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableJobPortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableJobPortrait;
		}

		private IUIElemento dibujarSelectableProfilePortrait(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is InterpretationProfilePortraitAttribute) is InterpretationProfilePortraitAttribute))
			{
				return null;
			}
			SelectableProfilePortrait selectableProfilePortrait = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.selectableProfilePortrait);
			PostDibujarElemento1(panel, selectableProfilePortrait, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, selectableProfilePortrait, fieldInfo, attr, modelOwner, extradata);
			return selectableProfilePortrait;
		}

		private IUIElemento dibujarGameplayObjective(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is GameplayObjectiveAttribute) is GameplayObjectiveAttribute))
			{
				return null;
			}
			GamePlayObjectiveUIElemento gamePlayObjectiveUIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.gameplayObjective);
			PostDibujarElemento1(panel, gamePlayObjectiveUIElemento, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, gamePlayObjectiveUIElemento, fieldInfo, attr, modelOwner, extradata);
			return gamePlayObjectiveUIElemento;
		}

		private IUIElemento dibujarClickableLabelConValor(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is ClickableLabelConValorAttribute) is ClickableLabelConValorAttribute))
			{
				return null;
			}
			BotonElementBase botonElementBase = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.clickableLabelConValor);
			SetDelegadoAClickable(botonElementBase, fieldInfo as MethodInfo, panel, modelOwner);
			PostDibujarElemento1(panel, botonElementBase, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, botonElementBase, fieldInfo, attr, modelOwner, extradata);
			return botonElementBase;
		}

		private IUIElemento dibujarClickableLabel(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is ClickableLabelAttribute) is ClickableLabelAttribute))
			{
				return null;
			}
			BotonElementBase botonElementBase = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.clickableLabel);
			SetDelegadoAClickable(botonElementBase, fieldInfo as MethodInfo, panel, modelOwner);
			PostDibujarElemento1(panel, botonElementBase, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, botonElementBase, fieldInfo, attr, modelOwner, extradata);
			return botonElementBase;
		}

		private IUIElemento dibujarClickableLabelFav(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is ClickableFavoritableLabelAttribute) is ClickableFavoritableLabelAttribute))
			{
				return null;
			}
			BotonElementBase botonElementBase = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.clickableFavoritableLabel);
			SetDelegadoAClickable(botonElementBase, fieldInfo as MethodInfo, panel, modelOwner);
			PostDibujarElemento1(panel, botonElementBase, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, botonElementBase, fieldInfo, attr, modelOwner, extradata);
			return botonElementBase;
		}

		private IUIElemento dibujarDesplegable(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is DesplegableAttribute) is DesplegableAttribute))
			{
				return null;
			}
			DesplegableElement desplegableElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.desplegable);
			PostDibujarElemento1(panel, desplegableElement, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, desplegableElement, fieldInfo, attr, modelOwner, extradata);
			return desplegableElement;
		}

		private IUIElemento dibujarDesplegableCompacto(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			DesplegableElementToolTip desplegableElementToolTip = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.desplegableCompacto);
			PostDibujarElemento1(panel, desplegableElementToolTip, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, desplegableElementToolTip, fieldInfo, attr, modelOwner, extradata);
			return desplegableElementToolTip;
		}

		private IUIElemento dibujarDesplegableConToolTip(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			DesplegableElementToolTip desplegableElementToolTip = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.desplegableConToolTip);
			PostDibujarElemento1(panel, desplegableElementToolTip, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, desplegableElementToolTip, fieldInfo, attr, modelOwner, extradata);
			return desplegableElementToolTip;
		}

		private IUIElemento dibujarDesplegableLabelCorto(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			DesplegableElementToolTip desplegableElementToolTip = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.desplegableLabelCorto);
			PostDibujarElemento1(panel, desplegableElementToolTip, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, desplegableElementToolTip, fieldInfo, attr, modelOwner, extradata);
			return desplegableElementToolTip;
		}

		private IUIElemento dibujarDesplegableHelp(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is DesplegableHelpBotonAttribute) is DesplegableHelpBotonAttribute))
			{
				return null;
			}
			DesplegableElementHelpButton desplegableElementHelpButton = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.desplegableHelpBoton);
			if (extradata.paraType.secondaryActions.TryGetValue((modelOwner.GetType(), fieldInfo.Name), out var value))
			{
				SetDelegadoAClickable(desplegableElementHelpButton, value, panel, modelOwner);
			}
			PostDibujarElemento1(panel, desplegableElementHelpButton, fieldInfo, attr, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, desplegableElementHelpButton, fieldInfo, attr, modelOwner, extradata);
			return desplegableElementHelpButton;
		}

		private IUIElemento dibujaToggle(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is ToggleAttribute) is ToggleAttribute toggleAttribute))
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.toggle);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			if (toggleAttribute.useTooltip && uIElemento is ToggleElement toggleElement)
			{
				ConfigureToggleTooltip(toggleElement);
			}
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		// Converts ToggleElement's inline description into a hover SimpleTooltip and aligns columns with tooltip sliders
		private static void ConfigureToggleTooltip(ToggleElement toggleElement)
		{
			string tooltipText = (toggleElement.descripcion != null) ? toggleElement.descripcion.text : string.Empty;
			if (toggleElement.descripcion != null)
			{
				toggleElement.descripcion.text = string.Empty;
				toggleElement.descripcion.gameObject.SetActive(value: false);
				LayoutElement descPanelLayout = toggleElement.descripcion.transform.parent?.GetComponent<LayoutElement>();
				if (descPanelLayout != null)
				{
					descPanelLayout.minWidth = -1f;
				}
			}
			LayoutElement labelPanelLayout = toggleElement.label?.transform.parent?.GetComponent<LayoutElement>();
			if (labelPanelLayout != null)
			{
				labelPanelLayout.minWidth = 120f;
			}
			LayoutElement elementPanelLayout = toggleElement.toggle?.transform.parent?.GetComponent<LayoutElement>();
			if (elementPanelLayout != null)
			{
				elementPanelLayout.minWidth = 115f;
				elementPanelLayout.preferredWidth = -1f;
			}
			if (!string.IsNullOrWhiteSpace(tooltipText))
			{
				SimpleTooltip tooltip = toggleElement.GetComponent<SimpleTooltip>();
				if (tooltip == null)
				{
					tooltip = toggleElement.gameObject.AddComponent<SimpleTooltip>();
				}
				SimpleTooltip templateTooltip = MapaSingleton<MapaSingletonDeUIPrefabs>.instance.deslizableConToolTip?.tooltip;
				if (templateTooltip != null)
				{
					if (templateTooltip.simpleTooltipStyle != null)
					{
						tooltip.simpleTooltipStyle = templateTooltip.simpleTooltipStyle;
					}
					tooltip.widthMod = templateTooltip.widthMod;
				}
				tooltip.infoLeft = tooltipText;
			}
		}

		private IUIElemento dibujaTitleLabel(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is TittleLabelAttribute) is TittleLabelAttribute))
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.titulo);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujaLabelPar(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is LabelParAttribute) is LabelParAttribute))
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.labelPar);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujaLabelCortoLabelLargoPar(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is LabelCortoLabelLargoParAttribute) is LabelCortoLabelLargoParAttribute))
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.labelConrtoLAbelLargoPar);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujaLabelCortoLevel(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is LevelLabelCortoAttribute) is LevelLabelCortoAttribute))
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.levelLabelLargo);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujaRepInfo(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is RepInfoAttribute) is RepInfoAttribute))
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.reputacionInfo);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujaInfoLevel(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is InfoLevelAttribute) is InfoLevelAttribute))
			{
				return null;
			}
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.levelInfo);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		private IUIElemento dibujaImagen(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is ImagenAttribute) is ImagenAttribute))
			{
				return null;
			}
			ImagenFieldElement imagenFieldElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.Imagen);
			PostDibujarElemento1(panel, imagenFieldElement, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, imagenFieldElement, fieldInfo, attibutos, modelOwner, extradata);
			return imagenFieldElement;
		}

		private IUIElemento dibujaInfoLabel(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			if (!(attibutos.FirstOrDefault((Attribute a) => a is InfoLabelAttribute) is InfoLabelAttribute infoLabelAttribute))
			{
				return null;
			}
			LabelParElement labelParElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.infoLabel);
			if (!string.IsNullOrWhiteSpace(infoLabelAttribute.separador))
			{
				labelParElement.separador.text = infoLabelAttribute.separador;
			}
			PostDibujarElemento1(panel, labelParElement, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, labelParElement, fieldInfo, attibutos, modelOwner, extradata);
			return labelParElement;
		}

		private IUIElemento dibujaColorToggle(IUIPanel panel, MemberInfo fieldInfo, object modelOwner, int index, IEnumerable<Attribute> attibutos, ExtraData extradata)
		{
			UIElemento uIElemento = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.colorToggle);
			PostDibujarElemento1(panel, uIElemento, fieldInfo, attibutos, modelOwner, index, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, uIElemento, fieldInfo, attibutos, modelOwner, extradata);
			return uIElemento;
		}

		private void PostDibujarElemento1(IUIPanel panel, UIElemento elmento, MemberInfo fieldInfo, IEnumerable<Attribute> attr, object modelOwner, int index, bool useElementDespAsDefault = false, ExtraData extradata = null)
		{
			setSize(modelOwner, elmento, attr, extradata.paraType.miembrosV2, null);
			if (!addLabelOld(elmento, fieldInfo, attr))
			{
				addLabel(elmento, fieldInfo, modelOwner, index, attr, extradata);
			}
			addLabelMultiOld(elmento, fieldInfo, attr);
			addLabelMulti(elmento, fieldInfo, modelOwner, index, attr, extradata);
			addDescripcionOld(elmento, fieldInfo, attr, useElementDespAsDefault);
			addDescripcion(elmento, fieldInfo, modelOwner, index, attr, extradata);
			addDescripcionSimple(elmento, fieldInfo, modelOwner, index, attr, extradata);
			addConfirmable(elmento, fieldInfo, attr, modelOwner, extradata);
			addAccionName(elmento, attr);
			addEnabledState(elmento, attr);
			setLayout(elmento, attr);
		}

		private void PostDibujarElemento2(IUIPanel panel, UIElemento elmento, MemberInfo fieldInfo, IEnumerable<Attribute> attr, object modelOwner, ExtraData extradata)
		{
			addUIElementoAPanel(panel, elmento, attr, null);
			AddExtraDataAElemento(elmento, fieldInfo, modelOwner, extradata);
		}

		private void PostDibujarElemento2(IUIPanel panel, Transform targetToAddTo, UIElemento elmento, MemberInfo fieldInfo, object modelOwner, ExtraData extradata)
		{
			addUIElementoAPanel(targetToAddTo, elmento);
			AddExtraDataAElemento(elmento, fieldInfo, modelOwner, extradata);
		}

		private void SetLinkedElements(IDictionary<IUIElemento, List<IUIElemento>> elementos, IUIElemento elmento)
		{
			if (elmento is IUIElementoConInvertLinkedElements iUIElementoConInvertLinkedElements && elementos.TryGetValue(elmento, out var value))
			{
				iUIElementoConInvertLinkedElements.InvertLinked = value;
			}
		}

		private void BindElemento(IUIPanel panel, IUIElemento elmento, MemberInfo fieldInfo, string modeloName, object valor, object modelOwner, bool ignoreValue, bool isListItem, IEnumerable<Attribute> attr)
		{
			IUIElementoConValorSoloEscritura iUIElementoConValorSoloEscritura = elmento as IUIElementoConValorSoloEscritura;
			if (iUIElementoConValorSoloEscritura == null || ignoreValue)
			{
				addModel(elmento, fieldInfo, modeloName, isListItem, attr);
			}
			else
			{
				addModel(iUIElementoConValorSoloEscritura, fieldInfo, modeloName, valor, isListItem, attr);
			}
			SecAddModel(elmento, fieldInfo, attr);
		}

		private void AddExtraDataAElemento(IUIElemento elemento, MemberInfo fieldInfo, object modelOwner, ExtraData extradata)
		{
			if (extradata == null)
			{
				return;
			}
			Type type = modelOwner.GetType();
			if (elemento is IUIElementoConExtraData iUIElementoConExtraData)
			{
				List<Func<object>> list = new List<Func<object>>();
				if (extradata.paraModel.dataDelegates.ContainsKey((modelOwner, fieldInfo.Name)))
				{
					list.AddRange(extradata.paraModel.dataDelegates[(modelOwner, fieldInfo.Name)]);
				}
				if (extradata.paraModel.dataDelegates.ContainsKey((modelOwner, "TODOS*TODOS*TODOS")))
				{
					list.AddRange(extradata.paraModel.dataDelegates[(modelOwner, "TODOS*TODOS*TODOS")]);
				}
				iUIElementoConExtraData.extradata = list;
			}
			if (elemento is IUIElementoActivable iUIElementoActivable)
			{
				List<Func<bool>> list2 = new List<Func<bool>>();
				if (extradata.paraType.activatedDelegates.ContainsKey((type, fieldInfo.Name)))
				{
					list2.AddRange(extradata.paraType.activatedDelegates[(type, fieldInfo.Name)]);
				}
				if (extradata.paraType.activatedDelegates.ContainsKey((type, "TODOS*TODOS*TODOS")))
				{
					list2.AddRange(extradata.paraType.activatedDelegates[(type, "TODOS*TODOS*TODOS")]);
				}
				iUIElementoActivable.canBeActivatedDelegates = list2;
			}
		}

		private BotonElementBase DibujarBotonDePanel(MethodInfo info, object modelOwner, IUIPanel panel, Transform panelParaBotones, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is ClickableAttribute) is ClickableAttribute))
			{
				return null;
			}
			BotonElement botonElement = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.botonDePanel);
			SetDelegadoAClickable(botonElement, info, panel, modelOwner);
			PostDibujarElemento1(panel, botonElement, info, attr, modelOwner, -1, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, panelParaBotones, botonElement, info, modelOwner, extradata);
			return botonElement;
		}

		private BotonElementBase DibujarBotonDePanelConfirmable(MethodInfo info, object modelOwner, IUIPanel panel, Transform panelParaBotones, IEnumerable<Attribute> attr, ExtraData extradata)
		{
			if (!(attr.FirstOrDefault((Attribute a) => a is ClickableAttribute) is ClickableAttribute))
			{
				return null;
			}
			BotonElementConfirmable botonElementConfirmable = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.botonDePanelConfirmable);
			SetDelegadoAClickable(botonElementConfirmable, info, panel, modelOwner);
			PostDibujarElemento1(panel, botonElementConfirmable, info, attr, modelOwner, -1, useElementDespAsDefault: false, extradata);
			PostDibujarElemento2(panel, panelParaBotones, botonElementConfirmable, info, modelOwner, extradata);
			return botonElementConfirmable;
		}

		private void addModel(IUIElementoConValorSoloEscritura instanciado, MemberInfo info, string modeloName, object initialValue, bool isListItem, IEnumerable<Attribute> attr)
		{
			if (instanciado.isBinded)
			{
				throw new InvalidOperationException();
			}
			instanciado.Bind(modeloName, info.GetUnderlyingType(), initialValue, isListItem);
		}

		private void addModel(IUIElemento instanciado, MemberInfo info, string modeloName, bool isListItem, IEnumerable<Attribute> attr)
		{
			if (instanciado.isBinded)
			{
				throw new InvalidOperationException();
			}
			instanciado.Bind(modeloName, info.GetUnderlyingType(), isListItem);
		}

		private void SecAddModel(IUIElemento instanciado, MemberInfo info, IEnumerable<Attribute> attr)
		{
			if (instanciado is IUIElementoSecondaryBindable iUIElementoSecondaryBindable && attr.FirstOrDefault((Attribute a) => a is SecondaryModelAttribute) is SecondaryModelAttribute secondaryModelAttribute)
			{
				Func<object> getter = SecondaryModelAttribute.GetGetter(secondaryModelAttribute, null);
				iUIElementoSecondaryBindable.SecondaryBind(secondaryModelAttribute.member, secondaryModelAttribute.type, secondaryModelAttribute.index, getter);
			}
		}

		private void addConfirmable(UIElemento elemento, MemberInfo member, IEnumerable<Attribute> atributes, object modelOwner, ExtraData extradata)
		{
			if (!(elemento is IUIElementoConfirmable iUIElementoConfirmable) || !(atributes.FirstOrDefault((Attribute a) => a is ClickableConfirmableAttribute) is ClickableConfirmableAttribute clickableConfirmableAttribute))
			{
				return;
			}
			TextoLocalizadoAttribute currentLocalizationOrDefault = GetCurrentLocalizationOrDefault<ConfirmablePreguntaAttribute>(atributes, member.Name, "US");
			if (currentLocalizationOrDefault != null)
			{
				iUIElementoConfirmable.confirmar = clickableConfirmableAttribute.confirmar;
				iUIElementoConfirmable.confirmarText = currentLocalizationOrDefault.text.GetLocalizedText();
				if (extradata != null && extradata.paraType.confirmables.ContainsKey((modelOwner.GetType(), member.Name)))
				{
					iUIElementoConfirmable.confirmarDelegate = extradata.paraType.confirmables[(modelOwner.GetType(), member.Name)];
				}
			}
		}

		private void addEnabledState(UIElemento elemento, IEnumerable<Attribute> atributes)
		{
			if (elemento is IUIElementoActivable iUIElementoActivable)
			{
				DynamicUIElementAttribute dynamicUIElementAttribute = atributes.FirstOrDefault((Attribute a) => a is DynamicUIElementAttribute) as DynamicUIElementAttribute;
				if (atributes.FirstOrDefault((Attribute a) => a is UIElementDisabledAttribute) is UIElementDisabledAttribute)
				{
					iUIElementoActivable.activatedInitialState = false;
				}
				else
				{
					iUIElementoActivable.activatedInitialState = dynamicUIElementAttribute?.enabled ?? true;
				}
			}
		}

		private void setLayout(UIElemento elemento, IEnumerable<Attribute> atributes)
		{
			IBaseLayoutAttribute layoutParaElemento = TryGetAttributeLast<IBaseLayoutAttribute>(atributes);
			SetUILabelAtributosToElement(elemento, layoutParaElemento);
		}

		private void addAccionName(UIElemento elemento, IEnumerable<Attribute> atributes)
		{
			if (elemento is IUIElementoConAccionName iUIElementoConAccionName && atributes.FirstOrDefault((Attribute a) => a is AccionNameAttribute) is AccionNameAttribute accionNameAttribute)
			{
				iUIElementoConAccionName.accionName = accionNameAttribute.nombre;
			}
		}

		private void setSize(object model, UIElemento element, IEnumerable<Attribute> atributes, IReadOnlyList<MemberInfo> miembros, IElementLayoutAttribute overrideingLayout)
		{
			IElementLayoutAttribute sisable = overrideingLayout ?? GetAttribute<IElementLayoutAttribute>(atributes);
			HeightDinamicoAttribute attribute = GetAttribute<HeightDinamicoAttribute>(atributes);
			setSize(sisable, element.transform, model, attribute, miembros);
		}

		private void setPanelAlyoutGroupAttributes(object model, IUIPanel panel, IEnumerable<Attribute> atributes, IReadOnlyList<MemberInfo> miembros, IPanelLayoutAttribute overrideingLayout)
		{
			IPanelLayoutAttribute atributo = overrideingLayout ?? GetAttribute<IPanelLayoutAttribute>(atributes);
			if (atributo == null)
			{
				return;
			}
			List<HorizontalOrVerticalLayoutGroup> list = new List<HorizontalOrVerticalLayoutGroup>();
			List<LayoutElement> list2 = new List<LayoutElement>();
			for (int i = 0; i < panel.getParentCount; i++)
			{
				HorizontalOrVerticalLayoutGroup component = null;
				LayoutElement component2 = null;
				Transform parentPara = panel.GetParentPara(i);
				if (parentPara?.TryGetComponent<HorizontalOrVerticalLayoutGroup>(out component) == true)
				{
					list.Add(component);
				}
				if (parentPara?.TryGetComponent<LayoutElement>(out component2) == true)
				{
					list2.Add(component2);
				}
			}
			if (atributo.controlChildWidth.HasValue)
			{
				list.ForEach(delegate(HorizontalOrVerticalLayoutGroup lg)
				{
					lg.childControlWidth = atributo.controlChildWidth.Value;
				});
			}
			if (atributo.controlChildHeight.HasValue)
			{
				list.ForEach(delegate(HorizontalOrVerticalLayoutGroup lg)
				{
					lg.childControlHeight = atributo.controlChildHeight.Value;
				});
			}
			if (atributo.childForceExpandWidth.HasValue)
			{
				list.ForEach(delegate(HorizontalOrVerticalLayoutGroup lg)
				{
					lg.childForceExpandWidth = atributo.childForceExpandWidth.Value;
				});
			}
			if (atributo.childForceExpandHeight.HasValue)
			{
				list.ForEach(delegate(HorizontalOrVerticalLayoutGroup lg)
				{
					lg.childForceExpandHeight = atributo.childForceExpandHeight.Value;
				});
			}
			if (atributo.flexibleHeight.HasValue)
			{
				list2.ForEach(delegate(LayoutElement le)
				{
					le.flexibleHeight = atributo.flexibleHeight.Value;
				});
			}
			if (atributo.flexibleWidth.HasValue)
			{
				list2.ForEach(delegate(LayoutElement le)
				{
					le.flexibleWidth = atributo.flexibleWidth.Value;
				});
			}
			RectTransform rectTransform = panel.transform as RectTransform;
			if (atributo.posXByUser)
			{
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				anchoredPosition.x = atributo.posX;
				rectTransform.anchoredPosition = anchoredPosition;
			}
			if (atributo.posYByUser)
			{
				Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
				anchoredPosition2.y = atributo.posY;
				rectTransform.anchoredPosition = anchoredPosition2;
			}
		}

		private void setPanelAttributes(object model, IUIPanel panel, IEnumerable<Attribute> atributes, IReadOnlyList<MemberInfo> miembros)
		{
			IPanelAttribute attribute = GetAttribute<IPanelAttribute>(atributes);
			if (attribute == null)
			{
				return;
			}
			Image component = panel.transform.GetComponent<Image>();
			if (component == null)
			{
				return;
			}
			if (attribute.backgroundTypeByUser)
			{
				switch (attribute.backgroundType)
				{
				case PanelBackgroundType.None:
					component.sprite = null;
					break;
				case PanelBackgroundType.selection:
					component.sprite = MapaSingleton<MapaSingletonDeUIPrefabs>.instance.panelBackgroundsSelection;
					break;
				case PanelBackgroundType.window:
					component.sprite = MapaSingleton<MapaSingletonDeUIPrefabs>.instance.panelBackgroundsWindow;
					break;
				default:
					throw new ArgumentOutOfRangeException(attribute.backgroundType.ToString());
				}
			}
			if (attribute.backgroundColorByUser)
			{
				float a = component.color.a;
				switch (attribute.backgroundColor)
				{
				case PanelBackgroundColor.black:
				{
					Color black = Color.black;
					black.a = a;
					component.color = black;
					break;
				}
				case PanelBackgroundColor.white:
				{
					Color white = Color.white;
					white.a = a;
					component.color = white;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(attribute.backgroundColor.ToString());
				}
			}
			if (attribute.backgroundAlphaByUser)
			{
				Color color = component.color;
				color.a = attribute.backgroundAlpha;
				component.color = color;
			}
		}

		private void setSize(IElementLayoutAttribute sisable, Transform element, object model, HeightDinamicoAttribute dinamicHeight, IReadOnlyList<MemberInfo> miembros)
		{
			if (sisable == null)
			{
				return;
			}
			int? num = null;
			if (dinamicHeight != null)
			{
				string para = dinamicHeight.dinamicoMethodTarget;
				MethodInfo methodInfo = miembros.FirstOrDefault((MemberInfo m) => m.Name == para) as MethodInfo;
				if (methodInfo != null)
				{
					if (methodInfo.GetParameters().Length != 0)
					{
						Debug.LogException(new NotSupportedException("metodo debe tener zero parametros. en metodo: " + methodInfo.Name));
					}
					if (methodInfo.ReturnType != typeof(int))
					{
						Debug.LogException(new NotSupportedException("Se necesita Return type tipo :" + typeof(int).Name + ". en metodo: " + methodInfo.Name));
					}
					HeightDinamicoAttribute.HeightDinamicaHandler heightDinamicaHandler;
					try
					{
						heightDinamicaHandler = (HeightDinamicoAttribute.HeightDinamicaHandler)methodInfo.CreateDelegate(typeof(HeightDinamicoAttribute.HeightDinamicaHandler), model);
					}
					catch (Exception ex)
					{
						Debug.LogException(new NotSupportedException(ex.Message, ex));
						heightDinamicaHandler = null;
					}
					num = heightDinamicaHandler?.Invoke();
				}
			}
			RectTransform component = element.GetComponent<RectTransform>();
			LayoutElement component2 = element.GetComponent<LayoutElement>();
			LayoutElement layoutElement = element.transform.parent?.GetComponent<LayoutElement>();
			if (sisable.scaleModByUser)
			{
				component.localScale *= sisable.scaleMod;
			}
			bool num2 = sisable.heightByUser || num.HasValue;
			int num3 = (num.HasValue ? num.Value : sisable.height);
			if (num2)
			{
				component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num3);
				if (component2 != null)
				{
					float preferredHeight = (component2.minHeight = num3);
					component2.preferredHeight = preferredHeight;
					if (!sisable.unlockFlexibleIfHeightWasSet)
					{
						component2.flexibleHeight = 0f;
					}
				}
				if ((bool)layoutElement && !sisable.unlockParentFlexibleIfHeightWasSet)
				{
					layoutElement.flexibleHeight = 0f;
				}
			}
			if (sisable.widthByUser)
			{
				component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sisable.width);
				if (component2 != null)
				{
					float preferredHeight = (component2.minWidth = sisable.width);
					component2.preferredWidth = preferredHeight;
					if (!sisable.unlockFlexibleIfWidthWasSet)
					{
						component2.flexibleWidth = 0f;
					}
				}
				if ((bool)layoutElement && !sisable.unlockParentFlexibleIfWidthWasSet)
				{
					layoutElement.flexibleWidth = 0f;
				}
			}
			if (sisable.heightModByUser)
			{
				if (component2 != null)
				{
					component2.preferredHeight *= sisable.heightMod;
					component2.minHeight *= sisable.heightMod;
					if (!sisable.unlockFlexibleIfHeightWasSet)
					{
						component2.flexibleHeight = 0f;
					}
				}
				if ((bool)layoutElement && !sisable.unlockParentFlexibleIfHeightWasSet)
				{
					layoutElement.flexibleHeight = 0f;
				}
			}
			if (!sisable.widthModByUser)
			{
				return;
			}
			if (component2 != null)
			{
				component2.preferredWidth *= sisable.widthMod;
				component2.minWidth *= sisable.widthMod;
				if (!sisable.unlockFlexibleIfWidthWasSet)
				{
					component2.flexibleWidth = 0f;
				}
			}
			if ((bool)layoutElement && !sisable.unlockParentFlexibleIfWidthWasSet)
			{
				layoutElement.flexibleWidth = 0f;
			}
		}

		private bool addLabelOld(UIElemento elemento, MemberInfo member, IEnumerable<Attribute> atributes)
		{
			if (!(elemento is IUIElementoConLabel iUIElementoConLabel) || iUIElementoConLabel.label == null)
			{
				return false;
			}
			TextoLocalizadoAttribute currentLocalization = GetCurrentLocalization<LabelAttribute>(atributes);
			if (currentLocalization != null)
			{
				if (!string.IsNullOrWhiteSpace(currentLocalization.text))
				{
					iUIElementoConLabel.SetLocalizedText(currentLocalization.text);
				}
				SetUILabelAtributosToFont(iUIElementoConLabel, iUIElementoConLabel.label, TryGetAttributeFirst<IFontAttribute>(atributes), TryGetAttributeLast<IBaseLayoutAttribute>(atributes));
				return true;
			}
			return false;
		}

		private void addLabel(UIElemento elemento, MemberInfo member, object modelOwner, int index, IEnumerable<Attribute> atributes, ExtraData extradata)
		{
			if (!(elemento is IUIElementoConLabel iUIElementoConLabel) || iUIElementoConLabel.label == null)
			{
				return;
			}
			TextoLocalizadoAttribute currentLocalization = GetCurrentLocalization<LabelLocalizadoAttribute>(atributes);
			TValleUILocalTextAttribute currentLocalizationModding;
			LabelDinamicoAttribute.LabelDinamicaHandler value;
			if (currentLocalization != null)
			{
				if (!string.IsNullOrWhiteSpace(currentLocalization.text))
				{
					iUIElementoConLabel.SetLocalizedText(currentLocalization.text);
				}
			}
			else if ((currentLocalizationModding = GetCurrentLocalizationModding<Assets.TValle.Tools.Runtime.UI.LabelAttribute>(atributes)) != null)
			{
				if (!string.IsNullOrWhiteSpace(currentLocalizationModding.text))
				{
					iUIElementoConLabel.SetLocalizedText(currentLocalizationModding.text);
				}
			}
			else if (extradata != null && member != null && modelOwner != null && extradata.paraType.labelDinamicos.TryGetValue((modelOwner.GetType(), member.Name), out value) && value != null)
			{
				string text = value();
				if (!string.IsNullOrWhiteSpace(text))
				{
					iUIElementoConLabel.SetLocalizedText(text);
				}
			}
			else
			{
				FieldInfo fieldInfo = member as FieldInfo;
				if (fieldInfo != null && !fieldInfo.IsCollection())
				{
					string text2;
					try
					{
						text2 = fieldInfo.GetValue(modelOwner).ToString();
					}
					catch (Exception ex)
					{
						throw ex;
					}
					if (!string.IsNullOrWhiteSpace(text2))
					{
						iUIElementoConLabel.SetLocalizedText(text2);
					}
				}
			}
			IFontAttribute font = TryGetAttributeFirst<IFontAttribute>(atributes);
			IBaseLayoutAttribute layoutParaText = TryGetAttributeLast<IBaseLayoutAttribute>(atributes);
			SetUILabelAtributosToFont(iUIElementoConLabel, iUIElementoConLabel.label, font, layoutParaText);
		}

		private void addLabelMultiOld(UIElemento elemento, MemberInfo member, IEnumerable<Attribute> atributes)
		{
			if (!(elemento is IUIElementoConMultiLabel iUIElementoConMultiLabel))
			{
				return;
			}
			IList<TextoLocalizadoAttribute> currentLocalizationsOrDefault = GetCurrentLocalizationsOrDefault<LabelAttribute>(atributes, member.Name, "US");
			int num = Mathf.Min(currentLocalizationsOrDefault.Count, iUIElementoConMultiLabel.labels.Count);
			for (int i = 0; i < num; i++)
			{
				TextMeshProUGUI textMeshProUGUI = iUIElementoConMultiLabel.labels[i];
				TextoLocalizadoAttribute textoLocalizadoAttribute = currentLocalizationsOrDefault[i];
				if (textoLocalizadoAttribute != null)
				{
					if (!string.IsNullOrWhiteSpace(textoLocalizadoAttribute.text))
					{
						textMeshProUGUI.SetLocalizedText(textoLocalizadoAttribute.text);
					}
					SetUILabelAtributosToFont(iUIElementoConMultiLabel, textMeshProUGUI, TryGetAttributeFirst<IFontAttribute>(atributes), TryGetAttributeLast<IBaseLayoutAttribute>(atributes));
				}
			}
		}

		private void addLabelMulti(UIElemento elemento, MemberInfo member, object modelOwner, int index, IEnumerable<Attribute> atributes, ExtraData extradata)
		{
			if (!(elemento is IUIElementoConMultiLabel iUIElementoConMultiLabel))
			{
				return;
			}
			IList<TextoLocalizadoAttribute> currentLocalizations = GetCurrentLocalizations<LabelLocalizadoAttribute>(atributes);
			if (currentLocalizations != null && currentLocalizations.Count > 0)
			{
				int num = Mathf.Min(currentLocalizations.Count, iUIElementoConMultiLabel.labels.Count);
				for (int i = 0; i < num; i++)
				{
					TextMeshProUGUI textUI = iUIElementoConMultiLabel.labels[i];
					TextoLocalizadoAttribute textoLocalizadoAttribute = currentLocalizations[i];
					if (textoLocalizadoAttribute != null && !string.IsNullOrWhiteSpace(textoLocalizadoAttribute.text))
					{
						textUI.SetLocalizedText(textoLocalizadoAttribute.text);
					}
				}
			}
			for (int j = 0; j < iUIElementoConMultiLabel.labels.Count; j++)
			{
				SetUILabelAtributosToFont(iUIElementoConMultiLabel, iUIElementoConMultiLabel.labels[j], TryGetAttributeAt<IFontAttribute>(atributes, j), TryGetAttributeAt<IBaseLayoutAttribute>(atributes, j));
			}
		}

		private void addDescripcionOld(UIElemento elemento, MemberInfo member, IEnumerable<Attribute> atributes, bool useElementDespAsDefault)
		{
			if (!(elemento is IUIElementoConDescripcion iUIElementoConDescripcion))
			{
				return;
			}
			IList<TextoLocalizadoAttribute> currentLocalizationsOrDefault = GetCurrentLocalizationsOrDefault<DescripcionAttribute>(atributes, useElementDespAsDefault ? iUIElementoConDescripcion.descripcion.text : string.Empty, "US");
			if (currentLocalizationsOrDefault.Count <= 0)
			{
				return;
			}
			string text = string.Empty;
			foreach (TextoLocalizadoAttribute item in currentLocalizationsOrDefault)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					text += "\n";
				}
				if (!string.IsNullOrWhiteSpace(item.text))
				{
					text += item.text.GetLocalizedText();
				}
			}
			iUIElementoConDescripcion.descripcion.text = text;
			SetUILabelAtributosToFont(iUIElementoConDescripcion, iUIElementoConDescripcion.descripcion, currentLocalizationsOrDefault.FirstOrDefault() as IFontAttribute, TryGetAttributeLast<IBaseLayoutAttribute>(atributes));
		}

		private void addDescripcion(UIElemento elemento, MemberInfo member, object modelOwner, int index, IEnumerable<Attribute> atributes, ExtraData extradata)
		{
			if (!(elemento is IUIElementoConDescripcion iUIElementoConDescripcion))
			{
				return;
			}
			string text = string.Empty;
			IList<TextoLocalizadoAttribute> currentLocalizations = GetCurrentLocalizations<DescripcionLocalizadoAttribute>(atributes);
			if (currentLocalizations != null && currentLocalizations.Count > 0)
			{
				IFontAttribute font = TryGetAttributeFirst<IFontAttribute>(atributes);
				IBaseLayoutAttribute layoutParaText = TryGetAttributeLast<IBaseLayoutAttribute>(atributes);
				foreach (TextoLocalizadoAttribute item in currentLocalizations)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						text += "\n";
					}
					if (!string.IsNullOrWhiteSpace(item.text))
					{
						text += item.text.GetLocalizedText();
					}
				}
				SetUILabelAtributosToFont(iUIElementoConDescripcion, iUIElementoConDescripcion.descripcion, font, layoutParaText);
			}
			IList<TValleUILocalTextAttribute> currentLocalizationsModding;
			if ((currentLocalizationsModding = GetCurrentLocalizationsModding<Assets.TValle.Tools.Runtime.UI.LabelAttribute>(atributes)) != null && currentLocalizationsModding.Count > 0)
			{
				IFontAttribute font2 = TryGetAttributeFirst<IFontAttribute>(atributes);
				IBaseLayoutAttribute layoutParaText2 = TryGetAttributeLast<IBaseLayoutAttribute>(atributes);
				foreach (TValleUILocalTextAttribute item2 in currentLocalizationsModding)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						text += "\n";
					}
					if (!string.IsNullOrWhiteSpace(item2.text))
					{
						text += item2.text;
					}
				}
				SetUILabelAtributosToFont(iUIElementoConDescripcion, iUIElementoConDescripcion.descripcion, font2, layoutParaText2);
			}
			if (extradata != null && member != null && modelOwner != null)
			{
				(Type, string) key = (modelOwner.GetType(), member.Name);
				if (extradata.paraType.descripcionesDinamicas.TryGetValue(key, out var value))
				{
					foreach (DescripcionDinamicaAttribute.DescripcionDinamicaHandler item3 in value)
					{
						if (item3 != null)
						{
							if (!string.IsNullOrWhiteSpace(text))
							{
								text += "\n";
							}
							float widthMod;
							string text2 = item3(out widthMod, index);
							if (!string.IsNullOrWhiteSpace(text2))
							{
								text += text2;
							}
						}
					}
				}
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				iUIElementoConDescripcion.descripcion.text = text;
			}
		}

		private void addDescripcionSimple(UIElemento elemento, MemberInfo member, object modelOwner, int index, IEnumerable<Attribute> atributes, ExtraData extradata)
		{
			if (!(elemento is IUIElementoConDescripcionSimple iUIElementoConDescripcionSimple))
			{
				return;
			}
			string text = string.Empty;
			IList<TextoLocalizadoAttribute> currentLocalizations = GetCurrentLocalizations<DescripcionLocalizadoAttribute>(atributes);
			if (currentLocalizations != null && currentLocalizations.Count > 0)
			{
				foreach (DescripcionLocalizadoAttribute item in currentLocalizations)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						text += "\n";
					}
					if (!string.IsNullOrWhiteSpace(item.text))
					{
						text += item.text.GetLocalizedText();
					}
				}
			}
			if (extradata != null && member != null && modelOwner != null)
			{
				(Type, string) key = (modelOwner.GetType(), member.Name);
				if (extradata.paraType.descripcionesDinamicas.TryGetValue(key, out var value))
				{
					foreach (DescripcionDinamicaAttribute.DescripcionDinamicaHandler item2 in value)
					{
						if (item2 != null)
						{
							if (!string.IsNullOrWhiteSpace(text))
							{
								text += "\n";
							}
							float widthMod;
							string text2 = item2(out widthMod, index);
							iUIElementoConDescripcionSimple.widthMod = widthMod;
							if (!string.IsNullOrWhiteSpace(text2))
							{
								text += text2;
							}
						}
					}
				}
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				iUIElementoConDescripcionSimple.SetLocalizedText(text);
			}
		}

		private void SetValueAElementoDesdeModelo(IUIElementoConValor elemento, object modelo, bool silenced)
		{
			if (!elemento.isBinded)
			{
				throw new InvalidOperationException();
			}
			Type type = modelo.GetType();
			FieldInfo field = type.GetField(elemento.modelName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			PropertyInfo property = type.GetProperty(elemento.modelName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			if ((field != null) ? field.IsDefined(typeof(IgnoreValueAttribute)) : (property != null && property.IsDefined(typeof(IgnoreValueAttribute))))
			{
				return;
			}
			object value;
			if (field != null)
			{
				value = field.GetValue(modelo);
			}
			else
			{
				if (!(property != null))
				{
					return;
				}
				value = property.GetValue(modelo);
			}
			if (value == null)
			{
				return;
			}
			if (elemento.modelItemIndex > -1)
			{
				IList list;
				if (field != null)
				{
					list = field.GetValue(modelo) as IList;
				}
				else
				{
					if (!(property != null))
					{
						return;
					}
					list = property.GetValue(modelo) as IList;
				}
				if (list.ContieneIndexBase(elemento.modelItemIndex))
				{
					object valor;
					try
					{
						valor = list[elemento.modelItemIndex];
					}
					catch (Exception)
					{
						throw;
					}
					elemento.SetValor(valor, silenced);
				}
			}
			else
			{
				elemento.SetValor(value, silenced);
			}
		}

		private void SetValueAModeloDesdeElemento(object modelo, IUIElementoConValor elemento)
		{
			if (!elemento.isBinded)
			{
				throw new InvalidOperationException();
			}
			Type type = modelo.GetType();
			FieldInfo field = type.GetField(elemento.modelName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			PropertyInfo property = type.GetProperty(elemento.modelName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			bool flag = ((field != null) ? field.IsDefined(typeof(IgnoreValueAttribute)) : (property != null && property.IsDefined(typeof(IgnoreValueAttribute))));
			if (flag || (field == null && property == null))
			{
				return;
			}
			object valor = elemento.GetValor();
			if (valor == null)
			{
				return;
			}
			if (elemento.modelItemIndex > -1)
			{
				IList list;
				if (field != null)
				{
					list = field.GetValue(modelo) as IList;
				}
				else
				{
					if (!(property != null))
					{
						return;
					}
					list = property.GetValue(modelo) as IList;
				}
				list[elemento.modelItemIndex] = valor;
			}
			else
			{
				if (field != null)
				{
					field.SetValue(modelo, valor);
				}
				if (property != null)
				{
					property.SetValue(modelo, valor);
				}
			}
		}

		private IEnumerator AsynDrawer(IUIPanel addTo, IEnumerable items, DynamicUIElementAttribute dina, MemberInfo memberInfo, object modelOwner, IEnumerable<Attribute> attr, ExtraData extradata, List<IUIElemento> todosLosElementosResultadoCopia)
		{
			bool ignorarValue = memberInfo.IsDefined(typeof(IgnoreValueAttribute));
			double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
			int index = -1;
			Vector2? ultimaContentPosition = null;
			List<IUIElemento> lastAdded = new List<IUIElemento>();
			Type type = modelOwner.GetType();
			MethodInfo[] members = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			foreach (object item in items)
			{
				index++;
				Vector2? vector = null;
				try
				{
					vector = ((!addTo.requiereFixDeScrollRect) ? ((Vector2?)null) : addTo.scrollRectUI?.content?.anchoredPosition);
					IEnumerable<Attribute> attr2 = extradata.overrides.Concat(attr, modelOwner, memberInfo.Name, index);
					IUIElemento iUIElemento = InstanciarUIElemento(dina, addTo, memberInfo, modelOwner, attr2, extradata, index);
					string text = JsonUtility.ToJson(new ModeloConIndex
					{
						index = index,
						modeloName = memberInfo.Name
					});
					object valor = (ignorarValue ? null : item);
					BindElemento(addTo, iUIElemento, memberInfo, text, valor, text, ignorarValue, isListItem: true, attr2);
					addTo.AddElementOnAsyncMode(text, iUIElemento);
					lastAdded.Add(iUIElemento);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
					Debug.LogError($"Error agregando elemento {index} de {memberInfo.Name}");
				}
				if (Time.realtimeSinceStartupAsDouble - realtimeSinceStartupAsDouble >= 0.016)
				{
					if (vector.HasValue && addTo?.scrollRectUI?.content != null)
					{
						Canvas.ForceUpdateCanvases();
						addTo.scrollRectUI.content.anchoredPosition = vector.Value;
						ultimaContentPosition = vector.Value;
					}
					AddListinersToPanelAsync(addTo, modelOwner, lastAdded, members, todosLosElementosResultadoCopia);
					todosLosElementosResultadoCopia.AddRange(lastAdded);
					lastAdded.Clear();
					yield return null;
					if (addTo.panel == null)
					{
						yield break;
					}
					realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
				}
			}
			if (ultimaContentPosition.HasValue && addTo?.scrollRectUI?.content != null)
			{
				Canvas.ForceUpdateCanvases();
				addTo.scrollRectUI.content.anchoredPosition = ultimaContentPosition.Value;
			}
			if (lastAdded.Count > 0)
			{
				AddListinersToPanelAsync(addTo, modelOwner, lastAdded, members, todosLosElementosResultadoCopia);
				todosLosElementosResultadoCopia.AddRange(lastAdded);
				lastAdded.Clear();
			}
			m_CoroutineDePedido.Remove(modelOwner);
		}
	}
}
