using System;
using UnityEngine;

namespace Assets._ReusableScripts.Particles.Testing
{
	[RequireComponent(typeof(ParticleSystem))]
	public class SetParticleOffSet : MonoBehaviour
	{
		public float offSet = 1.5f;

		private ParticleSystem m_ParticleSystem;

		private ParticleSystem.Particle[] particles;

		public Transform target;

		private void Awake()
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			m_ParticleSystem = GetComponent<ParticleSystem>();
			ParticleSystem.EmissionModule emission = m_ParticleSystem.emission;
			ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
			rateOverTime.constantMax = 0f;
			emission.rateOverTime = rateOverTime;
			particles = new ParticleSystem.Particle[m_ParticleSystem.main.maxParticles];
		}

		private void Start()
		{
			m_ParticleSystem.Clear();
			InvokeRepeating("Emit", 1f, 3f);
		}

		private void Emit()
		{
			m_ParticleSystem.Clear();
			m_ParticleSystem.Emit(1);
			ParticleSystem.Particle particle = particles[0];
			Vector3 center = m_ParticleSystem.shape.skinnedMeshRenderer.localBounds.center;
			Debug.DrawRay(m_ParticleSystem.transform.TransformPoint(particle.position + center), Quaternion.Euler(particle.rotation3D) * Vector3.forward, Color.red, 3f, depthTest: false);
			particles[0] = particle;
			m_ParticleSystem.SetParticles(particles, 1);
		}

		private void OnDrawGizmos()
		{
			if (!(target == null))
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireCube(target.position, Vector3.one * 0.1f);
			}
		}
	}
}
