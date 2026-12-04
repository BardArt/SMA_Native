using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class ScrollablePanelConBuscadorYFavoritos : ScrollablePanel, IUIPanelConEventos, IUIPanel, IUIElemento, IUIPanelConExtraData
	{
		public const string buscandoKey = "BUSCANDO";

		public const string soloFavoritosKey = "SOLO_FAVORITOS";

		public TMP_InputField buscadorInput;

		public Toggle soloFavoritosToggle;

		private Dictionary<string, Func<object>> m_extradata = new Dictionary<string, Func<object>>();

		private Queue<SelectablePortraitBase> m_toLoadPortraits = new Queue<SelectablePortraitBase>();

		private UIPanelEvent m_onEvent = new UIPanelEvent();

		public UIPanelEvent onEvent => m_onEvent;

		public IReadOnlyDictionary<string, Func<object>> extradata => m_extradata;

		public void SetExtraData(Dictionary<string, Func<object>> Extradata)
		{
			m_extradata = Extradata;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (buscadorInput == null)
			{
				throw new ArgumentNullException("buscadorInput", "buscadorInput null reference.");
			}
			if (soloFavoritosToggle == null)
			{
				throw new ArgumentNullException("soloFavoritosToggle", "soloFavoritosToggle null reference.");
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (m_extradata.TryGetValue("SOLO_FAVORITOS", out var value))
			{
				soloFavoritosToggle.isOn = Convert.ToBoolean(value?.Invoke());
			}
			if (m_extradata.TryGetValue("BUSCANDO", out var value2))
			{
				buscadorInput.text = Convert.ToString(value2?.Invoke());
			}
			buscadorInput.onValueChanged.AddListener(OnBuscadorChanged);
			soloFavoritosToggle.onValueChanged.AddListener(OnSoloFavoritosChanged);
		}

		private void OnBuscadorChanged(string value)
		{
			m_onEvent?.Invoke("BUSCANDO", value, this);
		}

		private void OnSoloFavoritosChanged(bool value)
		{
			m_onEvent?.Invoke("SOLO_FAVORITOS", value, this);
		}

		public override void AddElementos(IEnumerable<KeyValuePair<string, IUIElemento>> pares)
		{
			base.AddElementos(pares);
			foreach (KeyValuePair<string, IUIElemento> pare in pares)
			{
				SelectablePortraitBase selectablePortraitBase = pare.Value as SelectablePortraitBase;
				if (!(selectablePortraitBase == null))
				{
					m_toLoadPortraits.Enqueue(selectablePortraitBase);
				}
			}
			StartCoroutine(RoutineLoadImages(m_toLoadPortraits));
		}

		public override void AddElementOnAsyncMode(string model, IUIElemento element)
		{
			base.AddElementOnAsyncMode(model, element);
			SelectablePortraitBase selectablePortraitBase = element as SelectablePortraitBase;
			if (!(selectablePortraitBase == null))
			{
				StartCoroutine(RoutineLoadImage(selectablePortraitBase));
			}
		}

		public static IEnumerator RoutineLoadImage<T>(T toLoadPortrait) where T : SelectablePortraitBase
		{
			yield return null;
			toLoadPortrait.DoLoad();
		}

		public static IEnumerator RoutineLoadImages<T>(Queue<T> toLoadPortraits, double maxTimePerFrame = 0.016) where T : SelectablePortraitBase
		{
			yield return null;
			while (toLoadPortraits.Count > 0)
			{
				double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
				while (toLoadPortraits.Count > 0)
				{
					toLoadPortraits.Dequeue().DoLoad();
					if (Time.realtimeSinceStartupAsDouble - realtimeSinceStartupAsDouble >= maxTimePerFrame)
					{
						yield return null;
						break;
					}
				}
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
