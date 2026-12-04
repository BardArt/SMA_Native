using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.UI.Globals;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Globales
{
	public class UILocalization : Singleton<UILocalization>, IUIMainLocalizador, IMainUILocalizador
	{
		private Dictionary<string, string> m_Localizado = new Dictionary<string, string>();

		private Dictionary<string, string> m_KeysTemp = new Dictionary<string, string>();

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			if (!Singleton<LocalizationLoader>.IsInScene)
			{
				Singleton<LocalizationLoader>.TryIniciar();
			}
			Singleton<LocalizationLoader>.instance.onLoadingAssets += Instance_onLoadingAssets;
			Singleton<LocalizationLoader>.instance.onPackLoaded += Instance_onPackLoaded;
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			CleanUp();
			if (Singleton<LocalizationLoader>.IsInScene)
			{
				Singleton<LocalizationLoader>.instance.onLoadingAssets -= Instance_onLoadingAssets;
				Singleton<LocalizationLoader>.instance.onPackLoaded -= Instance_onPackLoaded;
			}
		}

		string IUIMainLocalizador.GetLocalizedText(string text)
		{
			return TryLocalize(text);
		}

		string IMainUILocalizador.GetLocalizedText(string text)
		{
			return TryLocalize(text);
		}

		public string TryLocalize(string original)
		{
			if (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId == DisplayLocalizacion.US)
			{
				return original;
			}
			if (string.IsNullOrWhiteSpace(original))
			{
				return original;
			}
			if (!m_KeysTemp.TryGetValue(original, out var value))
			{
				value = original.CreatePrefix() + "_" + original.ToHashHexa();
				m_KeysTemp.Add(original, value);
			}
			if (!m_Localizado.TryGetValue(value, out var value2))
			{
				if (Application.isEditor)
				{
					Debug.LogWarning("no se encontro traduccion para UI: " + original, this);
				}
				return original;
			}
			return value2;
		}

		private void Instance_onPackLoaded(string arg1, string arg2, IList<ScriptableObject> arg3)
		{
			if (!arg1.EndsWith("LOCAL UI"))
			{
				return;
			}
			foreach (ScriptableObject item in arg3)
			{
				if (!(item is SMAUITraduccionLineas))
				{
					continue;
				}
				SMAUITraduccionLineas sMAUITraduccionLineas = (SMAUITraduccionLineas)item;
				for (int i = 0; i < sMAUITraduccionLineas.keys.Count; i++)
				{
					string text = sMAUITraduccionLineas.keys[i];
					try
					{
						if (!m_Localizado.TryAdd(text, sMAUITraduccionLineas.textos[i]))
						{
							Debug.LogWarning("no se puede agregar: " + text + "\n" + sMAUITraduccionLineas.textos[i] + "\nya existe:\n" + m_Localizado[text], this);
						}
					}
					catch (Exception)
					{
						throw;
					}
				}
			}
		}

		private void Instance_onLoadingAssets()
		{
			CleanUp();
		}

		private void CleanUp()
		{
			m_Localizado.Clear();
		}
	}
}
