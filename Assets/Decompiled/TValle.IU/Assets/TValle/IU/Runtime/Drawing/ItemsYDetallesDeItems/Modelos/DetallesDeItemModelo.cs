using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(tipo = TipoDePanel.nestedContainer)]
	public class DetallesDeItemModelo
	{
		[Ignore]
		public string ID;

		[Ignore]
		public string accion1Label = "Accion 1";

		[Ignore]
		public string accion1ConfirmacionPregunta;

		[Ignore]
		public string nombre = "---";

		[Order(0)]
		[FontProConfigUI(fontSizeMod = 0.75f, alignment = TextAlignmentOptions.Center, fontStyle = FontStyles.Italic)]
		[LayoutConfigUI(heightMod = 0.5f)]
		public string subTitle = "--";

		[Order(1)]
		[TextArea]
		[LayoutConfigUI(height = 150, topPadding = 5, leftPadding = 20)]
		[FontProConfigUI(alignment = TextAlignmentOptions.TopLeft)]
		public string descripcion = "---------------";

		[Order(2)]
		[Modelo]
		public SubDetallesDeItemModelo subDetallesDeItemModelo = new SubDetallesDeItemModelo();

		[ActivatedDelegates(para = "Accion1")]
		public bool isAccion1Enabled => !string.IsNullOrWhiteSpace(ID);

		public event Action<DetallesDeItemModelo> accion1;

		public string GetTittle()
		{
			return nombre;
		}

		public string GetAccion1Label()
		{
			return accion1Label;
		}

		[Order(3)]
		[BotonDePanelConfirmable(confirmar = true)]
		[LabelDinamico(dinamicoMethodTarget = "GetAccion1Label")]
		[AccionName("ACCION 1 DE DETALLES")]
		[ConfirmablePregunta("Are you sure you want to do this?", "US")]
		public void Accion1()
		{
			this.accion1?.Invoke(this);
		}

		[ConfirmableListener(member = "Accion1")]
		protected bool Accion1ConfirmacionDelegado(out string pregunta)
		{
			if (!string.IsNullOrWhiteSpace(accion1ConfirmacionPregunta))
			{
				pregunta = accion1ConfirmacionPregunta;
			}
			else
			{
				pregunta = null;
			}
			return true;
		}
	}
}
