using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	public sealed class DonaDeInteraccion : DonaDeInteraccionBase<DonaDeInteraccion, BotonElementConValor>
	{
		private static DonaDeInteraccion m_main;

		public static DonaDeInteraccion main => m_main;

		protected override void AwakeUnityEvent()
		{
			m_main = this;
			base.AwakeUnityEvent();
		}

		protected override void ApplyInitialStateToButtonInstance(BotonElementConValor instance, Item config)
		{
			instance.boton.enabled = !config.grayOut;
		}

		protected override void AddListenersToButtonInstance(BotonElementConValor instance, Item config)
		{
			if (config.clickedCallback != null)
			{
				instance.onClicked.AddListener(config.clickedCallback);
			}
			instance.onClickedElement.AddListener(OnClicked);
		}

		private void OnClicked(IUIBoton botton)
		{
			if (m_callBacksDeItemsDeDona.TryGetValue((IUIElementoConValor)botton, out var value))
			{
				value?.Invoke((IUIElementoConValor)botton, this);
			}
		}
	}
}
