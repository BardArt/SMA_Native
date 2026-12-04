using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(width = 475, height = 900)]
	[Label("Makeover Editor", "US", alignment = TextAlignmentOptions.MidlineRight, fontStyle = FontStyles.Bold, fontSizeMod = 1.25f)]
	public class MakeoverToEdit
	{
		[Modelo]
		[Label("MakeUp (BETA)", "US")]
		public MakeUpMakeover makeUp = new MakeUpMakeover();

		[Modelo]
		[Label("Hair", "US")]
		public HairMakeover hair = new HairMakeover();

		[Modelo]
		[Label("Eyebrows", "US")]
		public EyebrowsMakeover eyebrows = new EyebrowsMakeover();

		[Modelo]
		[Label("Eyelashes", "US")]
		public EyelashesMakeover eyelashes = new EyelashesMakeover();

		[Modelo]
		[Label("Lipstick Color", "US")]
		public LipstickMakeover lipstick = new LipstickMakeover();

		public event Action<IUIElementoConValor, IUIPanel> onModelChanged;

		public event Action accion1;

		[ModelValueChangedListener(escucharTodosLosElementosAnteriores = true)]
		protected virtual void OnModelChanged(IUIElementoConValor elemento)
		{
			this.onModelChanged?.Invoke(elemento, elemento.transform.GetComponentInParent<IUIPanel>());
		}

		[BotonDePanel]
		[Label("Ok", "US")]
		public void Accion1()
		{
			this.accion1?.Invoke();
		}
	}
}
