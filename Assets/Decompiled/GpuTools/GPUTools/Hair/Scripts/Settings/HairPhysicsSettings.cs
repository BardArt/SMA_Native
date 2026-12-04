using System;
using System.Collections.Generic;
using System.Linq;
using GPUTools.Hair.Scripts.Geometry.Constrains;
using GPUTools.Hair.Scripts.Settings.Abstract;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Settings
{
	[Serializable]
	public class HairPhysicsSettings : HairSettingsBase
	{
		public bool DebugDraw;

		public bool IsEnabled = true;

		public int Iterations = 1;

		public bool FastMovement = true;

		public Vector3 Gravity = new Vector3(0f, -1f, 0f);

		public float Drag;

		public float StandRadius = 0.1f;

		public AnimationCurve ElasticityCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		public float WindMultiplier = 0.0001f;

		public List<GameObject> ColliderProviders = new List<GameObject>();

		public List<GameObject> AccessoriesProviders = new List<GameObject>();

		public List<HairJointArea> JointAreas = new List<HairJointArea>();

		public bool UseDeltaTime;

		private List<SphereCollider> colliders;

		public List<SphereCollider> GetColliders()
		{
			List<SphereCollider> list = new List<SphereCollider>();
			foreach (GameObject colliderProvider in ColliderProviders)
			{
				list.AddRange(colliderProvider.GetComponents<SphereCollider>().ToList());
			}
			return list;
		}

		public override bool Validate()
		{
			foreach (GameObject colliderProvider in ColliderProviders)
			{
				if (colliderProvider == null)
				{
					Debug.LogError("Setup Colliders Provider in Physics Settings it can't be null.");
					return false;
				}
			}
			return true;
		}
	}
}
