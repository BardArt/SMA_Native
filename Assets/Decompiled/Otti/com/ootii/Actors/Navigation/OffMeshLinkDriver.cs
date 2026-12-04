using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Helpers;

namespace com.ootii.Actors.Navigation
{
	[RequireComponent(typeof(NavMeshAgent))]
	public class OffMeshLinkDriver : MonoBehaviour
	{
		protected NavMeshAgent mNavMeshAgent;

		protected OffMeshLinkMoveType mMoveType;

		protected float mSpeed;

		protected float mHeight = 1f;

		protected AnimationCurve mCurve;

		protected bool mHasCompleted;

		protected OffMeshLinkData mOffMeshLinkData;

		protected MotionController mMotionController;

		protected Vector3 mStartPosition = Vector3.zero;

		public NavMeshAgent NavMeshAgent
		{
			get
			{
				return mNavMeshAgent;
			}
			set
			{
				mNavMeshAgent = value;
			}
		}

		public OffMeshLinkMoveType MoveType
		{
			get
			{
				return mMoveType;
			}
			set
			{
				mMoveType = value;
			}
		}

		public float Speed
		{
			get
			{
				return mSpeed;
			}
			set
			{
				mSpeed = value;
			}
		}

		public float Height
		{
			get
			{
				return mHeight;
			}
			set
			{
				mHeight = value;
			}
		}

		public AnimationCurve Curve
		{
			get
			{
				return mCurve;
			}
			set
			{
				mCurve = value;
			}
		}

		public bool HasCompleted => mHasCompleted;

		public IEnumerator Start()
		{
			mMotionController = base.gameObject.GetComponent<MotionController>();
			mNavMeshAgent = base.gameObject.GetComponent<NavMeshAgent>();
			mNavMeshAgent.autoTraverseOffMeshLink = false;
			mOffMeshLinkData = mNavMeshAgent.currentOffMeshLinkData;
			mHasCompleted = false;
			mStartPosition = mMotionController._Transform.position;
			float rSpeed = ((mSpeed > 0f) ? mSpeed : mNavMeshAgent.speed);
			if (mNavMeshAgent.isOnOffMeshLink)
			{
				if (mMoveType == OffMeshLinkMoveType.AutoDetect)
				{
					if (mOffMeshLinkData.offMeshLink != null)
					{
						if (mOffMeshLinkData.offMeshLink.area == NavMesh.GetAreaFromName("Climb Onto"))
						{
							MoveType = OffMeshLinkMoveType.ClimbOnto;
						}
					}
					else if (mOffMeshLinkData.linkType == OffMeshLinkType.LinkTypeDropDown)
					{
						MoveType = OffMeshLinkMoveType.Drop;
					}
					if (mMoveType == OffMeshLinkMoveType.AutoDetect)
					{
						mMoveType = OffMeshLinkMoveType.Parabola;
					}
				}
				if (mMoveType == OffMeshLinkMoveType.Teleport)
				{
					mNavMeshAgent.Warp(mOffMeshLinkData.endPos);
				}
				else if (mMoveType == OffMeshLinkMoveType.Linear)
				{
					yield return mMotionController.StartCoroutine(MoveLinear(rSpeed));
				}
				else if (mMoveType == OffMeshLinkMoveType.Parabola)
				{
					yield return mMotionController.StartCoroutine(MoveParabola(mHeight, rSpeed));
				}
				else if (mMoveType == OffMeshLinkMoveType.Curve)
				{
					yield return mMotionController.StartCoroutine(MoveCurve(rSpeed));
				}
				else if (mMoveType == OffMeshLinkMoveType.Drop)
				{
					yield return mMotionController.StartCoroutine(MoveDrop(rSpeed));
				}
				else if (mMoveType == OffMeshLinkMoveType.ClimbOnto)
				{
					yield return mMotionController.StartCoroutine(ClimbUp(rSpeed));
				}
				mNavMeshAgent.CompleteOffMeshLink();
			}
			mHasCompleted = true;
		}

		protected IEnumerator MoveLinear(float rSpeed)
		{
			Vector3 lEndPos = mOffMeshLinkData.endPos + Vector3.up * mNavMeshAgent.baseOffset;
			while (mNavMeshAgent.transform.position != lEndPos)
			{
				mNavMeshAgent.transform.position = Vector3.MoveTowards(mNavMeshAgent.transform.position, lEndPos, rSpeed * Time.deltaTime);
				yield return null;
			}
		}

		protected IEnumerator MoveParabola(float rHeight, float rSpeed)
		{
			Vector3 lTargetPosition = mOffMeshLinkData.startPos + Vector3.up * mNavMeshAgent.baseOffset;
			while (mMotionController._Transform.position != lTargetPosition)
			{
				mMotionController._Transform.position = Vector3.MoveTowards(mMotionController._Transform.position, lTargetPosition, rSpeed * Time.deltaTime);
				yield return null;
			}
			float lDuration = Vector3.Distance(mOffMeshLinkData.startPos, mOffMeshLinkData.endPos) / rSpeed;
			Vector3 lStartPos = mNavMeshAgent.transform.position;
			Vector3 lEndPos = mOffMeshLinkData.endPos + Vector3.up * mNavMeshAgent.baseOffset;
			float lNormalizedTime = 0f;
			while (lNormalizedTime < 1f)
			{
				float num = rHeight * 4f * (lNormalizedTime - lNormalizedTime * lNormalizedTime);
				mNavMeshAgent.transform.position = Vector3.Lerp(lStartPos, lEndPos, lNormalizedTime) + Vector3.up * num;
				lNormalizedTime += Time.deltaTime / lDuration;
				yield return null;
			}
		}

