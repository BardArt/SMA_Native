using System;
using UnityEngine;

namespace TValleCustomClases
{
	public class TargetScoreGenerator
	{
		public enum ScorePriority
		{
			none,
			low,
			normal,
			high,
			extreme
		}

		private Transform m_actor;

		public TargetScoreGenerator(Transform actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor", "actor null reference.");
			}
			m_actor = actor;
		}

		public double Calcule(Transform target, ScorePriority anglePriority, AngleLimits angleLimits, ScorePriority distancePriority, DistanceLimits distanceLimits, float Mod = 1f)
		{
			Vector3 direction = target.position - m_actor.position;
			return getScore(direction, anglePriority, angleLimits, distancePriority, distanceLimits, Mod);
		}

		private double getScore(Vector3 direction, ScorePriority anglePriority, AngleLimits angleLimits, ScorePriority distancePriority, DistanceLimits distanceLimits, float Mod)
		{
			if (distancePriority == ScorePriority.none && anglePriority == ScorePriority.none)
			{
				return 0.0;
			}
			double num = 0.0;
			if (distancePriority != ScorePriority.none)
			{
				num = getDistanceScore(distanceLimits, direction, distancePriority, Mod);
			}
			double num2 = 0.0;
			if (anglePriority != ScorePriority.none)
			{
				num2 = getAngleScore(angleLimits, direction, anglePriority, Mod);
			}
			return num + num2;
		}

		private double getAngleScore(AngleLimits angleLimits, Vector3 direction, ScorePriority scorePriority, float Mod)
		{
			Vector3 localDirectionToTarget = m_actor.InverseTransformDirection(direction);
			double num = CalculeAimAngleLimits.LocalVerticalAngle(localDirectionToTarget);
			double num2 = CalculeAimAngleLimits.LocalHorizontalAngle(localDirectionToTarget);
			double num3 = (num - (double)angleLimits.lowVertical) / (double)(angleLimits.highVertical - angleLimits.lowVertical);
			double num4 = num2 / (double)angleLimits.horizontal;
			double score = (num3 + num4) / 2.0;
			score = GetScoreWithPriority(score, scorePriority) * (double)Mod;
			return 1.0 / score;
		}

		private double getDistanceScore(DistanceLimits distanceLimits, Vector3 direction, ScorePriority scorePriority, float Mod)
		{
			double num = distanceLimits.sqrMin;
			double num2 = distanceLimits.sqrMax;
			double score = ((double)direction.sqrMagnitude - num) / (num2 - num);
			score = GetScoreWithPriority(score, scorePriority) * (double)Mod;
			return 1.0 / score;
		}

		private static double GetScoreWithPriority(double score, ScorePriority pri)
		{
			double num = scorePriorityModificator(pri);
			score = abs(score);
			return pri switch
			{
				ScorePriority.none => num, 
				ScorePriority.low => (score + 0.1) * num, 
				ScorePriority.normal => score * num, 
				ScorePriority.high => score * num, 
				ScorePriority.extreme => score * num, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		private static double abs(double v)
		{
			if (v < 0.0)
			{
				return v * -1.0;
			}
			return v;
		}

		private static double scorePriorityModificator(ScorePriority pri)
		{
			return pri switch
			{
				ScorePriority.none => double.PositiveInfinity, 
				ScorePriority.low => 10000.0, 
				ScorePriority.normal => 1.0, 
				ScorePriority.high => 0.0001, 
				ScorePriority.extreme => 1E-08, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}
}
