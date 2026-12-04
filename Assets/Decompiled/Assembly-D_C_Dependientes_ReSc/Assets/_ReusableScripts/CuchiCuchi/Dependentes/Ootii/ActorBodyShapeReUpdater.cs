using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using com.ootii.Actors;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii
{
	public class ActorBodyShapeReUpdater : AplicableBehaviour
	{
		public GlobalUpdater.UpdateType updateEvent = GlobalUpdater.UpdateType.lateUpdateAfterMalePupetMaster;

		private ActorController m_actor;

		private Transform suelo;

		private Transform head;

		private Transform hips;

		private Animator anim;

		public override int updateEvent1Index => (int)updateEvent;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_actor = GetComponentInChildren<ActorController>();
			m_actor.stared += M_actor_stared;
			if (m_actor == null)
			{
				throw new ArgumentNullException("m_actor", "m_actor null reference.");
			}
			anim = this.GetComponentEnCharacter<Animator>();
			suelo = anim.transform.CreateChild("TRansform_ActorBodyShapeReUpdater");
			head = anim.GetBoneTransform(HumanBodyBones.Head);
			hips = anim.GetBoneTransform(HumanBodyBones.Hips);
		}

		private void M_actor_stared(ActorController obj)
		{
			UpdatePosition();
			for (int i = 0; i < m_actor.BodyShapes.Count; i++)
			{
				if (m_actor.BodyShapes[i] is BodyCapsule bodyCapsule && bodyCapsule.Transform != suelo)
				{
					bodyCapsule.Transform = suelo;
				}
			}
		}

		public void UpdateEventType()
		{
			ReSubscribeToGlobalUpdater();
		}

		private void UpdatePosition()
		{
			Vector3 position = Math3d.ProjectPointOnPlane(anim.transform.up, anim.transform.position, hips.position);
			suelo.SetPositionAndRotation(position, anim.transform.rotation);
		}

		public sealed override void OnUpdateEvent1()
		{
			if (m_actor._IsEnabled)
			{
				UpdatePosition();
				for (int i = 0; i < m_actor.BodyShapes.Count; i++)
				{
					m_actor.BodyShapes[i].LateUpdate();
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Reaccignar Evento de Update",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			UpdateEventType();
		}
	}
}
