using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Puppet;
using Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Mapas.Configuraciones;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scriptables;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses
{
	[CreateAssetMenu(fileName = "Configuracion De Poscion Sexual", menuName = "Objetos/CuChiCuChi/ConfiguracionDePoscionSexual")]
	public class ConfiguracionDePoscionSexual : ScriptableObject
	{
		[Serializable]
		public class LimitarRotaciones
		{
			public bool Spine1;

			public bool Spine2;

			public bool Neck;

			public bool Head;

			public bool Shoulders;

			public bool Arms;

			[Header("Generalmente estan siempre limitados")]
			public bool knees = true;

			public bool elbow = true;

			public bool thighs = true;

			[Header("Limites en angulos")]
			public RotationLimits spine1RotationLimits = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -40f,
				highX = 40f,
				Y = 40f,
				Z = 40f
			};

			public RotationLimits spine2RotationLimits = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -40f,
				highX = 40f,
				Y = 40f,
				Z = 40f
			};

			public RotationLimits neckRotationLimits = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -40f,
				highX = 40f,
				Y = 40f,
				Z = 40f
			};

			public RotationLimits headRotationLimitsV2 = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -45f,
				highX = 45f,
				Y = 40f,
				Z = 80f
			};

			public RotationLimits shouldersRotationLimits = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -25f,
				highX = 40f,
				Y = 17f,
				Z = 15f
			};

			public RotationLimits kneesRotationLimits = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -6f,
				highX = 150f,
				Y = 10f,
				Z = 30f
			};

			public RotationLimits armsRotationLimits = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -40f,
				highX = 125f,
				Y = 110f,
				Z = 110f
			};

			public RotationLimits elbowRotationLimitsV3 = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -5f,
				highX = 155f,
				Y = 45f,
				Z = 90f
			};

			public RotationLimits thighsRotationLimits = new RotationLimits
			{
				usos = RotationLimits.Usos.all,
				lowX = -120f,
				highX = 45f,
				Y = 50f,
				Z = 50f
			};
		}

		[Serializable]
		public class Ataduras
		{
			public float delay = 1f;

			public TipoDeAtadura hips;

			public TipoDeAtadura manoR;

			public TipoDeAtadura manoL;

			public TipoDeAtadura canillaR;

			public TipoDeAtadura canillaL;

			public TipoDeAtadura pieR;

			public TipoDeAtadura pieL;
		}

		[Obsolete("hace conflicto con interacciones segundarias", true)]
		public class AtadurasAMuscles
		{
			[Serializable]
			public class AtaduraAMuscle
			{
				public bool activar;

				public TipoDeMuscleAlQueSePuedeAtar target;
			}

			public float delay = 0.1f;

			public AtaduraAMuscle manoR;

			public AtaduraAMuscle manoL;
		}

		[Serializable]
		public class AtadurasAAnimacionV2
		{
			[Serializable]
			public class AtaduraAAnimacion
			{
				public bool activar;

				[Range(0f, 1f)]
				public float weight = 1f;

				[Tooltip("esta atadura no sera posible. ni manual ni automaticamente")]
				public bool ignorar;
			}

			public float delay = 1f;

			public AtaduraAAnimacion hipsR = new AtaduraAAnimacion();

			public AtaduraAAnimacion hipsL = new AtaduraAAnimacion();

			public AtaduraAAnimacion manoR = new AtaduraAAnimacion();

			public AtaduraAAnimacion manoL = new AtaduraAAnimacion();

			public AtaduraAAnimacion pieR = new AtaduraAAnimacion();

			public AtaduraAAnimacion pieL = new AtaduraAAnimacion();

			public AtaduraAAnimacion rodillaR = new AtaduraAAnimacion();

			public AtaduraAAnimacion rodillaL = new AtaduraAAnimacion();
		}

		[Serializable]
		[Obsolete("usar v2", true)]
		public class AtadurasAAnimacion
		{
			public float delay = 1f;

			public bool hipsR;

			public bool hipsL;

			public bool manoR;

			public bool manoL;

			public bool pieR;

			public bool pieL;

			public bool rodillaR;

			public bool rodillaL;
		}

		[Serializable]
		public struct RotationLimits
		{
			[Flags]
			public enum Usos
			{
				None = 0,
				x = 1,
				y = 2,
				z = 3,
				all = -1
			}

			public Usos usos;

			[Range(-177f, 177f)]
			public float lowX;

			[Range(-177f, 177f)]
			public float highX;

			[Range(3f, 177f)]
			public float Y;

			[Range(3f, 177f)]
			public float Z;
		}

		[Serializable]
		public class Colliders
		{
			public bool manos = true;

			public bool anteBrazos = true;

			public bool brazos = true;

			public bool pirnas = true;

			public bool canillas = true;

			public bool pies = true;

			public bool MuscleEsManos(Animator anim, Muscle muscle)
			{
				if (!MuscleEs(HumanBodyBones.LeftHand, anim, muscle))
				{
					return MuscleEs(HumanBodyBones.RightHand, anim, muscle);
				}
				return true;
			}

			public bool MuscleEsAnteBrazo(Animator anim, Muscle muscle)
			{
				if (!MuscleEs(HumanBodyBones.LeftLowerArm, anim, muscle))
				{
					return MuscleEs(HumanBodyBones.RightLowerArm, anim, muscle);
				}
				return true;
			}

			public bool MuscleEsBrazo(Animator anim, Muscle muscle)
			{
				if (!MuscleEs(HumanBodyBones.LeftUpperArm, anim, muscle))
				{
					return MuscleEs(HumanBodyBones.RightUpperArm, anim, muscle);
				}
				return true;
			}

			public bool MuscleEsPies(Animator anim, Muscle muscle)
			{
				if (!MuscleEs(HumanBodyBones.LeftFoot, anim, muscle))
				{
					return MuscleEs(HumanBodyBones.RightFoot, anim, muscle);
				}
				return true;
			}

			public bool MuscleEsCanillas(Animator anim, Muscle muscle)
			{
				if (!MuscleEs(HumanBodyBones.LeftLowerLeg, anim, muscle))
				{
					return MuscleEs(HumanBodyBones.RightLowerLeg, anim, muscle);
				}
				return true;
			}

			public bool MuscleEsPiernas(Animator anim, Muscle muscle)
			{
				if (!MuscleEs(HumanBodyBones.LeftUpperLeg, anim, muscle))
				{
					return MuscleEs(HumanBodyBones.RightUpperLeg, anim, muscle);
				}
				return true;
			}

			public bool MuscleEs(HumanBodyBones bone, Animator anim, Muscle muscle)
			{
				Transform boneTransform = anim.GetBoneTransform(bone);
				return muscle.target == boneTransform;
			}
		}

		public TipoDePose pose;

		[Header("Config Mapas")]
		public RuntimeAnimatorController controller;

		public ReusableAnimatorConfig animatorConfig;

		public ReusablePuppetConfig puppetConfig;

		public ReusableMusclesConfig musclesConfig;

		[Header("Modficadores Config Mapas")]
		public ReusableMusclesPinChangePorOffsetsConfig musclesPinModsConfig;

		public ReusableMusclesPropsModsPorOffsetsConfig musclesSpriDampModsConfig;

		[Header("Muscles Configs")]
		[Tooltip("Crea ataduras del puppet hacia a posicion de animacion/IK")]
		public AtadurasAAnimacionV2 atadurasAAnimacionV2 = new AtadurasAAnimacionV2();

		[NonSerialized]
		[Obsolete("ahora podemos definir weight", true)]
		public AtadurasAAnimacion atadurasAAnimacion = new AtadurasAAnimacion();

		[NonSerialized]
		[Obsolete("hace conflicto con interacciones segundarias", true)]
		public AtadurasAMuscles atadurasAMuscles = new AtadurasAMuscles();

		public Ataduras ataduras = new Ataduras();

		public Colliders colliders = new Colliders();

		public LimitarRotaciones limitarRotaciones = new LimitarRotaciones();

		public void AplicarOnFemale(PuppetMaster puppet, FemaleAnimController femaleController, bool puppetModoPorAnimatorState)
		{
			Animator targetAnimator = puppet.targetAnimator;
			if (targetAnimator == null)
			{
				throw new ArgumentNullException("animator", "animator null reference.");
			}
			animatorConfig.animatorConfig.AplicarOnFemale(targetAnimator, femaleController);
			musclesConfig.musclesConfig.AplicarOnFemale(puppet, femaleController);
			puppetConfig.puppetConfig.flagPuppetModoPorAnimatorState = puppetModoPorAnimatorState;
			puppetConfig.puppetConfig.AplicarOnFemale(puppet, femaleController);
			if (controller != null)
			{
				targetAnimator.runtimeAnimatorController = controller;
			}
			PuppetMuscleModsSegunOffsets componentInChildren = puppet.GetComponentInChildren<PuppetMuscleModsSegunOffsets>();
			if (componentInChildren == null)
			{
				Debug.LogWarning("No se podran cargar configuraciones de modificacion por q el holder es nullo", puppet);
			}
			else
			{
				if (musclesPinModsConfig != null)
				{
					componentInChildren.LoadOnFemale(musclesPinModsConfig.configs, femaleController);
				}
				else
				{
					componentInChildren.ResetPinMods();
				}
				if (musclesSpriDampModsConfig != null)
				{
					componentInChildren.LoadOnFemale(musclesSpriDampModsConfig.configs, femaleController);
				}
				else
				{
					componentInChildren.ResetSpringDamperMods();
				}
			}
			Muscle[] muscles = puppet.muscles;
			foreach (Muscle muscle in muscles)
			{
				bool enable = true;
				if (colliders.MuscleEsManos(targetAnimator, muscle))
				{
					enable = colliders.manos;
				}
				else if (colliders.MuscleEsAnteBrazo(targetAnimator, muscle))
				{
					enable = colliders.anteBrazos;
				}
				else if (colliders.MuscleEsBrazo(targetAnimator, muscle))
				{
					enable = colliders.brazos;
				}
				else if (colliders.MuscleEsPies(targetAnimator, muscle))
				{
					enable = colliders.pies;
				}
				else if (colliders.MuscleEsCanillas(targetAnimator, muscle))
				{
					enable = colliders.canillas;
				}
				else if (colliders.MuscleEsPiernas(targetAnimator, muscle))
				{
					enable = colliders.pirnas;
				}
				DisableColliders(enable, muscle);
			}
			Muscle muscle2 = puppet.GetMuscle(targetAnimator, HumanBodyBones.Spine);
			Muscle muscle3 = puppet.GetMuscle(targetAnimator, HumanBodyBones.Chest);
			Muscle muscle4 = puppet.GetMuscle(targetAnimator, HumanBodyBones.Head);
			Muscle muscle5 = puppet.GetMuscle(targetAnimator, HumanBodyBones.Neck);
			Muscle muscle6 = puppet.GetMuscle(targetAnimator, HumanBodyBones.LeftShoulder);
			Muscle muscle7 = puppet.GetMuscle(targetAnimator, HumanBodyBones.RightShoulder);
			Muscle muscle8 = puppet.GetMuscle(targetAnimator, HumanBodyBones.LeftUpperArm);
			Muscle muscle9 = puppet.GetMuscle(targetAnimator, HumanBodyBones.RightUpperArm);
			Muscle muscle10 = puppet.GetMuscle(targetAnimator, HumanBodyBones.LeftLowerArm);
			Muscle muscle11 = puppet.GetMuscle(targetAnimator, HumanBodyBones.RightLowerArm);
			Muscle muscle12 = puppet.GetMuscle(targetAnimator, HumanBodyBones.LeftLowerLeg);
			Muscle muscle13 = puppet.GetMuscle(targetAnimator, HumanBodyBones.RightLowerLeg);
			Muscle muscle14 = puppet.GetMuscle(targetAnimator, HumanBodyBones.LeftUpperLeg);
			Muscle muscle15 = puppet.GetMuscle(targetAnimator, HumanBodyBones.RightUpperLeg);
			if (limitarRotaciones.Spine1)
			{
				Limitar(muscle2, limitarRotaciones.spine1RotationLimits);
			}
			else
			{
				Liberar(muscle2);
			}
			if (limitarRotaciones.Spine2)
			{
				Limitar(muscle3, limitarRotaciones.spine2RotationLimits);
			}
			else
			{
				Liberar(muscle3);
			}
			if (limitarRotaciones.Neck)
			{
				Limitar(muscle5, limitarRotaciones.neckRotationLimits);
			}
			else
			{
				Liberar(muscle5);
			}
			if (limitarRotaciones.Head)
			{
				Limitar(muscle4, limitarRotaciones.headRotationLimitsV2);
			}
			else
			{
				Liberar(muscle4);
			}
			if (limitarRotaciones.Shoulders)
			{
				Limitar(muscle6, limitarRotaciones.shouldersRotationLimits);
				Limitar(muscle7, limitarRotaciones.shouldersRotationLimits);
			}
			else
			{
				Liberar(muscle6);
				Liberar(muscle7);
			}
			if (limitarRotaciones.Arms)
			{
				Limitar(muscle8, limitarRotaciones.armsRotationLimits);
				Limitar(muscle9, limitarRotaciones.armsRotationLimits);
			}
			else
			{
				Liberar(muscle8);
				Liberar(muscle9);
			}
			if (limitarRotaciones.elbow)
			{
				Limitar(muscle10, limitarRotaciones.elbowRotationLimitsV3);
				Limitar(muscle11, limitarRotaciones.elbowRotationLimitsV3);
			}
			else
			{
				Liberar(muscle10);
				Liberar(muscle11);
			}
			if (limitarRotaciones.knees)
			{
				Limitar(muscle12, limitarRotaciones.kneesRotationLimits);
				Limitar(muscle13, limitarRotaciones.kneesRotationLimits);
			}
			else
			{
				Liberar(muscle12);
				Liberar(muscle13);
			}
			if (limitarRotaciones.thighs)
			{
				Limitar(muscle14, limitarRotaciones.thighsRotationLimits);
				Limitar(muscle15, limitarRotaciones.thighsRotationLimits);
			}
			else
			{
				Liberar(muscle14);
				Liberar(muscle15);
			}
		}

		private void Limitar(Muscle muscle, RotationLimits limites)
		{
			Liberar(muscle);
			RotationLimits.Usos usos = limites.usos;
			if (((int)usos).HasFlag(1))
			{
				muscle.joint.angularXMotion = ConfigurableJointMotion.Limited;
			}
			if (((int)usos).HasFlag(2))
			{
				muscle.joint.angularYMotion = ConfigurableJointMotion.Limited;
			}
			if (((int)usos).HasFlag(3))
			{
				muscle.joint.angularZMotion = ConfigurableJointMotion.Limited;
			}
			SoftJointLimit lowAngularXLimit = muscle.joint.lowAngularXLimit;
			SoftJointLimit highAngularXLimit = muscle.joint.highAngularXLimit;
			SoftJointLimit angularYLimit = muscle.joint.angularYLimit;
			SoftJointLimit angularZLimit = muscle.joint.angularZLimit;
			lowAngularXLimit.limit = limites.lowX;
			highAngularXLimit.limit = limites.highX;
			angularYLimit.limit = limites.Y;
			angularZLimit.limit = limites.Z;
			muscle.joint.lowAngularXLimit = lowAngularXLimit;
			muscle.joint.highAngularXLimit = highAngularXLimit;
			muscle.joint.angularYLimit = angularYLimit;
			muscle.joint.angularZLimit = angularZLimit;
		}

		private void Liberar(Muscle muscle)
		{
			muscle.joint.angularXMotion = ConfigurableJointMotion.Free;
			muscle.joint.angularYMotion = ConfigurableJointMotion.Free;
			muscle.joint.angularZMotion = ConfigurableJointMotion.Free;
		}

		private void DisableColliders(bool enable, Muscle muscle)
		{
			if (!enable)
			{
				Collider[] array = muscle.colliders;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].isTrigger = true;
				}
			}
			else
			{
				Collider[] array = muscle.colliders;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].isTrigger = false;
				}
			}
		}
	}
}
