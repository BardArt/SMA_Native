using UnityEngine;
using com.ootii.Collections;

namespace com.ootii.Actors.LifeCores
{
	public class SpawnParticles : ActorCoreEffect
	{
		protected ParticleCore mParticleCore;

		private static ObjectPool<SpawnParticles> sPool = new ObjectPool<SpawnParticles>(5, 5);

		public override float Age
		{
			get
			{
				return mAge;
			}
			set
			{
				mAge = value;
				if (mParticleCore != null)
				{
					mParticleCore.Age = value;
				}
			}
		}

		public override float MaxAge
		{
			get
			{
				return _MaxAge;
			}
			set
			{
				_MaxAge = value;
				if (mParticleCore != null)
				{
					mParticleCore.MaxAge = value;
				}
			}
		}

		public SpawnParticles()
		{
		}

		public SpawnParticles(ActorCore rActorCore)
			: base(rActorCore)
		{
			mActorCore = rActorCore;
		}

		public virtual void Activate(float rMaxAge, GameObject rPrefab, Transform rParent = null)
		{
			if (rPrefab == null)
			{
				return;
			}
			GameObject gameObject = Object.Instantiate(rPrefab);
			if (gameObject != null)
			{
				mParticleCore = gameObject.GetComponent<ParticleCore>();
				if (mParticleCore != null)
				{
					gameObject.transform.parent = ((rParent != null) ? rParent : mActorCore.Transform);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localRotation = Quaternion.identity;
					mParticleCore.Age = 0f;
					mParticleCore.MaxAge = rMaxAge;
					mParticleCore.Prefab = rPrefab;
					mParticleCore.OnReleasedEvent = OnParticleCoreReleased;
					mParticleCore.Play();
					base.Activate(0f, rMaxAge);
				}
				else
				{
					Object.Destroy(gameObject);
				}
			}
		}

		public override void Deactivate()
		{
			if (mParticleCore == null)
			{
				base.Deactivate();
			}
			else
			{
				mParticleCore.Stop();
			}
		}

		public override bool Update()
		{
			if (mParticleCore == null)
			{
				return false;
			}
			return true;
		}

		private void OnParticleCoreReleased(ILifeCore rCore, object rUserData = null)
		{
			if (mParticleCore != null)
			{
				mParticleCore.OnReleasedEvent = null;
				mParticleCore = null;
			}
			base.Deactivate();
		}

		public override void Release()
		{
			Release(this);
		}

		public static SpawnParticles Allocate()
		{
			return sPool.Allocate();
		}

		public static void Release(SpawnParticles rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				sPool.Release(rInstance);
			}
		}
	}
}
