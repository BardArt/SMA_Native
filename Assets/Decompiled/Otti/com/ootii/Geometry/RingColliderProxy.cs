using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Geometry
{
	public class RingColliderProxy : ColliderProxy
	{
		public int _Segments = 16;

		public float _Thickness = 0.5f;

		public Vector3 _Normal = Vector3.up;

		public Vector3 _Forward = Vector3.forward;

		public float _Speed;

		protected float mSegmentAngle;

		protected bool mEnable = true;

		protected bool mIsUpdating = true;

		protected float mElapsedAngle;

		protected List<Collider> mColliders = new List<Collider>();

		public int Segments
		{
			get
			{
				return _Segments;
			}
			set
			{
				_Segments = value;
			}
		}

		public float Thickness
		{
			get
			{
				return _Thickness;
			}
			set
			{
				_Thickness = value;
			}
		}

		public Vector3 Normal
		{
			get
			{
				return _Normal;
			}
			set
			{
				_Normal = value;
			}
		}

		public Vector3 Forward
		{
			get
			{
				return _Forward;
			}
			set
			{
				_Forward = value;
			}
		}

		public float Speed
		{
			get
			{
				return _Speed;
			}
			set
			{
				_Speed = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		protected void Start()
		{
			mSegmentAngle = 360f / (float)_Segments;
			Vector3 lossyScale = base.gameObject.transform.lossyScale;
			float x = 1.1f * (mSegmentAngle * (MathF.PI / 180f));
			float z = _Thickness / lossyScale.x;
			Vector3 vector = _Forward;
			Quaternion quaternion = Quaternion.AngleAxis(mSegmentAngle, _Normal);
			GameObject gameObject = new GameObject("collider", typeof(BoxCollider), typeof(ColliderProxy));
			BoxCollider component = gameObject.GetComponent<BoxCollider>();
			component.enabled = _Speed == 0f;
			component.isTrigger = true;
			gameObject.GetComponent<ColliderProxy>().Target = _Target;
			GameObject gameObject2 = gameObject;
			for (int i = 0; i < _Segments; i++)
			{
				vector = quaternion * vector;
				if (gameObject2 == null)
				{
					gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				}
				gameObject2.transform.parent = base.transform;
				gameObject2.transform.localScale = new Vector3(x, 1f, z);
				gameObject2.transform.localPosition = vector;
				gameObject2.transform.forward = (gameObject2.transform.position - base.gameObject.transform.position).normalized;
				mColliders.Add(gameObject2.GetComponent<BoxCollider>());
				gameObject2 = null;
			}
			mEnable = true;
			mIsUpdating = _Speed != 0f;
		}

		public override void Reset()
		{
			EnableColliders(rEnable: false);
			EnableColliders(rEnable: true, _Speed);
		}

		public override void EnableColliders(bool rEnable, float rSpeed = 0f)
		{
			if (rSpeed == 0f)
			{
				for (int i = 0; i < mColliders.Count; i++)
				{
					mColliders[i].enabled = rEnable;
				}
				mIsUpdating = false;
			}
			else
			{
				_Speed = rSpeed;
				mEnable = rEnable;
				mIsUpdating = true;
				mElapsedAngle = 0f;
			}
		}

		protected void Update()
		{
			if (!mIsUpdating)
			{
				return;
			}
			float num = Mathf.Sign(_Speed);
			float num2 = Mathf.Abs(_Speed);
			mElapsedAngle += num2 * Time.deltaTime;
			if (num > 0f)
			{
				float num3 = Mathf.Floor(mElapsedAngle / mSegmentAngle);
				for (int i = 0; (float)i <= num3 && i < mColliders.Count; i++)
				{
					if (mColliders[i].enabled != mEnable)
					{
						mColliders[i].enabled = mEnable;
					}
				}
				if (num3 >= (float)mColliders.Count)
				{
					mIsUpdating = false;
				}
			}
			else if (num < 0f)
			{
				float num4 = Mathf.Floor((360f - mElapsedAngle) / mSegmentAngle);
				for (int j = (int)num4; j < mColliders.Count; j++)
				{
					if (mColliders[j].enabled != mEnable)
					{
						mColliders[j].enabled = mEnable;
					}
				}
				if (num4 <= 0f)
				{
					mIsUpdating = false;
				}
			}
			else
			{
				mIsUpdating = false;
			}
		}
	}
}
