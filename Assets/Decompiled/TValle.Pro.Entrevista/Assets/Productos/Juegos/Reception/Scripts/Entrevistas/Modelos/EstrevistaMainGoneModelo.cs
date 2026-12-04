using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Label("Agency Hub", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	[Modelo]
	public class EstrevistaMainGoneModelo
	{
		public Func<bool> confirmarOnRestDelegate;

		[SerializeField]
		private bool m_modeloEsDeCampaing;

		[ActivatedDelegates(para = "StartRating")]
		public bool femaleCharacterCanBeRated
		{
			get
			{
				return m_modeloEsDeCampaing;
			}
			set
			{
				m_modeloEsDeCampaing = value;
			}
		}

		public event Action<EstrevistaMainGoneModelo> onStartRating;

		public event Action<EstrevistaMainGoneModelo> onResting;

		public event Action onShowMyInfo;

		[Label("Rating Adjustments", "US")]
		[Descripcion("-Manually adjust model ratings for attributes. This panel allows you to override based on your own evaluation.", "US")]
		[Descripcion("-If you select 'Next Phase' for the current campaign, the new models in that phase will be more (increasing scores) or less (decreasing scores) similar to this model.", "US")]
		[AccionName("StartRatingFemale")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void StartRating()
		{
			this.onStartRating?.Invoke(this);
		}

		[Label("Rest for a while", "US")]
		[Descripcion("-Rest till next appointment.", "US")]
		[AccionName("RestingTillNextDate")]
		[ClickableLabelDescriptable(confirmar = true)]
		[ConfirmablePregunta("<B>Do you really want to rest without rating her?</B>\n<i><size=11>It is Ok To Ignore, the minimum score will be assigned automatically.</size></i>", "US")]
		public void OnRest()
		{
			this.onResting?.Invoke(this);
		}

		[Separador(height = 15)]
		[ClickableLabelDescriptable(confirmar = false)]
		[Label("My Info", "US")]
		[Descripcion("-Click here to see some information about the Main Hero.", "US")]
		public void ShowInfo()
		{
			this.onShowMyInfo?.Invoke();
		}

		[ConfirmableListener(member = "OnRest")]
		public bool ConfirmarOnRest(out string msg)
		{
			msg = null;
			return confirmarOnRestDelegate?.Invoke() == true;
		}
	}
}
