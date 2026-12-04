using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas
{
	[RequireComponent(typeof(HitSkinBasica))]
	public abstract class ParticulasParaHitSkin : CustomUpdatedMonobehaviourBase, ParticulasParaHitSkin.IOnCollisionListiner
	{
		public delegate void OnCollisionHandler(ParticulasParaHitSkin particlesParaSkin, HitSkinBasica skin, ParticleSystem collisionando, ParticleCollisionBroadCaster broadCaster);

		public interface IOnCollisionListiner
		{
			void OnCollision(GameObject particles, ParticleCollisionBroadCaster broadCaster);
		}

		public bool breakOnCollision;

		protected HitSkinBasica m_HitSkinBasica;

		protected ParticleSystem m_ParticleSystem;

		[SerializeField]
		protected List<GameObject> m_targets = new List<GameObject>();

		public List<GameObject> targets => m_targets;

		public event OnCollisionHandler collisioned;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_HitSkinBasica = GetComponent<HitSkinBasica>();
			if (m_HitSkinBasica == null)
			{
				throw new ArgumentNullException("m_HitSkinBasica", "m_HitSkinBasica null reference.");
			}
			if (m_HitSkinBasica.isStared)
			{
				Iniciar();
			}
			else
			{
				m_HitSkinBasica.stared += M_HitSkinBasica_stared;
			}
		}

		private void M_HitSkinBasica_stared(object obj)
		{
			Iniciar();
		}

		private void Iniciar()
		{
			if (m_targets.Count == 0)
			{
				Debug.LogError(base.name + " no contiene targets para obtener las collisiones");
			}
			m_ParticleSystem = ProducirParticleSystem();
			if (m_ParticleSystem == null)
			{
				throw new ArgumentNullException("m_ParticleSystem", "m_ParticleSystem null reference.");
			}
			if (m_HitSkinBasica.rigid != null)
			{
				m_HitSkinBasica.rigid.gameObject.AddComponent<ParticleCollisionBroadCaster>().Init(this);
				return;
			}
			HashSet<Rigidbody> hashSet = new HashSet<Rigidbody>();
			HashSet<Transform> hashSet2 = new HashSet<Transform>();
			foreach (Collider skinCollider in m_HitSkinBasica.skinColliders)
			{
				if ((bool)skinCollider.attachedRigidbody)
				{
					hashSet.Add(skinCollider.attachedRigidbody);
				}
				else
				{
					hashSet2.Add(skinCollider.transform);
				}
			}
			foreach (Transform item in hashSet2)
			{
				item.gameObject.AddComponent<ParticleCollisionBroadCaster>().Init(this);
			}
			foreach (Rigidbody item2 in hashSet)
			{
				item2.gameObject.AddComponent<ParticleCollisionBroadCaster>().Init(this);
			}
		}

		void IOnCollisionListiner.OnCollision(GameObject particles, ParticleCollisionBroadCaster broadCaster)
		{
			if (breakOnCollision && Application.isEditor)
			{
				Debug.Break();
			}
			ParticleSystem component = particles.GetComponent<ParticleSystem>();
			if (!(component == null) && !(broadCaster == null))
			{
				OnParticulasCollisionandoConCollider(component, broadCaster);
				this.collisioned?.Invoke(this, m_HitSkinBasica, component, broadCaster);
			}
		}

		protected abstract ParticleSystem ProducirParticleSystem();

		protected abstract void OnParticulasCollisionandoConCollider(ParticleSystem particlesSysContraCollider, ParticleCollisionBroadCaster broadCaster);
	}
}
