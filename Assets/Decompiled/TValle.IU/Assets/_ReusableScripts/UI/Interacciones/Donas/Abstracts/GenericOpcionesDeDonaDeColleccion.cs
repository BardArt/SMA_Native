using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine.Events;

namespace Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts
{
	[Obsolete("usar la version para THS")]
	public abstract class GenericOpcionesDeDonaDeColleccion : AplicableBehaviour, IOpcionesDeDonaProductor
	{
		public abstract int count { get; }

		[Obsolete("", true)]
		public abstract object DataModelDeIndex(int index);

		[Obsolete("", true)]
		public abstract string ModelDeIndex(int index);

		public abstract bool DibujarIndex(int index);

		public abstract string ObtenerModeloDeIndex(int index);

		public abstract Type ObtenerModeloInstanceTypeDeIndex(int index);

		public abstract string TextDeIndex(int index);

		public abstract bool IndexEsGreyOut(int index);

		public abstract UnityAction OnClickDeIndex(int index);

		public abstract UnityAction<IUIElementoConValor, DonaDeInteraccionBase> OnClickCompletoDeIndex(int index);

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (DonaDeInteraccion.main != null)
			{
				DonaDeInteraccion.main.changingState += Main_changingState;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (DonaDeInteraccion.main != null)
			{
				DonaDeInteraccion.main.changingState -= Main_changingState;
			}
		}

		private void Main_changingState(bool drawing, DonaDeInteraccionBase sender)
		{
			OnDonaStateChanged(drawing, sender);
		}

		protected virtual void OnDonaStateChanged(bool drawing, DonaDeInteraccionBase sender)
		{
		}

		protected virtual void LoadingItems(LoaderOpcionesDeDonaBase caller)
		{
		}

		protected virtual void LoadedItems(LoaderOpcionesDeDonaBase caller)
		{
		}

		public IEnumerable<DonaDeInteraccionBase.Item> ObtenerItems(LoaderOpcionesDeDonaBase caller)
		{
			LoadingItems(caller);
			try
			{
				List<int> list = new List<int>();
				for (int i = 0; i < count; i++)
				{
					if (DibujarIndex(i))
					{
						list.Add(i);
					}
				}
				List<DonaDeInteraccionBase.Item> list2 = new List<DonaDeInteraccionBase.Item>(list.Count);
				foreach (int item2 in list)
				{
					bool grayOut = IndexEsGreyOut(item2);
					DonaDeInteraccionBase.Item item = new DonaDeInteraccionBase.Item
					{
						clickedCallback = OnClickDeIndex(item2),
						clickedCallbackCompleto = OnClickCompletoDeIndex(item2),
						grayOut = grayOut,
						hidden = false,
						text = TextDeIndex(item2),
						modelo = ObtenerModeloDeIndex(item2),
						modeloInstanceType = ObtenerModeloInstanceTypeDeIndex(item2)
					};
					list2.Add(item);
				}
				return list2;
			}
			finally
			{
				LoadedItems(caller);
			}
		}
	}
}
