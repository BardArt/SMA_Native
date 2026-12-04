using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.UI.Interacciones.Donas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI
{
	public class SitDownIsGreyOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		[Tooltip("true para checkear si sentarse es gray out, false para checkear si levantarse de la silal es grayout")]
		[SerializeField]
		private bool m_esParaSentarse;

		private FemaleAnimController m_FemaleAnimController;

		public bool isGreyOut
		{
			get
			{
				if (m_esParaSentarse)
				{
					if (m_FemaleAnimController.currentRecostableOnRange != null)
					{
						return m_FemaleAnimController.animatedPoseID.EsRecostadaAnim();
					}
					return true;
				}
				return !m_FemaleAnimController.animatedPoseID.EsRecostadaAnim();
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleAnimController = this.GetComponentEnRoot<FemaleAnimController>();
			if (m_FemaleAnimController == null)
			{
				throw new ArgumentNullException("m_FemaleAnimController", "m_FemaleAnimController null reference.");
			}
		}
	}
}
