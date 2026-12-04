using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts
{
	[Obsolete("usar la version para THS")]
	public class GenericOpcionesDeDonaDeEnumerable<TEnum, TCurrentCliked> : GenericOpcionesDeDonaDeColleccion where TEnum : struct where TCurrentCliked : OpcionesDeDonaCurrentClicked<TEnum>, new()
	{
		public delegate void ClickEventHandler(int index, TEnum enumerable, IUIElementoConValor button, DonaDeInteraccionBase dona);

		private static List<int> m_IntValores;

		private static List<string> m_Nombres;

		private static List<TEnum> m_Valores;

		[ReadOnlyUI]
		[SerializeField]
		private TCurrentCliked m_debugCurrentClicked;

		[NonSerialized]
		private TCurrentCliked m_CurrentClicked;

		public static IReadOnlyList<TEnum> valores => m_Valores;

		public static IReadOnlyList<int> intValores => m_IntValores;

		public TCurrentCliked currentClicked => m_CurrentClicked;

		public override int count => m_Valores.Count;

		public event ClickEventHandler onOpccionClicked;

		static GenericOpcionesDeDonaDeEnumerable()
		{
			if (!typeof(TEnum).IsEnum)
			{
				throw new InvalidOperationException(typeof(TEnum).Name + " no es Enum");
			}
			m_IntValores = new List<int>();
			m_Valores = new List<TEnum>();
			m_Nombres = new List<string>();
			foreach (TEnum item in typeof(TEnum).GetEnumValoresObject())
			{
				m_Valores.Add(item);
			}
			foreach (int item2 in typeof(TEnum).GetEnumValoresInt())
			{
				m_IntValores.Add(item2);
			}
			foreach (string enumValoresNombre in typeof(TEnum).GetEnumValoresNombres())
			{
				m_Nombres.Add(enumValoresNombre);
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			onOpccionClicked += OnOpccionCliked;
		}

		protected override void OnDonaStateChanged(bool drawing, DonaDeInteraccionBase sender)
		{
			base.OnDonaStateChanged(drawing, sender);
			if (drawing)
			{
				if (Application.isEditor)
				{
					m_debugCurrentClicked = new TCurrentCliked();
				}
				m_CurrentClicked = null;
			}
		}

		protected virtual void OnOpccionCliked(int index, TEnum enumerable, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			IUIElementoConLabel iUIElementoConLabel = button as IUIElementoConLabel;
			TCurrentCliked val = new TCurrentCliked
			{
				enumerable = enumerable,
				index = index,
				text = ((iUIElementoConLabel != null) ? iUIElementoConLabel.label.text : string.Empty)
			};
			m_CurrentClicked = val;
			if (Application.isEditor)
			{
				m_debugCurrentClicked = m_CurrentClicked;
			}
		}

		[Obsolete("", true)]
		public override string ModelDeIndex(int index)
		{
			return index.ToString();
		}

		[Obsolete("", true)]
		public override object DataModelDeIndex(int index)
		{
			return m_Valores[index];
		}

		public override string ObtenerModeloDeIndex(int index)
		{
			return m_Nombres[index];
		}

		public override Type ObtenerModeloInstanceTypeDeIndex(int index)
		{
			return typeof(TEnum);
		}

		public override bool DibujarIndex(int index)
		{
			return true;
		}

		public override bool IndexEsGreyOut(int index)
		{
			return false;
		}

		public override string TextDeIndex(int index)
		{
			return m_Valores[index].ToString();
		}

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
			int result = -1;
			int.TryParse(but.modelName, out result);
			TEnum enumerable = (TEnum)but.GetValor();
			this.onOpccionClicked?.Invoke(result, enumerable, but, dona);
		}
	}
}
