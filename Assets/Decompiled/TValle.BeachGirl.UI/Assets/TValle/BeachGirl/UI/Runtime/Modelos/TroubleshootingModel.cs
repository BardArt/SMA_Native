using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using IngameDebugConsole;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class TroubleshootingModel : BindableModel, ISeccionesDeConfiguracionModel
	{
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.hairTroubleshooting)]
		public bool hair;

		public SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.troubleshooting;

		public event Action<TroubleshootingModel> onLoggerOpened;

		[ClickableLabel]
		[Label("Toggle Logger", "US")]
		public void OpenLogger()
		{
			DebugLogManager instance = DebugLogManager.Instance;
			if (instance.gameObject.activeSelf)
			{
				instance.HideLogWindow();
				instance.gameObject.SetActive(value: false);
			}
			else
			{
				instance.gameObject.SetActive(value: true);
				instance.ShowLogWindow();
			}
			this.onLoggerOpened?.Invoke(this);
		}
	}
}
