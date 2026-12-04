using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Lang
{
	public class BarkSystemLocalization : Singleton<BarkSystemLocalization>
	{
		private Dictionary<(string frase, TipoDeEstimulo tipo), (SMAGenericTraduccion, Dictionary<SMAGenericTranslationKey, int>)> m_barkKeys = new Dictionary<(string, TipoDeEstimulo), (SMAGenericTraduccion, Dictionary<SMAGenericTranslationKey, int>)>();

		private Dictionary<(string frase, TipoDeEstimulo tipo), SMAGenericTraduccionLineas> m_barkText = new Dictionary<(string, TipoDeEstimulo), SMAGenericTraduccionLineas>();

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

		private void Instance_onPackLoaded(string arg1, string arg2, IList<ScriptableObject> arg3)
		{
			if (!arg1.EndsWith("LOCAL Generics"))
			{
				return;
			}
			foreach (ScriptableObject item in arg3)
			{
				if (item is SMAGenericTraduccion)
				{
					SMAGenericTraduccion sMAGenericTraduccion = (SMAGenericTraduccion)item;
					Dictionary<SMAGenericTranslationKey, int> dictionary = new Dictionary<SMAGenericTranslationKey, int>();
					for (int i = 0; i < sMAGenericTraduccion.keys.Length; i++)
					{
						dictionary.Add(sMAGenericTraduccion.keys[i], sMAGenericTraduccion.indexes[i]);
					}
					m_barkKeys.Add((sMAGenericTraduccion.frase, Enum.Parse<TipoDeEstimulo>(sMAGenericTraduccion.tipo)), (sMAGenericTraduccion, dictionary));
				}
				else if (item is SMAGenericTraduccionLineas)
				{
					SMAGenericTraduccionLineas sMAGenericTraduccionLineas = (SMAGenericTraduccionLineas)item;
					m_barkText.Add((sMAGenericTraduccionLineas.frase, Enum.Parse<TipoDeEstimulo>(sMAGenericTraduccionLineas.tipo)), sMAGenericTraduccionLineas);
				}
			}
		}

		private void Instance_onLoadingAssets()
		{
			CleanUp();
		}

		private void CleanUp()
		{
			m_barkKeys.Clear();
			m_barkText.Clear();
		}

		public string GetTextLocalized(string fraseMapName, TipoDeEstimulo tipo, SMAGenericTranslationKey key)
		{
			try
			{
				if (!m_barkKeys.TryGetValue((fraseMapName, tipo), out var value))
				{
					return string.Empty;
				}
				if (!value.Item2.TryGetValue(key, out var value2))
				{
					return string.Empty;
				}
				if (!m_barkText.TryGetValue((fraseMapName, tipo), out var value3))
				{
					return string.Empty;
				}
				return value3.lines[value2];
			}
			catch (Exception exception)
			{
				Debug.LogWarning("Error obteniendo bark localizado", this);
				Debug.LogException(exception, this);
				return string.Empty;
			}
		}
	}
}
