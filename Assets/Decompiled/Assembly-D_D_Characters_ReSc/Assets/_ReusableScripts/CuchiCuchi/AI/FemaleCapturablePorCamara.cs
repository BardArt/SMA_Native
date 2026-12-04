using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class FemaleCapturablePorCamara : CustomUpdatedMonobehaviourBase
	{
		private List<CapturaPorCamara> m_capturasEnFrame = new List<CapturaPorCamara>();

		private Character m_owner;

		private SiendoCapturadoPorCamara m_SiendoCapturadoPorCamara;

		public override int updateEvent1Index => 69;

		public IReadOnlyList<CapturaPorCamara> capturasEnFrame => m_capturasEnFrame;

		public SiendoCapturadoPorCamara siendoCapturadoPorCamara => m_SiendoCapturadoPorCamara;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			IParteDelCuerpoHumanoPrioridades componentEnRoot = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			m_SiendoCapturadoPorCamara = new SiendoCapturadoPorCamara(this, componentEnRoot);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
		}

		public void CamaraCapturoParte(ParteDelCuerpoHumano parte, Side Side, HitSkinBasica Skin, RaycastHit Hit, CamaraFotograficaDeCharacter camara)
		{
			m_capturasEnFrame.Add(new CapturaPorCamara
			{
				capturada = parte,
				skin = Skin,
				hit = Hit,
				camara = camara,
				side = Side
			});
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				m_SiendoCapturadoPorCamara.Update_();
			}
			finally
			{
				m_capturasEnFrame.Clear();
			}
		}
	}
}
