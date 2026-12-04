using System;
using System.Collections;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases
{
	[Serializable]
	public class PuppetConfig : ConfiguracionParaTarget<PuppetMaster>
	{
		[Serializable]
		public class Mode
		{
			public PuppetMaster.Mode mode;

			public float blendTime = 0.1f;
		}

		[Serializable]
		public class DelayedMode : Mode
		{
			public float startTime;
		}

		[LargeHeader("Simulation")]
		public PuppetMaster.State state;

		public PuppetMaster.StateSettings stateSettings = PuppetMaster.StateSettings.Default;

		public Mode startMode = new Mode();

		public List<DelayedMode> delayedMode = new List<DelayedMode>();

		[NonSerialized]
		[Obsolete]
		public PuppetMaster.Mode mode;

		[NonSerialized]
		[Obsolete]
		public float blendTime = 0.1f;

		[NonSerialized]
		[Obsolete]
		public PuppetMaster.Mode endMode;

		[NonSerialized]
		[Obsolete]
		public float endModeLoadDelay;

		public bool fixTargetTransforms = true;

		public int solverIterationCount = 6;

		[NonSerialized]
		[Obsolete]
		public bool visualizeTargetPose;

		[LargeHeader("Master Weights")]
		[Range(0f, 1f)]
		public float mappingWeight = 1f;

		[Range(0f, 1f)]
		public float pinWeight = 1f;

		[Range(0f, 1f)]
		public float muscleWeight = 1f;

		[LargeHeader("Joint and Muscle Settings")]
		public float muscleSpring = 100f;

		public float muscleDamper;

		[Range(1f, 8f)]
		public float pinPow = 4f;

		[Range(0f, 100f)]
		public float pinDistanceFalloff = 5f;

		public bool updateJointAnchors = true;

		public bool angularLimits;

		public bool internalCollisions;

		[NonSerialized]
		public bool flagPuppetModoPorAnimatorState;

		protected override void OnAplicarOnFemale(PuppetMaster target, FemaleAnimController controller)
		{
			bool flag = flagPuppetModoPorAnimatorState;
			flagPuppetModoPorAnimatorState = false;
			PuppetMaster p = target;
			if (p.targetRoot == null)
			{
				Debug.LogWarning("Please assign 'Target Root' for PuppetMaster using a Humanoid Config.", p.transform);
				return;
			}
			if (p.targetAnimator == null)
			{
				Debug.LogError("PuppetMaster 'Target Root' does not have an Animator component. Can not use Humanoid Config.", p.transform);
				return;
			}
			if (!p.targetAnimator.isHuman)
			{
				Debug.LogError("PuppetMaster target is not a Humanoid. Can not use Humanoid Config.", p.transform);
				return;
			}
			p.state = state;
			p.stateSettings = stateSettings;
			List<GlobalUpdater.Corrutina> list = ((controller.GetData(target) ?? new List<GlobalUpdater.Corrutina>()) as List<GlobalUpdater.Corrutina>) ?? new List<GlobalUpdater.Corrutina>();
			for (int i = 0; i < list.Count; i++)
			{
				GlobalUpdater.Corrutina corrutina = list[i];
				if (corrutina != null && !corrutina.finalizada)
				{
					corrutina.Stop();
				}
			}
			list.Clear();
			controller.SetData(target, list);
			if (!flag)
			{
				p.mode = startMode.mode;
				p.blendTime = startMode.blendTime;
				for (int j = 0; j < delayedMode.Count; j++)
				{
					DelayedMode modeDel = delayedMode[j];
					if (controller.animatedPoseID == FemaleAnimatedPoseIDs.None)
					{
						GlobalUpdater.instancia.Invokar(delegate
						{
							if ((bool)p)
							{
								p.mode = modeDel.mode;
								p.blendTime = modeDel.blendTime;
							}
						}, modeDel.startTime);
					}
					else
					{
						GlobalUpdater.Corrutina item = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, controller, DelayModeRutine(modeDel, p, controller, this));
						list.Add(item);
					}
				}
				controller.SetData(target, list);
			}
			else
			{
				GlobalUpdater.Corrutina item2 = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdate1, controller, DelayModeByAnimatorRutine(p, controller, this));
				list.Add(item2);
				controller.SetData(target, list);
			}
			p.fixTargetTransforms = fixTargetTransforms;
			p.solverIterationCount = solverIterationCount;
			p.mappingWeight = mappingWeight;
			p.pinWeight = pinWeight;
			p.muscleWeight = muscleWeight;
			Vector3 lossyScale = p.transform.lossyScale;
			float f = Mathf.Pow(lossyScale.x * lossyScale.y * lossyScale.z, 1f / 3f);
			p.muscleSpring = muscleSpring * Mathf.Pow(f, 2f);
			p.muscleDamper = muscleDamper * Mathf.Pow(f, 2f);
			p.pinPow = pinPow;
			p.pinDistanceFalloff = pinDistanceFalloff;
			p.updateJointAnchors = updateJointAnchors;
			p.supportTranslationAnimation = true;
			p.angularLimits = angularLimits;
			p.internalCollisions = internalCollisions;
		}

		private static IEnumerator DelayModeByAnimatorRutine(PuppetMaster target, FemaleAnimController controller, PuppetConfig sender)
		{
			target.mode = PuppetMaster.Mode.Disabled;
			target.blendTime = 0.5f;
			yield return new ManualCorrutina.TValleWaitForSeconds(0.5f);
			target.mode = PuppetMaster.Mode.Kinematic;
			target.blendTime = 0.5f;
			while (true)
			{
				yield return null;
				if (target == null || controller == null || controller.animator == null)
				{
					yield break;
				}
				if (controller.animator.IsInTransition(0))
				{
					continue;
				}
				AnimatorStateInfo currentAnimatorStateInfo = controller.animator.GetCurrentAnimatorStateInfo(0);
				if (!currentAnimatorStateInfo.loop)
				{
					continue;
				}
				float num = currentAnimatorStateInfo.normalizedTime * currentAnimatorStateInfo.length;
				float tiempoEnd = num + 0.5f;
				float currentTime = num;
				do
				{
					yield return null;
					currentAnimatorStateInfo = controller.animator.GetCurrentAnimatorStateInfo(0);
					if (controller.animator.IsInTransition(0) || !currentAnimatorStateInfo.loop)
					{
						break;
					}
					currentTime = currentAnimatorStateInfo.normalizedTime * currentAnimatorStateInfo.length;
				}
				while (currentTime <= tiempoEnd);
				if (currentTime >= tiempoEnd)
				{
					break;
				}
			}
			target.mode = PuppetMaster.Mode.Active;
			target.blendTime = 1f;
		}

		private static IEnumerator DelayModeRutine(DelayedMode modeDel, PuppetMaster target, FemaleAnimController controller, PuppetConfig sender)
		{
			float startTime = Time.time;
			do
			{
				yield return null;
				if (Time.time - startTime > 10f)
				{
					Debug.LogError("AnimatorStateInfo was never completed");
					break;
				}
			}
			while (controller.character.bodyAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f);
			float dalayStartTime = Time.time;
			do
			{
				yield return null;
			}
			while (!(Time.time - dalayStartTime > modeDel.startTime * 0.333f));
			if (target != null)
			{
				target.mode = modeDel.mode;
				target.blendTime = modeDel.blendTime * 0.333f;
			}
		}
	}
}
