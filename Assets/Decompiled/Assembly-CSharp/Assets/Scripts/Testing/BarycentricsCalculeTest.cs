using UnityEngine;

namespace Assets.Scripts.Testing
{
	public class BarycentricsCalculeTest : CustomMonobehaviour
	{
		public Transform p;

		public Transform a;

		public Transform b;

		public Transform c;

		private void OnDrawGizmos()
		{
			Gizmos.color = Color.cyan;
			if ((bool)a && (bool)b)
			{
				Gizmos.DrawLine(a.position, b.position);
			}
			if ((bool)b && (bool)c)
			{
				Gizmos.DrawLine(b.position, c.position);
			}
			if ((bool)c && (bool)a)
			{
				Gizmos.DrawLine(c.position, a.position);
			}
			if ((bool)a && (bool)b && (bool)c)
			{
				Vector3 vector = Math3d.CalculateSurfaceNormal(a.position, b.position, c.position);
				Vector3 vector2 = (a.position + b.position + c.position) / 3f;
				float magnitude = (a.position - b.position + (b.position - c.position) + (c.position - b.position)).magnitude;
				Gizmos.DrawRay(vector2, vector * magnitude / 3f);
				if ((bool)p)
				{
					Gizmos.color = Color.black;
					DebugExtension.DrawPoint(p.position, Color.black, magnitude * 0.05f);
					Vector3 position = Math3d.ProjectPointOnPlane(vector, vector2, p.position);
					DebugExtension.DrawPoint(position, Color.white, magnitude * 0.05f);
					Vector3 vector3 = Math3d.CalculateBarycentricCoordinate(position, a.position, b.position, c.position);
					Vector3 position2 = a.position * vector3.x + b.position * vector3.y + c.position * vector3.z;
					Color color = ((!(vector3.x < 0f) && !(vector3.y < 0f) && !(vector3.z < 0f)) ? Color.green : Color.red);
					DebugExtension.DrawPoint(position2, color, magnitude * 0.05f);
				}
			}
		}
	}
}
