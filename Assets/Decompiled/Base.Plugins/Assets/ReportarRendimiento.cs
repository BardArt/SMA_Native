using System.Diagnostics;
using UnityEngine;

namespace Assets
{
	public static class ReportarRendimiento
	{
		[Conditional("UNITY_EDITOR")]
		public static void BeginSample(string name)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void BeginSample(string name, Object obj)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void BeginSampleEspecifico(string name, object t)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void EndSample()
		{
		}
	}
}
