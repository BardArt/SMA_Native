using System;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Actors.Attributes;
using com.ootii.Geometry;

namespace com.ootii.Graphics.UI
{
	public class Reticle : MonoBehaviour, IReticle
	{
		public static bool DefaultIsVisible;

		public static IReticle Instance;

		public bool _IsVisible = true;

		public Vector2 _Size = new Vector2(32f, 32f);

		public Vector2 _Offset = new Vector2(0f, 0f);

		protected float mFillPercent;

		public Texture2D _BGTexture;

		public Texture2D _FillTexture;

		public Transform _RaycastRoot;

		protected Rect mScreenRect;

		protected Material mClearMaterial;

		protected Material mBlitMaterial;

		protected RenderTexture mRenderTexture;

		public bool IsVisible
		{
			get
			{
				return _IsVisible;
			}
			set
			{
				_IsVisible = value;
			}
		}

		public Vector2 Size
		{
			get
			{
				return _Size;
			}
			set
			{
				_Size = value;
			}
		}

		public Vector2 Offset
		{
			get
			{
				return _Offset;
			}
			set
			{
				_Offset = value;
			}
		}

		public float FillPercent
		{
			get
			{
				return mFillPercent;
			}
			set
			{
				if (value != mFillPercent)
				{
					CreateTexture(value);
					mFillPercent = value;
				}
			}
		}

		public Texture2D BGTexture
		{
			get
			{
				return _BGTexture;
			}
			set
			{
				_BGTexture = value;
				if (Application.isPlaying)
				{
					CreateTexture(mFillPercent);
				}
			}
		}

		public Texture2D FillTexture
		{
			get
			{
				return _FillTexture;
			}
			set
			{
				_FillTexture = value;
				if (Application.isPlaying)
				{
					CreateTexture(mFillPercent);
				}
			}
		}

		public virtual Transform RaycastRoot
		{
			get
			{
				return _RaycastRoot;
			}
			set
			{
				_RaycastRoot = value;
			}
		}

		private void Start()
		{
			if (Instance == null)
			{
				DefaultIsVisible = IsVisible;
				Instance = this;
			}
			if (RaycastRoot == null && Camera.main != null)
			{
				RaycastRoot = Camera.main.transform;
			}
			if (_FillTexture != null)
			{
				FillTexture = _FillTexture;
			}
			if (_BGTexture != null)
			{
				BGTexture = _BGTexture;
			}
			FillPercent = 1f;
			FillPercent = 0f;
		}

		public virtual bool FindTarget(out RaycastHit rHitInfo, float rMinDistance, float rMaxDistance, float rRadius, int rLayerMask = -1, string rTags = "", Transform rIgnore = null, List<Transform> rIgnoreList = null)
		{
			bool result = false;
			rHitInfo = RaycastExt.EmptyHitInfo;
			RaycastHit[] rHitInfos;
			int num = RaycastAll(out rHitInfos, rMinDistance, rMaxDistance, rRadius, rLayerMask, rIgnore, rIgnoreList);
			if (num > 0)
			{
				if (rTags == null || rTags.Length == 0)
				{
					result = true;
					rHitInfo = rHitInfos[0];
				}
				else
				{
					for (int i = 0; i < num; i++)
					{
						IAttributeSource component = rHitInfos[i].collider.gameObject.GetComponent<IAttributeSource>();
						if (component != null && component.AttributesExist(rTags, rRequireAll: false))
						{
							result = true;
							rHitInfo = rHitInfos[i];
							break;
						}
					}
				}
			}
			return result;
		}

		public virtual int RaycastAll(out RaycastHit[] rHitInfos, float rMinDistance, float rMaxDistance, float rRadius, int rLayerMask = -1, Transform rIgnore = null, List<Transform> rIgnoreList = null)
		{
			if (RaycastRoot == null && Camera.main != null)
			{
				RaycastRoot = Camera.main.transform;
			}
			Transform transform = ((RaycastRoot != null) ? RaycastRoot : null);
			if (transform == null)
			{
				transform = base.transform;
			}
			Vector3 rRayStart = transform.position + transform.forward * rMinDistance;
			Vector3 forward = transform.forward;
			int num = 0;
			num = ((!(rRadius <= 0f)) ? RaycastExt.SafeSphereCastAll(rRayStart, forward, rRadius, out rHitInfos, rMaxDistance - rMinDistance, rLayerMask, rIgnore, rIgnoreList) : RaycastExt.SafeRaycastAll(rRayStart, forward, out rHitInfos, rMaxDistance - rMinDistance, rLayerMask, rIgnore, rIgnoreList));
			if (num > 1)
			{
				Array.Sort(rHitInfos, 0, num, RaycastExt.HitDistanceComparer);
			}
			return num;
		}

		public virtual bool Raycast(out RaycastHit rHitInfo, float rMinDistance, float rMaxDistance, float rRadius, int rLayerMask = -1, Transform rIgnore = null)
		{
			if (RaycastRoot == null && Camera.main != null)
			{
				RaycastRoot = Camera.main.transform;
			}
			Transform transform = ((RaycastRoot != null) ? RaycastRoot : null);
			if (transform == null)
			{
				transform = base.transform;
			}
			Vector3 rRayStart = transform.position + transform.forward * rMinDistance;
			Vector3 forward = transform.forward;
			rHitInfo = RaycastExt.EmptyHitInfo;
			if (rRadius > 0f && RaycastExt.SafeSphereCast(rRayStart, forward, rRadius, out rHitInfo, rMaxDistance - rMinDistance, rLayerMask, rIgnore))
			{
				return true;
			}
			if (RaycastExt.SafeRaycast(rRayStart, forward, out rHitInfo, rMaxDistance, rLayerMask, rIgnore))
			{
				return true;
			}
			return false;
		}

		protected virtual void OnGUI()
		{
			if (_IsVisible)
			{
				Texture texture = mRenderTexture;
				if (!(texture == null))
				{
					mScreenRect.x = ((float)Screen.width - _Size.x) / 2f + _Offset.x;
					mScreenRect.y = ((float)Screen.height - _Size.y) / 2f + _Offset.y;
					mScreenRect.width = _Size.x;
					mScreenRect.height = _Size.y;
					GUI.DrawTexture(mScreenRect, texture);
				}
			}
		}

		protected virtual void CreateTexture(float rPercent)
		{
			if (!(_BGTexture == null))
			{
				if (mClearMaterial == null)
				{
					mClearMaterial = new Material(Shader.Find("Hidden/ClearBlit"));
				}
				if (mBlitMaterial == null)
				{
					mBlitMaterial = new Material(Shader.Find("Hidden/RadialBlit"));
				}
				if (mRenderTexture == null)
				{
					mRenderTexture = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
					mRenderTexture.wrapMode = TextureWrapMode.Clamp;
					mRenderTexture.filterMode = FilterMode.Trilinear;
					mRenderTexture.anisoLevel = 2;
					mRenderTexture.antiAliasing = 4;
				}
				UnityEngine.Graphics.Blit(_BGTexture, mRenderTexture, mClearMaterial, 0);
				mBlitMaterial.SetFloat("_Angle", Mathf.Lerp(-3.1416f, 3.1416f, rPercent));
				mBlitMaterial.SetTexture("_FillTex", _FillTexture);
				UnityEngine.Graphics.Blit(_BGTexture, mRenderTexture, mBlitMaterial, 0);
			}
		}
	}
}
