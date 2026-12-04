using UnityEngine;

namespace com.ootii.Input
{
	[AddComponentMenu("ootii/Input Sources/Unity Input Source")]
	public class UnityInputSource : MonoBehaviour, IInputSource
	{
		public float emulatedXMovement;

		public float emulatedYMovement;

		public bool emulatedIsGoingFaster;

		public float ViewXMod = 1f;

		public float ViewYMod = 1f;

		protected bool _IsEnabled = true;

		protected bool _IsMovementEnabled = true;

		protected bool _IsViewEnabled = true;

		public bool _IsXboxControllerEnabled;

		public int _ViewActivator = 2;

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

		public virtual bool IsMovementEnabled
		{
			get
			{
				return _IsMovementEnabled;
			}
			set
			{
				_IsMovementEnabled = value;
			}
		}

		public virtual bool IsViewEnabled
		{
			get
			{
				return _IsViewEnabled;
			}
			set
			{
				_IsViewEnabled = value;
			}
		}

		public virtual bool IsXboxControllerEnabled => _IsXboxControllerEnabled;

		public virtual float InputFromCameraAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual float InputFromAvatarAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual float MovementX
		{
			get
			{
				float num = emulatedXMovement;
				if (!_IsEnabled || !_IsMovementEnabled)
				{
					return num;
				}
				if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow))
				{
					num += 1f;
					Mathf.Clamp(num, -1f, 1f);
				}
				if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow))
				{
					num -= 1f;
					Mathf.Clamp(num, -1f, 1f);
				}
				if (_IsXboxControllerEnabled && num == 0f)
				{
					try
					{
						num = UnityEngine.Input.GetAxis("WXLeftStickX");
					}
					catch
					{
					}
				}
				return num;
			}
		}

		public virtual float MovementY
		{
			get
			{
				float num = emulatedYMovement;
				if (!_IsEnabled || !_IsMovementEnabled)
				{
					return num;
				}
				if (UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.UpArrow))
				{
					num += 1f;
					Mathf.Clamp(num, -1f, 1f);
				}
				if (UnityEngine.Input.GetKey(KeyCode.S) || UnityEngine.Input.GetKey(KeyCode.DownArrow))
				{
					num -= 1f;
					Mathf.Clamp(num, -1f, 1f);
				}
				if (_IsXboxControllerEnabled && num == 0f)
				{
					try
					{
						num = UnityEngine.Input.GetAxis("WXLeftStickY");
					}
					catch
					{
					}
				}
				return num;
			}
		}

		public virtual bool IsGoingFaster
		{
			get
			{
				bool flag = emulatedIsGoingFaster;
				if (!_IsEnabled || !_IsMovementEnabled)
				{
					return flag;
				}
				try
				{
					return flag || UnityEngine.Input.GetButton("GoFaster");
				}
				catch
				{
					return false;
				}
			}
		}

		public virtual float MovementSqr
		{
			get
			{
				if (!_IsEnabled || !_IsMovementEnabled)
				{
					return 0f;
				}
				float movementX = MovementX;
				float movementY = MovementY;
				return movementX * movementX + movementY * movementY;
			}
		}

		public virtual float ViewX
		{
			get
			{
				if (!_IsEnabled || !_IsViewEnabled)
				{
					return 0f;
				}
				float num = UnityEngine.Input.GetAxis("Mouse X") * ViewXMod;
				if (_IsXboxControllerEnabled && num == 0f)
				{
					num = UnityEngine.Input.GetAxis("WXRightStickX") * (Time.deltaTime / 0.01666f);
				}
				return num;
			}
		}

		public virtual float ViewY
		{
			get
			{
				if (!_IsEnabled || !_IsViewEnabled)
				{
					return 0f;
				}
				float num = UnityEngine.Input.GetAxis("Mouse Y") * ViewYMod;
				if (_IsXboxControllerEnabled && num == 0f)
				{
					num = UnityEngine.Input.GetAxis("WXRightStickY") * (Time.deltaTime / 0.01666f);
				}
				return num;
			}
		}

		public virtual bool IsViewingActivated
		{
			get
			{
				if (!_IsEnabled || !_IsViewEnabled)
				{
					return false;
				}
				bool flag = false;
				if (_IsXboxControllerEnabled)
				{
					flag = UnityEngine.Input.GetAxis("WXRightStickX") != 0f;
					if (!flag)
					{
						flag = UnityEngine.Input.GetAxis("WXRightStickY") != 0f;
					}
				}
				if (!flag)
				{
					if (_ViewActivator == 0)
					{
						flag = true;
					}
					else if (_ViewActivator == 1)
					{
						flag = UnityEngine.Input.GetMouseButton(0);
					}
					else if (_ViewActivator == 2)
					{
						flag = UnityEngine.Input.GetMouseButton(1);
					}
					else if (_ViewActivator == 3)
					{
						flag = UnityEngine.Input.GetMouseButton(0);
						if (!flag)
						{
							flag = UnityEngine.Input.GetMouseButton(1);
						}
					}
					else if (_ViewActivator == 4)
					{
						flag = UnityEngine.Input.GetMouseButton(2);
					}
				}
				return flag;
			}
		}

		public int ViewActivator
		{
			get
			{
				return _ViewActivator;
			}
			set
			{
				_ViewActivator = value;
			}
		}

		private void Start()
		{
			Debug.LogError("Esto esta obsoleto");
		}

		public virtual bool IsJustPressed(KeyCode rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return UnityEngine.Input.GetKeyDown(rKey);
		}

		public virtual bool IsJustPressed(int rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return UnityEngine.Input.GetKeyDown((KeyCode)rKey);
		}

		public virtual bool IsJustPressed(string rAction)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			try
			{
				return UnityEngine.Input.GetButtonDown(rAction);
			}
			catch
			{
				return false;
			}
		}

		public virtual bool IsPressed(KeyCode rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return UnityEngine.Input.GetKey(rKey);
		}

		public virtual bool IsPressed(int rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return UnityEngine.Input.GetKey((KeyCode)rKey);
		}

		public virtual bool IsPressed(string rAction)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			try
			{
				bool flag = UnityEngine.Input.GetButton(rAction);
				if (!flag)
				{
					flag = UnityEngine.Input.GetAxis(rAction) != 0f;
				}
				return flag;
			}
			catch
			{
				return false;
			}
		}

		public virtual bool IsJustReleased(KeyCode rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return UnityEngine.Input.GetKeyUp(rKey);
		}

		public virtual bool IsJustReleased(int rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return UnityEngine.Input.GetKeyUp((KeyCode)rKey);
		}

		public virtual bool IsJustReleased(string rAction)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			try
			{
				return UnityEngine.Input.GetButtonUp(rAction);
			}
			catch
			{
				return false;
			}
		}

		public virtual bool IsReleased(KeyCode rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return !UnityEngine.Input.GetKey(rKey);
		}

		public virtual bool IsReleased(int rKey)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			return !UnityEngine.Input.GetKey((KeyCode)rKey);
		}

		public virtual bool IsReleased(string rAction)
		{
			if (!_IsEnabled || !_IsMovementEnabled)
			{
				return false;
			}
			try
			{
				bool flag = UnityEngine.Input.GetButton(rAction);
				if (!flag)
				{
					flag = UnityEngine.Input.GetAxis(rAction) != 0f;
				}
				return !flag;
			}
			catch
			{
				return false;
			}
		}

		public virtual float GetValue(int rKey)
		{
			return 0f;
		}

		public virtual float GetValue(string rAction)
		{
			try
			{
				return UnityEngine.Input.GetAxis(rAction);
			}
			catch
			{
				return 0f;
			}
		}
	}
}
