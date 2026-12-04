using UnityEngine;
using com.ootii.Collections;

namespace com.ootii.Actors.LifeCores
{
	public class ForceMovement : ActorCoreEffect
	{
		public Vector3 _Movement = Vector3.zero;

		public bool _ReduceMovementOverTime = true;

		protected ActorController mActorController;

		protected bool mStoredUseTransformPosition;

		protected bool mStoredUseTransformRotation;

		private static ObjectPool<ForceMovement> sPool = new ObjectPool<ForceMovement>(10, 10);

		public Vector3 Movement
		{
			get
			{
				return _Movement;
			}
			set
			{
				_Movement = value;
			}
		}

		public bool ReduceMovementOverTime
		{
			get
			{
				return _ReduceMovementOverTime;
			}
			set
			{
				_ReduceMovementOverTime = value;
			}
		}

		public ForceMovement()
		{
		}

		public ForceMovement(ActorCore rActorCore)
			: base(rActorCore)
		{
			mActorCore = rActorCore;
		}

		public override void Activate(float rTriggerDelay, float rMaxAge)
		{
			mActorController = mActorCore.gameObject.GetComponent<ActorController>();
			if (mActorController != null)
			{
				mStoredUseTransformPosition = mActorController.UseTransformPosition;
				mActorController.UseTransformPosition = true;
				mStoredUseTransformRotation = mActorController.UseTransformRotation;
				mActorController.UseTransformRotation = true;
			}
			base.Activate(rTriggerDelay, rMaxAge);
		}

		public override void Deactivate()
		{
			if (mActorController != null)
			{
				mActorController.UseTransformPosition = mStoredUseTransformPosition;
				mActorController.UseTransformRotation = mStoredUseTransformRotation;
				mActorController = null;
			}
			base.Deactivate();
		}

		public override bool Update()
		{
			if (mActorController == null)
			{
				return false;
			}
			if (!base.Update())
			{
				return false;
			}
			Vector3 movement = Movement;
			if (ReduceMovementOverTime)
			{
				float num = 1f - mAge / MaxAge;
				movement *= num;
			}
			mActorController._Transform.position = mActorController._Transform.position + movement * Time.deltaTime;
			return true;
		}

		public override void Release()
		{
			Release(this);
		}

		public static ForceMovement Allocate()
		{
			return sPool.Allocate();
		}

		public static void Release(ForceMovement rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				sPool.Release(rInstance);
			}
		}
	}
}
