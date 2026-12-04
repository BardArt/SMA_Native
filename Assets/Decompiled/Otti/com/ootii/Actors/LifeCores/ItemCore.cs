using UnityEngine;
using com.ootii.Base;
using com.ootii.Items;

namespace com.ootii.Actors.LifeCores
{
	public class ItemCore : BaseMonoObject, IItemCore, IItem, IBaseObject, ILifeCore
	{
		protected GameObject mPrefab;

		protected GameObject mOwner;

		public Vector3 _LocalPosition = Vector3.zero;

		public Quaternion _LocalRotation = Quaternion.identity;

		public Vector3 _LocalRotationEuler = Vector3.zero;

		public GameObject Prefab
		{
			get
			{
				return mPrefab;
			}
			set
			{
				mPrefab = value;
			}
		}

		public virtual GameObject Owner
		{
			get
			{
				return mOwner;
			}
			set
			{
				mOwner = value;
			}
		}

		public virtual Vector3 LocalPosition
		{
			get
			{
				return _LocalPosition;
			}
			set
			{
				_LocalPosition = value;
			}
		}

		public virtual Quaternion LocalRotation
		{
			get
			{
				return _LocalRotation;
			}
			set
			{
				_LocalRotation = value;
				_LocalRotationEuler = _LocalRotation.eulerAngles;
			}
		}

		public virtual Vector3 LocalRotationEuler
		{
			get
			{
				return _LocalRotationEuler;
			}
			set
			{
				_LocalRotationEuler = value;
				_LocalRotation = Quaternion.Euler(_LocalRotationEuler);
			}
		}

		protected virtual void OnEnable()
		{
			if (_LocalRotationEuler.sqrMagnitude == 0f)
			{
				_LocalRotationEuler = _LocalRotation.eulerAngles;
			}
			else
			{
				_LocalRotation = Quaternion.Euler(_LocalRotationEuler);
			}
		}

		public virtual void OnEquipped()
		{
		}

		public virtual void OnStored()
		{
		}

		GameObject ILifeCore.gameObject => base.gameObject;
	}
}
