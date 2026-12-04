using System;
using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime;
using Assets.Base.RootMotion.BeachGirl.Runtime.Ataduras.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public sealed class AtadurasDinamicasDePuppet : CustomUpdatedMonobehaviourBase, IAtadurasDePuppetAI
	{
		public CoolDown checkCoolDown = new CoolDown(0.666f);

		private DeteccionDePuntosDeApoyoDePuppet m_DeteccionDePuntosDeApoyoDePuppet;

		private AtadurasDePuppetController m_AtadurasDePuppetController;

		[Obsolete("hace conflicto con interacciones segundarias", true)]
		private AtadurasDePuppetHaciaMuscleController m_AtadurasDePuppetHaciaMuscleController;

		private IInteractionController m_InteractionEffectorController;

		private ICharacter m_character;

		private Dictionary<int, float> m_forzandoPuppetToAnim = new Dictionary<int, float>();

		private HashSet<int> m_estabaforzandoPuppetToAnim = new HashSet<int>();

		private HashSet<int> m_ignorar = new HashSet<int>();

		[Obsolete("", true)]
		private List<int> m_forzandoPuppetToPuppetFrom = new List<int>();

		[Obsolete("", true)]
		private List<int> m_forzandoPuppetToPuppetTo = new List<int>();

		[Obsolete("", true)]
		private HashSet<int> m_estabaforzandoPuppetToPuppet = new HashSet<int>();

		public sealed override int updateEvent1Index => 1;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_DeteccionDePuntosDeApoyoDePuppet = GetComponentInParent<DeteccionDePuntosDeApoyoDePuppet>();
			if (m_DeteccionDePuntosDeApoyoDePuppet == null)
			{
				throw new ArgumentNullException("m_DeteccionDePuntosDeApoyoDePuppet", "m_DeteccionDePuntosDeApoyoDePuppet null reference.");
			}
			m_AtadurasDePuppetController = m_DeteccionDePuntosDeApoyoDePuppet.GetComponentInChildren<AtadurasDePuppetController>();
			if (m_AtadurasDePuppetController == null)
			{
				throw new ArgumentNullException("m_AtadurasDePuppetController", "m_AtadurasDePuppetController null reference.");
			}
			m_InteractionEffectorController = m_DeteccionDePuntosDeApoyoDePuppet.GetComponentInChildren<IInteractionController>();
			if (m_InteractionEffectorController == null)
			{
				throw new ArgumentNullException("m_InteractionEffectorController", "m_InteractionEffectorController null reference.");
			}
			checkCoolDown.SetDefault(checkCoolDown.@default, 0.1f);
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_AtadurasDePuppetController.enabled && m_AtadurasDePuppetController.gameObject.activeInHierarchy)
			{
				m_AtadurasDePuppetController.DetenerOrdenes();
			}
		}

		public void Forzar(TipoDeAtaduraDePuppet tipo, float weight)
		{
			m_forzandoPuppetToAnim.Add((int)tipo, weight);
		}

		public void DejarDeForzar(TipoDeAtaduraDePuppet tipo)
		{
			m_forzandoPuppetToAnim.Remove((int)tipo);
			m_estabaforzandoPuppetToAnim.Add((int)tipo);
		}

		public void Ignorar(TipoDeAtaduraDePuppet tipo)
		{
			m_ignorar.Add((int)tipo);
		}

		public void DejarDeIgnorar(TipoDeAtaduraDePuppet tipo)
		{
			m_ignorar.Remove((int)tipo);
		}

		[Obsolete("hace conflicto con interacciones segundarias", true)]
		public void Forzar(TipoDeMuscleAlQueSePuedeAtar from, TipoDeMuscleAlQueSePuedeAtar to)
		{
			m_forzandoPuppetToPuppetFrom.Add((int)from);
			m_forzandoPuppetToPuppetTo.Add((int)to);
		}

		[Obsolete("hace conflicto con interacciones segundarias", true)]
		public void DejarDeForzar(TipoDeMuscleAlQueSePuedeAtar tipo)
		{
			int num = m_forzandoPuppetToPuppetFrom.IndexOf((int)tipo);
			if (num >= 0)
			{
				m_forzandoPuppetToPuppetFrom.RemoveAt(num);
				m_forzandoPuppetToPuppetTo.RemoveAt(num);
				m_estabaforzandoPuppetToPuppet.Add((int)tipo);
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			if (!checkCoolDown.isOn)
			{
				checkCoolDown.ApplyRandomMod(0.1f);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.piernaL.dos, TipoDeAtaduraDePuppet.pieL);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.piernaR.dos, TipoDeAtaduraDePuppet.pieR);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.piernaL.uno, TipoDeAtaduraDePuppet.rodillaL);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.piernaR.uno, TipoDeAtaduraDePuppet.rodillaR);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.piernaL.zero, TipoDeAtaduraDePuppet.caderaL);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.piernaR.zero, TipoDeAtaduraDePuppet.caderaR);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.brazoL.dos, TipoDeAtaduraDePuppet.manoL);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.brazoR.dos, TipoDeAtaduraDePuppet.manoR);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.brazoL.uno, TipoDeAtaduraDePuppet.codoL);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.brazoR.uno, TipoDeAtaduraDePuppet.codoR);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.brazoL.zero, TipoDeAtaduraDePuppet.hombroL);
				UpdatePunto(m_DeteccionDePuntosDeApoyoDePuppet.brazoR.zero, TipoDeAtaduraDePuppet.hombroR);
			}
		}

		private void UpdatePunto(DeteccionDePuntosDeApoyoBase.PuntoBase punto, TipoDeAtaduraDePuppet tipo)
		{
			bool esExtencion;
			FullBodyBipedEffector fullBodyBipedEffector = AtadurasDePuppetController.TipoAEffector(tipo, out esExtencion);
			float value;
			bool flag = m_forzandoPuppetToAnim.TryGetValue((int)tipo, out value);
			if (!m_ignorar.Contains((int)tipo) && m_character.isAlive && ((punto.apoyado && m_InteractionEffectorController.PuedeApoyarse(fullBodyBipedEffector, esExtencion)) || flag))
			{
				Collider collider = punto?.contra;
				Rigidbody rigidbody = ((collider == null) ? null : collider.attachedRigidbody);
				Muscle atarA = ((rigidbody == null) ? null : m_DeteccionDePuntosDeApoyoDePuppet.puppetMaster.TryGetMuscle(rigidbody));
				m_AtadurasDePuppetController.Apoyar(tipo, flag ? value : 1f, null, null, atarA);
			}
			else if (!m_estabaforzandoPuppetToAnim.Contains((int)tipo))
			{
				m_AtadurasDePuppetController.currentStado.DetenerOrdenEnSlot(tipo);
			}
			else
			{
				m_estabaforzandoPuppetToAnim.Remove((int)tipo);
				m_AtadurasDePuppetController.currentStado.DetenerOrdenEnSlot(tipo, interrumpirOrdenAbrutamente: true);
			}
		}

		[Obsolete("hace conflicto con interacciones segundarias", true)]
		private void UpdatePunto(TipoDeMuscleAlQueSePuedeAtar from, TipoDeMuscleAlQueSePuedeAtar to)
		{
			if (m_character.isAlive)
			{
				m_AtadurasDePuppetHaciaMuscleController.Atar(from, to, null, null);
				return;
			}
			if (!m_estabaforzandoPuppetToPuppet.Contains((int)from))
			{
				m_AtadurasDePuppetHaciaMuscleController.currentStado.DetenerOrdenEnSlot(from);
				return;
			}
			m_estabaforzandoPuppetToPuppet.Remove((int)from);
			m_AtadurasDePuppetHaciaMuscleController.currentStado.DetenerOrdenEnSlot(from, interrumpirOrdenAbrutamente: true);
		}
	}
}
