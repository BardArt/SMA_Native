using UnityEngine;
using com.ootii.Collections;

namespace com.ootii.Actors.LifeCores
{
	public class DecalCore : MonoBehaviour, ILifeCore
	{
		protected GameObject mPrefab;

		public float _MaxAge = 5f;

		protected float mAge;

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

		public virtual float MaxAge
		{
			get
			{
				return _MaxAge;
			}
			set
			{
				_MaxAge = value;
			}
		}

		public virtual float Age
		{
			get
			{
				return mAge;
			}
			set
			{
				mAge = value;
			}
		}

		public virtual void Activate()
		{
			mAge = 0f;
			AudioSource component = base.gameObject.GetComponent<AudioSource>();
			if (component != null)
			{
				component.Play();
			}
		}

		public virtual void Update()
		{
			mAge += Time.deltaTime;
			if (mAge >= _MaxAge)
			{
				Release();
			}
		}

		public virtual void Release()
		{
			if (mPrefab != null)
			{
				GameObjectPool.Release(mPrefab, base.gameObject);
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}

		GameObject ILifeCore.gameObject => base.gameObject;
	}
}
