using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	public class PuppetPinMusclesOnMoving : CustomUpdatedMonobehaviourBase
	{
		public bool alwaysMax;

		public float maxPin = 1f;

		public float maxDamper = 0.666f;

		public float velocityPin = 4f;

		public float velocityDamper = 2f;

		private PuppetMusclePropMods m_mods;

		private List<ModificadorDeFloat> m_minPinWs = new List<ModificadorDeFloat>();

		private List<ModificadorDeFloat> m_minDampers = new List<ModificadorDeFloat>();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update3;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_mods = this.GetComponentEnRoot<PuppetMusclePropMods>();
			if (m_mods == null)
			{
				throw new ArgumentNullException("m_mods", "m_mods null reference.");
			}
			Subs();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subs();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_mods != null)
			{
				Unsub();
			}
		}

		private void Subs()
		{
			Unsub();
			foreach (PuppetMusclePropMods.PropModificables propModificable in m_mods.propModificables)
			{
				if (propModificable.muscle.grupo != Muscle.GroupCompleto.ForeArm && propModificable.muscle.grupo != Muscle.GroupCompleto.Hand)
				{
					ModificadorDeFloat item = propModificable.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
					m_minPinWs.Add(item);
					ModificadorDeFloat item2 = propModificable.valoresMinimos.muscleDamper.ObtenerModificadorNotNull(this);
					m_minDampers.Add(item2);
				}
			}
		}

		private void Unsub()
		{
			for (int i = 0; i < m_minPinWs.Count; i++)
			{
				m_minPinWs[i]?.TryRemoverDeOwner();
			}
			for (int j = 0; j < m_minDampers.Count; j++)
			{
				m_minDampers[j]?.TryRemoverDeOwner();
			}
			m_minPinWs.Clear();
			m_minDampers.Clear();
		}

		public override void OnUpdateEvent1()
		{
			InputProxyVirtualesV2 characterMovement = Singleton<PlayerInputProxy>.instance.characterMovement;
			float target = ((alwaysMax || characterMovement.isTraslating) ? maxPin : 0f);
			for (int i = 0; i < m_minPinWs.Count; i++)
			{
				ModificadorDeFloat modificadorDeFloat = m_minPinWs[i];
				modificadorDeFloat.valor.valor = Mathf.MoveTowards(modificadorDeFloat.valor.valor, target, Time.deltaTime * velocityPin);
			}
			float target2 = ((alwaysMax || characterMovement.isTraslating) ? maxDamper : 0f);
			for (int j = 0; j < m_minDampers.Count; j++)
			{
				ModificadorDeFloat modificadorDeFloat2 = m_minDampers[j];
				modificadorDeFloat2.valor.valor = Mathf.MoveTowards(modificadorDeFloat2.valor.valor, target2, Time.deltaTime * velocityDamper);
			}
		}
	}
}
