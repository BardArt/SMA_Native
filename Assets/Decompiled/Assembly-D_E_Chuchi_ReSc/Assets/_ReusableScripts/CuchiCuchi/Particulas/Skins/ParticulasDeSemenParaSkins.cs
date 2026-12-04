using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas.Skins
{
	[Obsolete("", true)]
	public class ParticulasDeSemenParaSkins : ParticulasParaHitSkin
	{
		public delegate void OnCollisionDeSemenHandler(ParticulasDeSemenParaSkins particlesParaSkin, HitSkinBasica skin, SemenParticles semenCollisionando, ParticleCollisionBroadCaster broadCaster, int count, List<ParticleCollisionEvent> collisionEvents);

		public bool debugDrawEmits;

		public bool applyShapeToPosition;

		public bool transformar = true;

		public bool usarRootBone = true;

		[Range(0f, 1f)]
		public float velocityTransferMod;

		public bool inverseMatrix;

		private List<ParticleCollisionEvent> collisionEvents_Temp = new List<ParticleCollisionEvent>(200);

		private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>(200);

		private SkinnedMeshRenderer m_SkinnedMeshRenderer;

		private SemenParticles m_SemenParticles;

		public event OnCollisionDeSemenHandler collisionedPorSemen;

		protected override ParticleSystem ProducirParticleSystem()
		{
			ParticleSystem particleSystem = UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.semenParaSkin);
			particleSystem.name = "Semen Particulas Para Skin " + m_HitSkinBasica.name;
			particleSystem.transform.parent = base.transform;
			particleSystem.transform.localRotation = Quaternion.identity;
			particleSystem.transform.localPosition = Vector3.zero;
			particleSystem.transform.localScale = Vector3.one;
			m_SemenParticles = particleSystem.GetComponent<SemenParticles>();
			if (m_SemenParticles == null)
			{
				throw new ArgumentNullException("m_SemenParticles", "m_SemenParticles null reference.");
			}
			ParticleSystem.MainModule main = particleSystem.main;
			main.simulationSpace = ParticleSystemSimulationSpace.Local;
			main.gravityModifierMultiplier *= 0.33f;
			main.playOnAwake = false;
			particleSystem.gameObject.SetActive(value: false);
			particleSystem.gameObject.SetActive(value: true);
			particleSystem.Stop();
			ParticleSystem.CollisionModule collision = particleSystem.collision;
			collision.sendCollisionMessages = false;
			collision.dampen = new ParticleSystem.MinMaxCurve(0.95f, 1f);
			collision.bounce = new ParticleSystem.MinMaxCurve(0f, 0.18f);
			collision.lifetimeLoss = 0f;
			collision.collidesWith = MapaSingleton<ConfiguracionGlobal>.instance.layers.layerMaskToSemenConHoles;
			ParticleSystem.ShapeModule shape = particleSystem.shape;
			shape.scale = Vector3.one * 0.01f;
			if (GetComponentInParent<SkinnedMeshRenderer>() != null)
			{
				applyShapeToPosition = true;
				shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
				SkinnedMeshRenderer skinnedMeshRenderer = (shape.skinnedMeshRenderer = GetComponentInParent<SkinnedMeshRenderer>());
				m_SkinnedMeshRenderer = skinnedMeshRenderer;
				shape.meshShapeType = ParticleSystemMeshShapeType.Triangle;
				shape.useMeshColors = false;
			}
			else
			{
				shape.shapeType = ParticleSystemShapeType.Box;
				applyShapeToPosition = false;
			}
			ParticleSystem.EmissionModule emission = particleSystem.emission;
			emission.rateOverDistanceMultiplier = 0f;
			emission.rateOverTimeMultiplier = 0f;
			emission.SetBursts(new ParticleSystem.Burst[0]);
			emission.burstCount = 0;
			return particleSystem;
		}

		protected override void OnParticulasCollisionandoConCollider(ParticleSystem particlesSysContraCollider, ParticleCollisionBroadCaster broadCaster)
		{
			SemenParticles component = particlesSysContraCollider.GetComponent<SemenParticles>();
			if (component == null || m_targets.Count == 0)
			{
				return;
			}
			int num = 0;
			if (m_targets.Count > 1)
			{
				for (int i = 0; i < m_targets.Count; i++)
				{
					int num2 = component.particulas.GetCollisionEvents(m_targets[i], collisionEvents_Temp);
					if (num2 <= 0)
					{
						continue;
					}
					for (int j = 0; j < num2; j++)
					{
						if (num + j >= collisionEvents.Count)
						{
							collisionEvents.Add(collisionEvents_Temp[j]);
						}
						else
						{
							collisionEvents[num + j] = collisionEvents_Temp[j];
						}
					}
					num += num2;
				}
			}
			else
			{
				num = component.particulas.GetCollisionEvents(m_targets[0], collisionEvents);
			}
			if (num == 0)
			{
				return;
			}
			Matrix4x4 matrix4x = ((!(m_SkinnedMeshRenderer != null)) ? m_ParticleSystem.transform.worldToLocalMatrix : (usarRootBone ? m_SkinnedMeshRenderer.rootBone.worldToLocalMatrix : m_ParticleSystem.transform.worldToLocalMatrix));
			if (inverseMatrix)
			{
				matrix4x = matrix4x.inverse;
			}
			int count = Mathf.Min(num, collisionEvents.Count);
			for (int k = 0; k < num; k++)
			{
				ParticleCollisionEvent particleCollisionEvent = collisionEvents[k];
				ParticleSystem.EmitParams emitParams = default(ParticleSystem.EmitParams);
				if (!transformar)
				{
					emitParams.velocity = particleCollisionEvent.velocity * velocityTransferMod;
				}
				else
				{
					emitParams.velocity = matrix4x.MultiplyVector(particleCollisionEvent.velocity * velocityTransferMod);
				}
				if (!transformar)
				{
					emitParams.position = particleCollisionEvent.intersection;
				}
				else
				{
					emitParams.position = matrix4x.MultiplyPoint3x4(particleCollisionEvent.intersection);
				}
				emitParams.applyShapeToPosition = applyShapeToPosition;
				if (debugDrawEmits)
				{
					if (emitParams.velocity == Vector3.zero)
					{
						if (transformar)
						{
						}
					}
					else
					{
						_ = transformar;
					}
				}
				m_ParticleSystem.Emit(emitParams, 1);
			}
			if (num > 0)
			{
				m_SemenParticles.flagToSkipUpdate = true;
				m_SemenParticles.SimularPor(m_ParticleSystem.main.startLifetime.constantMax);
			}
			this.collisionedPorSemen?.Invoke(this, m_HitSkinBasica, component, broadCaster, count, collisionEvents);
		}
	}
}
