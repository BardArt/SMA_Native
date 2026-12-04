using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Geometry.Create
{
	[Serializable]
	public class GeometryGroupHistory
	{
		[SerializeField]
		private readonly List<List<Vector3>> history = new List<List<Vector3>>();

		[SerializeField]
		private int pointer;

		public bool IsUndo
		{
			get
			{
				if (history.Count > 0)
				{
					return pointer > 0;
				}
				return false;
			}
		}

		public bool IsRedo
		{
			get
			{
				if (history.Count > 1)
				{
					return pointer < history.Count - 1;
				}
				return false;
			}
		}

		public void Record(List<Vector3> list)
		{
			pointer = history.Count;
			history.Add(list.ToList());
			if (history.Count > 10)
			{
				history.RemoveAt(0);
			}
		}

		public List<Vector3> Undo()
		{
			if (pointer > 0)
			{
				pointer--;
			}
			return history[pointer].ToList();
		}

		public List<Vector3> Redo()
		{
			if (pointer < history.Count - 1)
			{
				pointer++;
			}
			return history[pointer].ToList();
		}

		public void Clear()
		{
			history.Clear();
			pointer = 0;
		}
	}
}
