using System;
using UnityEngine;

namespace Assets.NewFeatures.StaticMorphBake
{
	public static class StaticMorphBakeConfig
	{
		public static bool Enabled = true;

		public static bool BakeBody = true;

		public static bool BakeBrows = false;

		public static bool BakeScalp = true;

		public static bool BakeGarments = true;

		public static bool BakeExtended = true;

		public static bool BakeCavities = true;

		public static bool BakeMaleBody = true;

		public static bool BakePubes = true;

		public static int MinActiveStaticShapes = 4;

		public static int GarmentMinActiveStaticShapes = 1;

		public static float WeightEpsilon = 0.0001f;

		public static float SettleSeconds = 0.35f;

		public static float MonitorIntervalSeconds = 0.25f;

		public static int MaxBakesPerFrame = 2;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void ResetOnLoad()
		{
			Enabled = true;
			BakeBody = true;
			BakeBrows = false;
			BakeScalp = true;
			BakeGarments = true;
			BakeExtended = true;
			BakeCavities = true;
			BakeMaleBody = true;
			BakePubes = true;
			MinActiveStaticShapes = 4;
			GarmentMinActiveStaticShapes = 1;
			WeightEpsilon = 0.0001f;
			SettleSeconds = 0.35f;
			MonitorIntervalSeconds = 0.25f;
			MaxBakesPerFrame = 2;
			ApplyCommandLineArgs();
		}

		public static void ApplyCommandLineArgs()
		{
			try
			{
				ApplyCommandLineArgs(Environment.GetCommandLineArgs());
			}
			catch
			{
			}
		}

		public static void ApplyCommandLineArgs(string[] args)
		{
			if (args == null)
			{
				return;
			}
			for (int i = 0; i < args.Length; i++)
			{
				string a = args[i];
				if (string.Equals(a, "-sma-legacy-morphbake"))
				{
					Enabled = false;
				}
				else if (string.Equals(a, "-sma-legacy-morphbake-ext") || string.Equals(a, "-sma-legacy-wave1"))
				{
					BakeExtended = false;
				}
			}
		}
	}
}
