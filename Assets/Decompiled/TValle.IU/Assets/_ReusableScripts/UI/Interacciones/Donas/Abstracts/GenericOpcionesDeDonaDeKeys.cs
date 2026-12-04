using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts
{
	[Obsolete("usar la version para THS")]
	public abstract class GenericOpcionesDeDonaDeKeys<TKey, TCurrentCliked> : GenericOpcionesDeDonaDeColleccion where TKey : IEquatable<TKey> where TCurrentCliked : OpcionesDeDonaCurrentClickedKey<TKey>, new()
	{
		public delegate void ClickEventHandler(int index, TKey key, IUIElementoConValor button, DonaDeInteraccionBase dona);

		private struct IndexValorPar
		{
			public int index;

			public TKey key;
		}

		private static string serializedKeyTypeName;

		private static SerializableType serializedKeyType;

		[ReadOnlyUI]
		[SerializeField]
		private TCurrentCliked m_debugLastClicked;

		[ReadOnlyUI]
		[SerializeField]
		private List<TCurrentCliked> m_todosLosSelected = new List<TCurrentCliked>();

		[NonSerialized]
		private TCurrentCliked m_lastClicked;

		private HashSetList<TKey> m_dibujando = new HashSetList<TKey>();

		public IReadOnlyList<TCurrentCliked> todosLosSelected => m_todosLosSelected;

		public TCurrentCliked lastClicked => m_lastClicked;

		public override int count => m_dibujando.Count;

		public event ClickEventHandler onOpccionClicked;

		static GenericOpcionesDeDonaDeKeys()
		{
			serializedKeyType = new SerializableType(typeof(TKey));
			serializedKeyTypeName = serializedKeyType.ToString();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			onOpccionClicked += OnOpccionCliked;
		}

		protected abstract void LoadKeys(HashSetList<TKey> resultado);

		protected sealed override void LoadingItems(LoaderOpcionesDeDonaBase caller)
		{
			base.LoadingItems(caller);
			LoadKeys(m_dibujando);
		}

		protected override void OnDonaStateChanged(bool drawing, DonaDeInteraccionBase sender)
		{
			base.OnDonaStateChanged(drawing, sender);
			m_dibujando.Clear();
			if (drawing)
			{
				if (Application.isEditor)
				{
					m_debugLastClicked = new TCurrentCliked();
				}
				m_lastClicked = null;
				m_todosLosSelected.Clear();
			}
		}

		protected virtual void OnOpccionCliked(int index, TKey Key, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			IUIElementoConLabel iUIElementoConLabel = button as IUIElementoConLabel;
			TCurrentCliked item = (m_lastClicked = new TCurrentCliked
			{
				text = ((iUIElementoConLabel != null) ? iUIElementoConLabel.label.text : string.Empty),
				key = Key
			});
			if (Application.isEditor)
			{
				m_debugLastClicked = m_lastClicked;
			}
			for (int num = m_todosLosSelected.Count - 1; num >= 0; num--)
			{
				if (m_todosLosSelected[num].key.Equals(Key))
				{
					m_todosLosSelected.RemoveAt(num);
				}
			}
			if (Convert.ToBoolean(button.GetValor()))
			{
				m_todosLosSelected.Add(item);
			}
		}

		[Obsolete("", true)]
		public override string ModelDeIndex(int index)
		{
			return serializedKeyTypeName;
		}

		[Obsolete("", true)]
		public override object DataModelDeIndex(int index)
		{
			return m_dibujando[index];
		}

		public override string ObtenerModeloDeIndex(int index)
		{
			return JsonUtility.ToJson(new IndexValorPar
			{
				index = index,
				key = m_dibujando[index]
			});
		}

		public override Type ObtenerModeloInstanceTypeDeIndex(int index)
		{
			return typeof(TKey);
		}

		public override bool DibujarIndex(int index)
		{
			return true;
		}

		public override bool IndexEsGreyOut(int index)
		{
			return false;
		}

		public sealed override string TextDeIndex(int index)
		{
			return TextDeKey(m_dibujando[index]);
		}

		public abstract string TextDeKey(TKey key);

		public override UnityAction OnClickDeIndex(int index)
		{
			return null;
		}

		public override UnityAction<IUIElementoConValor, DonaDeInteraccionBase> OnClickCompletoDeIndex(int index)
		{
			return OnBotonClick;
		}

		private void OnBotonClick(IUIElementoConValor but, DonaDeInteraccionBase dona)
		{
			IndexValorPar indexValorPar = JsonUtility.FromJson<IndexValorPar>(but.modelName);
			this.onOpccionClicked?.Invoke(indexValorPar.index, indexValorPar.key, but, dona);
		}
	}
}
