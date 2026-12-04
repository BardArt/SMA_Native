using System;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Miscellaneous.Transforms;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	[Obsolete("hay q actializar", true)]
	public sealed class EstetoscopioInteractions : AplicableBehaviour
	{
		public float durationMod = 1f;

		public int ikIndex = -1;

		public int passIndex = -1;

		public bool updateAfterPhycisIK = true;

		public EstetoscopioPiel piel;

		public TrasnformCopiadorManual copiadorL;

		public TrasnformCopiadorManual copiadorR;

		public TrasnformCopiadorManual copiadorTomarR;

		[SerializeField]
		private Interaccion interaccionToggleOrejeras;

		[SerializeField]
		private int interaccionToggleOrejerasID = 10013;

		[SerializeField]
		private Interaccion interaccionTomarLector;

		[SerializeField]
		private int interaccionTomarLectorID = 10014;

		[SerializeField]
		private Interaccion interaccionLectorHaciaAdelante;

		[SerializeField]
		private int interaccionLectorHaciaAdelanteID = 10015;

		[SerializeField]
		private Interaccion interaccionHacerLectura;

		[SerializeField]
		private int interaccionHacerLecturaID = 10016;

		private IIKUpdater m_currentUserUpdater;

		private IInteraccionesDeCharacter m_currentUser;

		public IInteraccionesDeCharacter currentUser => m_currentUser;

		public IIKUpdater currentUserUpdater => m_currentUserUpdater;

		protected override void AwakeUnityEvent()
		{
			Debug.LogError("Añadir StretchToL y StretchToR", this);
			base.AwakeUnityEvent();
			if (piel == null)
			{
				throw new ArgumentNullException("piel", "piel null reference.");
			}
			if (copiadorL == null)
			{
				throw new ArgumentNullException("copiadorL", "copiadorL null reference.");
			}
			if (copiadorR == null)
			{
				throw new ArgumentNullException("copiadorR", "copiadorR null reference.");
			}
			if (copiadorTomarR == null)
			{
				throw new ArgumentNullException("copiadorTomarR", "copiadorTomarR null reference.");
			}
			if (interaccionToggleOrejeras == null)
			{
				throw new ArgumentNullException("interaccionDosManos", "interaccionDosManos null reference.");
			}
			if (interaccionTomarLector == null)
			{
				throw new ArgumentNullException("interaccionTomarLector", "interaccionTomarLector null reference.");
			}
			if (interaccionLectorHaciaAdelante == null)
			{
				throw new ArgumentNullException("interaccionLectorHaciaAdelante", "interaccionLectorHaciaAdelante null reference.");
			}
			if (interaccionHacerLectura == null)
			{
				throw new ArgumentNullException("interaccionHacerLectura", "interaccionHacerLectura null reference.");
			}
			piel.skinAdded += Piel_skinAdded;
			piel.skinRemoved += Piel_skinRemoved;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			piel.skinAdded -= Piel_skinAdded;
			piel.skinRemoved -= Piel_skinRemoved;
		}

		private void M_currentUserUpdater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (IKEventData.id == ikIndex && PassEventData.index == passIndex)
			{
				piel.ActualizarEstado();
				UpdateTodo();
			}
		}

		private void M_currentUserUpdater_physicsIKUpdated(IIKUpdater obj)
		{
			piel.ActualizarEstado();
			if (updateAfterPhycisIK)
			{
				UpdateTodo();
			}
		}

		private void UpdateTodo()
		{
			piel.ActualizarTransforms();
			copiadorL.Copiar();
			copiadorR.Copiar();
			copiadorTomarR.Copiar();
		}

		private void Piel_skinAdded(Skin obj)
		{
			m_currentUser = obj.owner.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_currentUser != null)
			{
				interaccionToggleOrejeras.tryEjecutarHandler = ToogleOrejerasHandler;
				if (!m_currentUser.TryAddInteraction(interaccionToggleOrejerasID, interaccionToggleOrejeras))
				{
					throw new InvalidOperationException();
				}
				if (!m_currentUser.TryAddInteraction(interaccionTomarLectorID, interaccionTomarLector))
				{
					throw new InvalidOperationException();
				}
				if (!m_currentUser.TryAddInteraction(interaccionLectorHaciaAdelanteID, interaccionLectorHaciaAdelante))
				{
					throw new InvalidOperationException();
				}
				if (!m_currentUser.TryAddInteraction(interaccionHacerLecturaID, interaccionHacerLectura))
				{
					throw new InvalidOperationException();
				}
			}
			m_currentUserUpdater = obj.owner.GetComponentEnRoot<IIKUpdater>();
			if (m_currentUserUpdater == null)
			{
				throw new ArgumentNullException("m_currentUserUpdater", "m_currentUserUpdater null reference.");
			}
			m_currentUserUpdater.onSingleIKUpdatingPass1 += M_currentUserUpdater_passing;
			m_currentUserUpdater.onPhysicsIKUpdated += M_currentUserUpdater_physicsIKUpdated;
		}

		private void Piel_skinRemoved(Skin obj)
		{
			if (m_currentUser != null)
			{
				if (!m_currentUser.TryRemoveInteraction(interaccionToggleOrejerasID))
				{
					throw new InvalidOperationException();
				}
				if (!m_currentUser.TryRemoveInteraction(interaccionTomarLectorID))
				{
					throw new InvalidOperationException();
				}
				if (!m_currentUser.TryRemoveInteraction(interaccionLectorHaciaAdelanteID))
				{
					throw new InvalidOperationException();
				}
				if (!m_currentUser.TryRemoveInteraction(interaccionHacerLecturaID))
				{
					throw new InvalidOperationException();
				}
				m_currentUser = null;
			}
			if (m_currentUserUpdater != null)
			{
				m_currentUserUpdater.onSingleIKUpdatingPass1 -= M_currentUserUpdater_passing;
				m_currentUserUpdater.onPhysicsIKUpdated -= M_currentUserUpdater_physicsIKUpdated;
				m_currentUserUpdater = null;
			}
		}

		private bool ToogleOrejerasHandler(Interaccion interaccion, out int prioridad, out float duracion, out ControllerPrioridadConfig priConfig, out float velocidadMod, out bool usartransiciones)
		{
			prioridad = int.MaxValue;
			duracion = (interaccionToggleOrejeras.ObtenerDuracionPorDefecto() * 0.5f + piel.timeToChangeState) * durationMod;
			priConfig = ControllerPrioridadConfig.interrumpir;
			velocidadMod = 1f;
			usartransiciones = false;
			return true;
		}

		public void ToggleState()
		{
			float duracion = (interaccionToggleOrejeras.ObtenerDuracionPorDefecto() * 0.5f + piel.timeToChangeState) * durationMod;
			interaccionToggleOrejeras.Ejecutar(int.MaxValue, duracion, ControllerPrioridadConfig.interrumpir, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			ToggleState();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Toggle Estado",
				editorTimeVisible = false
			};
		}
	}
}
