using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Navigation
{
	public class LookAtNextCornerWhenClose : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float statureToStartLookingAtPlayer = 0.333f;
		}

		private SimpleFemaleNavigation m_SimpleFemaleNavigation;

		private LookAtControllerV2 m_LookAtControllerV2;

		private ICharacter m_character;

		public Config config = new Config();

		private Transform m_nextCornerProxy;

		private Transform m_lastCornerProxy;

		[NonSerialized]
		private CoolDown m_canChangeMirarCornerCoolDown = new CoolDown(0.25f);

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_targetBeforeNav;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_targetOffsetBeforeNav;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SimpleFemaleNavigation = this.GetComponentEnRoot<SimpleFemaleNavigation>();
			if (m_SimpleFemaleNavigation == null)
			{
				throw new ArgumentNullException("m_SimpleFemaleNavigation", "m_SimpleFemaleNavigation null reference.");
			}
			m_LookAtControllerV2 = this.GetComponentEnRoot<LookAtControllerV2>();
			if (m_LookAtControllerV2 == null)
			{
				throw new ArgumentNullException("m_LookAtControllerV2", "m_LookAtControllerV2 null reference.");
			}
			m_character = this.GetComponentEnRoot<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_nextCornerProxy = base.transform.CreateChild("nextCornerProxy", heredarLayer: true);
			m_lastCornerProxy = base.transform.CreateChild("lastCornerProxy", heredarLayer: true);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SimpleFemaleNavigation.onNavStarting += M_SimpleFemaleNavigation_onNavStarting;
			m_SimpleFemaleNavigation.onNavStoped += M_SimpleFemaleNavigation_onNavStoped;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_SimpleFemaleNavigation != null)
			{
				m_SimpleFemaleNavigation.onNavStarting -= M_SimpleFemaleNavigation_onNavStarting;
				m_SimpleFemaleNavigation.onNavStoped -= M_SimpleFemaleNavigation_onNavStoped;
			}
		}

		private void M_SimpleFemaleNavigation_onNavStarting(SimpleFemaleNavigation.InstanciaDeNavegacion Navigation)
		{
			if (!(Navigation is SimpleFemaleNavigation.ICornerNavegacion))
			{
				return;
			}
			m_canChangeMirarCornerCoolDown.Reset();
			if (m_LookAtControllerV2.currentStado.Ejecutandose(0, out var orden))
			{
				m_targetBeforeNav = orden.ojosTarget?.transform ?? orden.headTarget?.transform;
				m_targetOffsetBeforeNav = ((orden.ojosTarget ?? orden.headTarget)?.vector).GetValueOrDefault();
				if (m_targetBeforeNav == m_nextCornerProxy || m_targetBeforeNav == m_lastCornerProxy)
				{
					m_targetBeforeNav = null;
					m_targetOffsetBeforeNav = Vector3.zero;
				}
			}
		}

		private void M_SimpleFemaleNavigation_onNavStoped(SimpleFemaleNavigation.InstanciaDeNavegacion Navigation)
		{
			if (CanRestoreLookAt())
			{
				RestoreLookAt();
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_nextCornerProxy != null)
			{
				UnityEngine.Object.Destroy(m_nextCornerProxy);
			}
			if (m_lastCornerProxy != null)
			{
				UnityEngine.Object.Destroy(m_lastCornerProxy);
			}
		}

		private bool CanRestoreLookAt()
		{
			if (m_targetBeforeNav != null && m_LookAtControllerV2.currentStado.Ejecutandose(0, out var orden))
			{
				if (!(orden.headTarget.transform == m_nextCornerProxy))
				{
					return orden.headTarget.transform == m_lastCornerProxy;
				}
				return true;
			}
			return false;
		}

		private bool RestoreLookAt()
		{
			m_LookAtControllerV2.TryDejarDeMirar(m_nextCornerProxy);
			m_LookAtControllerV2.TryDejarDeMirar(m_lastCornerProxy);
			bool num = m_LookAtControllerV2.Mirar(0.9f, 0.9f, m_targetBeforeNav, LookAtControllerV2.LookAtType.fijamente, evadeConstantemente: true, LookAtControllerV2.LookAtType.fijamente, evadeConstantementeEyes: true, 0.5f, int.MaxValue, 5f, ControllerPrioridadConfig.prioridad, m_targetOffsetBeforeNav, usarMaster: true, 2f);
			if (num)
			{
				m_targetBeforeNav = null;
				m_targetOffsetBeforeNav = Vector3.zero;
			}
			return num;
		}

		private bool ClearLookAt()
		{
			bool num = m_LookAtControllerV2.TryDejarDeMirar(m_nextCornerProxy);
			bool flag = m_LookAtControllerV2.TryDejarDeMirar(m_lastCornerProxy);
			return num || flag;
		}

		public override void OnUpdateEvent1()
		{
			if (m_canChangeMirarCornerCoolDown.isOn)
			{
				return;
			}
			SimpleFemaleNavigation.ICornerNavegacion cornerNavegacion = m_SimpleFemaleNavigation.currentNavigation as SimpleFemaleNavigation.ICornerNavegacion;
			if (IsValidNav(cornerNavegacion))
			{
				bool num = IsFirstCorner(cornerNavegacion);
				bool flag = IsLastCorner(cornerNavegacion);
				bool flag2 = (double)cornerNavegacion.distanceToEndCorner > (double)m_character.estatura * 0.2;
				bool flag3 = (double)cornerNavegacion.distanceToNextCorner > (double)m_character.estatura * 0.3;
				bool flag4 = !flag3;
				bool num2 = num && flag2;
				bool flag5 = cornerNavegacion.currentCornerIndex < cornerNavegacion.corners.Count;
				flag5 &= cornerNavegacion.angleToNextCorner > 45f || cornerNavegacion.angleToNextNextCorner > 45f;
				flag5 = flag5 && flag3;
				bool flag6 = CanRestoreLookAt();
				flag6 = flag6 && flag4;
				bool flag7 = flag || flag4;
				bool flag8;
				if (num2)
				{
					Vector3 vector = cornerNavegacion.corners[cornerNavegacion.corners.Count - 1];
					m_lastCornerProxy.position = vector + Vector3.up * m_character.estatura * 0.55f;
					flag8 = m_LookAtControllerV2.Mirar(0.75f, 0.75f, m_lastCornerProxy, LookAtControllerV2.LookAtType.fijamente, evadeConstantemente: true, LookAtControllerV2.LookAtType.fijamente, evadeConstantementeEyes: true, 1f, int.MaxValue, 3f, ControllerPrioridadConfig.prioridad, default(Vector3), usarMaster: true, 2f);
				}
				else if (!flag5)
				{
					flag8 = (flag6 ? RestoreLookAt() : (flag7 && ClearLookAt()));
				}
				else
				{
					Vector3 vector2 = cornerNavegacion.corners[cornerNavegacion.currentCornerIndex];
					m_nextCornerProxy.position = vector2 + Vector3.up * m_character.estatura * 0.66f;
					flag8 = m_LookAtControllerV2.Mirar(0.75f, 0.75f, m_nextCornerProxy, LookAtControllerV2.LookAtType.fijamente, evadeConstantemente: true, LookAtControllerV2.LookAtType.fijamente, evadeConstantementeEyes: true, 1f, int.MaxValue, 3f, ControllerPrioridadConfig.prioridad, default(Vector3), usarMaster: true, 2f);
				}
				if (flag8)
				{
					m_canChangeMirarCornerCoolDown.Apply();
				}
			}
		}

		public bool IsValidNav(SimpleFemaleNavigation.ICornerNavegacion currentNav)
		{
			if (currentNav == null || currentNav.finished || currentNav.corners.Count == 0 || !currentNav.corners.ContieneIndexReadOnly(currentNav.currentCornerIndex))
			{
				return false;
			}
			return true;
		}

		public bool IsFirstCorner(SimpleFemaleNavigation.ICornerNavegacion currentNav)
		{
			if (currentNav.currentCornerIndex > 0)
			{
				return false;
			}
			return true;
		}

		public bool IsLastCorner(SimpleFemaleNavigation.ICornerNavegacion currentNav)
		{
			if (currentNav.currentCornerIndex == currentNav.corners.Count - 1)
			{
				float num = m_character.estatura * config.statureToStartLookingAtPlayer;
				return (currentNav.corners[currentNav.corners.Count - 1] - m_character.bodyAnimator.transform.position).magnitude <= num;
			}
			return false;
		}
	}
}
