namespace Battlehub.RTCommon
{
	public class LockObject
	{
		private bool m_positionX;

		private bool m_positionY;

		private bool m_positionZ;

		private bool m_rotationX;

		private bool m_rotationY;

		private bool m_rotationZ;

		private bool m_rotationFree;

		private bool m_rotationScreen;

		private bool m_scaleX;

		private bool m_scaleY;

		private bool m_scaleZ;

		private LockObject m_globalLock;

		public bool PositionX
		{
			get
			{
				if (!m_positionX)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_positionX;
				}
				return true;
			}
			set
			{
				m_positionX = value;
			}
		}

		public bool PositionY
		{
			get
			{
				if (!m_positionY)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_positionY;
				}
				return true;
			}
			set
			{
				m_positionY = value;
			}
		}

		public bool PositionZ
		{
			get
			{
				if (!m_positionZ)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_positionZ;
				}
				return true;
			}
			set
			{
				m_positionZ = value;
			}
		}

		public bool RotationX
		{
			get
			{
				if (!m_rotationX)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_rotationX;
				}
				return true;
			}
			set
			{
				m_rotationX = value;
			}
		}

		public bool RotationY
		{
			get
			{
				if (!m_rotationY)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_rotationY;
				}
				return true;
			}
			set
			{
				m_rotationY = value;
			}
		}

		public bool RotationZ
		{
			get
			{
				if (!m_rotationZ)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_rotationZ;
				}
				return true;
			}
			set
			{
				m_rotationZ = value;
			}
		}

		public bool RotationFree
		{
			get
			{
				if (!m_rotationFree)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_rotationFree;
				}
				return true;
			}
			set
			{
				m_rotationFree = value;
			}
		}

		public bool RotationScreen
		{
			get
			{
				if (!m_rotationScreen)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_rotationScreen;
				}
				return true;
			}
			set
			{
				m_rotationScreen = value;
			}
		}

		public bool ScaleX
		{
			get
			{
				if (!m_scaleX)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_scaleX;
				}
				return true;
			}
			set
			{
				m_scaleX = value;
			}
		}

		public bool ScaleY
		{
			get
			{
				if (!m_scaleY)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_scaleY;
				}
				return true;
			}
			set
			{
				m_scaleY = value;
			}
		}

		public bool ScaleZ
		{
			get
			{
				if (!m_scaleZ)
				{
					if (m_globalLock == null)
					{
						return false;
					}
					return m_globalLock.m_scaleZ;
				}
				return true;
			}
			set
			{
				m_scaleZ = value;
			}
		}

		public RuntimePivotMode? PivotMode { get; set; }

		public RuntimePivotRotation? PivotRotation { get; set; }

		public bool IsPositionLocked
		{
			get
			{
				if (PositionX && PositionY)
				{
					return PositionZ;
				}
				return false;
			}
		}

		public bool IsRotationLocked
		{
			get
			{
				if (RotationX && RotationY && RotationZ && RotationFree)
				{
					return RotationScreen;
				}
				return false;
			}
		}

		public bool IsScaleLocked
		{
			get
			{
				if (ScaleX && ScaleY)
				{
					return ScaleZ;
				}
				return false;
			}
		}

		public void SetGlobalLock(LockObject gLock)
		{
			if (gLock == null)
			{
				m_globalLock = new LockObject();
			}
			else
			{
				m_globalLock = gLock;
			}
		}
	}
}
