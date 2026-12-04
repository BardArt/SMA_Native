using System;
using UnityEngine;

namespace com.ootii.Actors
{
	[Serializable]
	public class BaseSystemController : MonoBehaviour
	{
		private Animator m_animator;

		private bool m_stared;

		private bool m_awaked;

		[NonSerialized]
		public Transform _Transform;

		public bool _IsInternalUpdateEnabled = true;

		public bool _IsFixedUpdateEnabled;

		public float _FixedUpdateFPS = 60f;

		[NonSerialized]
		public float _DeltaTime;

		protected float mFixedUpdateFrameTime = 1f / 60f;

		protected bool mIsFirstUpdate = true;

		protected int mUpdateCount;

		protected int mUpdateIndex = 1;

		protected float mFixedElapsedTime;

		protected float mEditorLastTime;

		protected float mEditorDeltaTime;

		public Transform Transform => _Transform;

		public bool IsInternalUpdateEnabled
		{
			get
			{
				return _IsInternalUpdateEnabled;
			}
			set
			{
				_IsInternalUpdateEnabled = value;
			}
		}

		public virtual bool IsFixedUpdateEnabled
		{
			get
			{
				return _IsFixedUpdateEnabled;
			}
			set
			{
				_IsFixedUpdateEnabled = value;
			}
		}

		public virtual float FixedUpdateFPS
		{
			get
			{
				return _FixedUpdateFPS;
			}
			set
			{
				_FixedUpdateFPS = value;
				mFixedUpdateFrameTime = 1f / _FixedUpdateFPS;
			}
		}

		public float DeltaTime => _DeltaTime;

		private void Awake()
		{
			if (!m_awaked)
			{
				m_animator = GetComponentInChildren<Animator>();
				if (GetComponent<ITValleActorControllerUpdater>() == null)
				{
					base.gameObject.AddComponent<DefaultActorControllerUpdater>();
				}
				Awake_();
				m_awaked = true;
			}
		}

		public void DoStart()
		{
			if (!m_awaked)
			{
				Awake();
			}
			if (!m_stared)
			{
				if (m_animator != null)
				{
					m_animator.enabled = true;
				}
				Start();
				m_stared = true;
			}
		}

		protected virtual void Start()
		{
		}

		public void FixedUpdateActor()
		{
			FixedUpdate_();
		}

		public void UpdateActor()
		{
			Update_();
		}

		public void LateUpdateActor()
		{
			LateUpdate_();
		}

		protected virtual void Awake_()
		{
			mFixedUpdateFrameTime = 1f / _FixedUpdateFPS;
			_Transform = base.gameObject.transform;
		}

		protected virtual void FixedUpdate_()
		{
		}

		protected virtual void Update_()
		{
			if (!_IsInternalUpdateEnabled)
			{
				return;
			}
			float num = Time.realtimeSinceStartup;
			mEditorDeltaTime = num - mEditorLastTime;
			mEditorLastTime = num;
			mUpdateCount = 0;
			_DeltaTime = Time.deltaTime;
			if (_DeltaTime > 0.2f)
			{
				_DeltaTime = 1f / _FixedUpdateFPS;
			}
			if (!_IsFixedUpdateEnabled || _FixedUpdateFPS <= 0f)
			{
				mUpdateCount = 1;
			}
			else
			{
				_DeltaTime = mFixedUpdateFrameTime * Time.timeScale;
				if (Mathf.Abs(_DeltaTime - Time.deltaTime) < mFixedUpdateFrameTime * 0.0016f)
				{
					mUpdateCount = 1;
				}
				else
				{
					mFixedElapsedTime += mEditorDeltaTime;
					while (mFixedElapsedTime >= mFixedUpdateFrameTime)
					{
						mUpdateCount++;
						mFixedElapsedTime -= mFixedUpdateFrameTime;
						if (mUpdateCount >= 5)
						{
							mFixedElapsedTime = 0f;
							break;
						}
					}
				}
			}
			if (mUpdateCount > 0)
			{
				bool flag = mIsFirstUpdate;
				for (mUpdateIndex = 1; mUpdateIndex <= mUpdateCount; mUpdateIndex++)
				{
					ControllerUpdate(_DeltaTime, mUpdateIndex);
					mIsFirstUpdate = false;
				}
				mIsFirstUpdate = flag;
			}
			else
			{
				mUpdateIndex = 0;
				ControllerUpdate(_DeltaTime, mUpdateIndex);
			}
			mUpdateIndex = 1;
		}

		protected virtual void LateUpdate_()
		{
			if (!_IsInternalUpdateEnabled)
			{
				return;
			}
			if (mUpdateCount > 0)
			{
				for (mUpdateIndex = 1; mUpdateIndex <= mUpdateCount; mUpdateIndex++)
				{
					ControllerLateUpdate(_DeltaTime, mUpdateIndex);
					mIsFirstUpdate = false;
				}
			}
			else
			{
				mUpdateIndex = 0;
				ControllerLateUpdate(_DeltaTime, mUpdateIndex);
			}
			mUpdateIndex = 1;
		}

		public virtual void ControllerUpdate(float rDeltaTime, int rUpdateIndex)
		{
		}

		public virtual void ControllerLateUpdate(float rDeltaTime, int rUpdateIndex)
		{
		}
	}
}
