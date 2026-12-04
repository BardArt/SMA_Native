using System;
using UnityEngine;

namespace Assets._ReusableScripts.BoneColliders
{
	public abstract class BoneColliderGeneric<Tcol> : BoneCollider where Tcol : Collider
	{
		public Tcol boneCollider => (Tcol)m_Collider;

		public static T Crear<T>(MonoBehaviour owner, Transform targetBone, Transform parent, bool crearHijoParaElCollider = false) where T : BoneColliderGeneric<Tcol>
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			if (targetBone == null)
			{
				throw new ArgumentNullException("targetBone", "targetBone null reference.");
			}
			if (parent == null)
			{
				throw new ArgumentNullException("parent", "parent null reference.");
			}
			Transform transform = parent.CreateChild(targetBone.name);
			T val = transform.gameObject.AddComponent<T>();
			val.m_targetBone = targetBone;
			val.FollowTarget(force: false);
			if (!crearHijoParaElCollider)
			{
				val.m_Collider = transform.gameObject.AddComponent<Tcol>();
			}
			else
			{
				val.m_Collider = val.transform.CreateChild(val.name + "_Collider").gameObject.AddComponent<Tcol>();
			}
			val.Init(owner);
			return val;
		}
	}
}
