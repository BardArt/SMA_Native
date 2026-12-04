using UnityEngine;

namespace Battlehub.RTCommon
{
	public class InputLow : IInput
	{
		public virtual bool IsAnyKeyDown()
		{
			return Input.anyKeyDown;
		}

		public virtual bool GetKeyDown(KeyCode key)
		{
			return Input.GetKeyDown(key);
		}

		public virtual bool GetKeyUp(KeyCode key)
		{
			return Input.GetKeyUp(key);
		}

		public virtual bool GetKey(KeyCode key)
		{
			return Input.GetKey(key);
		}

		public virtual float GetAxis(InputAxis axis)
		{
			return axis switch
			{
				InputAxis.X => Input.GetAxis("Mouse X"), 
				InputAxis.Y => Input.GetAxis("Mouse Y"), 
				InputAxis.Z => Input.GetAxis("Mouse ScrollWheel"), 
				InputAxis.Horizontal => Input.GetAxis("Horizontal"), 
				InputAxis.Vertical => Input.GetAxis("Vertical"), 
				_ => 0f, 
			};
		}

		public virtual Vector3 GetPointerXY(int pointer)
		{
			if (pointer == 0)
			{
				return Input.mousePosition;
			}
			return Input.GetTouch(pointer).position;
		}

		public virtual bool GetPointerDown(int index)
		{
			return Input.GetMouseButtonDown(index);
		}

		public virtual bool GetPointerUp(int index)
		{
			return Input.GetMouseButtonUp(index);
		}

		public virtual bool GetPointer(int index)
		{
			return Input.GetMouseButton(index);
		}
	}
}
