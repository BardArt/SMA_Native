using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[AplicaAConjuntoDeFisico(para = "skin")]
	public struct InterpretacionDeFacialSkin
	{
		[SerializeField]
		private Interpretacion.Capacidad m_makeUpCheeksAmount;

		[SerializeField]
		private Interpretacion.Capacidad m_makeUpEyeshadowAmount;

		[SerializeField]
		private Interpretacion.CantidadNoContable m_makeUpMaxAmount;

		[LabelLocalizado("Difficulty", "US")]
		public SkinDifficulty difficulty;

		[LabelLocalizado("Makeup Amount (Cheeks)", "US")]
		public Interpretacion.Capacidad makeUpOnCheeks
		{
			get
			{
				return m_makeUpCheeksAmount;
			}
			set
			{
				m_makeUpCheeksAmount = value;
			}
		}

		[LabelLocalizado("Makeup Amount (Eyeshadow)", "US")]
		public Interpretacion.Capacidad makeUpEyeshadow
		{
			get
			{
				return m_makeUpEyeshadowAmount;
			}
			set
			{
				m_makeUpEyeshadowAmount = value;
			}
		}

		[AplicaAConjuntoDeFisico(para = "skin", weigth = 50)]
		[LabelLocalizado("Makeup Max Amount", "US")]
		public Interpretacion.CantidadNoContable makeUpMaxAmount
		{
			get
			{
				return m_makeUpMaxAmount;
			}
			set
			{
				m_makeUpMaxAmount = value;
			}
		}

		[UIElementDisabled]
		[LabelLocalizado("Freckles (Not Implemented)", "US")]
		public Interpretacion.CantidadNoContable frecklesAmount { get; set; }
	}
}
