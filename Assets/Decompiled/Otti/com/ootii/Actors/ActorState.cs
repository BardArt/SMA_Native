using UnityEngine;

namespace com.ootii.Actors
{
	public class ActorState
	{
		public const int STATE_COUNT = 20;

		public int ID;

		public int Stance;

		public bool IsMoveRequested;

		public Quaternion Rotation;

		public Quaternion RotationYaw;

		public Quaternion RotationTilt;

		public Vector3 Position;

		public Vector3 Velocity;

		public Vector3 Movement;

		public Vector3 MovementGroundAdjust;

		public Vector3 MovementSlideAdjust;

		public Vector3 MovementForceAdjust;

		public Vector3 MovementCounterAdjust;

		public Vector3 MovementPlatformAdjust;

		public Quaternion RotationPlatformAdjust;

		public bool IsGrounded;

		public bool IsSteppingUp;

		public bool IsSteppingDown;

		public bool IsPoppingUp;

		public bool IsTilting;

		public bool IsMovementBlocked;

		public Transform Ground;

		public Vector3 GroundPosition;

		public Quaternion GroundRotation;

		public Vector3 GroundLocalContactPoint;

		public float GroundSurfaceDistance;

		public Vector3 GroundSurfacePoint;

		public Vector3 GroundSurfaceNormal;

		public Vector3 GroundSurfaceDirection;

		public bool IsGroundSurfaceDirect = true;

		public float GroundSurfaceDirectDistance;

		public Vector3 GroundSurfaceDirectNormal;

		public float GroundSurfaceAngle;

		public float GroundSurfaceForwardAngle;

		public bool IsColliding;

		public Collider Collider;

		public RaycastHit ColliderHit;

		public Vector3 ColliderHitOrigin;

		public Transform PrevGround;

		public Vector3 PrevGroundPosition;

		public Quaternion PrevGroundRotation;

		public void Clear()
		{
			ID = 0;
			Stance = 0;
			IsMoveRequested = false;
			IsMovementBlocked = false;
			Rotation = Quaternion.identity;
			RotationYaw = Quaternion.identity;
			RotationTilt = Quaternion.identity;
			Position = Vector3.zero;
			Velocity = Vector3.zero;
			Movement = Vector3.zero;
			MovementGroundAdjust = Vector3.zero;
			MovementSlideAdjust = Vector3.zero;
			MovementForceAdjust = Vector3.zero;
			MovementCounterAdjust = Vector3.zero;
			MovementPlatformAdjust = Vector3.zero;
			RotationPlatformAdjust = Quaternion.identity;
			IsGrounded = false;
			IsSteppingUp = false;
			IsSteppingDown = false;
			IsPoppingUp = false;
			IsTilting = false;
			Ground = null;
			GroundPosition = Vector3.zero;
			GroundRotation = Quaternion.identity;
			PrevGround = null;
			PrevGroundPosition = Vector3.zero;
			PrevGroundRotation = Quaternion.identity;
			GroundLocalContactPoint = Vector3.zero;
			GroundSurfaceDistance = float.MaxValue;
			GroundSurfacePoint = Vector3.zero;
			GroundSurfaceNormal = Vector3.up;
			GroundSurfaceDirection = Vector3.down;
			GroundSurfaceAngle = 0f;
			GroundSurfaceForwardAngle = 0f;
			IsGroundSurfaceDirect = true;
			GroundSurfaceDirectDistance = 0f;
			GroundSurfaceDirectNormal = Vector3.up;
			IsColliding = false;
			Collider = null;
			ColliderHit = default(RaycastHit);
			ColliderHitOrigin = Vector3.zero;
		}

		public static ActorState State(ref ActorState[] rStates, int rDesiredIndex)
		{
			if (rDesiredIndex < 0)
			{
				rDesiredIndex = rStates.Length + rDesiredIndex;
			}
			return rStates[rDesiredIndex];
		}

		public static int Shift(ref ActorState[] rStates, int rCurrentIndex)
		{
			int num = (rCurrentIndex + 1) % rStates.Length;
			ActorState actorState = rStates[rCurrentIndex];
			ActorState obj = rStates[num];
			obj.Clear();
			obj.ID = actorState.ID++;
			obj.Stance = actorState.Stance;
			obj.GroundLocalContactPoint = actorState.GroundLocalContactPoint;
			obj.PrevGround = actorState.Ground;
			obj.PrevGroundPosition = actorState.GroundPosition;
			obj.PrevGroundRotation = actorState.GroundRotation;
			return num;
		}
	}
}
