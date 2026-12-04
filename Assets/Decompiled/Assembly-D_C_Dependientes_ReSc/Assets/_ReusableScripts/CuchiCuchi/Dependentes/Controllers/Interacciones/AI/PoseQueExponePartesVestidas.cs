using System;
using System.Collections.Generic;
using Assets.Base.RootMotion.BeachGirl.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	[RequireComponent(typeof(PoseQueExponePartes))]
	public class PoseQueExponePartesVestidas : CustomMonobehaviour
	{
		private HashSet<int> m_lastPartesSiendoExpuestasSet = new HashSet<int>();

		[ReadOnlyUI]
		[SerializeField]
		private List<ParteDelCuerpoHumano> m_currentPartesSiendoExpuestas = new List<ParteDelCuerpoHumano>();

		private HashSet<int> m_currentPartesSiendoExpuestasSet = new HashSet<int>();

		[ReadOnlyUI]
		[SerializeField]
		private List<ParteDelCuerpoHumano> m_NewPartsBeingExposed = new List<ParteDelCuerpoHumano>();

		[ReadOnlyUI]
		[SerializeField]
		private List<ParteDelCuerpoHumano> m_sessionPartsBeingExposed = new List<ParteDelCuerpoHumano>();

		private IRopaManager m_ropaManager;

		private PoseQueExponePartes m_PoseQueExponePartes;

		private CoolDown m_resetSessionCoolDown = new CoolDown(0.666f);

		private bool m_sessionNeedToEnd;

		public IReadOnlyList<ParteDelCuerpoHumano> newPartsBeingExposed => m_NewPartsBeingExposed;

		public IReadOnlyList<ParteDelCuerpoHumano> currentPartesSiendoExpuestas => m_currentPartesSiendoExpuestas;

		public IReadOnlyList<ParteDelCuerpoHumano> sessionPartsBeingExposed => m_sessionPartsBeingExposed;

		public bool isInSession => m_resetSessionCoolDown.isOn;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PoseQueExponePartes = GetComponent<PoseQueExponePartes>();
			if (m_PoseQueExponePartes == null)
			{
				throw new ArgumentNullException("m_PoseQueExponePartes", "m_PoseQueExponePartes null reference.");
			}
			m_ropaManager = this.GetComponentEnRoot<IRopaManager>();
			if (m_ropaManager == null)
			{
				throw new ArgumentNullException("m_ropaManager", "m_ropaManager null reference.");
			}
		}

		private void updatePartsBeingExposed()
		{
			m_PoseQueExponePartes.UpdateCurrentExposingPartes();
			m_currentPartesSiendoExpuestas.Clear();
			m_currentPartesSiendoExpuestasSet.Clear();
			m_ropaManager.TransferirCorregiendoPartesExpuestasSiEstanVestidas(m_PoseQueExponePartes.exponiendoPartes, m_currentPartesSiendoExpuestas, m_currentPartesSiendoExpuestasSet);
		}

		private void updateLastPartsBeingExposed()
		{
			m_lastPartesSiendoExpuestasSet.Clear();
			for (int i = 0; i < m_currentPartesSiendoExpuestas.Count; i++)
			{
				m_lastPartesSiendoExpuestasSet.Add((int)m_currentPartesSiendoExpuestas[i]);
			}
		}

		public void UpdateInitialPartsBeingExposed()
		{
			if (isInSession)
			{
				Debug.LogError("se intento actualizar las partes expuestas estando en session");
				return;
			}
			updatePartsBeingExposed();
			updateLastPartsBeingExposed();
		}

		public void UpdateNewPartsBeingExposed()
		{
			if (isInSession)
			{
				Debug.LogError("se intento actualizar las partes expuestas estando en session");
				return;
			}
			updatePartsBeingExposed();
			m_NewPartsBeingExposed.Clear();
			for (int i = 0; i < m_currentPartesSiendoExpuestas.Count; i++)
			{
				ParteDelCuerpoHumano item = m_currentPartesSiendoExpuestas[i];
				if (!m_lastPartesSiendoExpuestasSet.Contains((int)item))
				{
					m_NewPartsBeingExposed.Add(item);
				}
			}
			updateLastPartsBeingExposed();
		}

		public void UpdateSessionPartsBeingExposed()
		{
			if (!isInSession)
			{
				Debug.LogError("se intento actualizar las session partes expuestas no estando en session");
				return;
			}
			updatePartsBeingExposed();
			m_sessionPartsBeingExposed.Clear();
			for (int i = 0; i < m_currentPartesSiendoExpuestas.Count; i++)
			{
				ParteDelCuerpoHumano item = m_currentPartesSiendoExpuestas[i];
				if (!m_lastPartesSiendoExpuestasSet.Contains((int)item))
				{
					m_sessionPartsBeingExposed.Add(item);
				}
			}
		}

		public void StartOrStaySession()
		{
			m_resetSessionCoolDown.Apply();
			UpdateSessionPartsBeingExposed();
			m_sessionNeedToEnd = true;
		}

		public void TryEndSession(bool force)
		{
			if (force)
			{
				m_resetSessionCoolDown.Clear();
				m_resetSessionCoolDown.SetDefault(0.666f);
				m_sessionNeedToEnd = true;
			}
			if (m_sessionNeedToEnd && !isInSession)
			{
				m_sessionNeedToEnd = false;
				UpdateInitialPartsBeingExposed();
			}
		}
	}
}
