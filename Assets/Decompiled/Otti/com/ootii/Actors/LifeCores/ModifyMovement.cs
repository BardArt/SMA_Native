using System;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Collections;

namespace com.ootii.Actors.LifeCores
{
	public class ModifyMovement : ActorCoreEffect
	{
		public float _MovementFactor = 1f;

		protected float mOriginalSpeed;

		protected ActorController mActorController;

		protected NavMeshDriver mNavMeshDriver;

		protected NavMeshAgent mNavMeshAgent;

		private static ObjectPool<ModifyMovement> sPool = new ObjectPool<ModifyMovement>(10, 10);

		public float MovementFactor
		{
			get
			{
				return _MovementFactor;
			}
			set
			{
				_MovementFactor = value;
			}
		}

		public ModifyMovement()
		{
		}

		public ModifyMovement(ActorCore rActorCore)
			: base(rActorCore)
		{
			mActorCore = rActorCore;
		}

		public override void Activate(float rTriggerDelay, float rMaxAge)
		{
			bool flag = false;
			mActorController = mActorCore.gameObject.GetComponent<ActorController>();
			if (mActorController != null && !mActorController.UseTransformPosition)
			{
				flag = true;
				ActorController actorController = mActorController;
				actorController.OnPreControllerMove = (ControllerMoveDelegate)Delegate.Combine(actorController.OnPreControllerMove, new ControllerMoveDelegate(OnControllerMoved));
			}
			if (!flag)
			{
				mNavMeshDriver = mActorCore.gameObject.GetComponent<NavMeshDriver>();
				if (mNavMeshDriver != null)
				{
					flag = true;
					mOriginalSpeed = mNavMeshDriver.MovementSpeed;
					mNavMeshDriver.MovementSpeed *= _MovementFactor;
				}
			}
			if (!flag)
			{
				mNavMeshAgent = mActorCore.gameObject.GetComponent<NavMeshAgent>();
				if (mNavMeshAgent != null)
				{
					flag = true;
					mOriginalSpeed = mNavMeshAgent.speed;
					mNavMeshAgent.speed *= _MovementFactor;
				}
			}
			base.Activate(rTriggerDelay, rMaxAge);
		}

		public override void Deactivate()
		{
			if (mActorController != null)
			{
				ActorController actorController = mActorController;
				actorController.OnPreControllerMove = (ControllerMoveDelegate)Delegate.Remove(actorController.OnPreControllerMove, new ControllerMoveDelegate(OnControllerMoved));
				mActorController = null;
			}
			if (mNavMeshDriver != null)
			{
				mNavMeshDriver.MovementSpeed = mOriginalSpeed;
				mNavMeshDriver = null;
			}
			if (mNavMeshAgent != null)
			{
				mNavMeshAgent.speed = mOriginalSpeed;
				mNavMeshAgent = null;
			}
			base.Deactivate();
		}

		public override bool Update()
		{
			if (mActorController == null)
			{
				return false;
			}
			return true;
		}

		public override void Release()
		{
			Release(this);
		}

		protected void OnControllerMoved(ICharacterController rController, ref Vector3 rFinalPosition, ref Quaternion rFinalRotation)
		{
			if (_MovementFactor != 1f)
			{
				Vector3 vector = rFinalPosition - mActorController._Transform.position;
				rFinalPosition = mActorController._Transform.position + vector.normalized * (vector.magnitude * _MovementFactor);
			}
		}

		public static ModifyMovement Allocate()
		{
			return sPool.Allocate();
		}

		public static void Release(ModifyMovement rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				sPool.Release(rInstance);
			}
		}
	}
}
