using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.TavoBehaviours.IKs
{
	public class FixChainRotationSimple : AplicableCustomMonobehaviour
	{
		public bool fixZRotation = true;

		public bool fixYRotation = true;

		public bool fixXRotation;

		[SerializeField]
		private List<Transform> m_chain = new List<Transform>();

		public void Fix()
		{
			if (m_chain.Count == 0)
			{
				return;
			}
			if (fixXRotation)
			{
				Debug.LogException(new NotImplementedException(), this);
			}
			Vector3 forward = base.transform.forward;
			Vector3 up = base.transform.up;
			Vector3 right = base.transform.right;
			if (fixYRotation)
			{
				Vector3 planeNormal = right;
				foreach (Transform item in m_chain)
				{
					Vector3 forward2 = Math3d.ProjectVectorOnPlane(planeNormal, item.forward);
					item.rotation = Quaternion.LookRotation(forward2, item.up);
				}
			}
			if (!fixZRotation)
			{
				return;
			}
			foreach (Transform item2 in m_chain)
			{
				float num = Vector3.Dot(item2.forward, forward);
				if (num > 0f)
				{
					item2.rotation = Quaternion.LookRotation(item2.forward, up);
				}
				else if (num < 0f)
				{
					item2.rotation = Quaternion.LookRotation(item2.forward, -up);
				}
				else
				{
					item2.rotation = Quaternion.LookRotation(item2.forward, forward);
				}
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			m_chain.Clear();
			Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
			List<(Transform, int)> list = new List<(Transform, int)>();
			Transform[] array = componentsInChildren;
			foreach (Transform transform in array)
			{
				if (!(transform == base.transform) && transform.childCount == 0)
				{
					list.Add((transform, 0));
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			for (int j = 0; j < list.Count; j++)
			{
				int num = 1;
				(Transform, int) value = list[j];
				Transform parent = value.Item1.parent;
				while (parent != base.transform)
				{
					parent = parent.parent;
					num++;
					if (parent == null)
					{
						throw new ArgumentNullException("parent", "parent null reference.");
					}
					if (num >= 1000)
					{
						throw new StackOverflowException();
					}
				}
				value.Item2 = num;
				list[j] = value;
			}
			list.Sort(((Transform, int) x, (Transform, int) y) => y.Item2.CompareTo(x.Item2));
			Transform item = list[0].Item1;
			m_chain.Insert(0, item);
			Transform parent2 = item.parent;
			while (parent2 != base.transform)
			{
				m_chain.Insert(0, parent2);
				parent2 = parent2.parent;
			}
		}

		private void OnDrawGizmosSelected()
		{
			Transform transform = base.transform;
			float num = 0f;
			for (int i = 0; i < m_chain.Count; i++)
			{
				num += Vector3.Distance(transform.position, m_chain[i].position);
				transform = m_chain[i];
			}
			num /= (float)m_chain.Count;
			DrawAxis(num, base.transform);
			for (int j = 0; j < m_chain.Count; j++)
			{
				DrawAxis(num, m_chain[j]);
			}
		}

		private void DrawAxis(float distance, Transform trans)
		{
			DebugExtension.DrawArrow(trans.position, trans.forward * distance, Color.blue);
			DebugExtension.DrawArrow(trans.position, trans.up * distance, Color.green);
			DebugExtension.DrawArrow(trans.position, trans.right * distance, Color.red);
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Fix Chain"
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar2();
			foreach (Transform item in m_chain)
			{
				TValleEditorTools.SaveUndo(item);
			}
			Fix();
		}
	}
}
