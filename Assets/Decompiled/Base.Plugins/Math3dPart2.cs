using UnityEngine;

public class Math3dPart2
{
	private static Transform m_tempChild;

	private static Transform m_tempParent;

	private static Vector3[] positionRegister;

	private static float[] posTimeRegister;

	private static int positionSamplesTaken;

	private static Quaternion[] rotationRegister;

	private static float[] rotTimeRegister;

	private static int rotationSamplesTaken;

	private static Transform tempChild
	{
		get
		{
			if ((object)m_tempChild == null)
			{
				m_tempChild = new GameObject("Math3d_TempChild").transform;
				m_tempChild.gameObject.hideFlags = HideFlags.HideAndDontSave;
				Object.DontDestroyOnLoad(m_tempChild.gameObject);
				m_tempChild.parent = tempParent;
			}
			return m_tempChild;
		}
	}

	private static Transform tempParent
	{
		get
		{
			if ((object)m_tempParent == null)
			{
				m_tempParent = new GameObject("Math3d_TempParent").transform;
				m_tempParent.gameObject.hideFlags = HideFlags.HideAndDontSave;
				Object.DontDestroyOnLoad(m_tempParent.gameObject);
			}
			return m_tempParent;
		}
	}

	public static void Init()
	{
	}

	public static void TransformWithParent(out Quaternion childRotation, out Vector3 childPosition, Quaternion parentRotation, Vector3 parentPosition, Quaternion startParentRotation, Vector3 startParentPosition, Quaternion startChildRotation, Vector3 startChildPosition)
	{
		childRotation = Quaternion.identity;
		childPosition = Vector3.zero;
		tempParent.rotation = startParentRotation;
		tempParent.position = startParentPosition;
		tempParent.localScale = Vector3.one;
		tempChild.rotation = startChildRotation;
		tempChild.position = startChildPosition;
		tempChild.localScale = Vector3.one;
		tempParent.rotation = parentRotation;
		tempParent.position = parentPosition;
		childRotation = tempChild.rotation;
		childPosition = tempChild.position;
	}

	public static bool LinearAcceleration(out Vector3 vector, Vector3 position, int samples)
	{
		Vector3 zero = Vector3.zero;
		vector = Vector3.zero;
		if (samples < 3)
		{
			samples = 3;
		}
		if (positionRegister == null)
		{
			positionRegister = new Vector3[samples];
			posTimeRegister = new float[samples];
		}
		for (int i = 0; i < positionRegister.Length - 1; i++)
		{
			positionRegister[i] = positionRegister[i + 1];
			posTimeRegister[i] = posTimeRegister[i + 1];
		}
		positionRegister[positionRegister.Length - 1] = position;
		posTimeRegister[posTimeRegister.Length - 1] = Time.time;
		positionSamplesTaken++;
		if (positionSamplesTaken >= samples)
		{
			for (int j = 0; j < positionRegister.Length - 2; j++)
			{
				Vector3 vector2 = positionRegister[j + 1] - positionRegister[j];
				float num = posTimeRegister[j + 1] - posTimeRegister[j];
				if (num == 0f)
				{
					return false;
				}
				Vector3 vector3 = vector2 / num;
				vector2 = positionRegister[j + 2] - positionRegister[j + 1];
				num = posTimeRegister[j + 2] - posTimeRegister[j + 1];
				if (num == 0f)
				{
					return false;
				}
				Vector3 vector4 = vector2 / num;
				zero += vector4 - vector3;
			}
			zero /= (float)(positionRegister.Length - 2);
			float num2 = posTimeRegister[posTimeRegister.Length - 1] - posTimeRegister[0];
			vector = zero / num2;
			return true;
		}
		return false;
	}

	public static bool AngularAcceleration(out Vector3 vector, Quaternion rotation, int samples)
	{
		Vector3 zero = Vector3.zero;
		vector = Vector3.zero;
		if (samples < 3)
		{
			samples = 3;
		}
		if (rotationRegister == null)
		{
			rotationRegister = new Quaternion[samples];
			rotTimeRegister = new float[samples];
		}
		for (int i = 0; i < rotationRegister.Length - 1; i++)
		{
			rotationRegister[i] = rotationRegister[i + 1];
			rotTimeRegister[i] = rotTimeRegister[i + 1];
		}
		rotationRegister[rotationRegister.Length - 1] = rotation;
		rotTimeRegister[rotTimeRegister.Length - 1] = Time.time;
		rotationSamplesTaken++;
		if (rotationSamplesTaken >= samples)
		{
			for (int j = 0; j < rotationRegister.Length - 2; j++)
			{
				Quaternion rotation2 = Math3d.SubtractRotation(rotationRegister[j + 1], rotationRegister[j]);
				float num = rotTimeRegister[j + 1] - rotTimeRegister[j];
				if (num == 0f)
				{
					return false;
				}
				Vector3 vector2 = Math3d.RotDiffToSpeedVec(rotation2, num);
				rotation2 = Math3d.SubtractRotation(rotationRegister[j + 2], rotationRegister[j + 1]);
				num = rotTimeRegister[j + 2] - rotTimeRegister[j + 1];
				if (num == 0f)
				{
					return false;
				}
				Vector3 vector3 = Math3d.RotDiffToSpeedVec(rotation2, num);
				zero += vector3 - vector2;
			}
			zero /= (float)(rotationRegister.Length - 2);
			float num2 = rotTimeRegister[rotTimeRegister.Length - 1] - rotTimeRegister[0];
			vector = zero / num2;
			return true;
		}
		return false;
	}
}
