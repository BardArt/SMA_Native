using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chains.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Ai
{
	[Obsolete]
	public class FemaleVagLabiaInformer : FemaleInformer, IZonaErogenaInformer
	{
		private VagLabiaController m_VagLabiaController;

		private VagController m_VagController;

		private bool estabilizado;

		public float frameMovement
		{
			get
			{
				if (!estabilizado)
				{
					return 0f;
				}
				return m_VagLabiaController.l.collector.stepData.localCenterMovement + m_VagLabiaController.r.collector.stepData.localCenterMovement;
			}
		}

		public ZonaErogenaSensibilidad sensibilidad => ZonaErogenaSensibilidad.muyAlta;

		public ZonaErogenaPrivacidad privacidad => ZonaErogenaPrivacidad.alta;

		public ZonaErogenaMaxPlacer maxPlacer => ZonaErogenaMaxPlacer.alto;

		public ZonaErogenaUbicacion ubicacion => ZonaErogenaUbicacion.entrepierna;

		public Vector3 worldPosition => m_VagController.vagHoleController.hole.centroDePuntos.position;

		public Vector3 worldNormal => m_VagController.vagHoleController.hole.worldOutHoleDirection;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_VagLabiaController = m_FemaleChar.GetComponentInChildren<VagLabiaController>();
			m_VagController = m_FemaleChar.GetComponentInChildren<VagController>();
			if (m_VagLabiaController == null)
			{
				throw new ArgumentNullException("m_VagLabiaController", "m_VagLabiaController null reference.");
			}
			if (m_VagController == null)
			{
				throw new ArgumentNullException("m_VagController", "m_VagController null reference.");
			}
			GlobalUpdater.instancia.Invokar(delegate
			{
				estabilizado = true;
			}, 2f);
		}
	}
}
