using System;
using System.Collections.Generic;
using UnityEngine;

namespace TValleCustomClases
{
	public static class ObjectsInTrayectory
	{
		public delegate bool TryFind<T>(RaycastHit hit, out T itemFound);

		private static List<Vector3> points = new List<Vector3>();

		private static RaycastHit[] hitResults = new RaycastHit[100];

		public static void FindAllByParabolic<T>(TryFind<T> finder, Vector3 launchPosition, Vector3 launchDirection, float v0, float angle, float y0, float g, List<T> result, HashSet<Collider> ignoring, int precision = 5, float findRange = float.PositiveInfinity, bool debugDraw = false, float debugDrawDuration = 1f)
		{
			if (result.Count > 0)
			{
				result.Clear();
			}
			setPoints(launchPosition, launchDirection, v0, angle, y0, g, precision, findRange, debugDraw, debugDrawDuration);
			if (points.Count != 0)
			{
				for (int i = 1; i < points.Count; i++)
				{
					Vector3 vector = points[i - 1];
					Vector3 direction = points[i] - vector;
					int length = Physics.RaycastNonAlloc(vector, direction, hitResults, direction.magnitude, -1, QueryTriggerInteraction.Ignore);
					findItemsByDelegate(finder, length, hitResults, result, ignoring);
					Array.Clear(hitResults, 0, length);
				}
				points.Clear();
			}
		}

		public static void FindAllByDirect<T>(TryFind<T> finder, Vector3 launchPosition, Vector3 targetPosition, List<T> result, HashSet<Collider> ignoring, bool debugDraw = false, float debugDrawDuration = 1f)
		{
			if (result.Count > 0)
			{
				result.Clear();
			}
			points.Add(launchPosition);
			points.Add(targetPosition);
			for (int i = 1; i < points.Count; i++)
			{
				Vector3 vector = points[i - 1];
				Vector3 direction = points[i] - vector;
				int length = Physics.RaycastNonAlloc(vector, direction, hitResults, direction.magnitude, -1, QueryTriggerInteraction.Ignore);
				findItemsByDelegate(finder, length, hitResults, result, ignoring);
				Array.Clear(hitResults, 0, length);
			}
			points.Clear();
		}

		public static void FindCollidersParabolic(Vector3 launchPosition, Vector3 launchDirection, float v0, float angle, float y0, float g, List<Collider> result, int precision = 5, float findRange = float.PositiveInfinity, bool debugDraw = false, float debugDrawDuration = 1f)
		{
			if (result.Count > 0)
			{
				result.Clear();
			}
			setPoints(launchPosition, launchDirection, v0, angle, y0, g, precision, findRange, debugDraw, debugDrawDuration);
			if (points.Count != 0)
			{
				for (int i = 1; i < points.Count; i++)
				{
					Vector3 vector = points[i - 1];
					Vector3 direction = points[i] - vector;
					int length = Physics.RaycastNonAlloc(vector, direction, hitResults, direction.magnitude, -1, QueryTriggerInteraction.Ignore);
					addColliders(length, hitResults, result);
					Array.Clear(hitResults, 0, length);
				}
				points.Clear();
			}
		}

		private static void setPoints(Vector3 launchPosition, Vector3 launchDirection, float v0, float angle, float y0, float g, int precision, float findRange, bool debugDraw, float debugDrawDuration)
		{
			if (points.Count > 0)
			{
				points.Clear();
			}
			if (precision < 2 || findRange < 0f)
			{
				return;
			}
			y0 += 0.25f;
			float num = ProyectilTrayectory.MaxHorizontalDistanceTraveled(v0, angle, g, y0);
			if (!(num <= 0f))
			{
				findRange = ((findRange > num) ? num : findRange);
				Vector3 vector = launchDirection;
				vector.y = 0f;
				vector.Normalize();
				points.Add(launchPosition);
				for (int i = 0; i < precision; i++)
				{
					float num2 = findRange / (float)precision * (float)(i + 1);
					float num3 = ProyectilTrayectory.HeightAtX(num2, v0, angle, g);
					Vector3 item = vector * num2;
					item.y += num3;
					item += launchPosition;
					points.Add(item);
				}
			}
		}

		private static void addColliders(int length, RaycastHit[] a, List<Collider> b)
		{
			for (int i = 0; i < length; i++)
			{
				b.Add(a[i].collider);
			}
		}

		private static void findItemsByDelegate<T>(TryFind<T> finder, int length, RaycastHit[] a, List<T> b, HashSet<Collider> ignoring)
		{
			for (int i = 0; i < length; i++)
			{
				RaycastHit hit = a[i];
				Collider collider = hit.collider;
				if (!ignoring.Contains(collider) && finder(hit, out var itemFound))
				{
					b.Add(itemFound);
				}
			}
		}
	}
}
