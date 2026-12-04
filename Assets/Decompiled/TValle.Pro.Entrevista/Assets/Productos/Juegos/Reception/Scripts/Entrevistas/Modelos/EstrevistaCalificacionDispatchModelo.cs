using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Label("Agency Hub", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	[Modelo]
	public class EstrevistaCalificacionDispatchModelo
	{
		public event Action<EstrevistaCalificacionDispatchModelo> onGoBackClicked;

		public event Action<EstrevistaCalificacionDispatchModelo> onDispatchHerClicked;

		[Label("Go Back", "US")]
		[BotonDePanel]
		public void GoBack()
		{
			this.onGoBackClicked?.Invoke(this);
		}

		[Label("Turn Her Away", "US")]
		[Descripcion("-Tell her to leave.", "US")]
		[BotonDePanel]
		public void DispatchHer()
		{
			this.onDispatchHerClicked?.Invoke(this);
		}
	}
}
