using UnityEngine;

namespace com.ootii.Graphics.UI
{
	public class CrosshairFillCircle : MonoBehaviour
	{
		private static CrosshairFillCircle mInstance;

		public bool _IsEnabled;

		protected float mFillPercent;

		public Texture2D _BGTexture;

		public Texture2D _FillTexture;

		public float _Width = 32f;

		public float _Height = 32f;

		private Rect mScreenRect;

		private Material mClearMaterial;

		private Material mBlitMaterial;

		private RenderTexture mRenderTexture;

		public static CrosshairFillCircle Instance
		{
			get
			{
				return mInstance;
			}
			set
			{
				mInstance = value;
			}
		}

		public virtual bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public virtual float FillPercent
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

		public virtual Texture2D BGTexture
		{
			get
			{
				return _BGTexture;
			}
			set
			{
				_BGTexture = value;
			}
		}

		public virtual Texture2D FillTexture
		{
			get
			{
				return _FillTexture;
			}
			set
			{
				_FillTexture = value;
			}
		}

		public virtual float Width
		{
			get
			{
				return _Width;
			}
			set
			{
				_Width = value;
			}
		}

		public virtual float Height
		{
			get
			{
				return _Height;
			}
			set
			{
				_Height = value;
			}
		}

		private void Start()
		{
			if (Instance == null)
			{
				mInstance = this;
			}
			if (_FillTexture != null)
			{
				FillTexture = _FillTexture;
			}
			if (_BGTexture != null)
			{
				BGTexture = _BGTexture;
			}
			CreateTexture(0f);
		}

		private void OnGUI()
		{
			if (_IsEnabled && !(mRenderTexture == null))
			{
				mScreenRect.x = ((float)Screen.width - _Width) / 2f;
				mScreenRect.y = ((float)Screen.height - _Height) / 2f;
				mScreenRect.width = _Width;
				mScreenRect.height = _Height;
				GUI.DrawTexture(mScreenRect, mRenderTexture);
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
				}
				UnityEngine.Graphics.Blit(_BGTexture, mRenderTexture, mClearMaterial, 0);
				mBlitMaterial.SetFloat("_Angle", Mathf.Lerp(-3.1416f, 3.1416f, rPercent));
				mBlitMaterial.SetTexture("_FillTex", _FillTexture);
				UnityEngine.Graphics.Blit(_BGTexture, mRenderTexture, mBlitMaterial, 0);
			}
		}
	}
}
