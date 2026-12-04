using UnityEngine;

namespace com.ootii.Graphics.UI
{
	public class Crosshair : MonoBehaviour
	{
		private static Crosshair mInstance;

		public bool _IsEnabled;

		public bool _IsCursorEnabled = true;

		public Texture2D _Texture;

		public float _Width = 32f;

		public float _Height = 32f;

		private Rect mPosition;

		public static Crosshair Instance => mInstance;

		public bool IsEnabled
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

		public bool IsCursorEnabled
		{
			get
			{
				return _IsCursorEnabled;
			}
			set
			{
				_IsCursorEnabled = value;
				Cursor.lockState = ((!_IsCursorEnabled) ? CursorLockMode.Locked : CursorLockMode.None);
				Cursor.visible = _IsCursorEnabled;
			}
		}

		public Texture2D Texture
		{
			get
			{
				return _Texture;
			}
			set
			{
				_Texture = value;
				if (_Texture != null)
				{
					if (_Width == 0f)
					{
						_Width = _Texture.width;
					}
					if (_Height == 0f)
					{
						_Height = _Texture.height;
					}
					mPosition = new Rect(((float)Screen.width - _Width) / 2f, ((float)Screen.height - _Height) / 2f, _Width, _Height);
				}
			}
		}

		public float Width
		{
			get
			{
				return _Width;
			}
			set
			{
				_Width = value;
				Texture = _Texture;
			}
		}

		public float Height
		{
			get
			{
				return _Height;
			}
			set
			{
				_Height = value;
				Texture = _Texture;
			}
		}

		private void Start()
		{
			if (Instance == null)
			{
				mInstance = this;
			}
			if (_Texture != null)
			{
				Texture = _Texture;
			}
			IsCursorEnabled = _IsCursorEnabled;
		}

		private void OnGUI()
		{
			if (_IsEnabled && _Texture != null)
			{
				GUI.DrawTexture(mPosition, _Texture);
			}
		}
	}
}
