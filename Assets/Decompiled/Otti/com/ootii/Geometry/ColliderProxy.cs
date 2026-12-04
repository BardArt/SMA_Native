using System;
using System.Reflection;
using UnityEngine;

namespace com.ootii.Geometry
{
	public class ColliderProxy : MonoBehaviour
	{
		public GameObject _Target;

		protected Component mTarget;

		protected MethodInfo mOnTriggerEnter;

		protected MethodInfo mOnTriggerStay;

		protected MethodInfo mOnTriggerExit;

		public GameObject Target
		{
			get
			{
				return _Target;
			}
			set
			{
				_Target = value;
				BindTarget(_Target);
			}
		}

		protected virtual void Awake()
		{
			if (_Target != null)
			{
				BindTarget(_Target);
			}
		}

		public virtual void Reset()
		{
		}

		public virtual void EnableColliders(bool rEnable, float rSpeed = 0f)
		{
		}

		protected void BindTarget(GameObject rTarget)
		{
			mOnTriggerEnter = null;
			mOnTriggerStay = null;
			mOnTriggerExit = null;
			if (!(rTarget != null))
			{
				return;
			}
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			Component[] components = rTarget.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				Type type = components[i].GetType();
				if (!(type == typeof(Transform)) && !(type == typeof(Rigidbody)) && !(type == typeof(Collider)) && !(type == typeof(AudioSource)))
				{
					mOnTriggerEnter = type.GetMethod("OnTriggerEnter", bindingAttr, null, new Type[1] { typeof(Collider) }, null);
					if (mOnTriggerEnter != null)
					{
						mTarget = components[i];
						mOnTriggerStay = type.GetMethod("OnTriggerStay", bindingAttr, null, new Type[1] { typeof(Collider) }, null);
						mOnTriggerExit = type.GetMethod("OnTriggerExit", bindingAttr, null, new Type[1] { typeof(Collider) }, null);
					}
					if (mTarget != null)
					{
						break;
					}
				}
			}
		}

		protected virtual void OnTriggerEnter(Collider rCollider)
		{
			if (mOnTriggerEnter != null)
			{
				mOnTriggerEnter.Invoke(mTarget, new object[1] { rCollider });
			}
		}

		protected virtual void OnTriggerStay(Collider rCollider)
		{
			if (mOnTriggerStay != null)
			{
				mOnTriggerStay.Invoke(mTarget, new object[1] { rCollider });
			}
		}

		protected virtual void OnTriggerExit(Collider rCollider)
		{
			if (mOnTriggerExit != null)
			{
				mOnTriggerExit.Invoke(mTarget, new object[1] { rCollider });
			}
		}
	}
}
