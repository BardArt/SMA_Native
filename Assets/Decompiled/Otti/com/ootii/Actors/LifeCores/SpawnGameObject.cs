using System;
using UnityEngine;
using com.ootii.Collections;
using com.ootii.Geometry;

namespace com.ootii.Actors.LifeCores
{
	public class SpawnGameObject : ActorCoreEffect
	{
		public bool _ParentToTarget = true;

		protected Transform mTarget;

		public int _BoneIndex;

		public string _BoneName = "";

		public Vector3 _LocalPosition = Vector3.zero;

		public GameObject _Prefab;

		protected GameObject mInstance;

		private static ObjectPool<SpawnGameObject> sPool = new ObjectPool<SpawnGameObject>(5, 5);

		public bool ParentToTarget
		{
			get
			{
				return _ParentToTarget;
			}
			set
			{
				_ParentToTarget = value;
			}
		}

		public Transform Target
		{
			get
			{
				return mTarget;
			}
			set
			{
				mTarget = null;
			}
		}

		public int BoneIndex
		{
			get
			{
				return _BoneIndex;
			}
			set
			{
				_BoneIndex = value;
			}
		}

		public string BoneName
		{
			get
			{
				return _BoneName;
			}
			set
			{
				_BoneName = value;
			}
		}

		public Vector3 LocalPosition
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

		public virtual GameObject Prefab
		{
			get
			{
				return _Prefab;
			}
			set
			{
				_Prefab = value;
			}
		}

		public GameObject Instance => mInstance;

		public SpawnGameObject()
		{
		}

		public SpawnGameObject(ActorCore rActorCore)
			: base(rActorCore)
		{
			mActorCore = rActorCore;
		}

		public virtual void Activate(float rMaxAge, GameObject rPrefab)
		{
			if (_Prefab != null)
			{
				mInstance = UnityEngine.Object.Instantiate(_Prefab);
				if (mInstance != null)
				{
					if (ParentToTarget)
					{
						if (mTarget == null)
						{
							mTarget = mActorCore.Transform;
						}
						Transform transform = ((mTarget != null) ? mTarget.transform : null);
						if (_BoneIndex == 1 && _BoneName.Length > 0)
						{
							Transform transform2 = transform.FindTransform(_BoneName);
							if (transform2 != null)
							{
								transform = transform2;
							}
						}
						else if (_BoneIndex > 1 && _BoneName.Length > 0)
						{
							try
							{
								HumanBodyBones rBone = (HumanBodyBones)Enum.Parse(typeof(HumanBodyBones), _BoneName, ignoreCase: true);
								Transform transform3 = transform.FindTransform(rBone);
								if (transform3 != null)
								{
									transform = transform3;
								}
							}
							catch
							{
							}
						}
						mInstance.transform.parent = transform;
					}
					mInstance.transform.localPosition = _LocalPosition;
					mInstance.SetActive(value: true);
				}
			}
			base.Activate(0f, rMaxAge);
		}

		public override void Deactivate()
		{
			if (mInstance != null)
			{
				UnityEngine.Object.Destroy(mInstance);
				mInstance = null;
			}
			base.Deactivate();
		}

		public override void TriggerEffect()
		{
			base.TriggerEffect();
		}

		public override void Release()
		{
			_Prefab = null;
			Release(this);
		}

		public static SpawnGameObject Allocate()
		{
			return sPool.Allocate();
		}

		public static void Release(SpawnGameObject rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				sPool.Release(rInstance);
			}
		}
	}
}
