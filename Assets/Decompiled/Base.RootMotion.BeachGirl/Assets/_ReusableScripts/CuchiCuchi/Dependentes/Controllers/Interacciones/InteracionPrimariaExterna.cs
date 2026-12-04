using System;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public sealed class InteracionPrimariaExterna : InteraccionPrimariaBase
	{
		public bool trasladarUser = true;

		[SerializeField]
		private IInteractionController m_User;

		private AnimController m_animController;

		[ReadOnlyUI]
		[SerializeField]
		private IInteractionController m_ejecutandoseUser;

		protected override bool detenerTodasDelMismoLayer => true;

		public sealed override IInteractionController user => m_User;

		protected override AnimController animController => m_animController;

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!m_datos.isValid)
			{
				Debug.LogWarning(base.name + " Interaccion, no tiene datos validos");
			}
		}

		public bool TryEjecutarOn(Component other, int prioridad, float duracion, ControllerPrioridadConfig priConfig)
		{
			IInteractionController interactionController = m_User;
			try
			{
				ICharacterRoot componentInParent = other.GetComponentInParent<ICharacterRoot>();
				if (componentInParent == null)
				{
					return false;
				}
				IInteractionController componentInChildren = componentInParent.GetComponentInChildren<IInteractionController>(includeInactive: false);
				if (componentInChildren == null)
				{
					return false;
				}
				m_User = componentInChildren;
				if (componentInParent.GetComponentInChildren<AnimController>(includeInactive: false) == null)
				{
					return false;
				}
				bool num = Ejecutar(prioridad, duracion, priConfig, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
				if (!num)
				{
					m_User = null;
				}
				return num;
			}
			finally
			{
				m_User = interactionController;
			}
		}

		protected override void OnAdded(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			base.OnAdded(interaccionesDeCharacter);
			m_User = interaccionesDeCharacter.character.GetComponentInChildren<IInteractionController>(includeInactive: false);
		}

		protected override void OnRemoved(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			base.OnRemoved(interaccionesDeCharacter);
			m_User = null;
		}

		protected override void OnAplicar()
		{
			if (m_User == null)
			{
				m_User = GetFemaleFromScene();
			}
			if (TryEjecutarOn((Component)m_User, int.MaxValue, 10f, ControllerPrioridadConfig.prioridad))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		protected override void OnAplicar2()
		{
			if (m_User == null)
			{
				m_User = GetFemaleFromScene();
			}
			if (TryEjecutarOn((Component)m_User, int.MaxValue, 60f, ControllerPrioridadConfig.prioridad))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		protected override void OnAplicar3()
		{
			if (m_User == null)
			{
				m_User = GetFemaleFromScene();
			}
			if (TryEjecutarOn((Component)m_User, int.MaxValue, 600f, ControllerPrioridadConfig.prioridad))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		private IInteractionController GetFemaleFromScene()
		{
			Animator animator = UnityEngine.Object.FindObjectsOfType<Animator>().FirstOrDefault(delegate(Animator a)
			{
				ICharacter componentEnRoot = a.GetComponentEnRoot<ICharacter>();
				return componentEnRoot != null && componentEnRoot.sexo == Sexo.femenino;
			});
			if (animator == null)
			{
				return null;
			}
			return animator.GetComponentInChildren<IInteractionController>();
		}

		protected sealed override void DespuesDeDetenerse()
		{
			base.DespuesDeDetenerse();
		}

		protected sealed override bool AntesDeDetenerse()
		{
			return true;
		}

		protected override void OnForzada()
		{
		}

		protected sealed override bool OnPuedeEjecutarseConParametros(InteraccionStartParams parametros)
		{
			return true;
		}

		protected override void JustoAntesDeEjecutarse(ref InteraccionStartParams parametros)
		{
		}

		protected sealed override void DespuesDeEjecutarse(InteraccionStartParams parametros)
		{
		}

		protected override void Comienza()
		{
			m_ejecutandoseUser = user;
			ICharacter componentInParent = ((Component)user).GetComponentInParent<ICharacter>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("@char", "@char null reference.");
			}
			m_animController = componentInParent.GetComponentInChildren<AnimController>();
			if (m_animController == null)
			{
				throw new ArgumentNullException("m_animController", "m_animController null reference.");
			}
			if (trasladarUser && (!ExtendedMonoBehaviour.AlmostEqual(base.transform.position, componentInParent.posicion) || !ExtendedMonoBehaviour.AlmostEqual(base.transform.rotation, componentInParent.rotacion)))
			{
				componentInParent.SetPositionAndRotation(base.transform.position, base.transform.rotation);
			}
			base.Comienza();
		}

		protected override void Termina()
		{
			base.Termina();
			m_animController = null;
			m_ejecutandoseUser = null;
		}
	}
}
