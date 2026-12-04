using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class ParticlesEmitPositionTesting : CustomUpdatedMonobehaviourBase
	{
		public bool applyShapeToPosition = true;

		public bool traqnsformParmas;

		public bool usarRootBone = true;

		public ParticleSystem Semen;

		public List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();

		private ParticleSystem m_Local;

		private SkinnedMeshRenderer m_shape;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Local = Object.Instantiate(Semen);
			m_Local.Stop();
			m_Local.transform.parent = base.transform;
			m_Local.transform.localRotation = Quaternion.identity;
			m_Local.transform.localPosition = Vector3.zero;
			m_Local.transform.localScale = Vector3.one;
			ParticleSystem.MainModule main = m_Local.main;
			main.simulationSpace = ParticleSystemSimulationSpace.Local;
			main.gravityModifierMultiplier *= 0.5f;
			ParticleSystem.CollisionModule collision = m_Local.collision;
			collision.sendCollisionMessages = false;
			collision.dampen = new ParticleSystem.MinMaxCurve(0.9f, 1f);
			collision.bounce = new ParticleSystem.MinMaxCurve(0f, 0.28f);
			collision.lifetimeLoss = 0f;
			ParticleSystem.ShapeModule shape = m_Local.shape;
			shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
			shape.scale = Vector3.one * 0.01f;
			SkinnedMeshRenderer shape2 = (shape.skinnedMeshRenderer = GetComponentInParent<SkinnedMeshRenderer>());
			m_shape = shape2;
			ParticleSystem.EmissionModule emission = m_Local.emission;
			emission.rateOverDistanceMultiplier = 0f;
			emission.rateOverTimeMultiplier = 0f;
			emission.burstCount = 0;
			emission.SetBurst(0, default(ParticleSystem.Burst));
		}

		private void OnParticleCollision(GameObject particleObject)
		{
			ParticleSystem component = particleObject.GetComponent<ParticleSystem>();
			if (component == null)
			{
				return;
			}
			int num = component.GetCollisionEvents(base.gameObject, collisionEvents);
			MonoBehaviour.print(num);
			if (Semen == null || num == 0)
			{
				return;
			}
			Matrix4x4 matrix4x = (usarRootBone ? m_shape.rootBone.worldToLocalMatrix : m_Local.transform.worldToLocalMatrix);
			Mathf.Min(num, collisionEvents.Count);
			for (int i = 0; i < num; i++)
			{
				ParticleCollisionEvent particleCollisionEvent = collisionEvents[i];
				ParticleSystem.EmitParams emitParams = default(ParticleSystem.EmitParams);
				if (traqnsformParmas)
				{
					emitParams.velocity = particleCollisionEvent.velocity * 0.1f;
				}
				else
				{
					emitParams.velocity = matrix4x.MultiplyVector(particleCollisionEvent.velocity * 0.1f);
				}
				if (traqnsformParmas)
				{
					emitParams.position = particleCollisionEvent.intersection;
				}
				else
				{
					emitParams.position = matrix4x.MultiplyPoint3x4(particleCollisionEvent.intersection);
				}
				emitParams.applyShapeToPosition = applyShapeToPosition;
				m_Local.Emit(emitParams, 1);
			}
		}
	}
}