		protected IEnumerator MoveCurve(float rSpeed)
		{
			float lDuration = Vector3.Distance(mOffMeshLinkData.startPos, mOffMeshLinkData.endPos) / rSpeed;
			Vector3 lStartPos = mNavMeshAgent.transform.position;
			Vector3 lEndPos = mOffMeshLinkData.endPos + Vector3.up * mNavMeshAgent.baseOffset;
			float lNormalizedTime = 0f;
			while (lNormalizedTime < 1f)
			{
				float num = ((mCurve != null) ? mCurve.Evaluate(lNormalizedTime) : 0f);
				mNavMeshAgent.transform.position = Vector3.Lerp(lStartPos, lEndPos, lNormalizedTime) + Vector3.up * num;
				lNormalizedTime += Time.deltaTime / lDuration;
				yield return null;
			}
		}

		protected IEnumerator MoveDrop(float rSpeed)
		{
			Vector3 lTargetPosition = mOffMeshLinkData.startPos + Vector3.up * mNavMeshAgent.baseOffset;
			while (mMotionController._Transform.position != lTargetPosition)
			{
				mMotionController._Transform.position = Vector3.MoveTowards(mMotionController._Transform.position, lTargetPosition, rSpeed * Time.deltaTime);
				yield return null;
			}
			float lFallStart = 0f;
			float lDuration = Vector3.Distance(mOffMeshLinkData.startPos, mOffMeshLinkData.endPos) / rSpeed;
			Vector3 lStartPos = mNavMeshAgent.transform.position;
			Vector3 lEndPos = mOffMeshLinkData.endPos + Vector3.up * mNavMeshAgent.baseOffset;
			float lNormalizedTime = 0f;
			while (lNormalizedTime < 1f)
			{
				if (lFallStart == 0f && !mMotionController.IsGrounded)
				{
					lFallStart = lNormalizedTime;
				}
				Vector3 vector = Vector3.Lerp(lStartPos, lEndPos, lNormalizedTime);
				float num = 1f - ((lFallStart == 0f) ? 0f : Mathf.Clamp01((lNormalizedTime - lFallStart) / (1f - lFallStart)));
				vector += Vector3.Project(mStartPosition - vector, mMotionController._Transform.up) * num;
				mNavMeshAgent.transform.position = vector;
				lNormalizedTime += Time.deltaTime / lDuration;
				yield return null;
			}
		}

		protected IEnumerator ClimbUp(float rSpeed)
		{
			bool lStoredUpdatePosition = mNavMeshAgent.updatePosition;
			bool lStoredUpdateRotation = mNavMeshAgent.updateRotation;
			mNavMeshAgent.updatePosition = false;
			mNavMeshAgent.updateRotation = false;
			Vector3 lTargetPosition = mOffMeshLinkData.startPos + Vector3.up * mNavMeshAgent.baseOffset;
			while (mMotionController._Transform.position != lTargetPosition)
			{
				mMotionController._Transform.position = Vector3.MoveTowards(mMotionController._Transform.position, lTargetPosition, rSpeed * Time.deltaTime);
				float horizontalAngle = NumberHelper.GetHorizontalAngle(mMotionController._Transform.forward, (mOffMeshLinkData.endPos - mOffMeshLinkData.startPos).normalized, mMotionController._Transform.up);
				mMotionController._Transform.rotation = mMotionController._Transform.rotation * Quaternion.AngleAxis(horizontalAngle * 0.05f, Vector3.up);
				yield return null;
			}
			NavigationMessage navigationMessage = NavigationMessage.Allocate();
			navigationMessage.ID = NavigationMessage.MSG_NAVIGATE_CLIMB;
			mMotionController.SendMessage(navigationMessage);
			if (navigationMessage.IsHandled)
			{
				mMotionController.ActorController.UseTransformPosition = false;
				MotionControllerMotion lMotion = navigationMessage.Recipient as MotionControllerMotion;
				while (lMotion != null && (lMotion.QueueActivation || lMotion.IsActive))
				{
					yield return null;
				}
				mMotionController.ActorController.UseTransformPosition = true;
				lTargetPosition = mOffMeshLinkData.endPos + Vector3.up * mNavMeshAgent.baseOffset;
				while (mMotionController._Transform.position != lTargetPosition)
				{
					mMotionController._Transform.position = Vector3.MoveTowards(mMotionController._Transform.position, lTargetPosition, rSpeed * Time.deltaTime);
					yield return null;
				}
			}
			else
			{
				yield return mMotionController.StartCoroutine(MoveParabola(mHeight, rSpeed));
			}
			mNavMeshAgent.Warp(mMotionController._Transform.position);
			mNavMeshAgent.updatePosition = lStoredUpdatePosition;
			mNavMeshAgent.updateRotation = lStoredUpdateRotation;
		}
	}
}
