using UnityEngine;

namespace Battlehub.RTCommon
{
	public interface IInput
	{
		bool IsAnyKeyDown();

		float GetAxis(InputAxis axis);

		bool GetKeyDown(KeyCode key);

		bool GetKeyUp(KeyCode key);

		bool GetKey(KeyCode key);

		Vector3 GetPointerXY(int pointer);

		bool GetPointerDown(int button);

		bool GetPointerUp(int button);

		bool GetPointer(int button);
	}
}
