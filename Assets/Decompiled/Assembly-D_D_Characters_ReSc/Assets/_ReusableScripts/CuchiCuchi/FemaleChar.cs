using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.DampedTrackConstraints.Implementation.Constraints;
using Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts;
using Assets.SystemasConstraints.DualQuaternionConstraints.Implementation.Constraints;
using Assets.SystemasConstraints.FollowRotationConstraints.Implementation.Constraints;
using Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts;
using Assets.SystemasConstraints.RunTime.LimitAxisRotation.Implementation.Constraints;
using Assets.SystemasConstraints.SemiTrackConstraints.Implementation.Constraints;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets.SystemasConstraints._Abstract;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Nariz;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Anuss;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[RequireComponent(typeof(FemaleSkins))]
	public class FemaleChar : IKCharacter, IFemaleChar, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		[Serializable]
		public class GlutenConstraintsV2 : ConstraintsGroupV2
		{
			public float positiveVolumenVariation = 2.5f;

			public float negativeVolumenVariation = 2f;

			public float glutenControlWeight = 0.125f;

			public StretchToPhysicsUserForSkeleton stretchToL;

			public StretchToPhysicsUserForSkeleton stretchToR;

			public FollowRotationMianUserForSkeleton glutenControlL;

			public FollowRotationMianUserForSkeleton glutenControlR;

			protected override void OnCrear(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				StretchToConfig stretchToConfig = new StretchToConfig
				{
					negativeVolumeVariation = negativeVolumenVariation,
					positiveVolumeVariation = positiveVolumenVariation,
					upwardAxis = Vector3.up
				};
				DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
				{
					forwardAxis = Vector3.forward
				};
				stretchToL = ExtTransform.GetChildNotNull(aName: instance.DAMPERGlute_L, some: constraintsHolderRoot).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				stretchToL.stretchToConfig = stretchToConfig;
				stretchToL.dampedTrackConfig = dampedTrackConfig;
				stretchToR = ExtTransform.GetChildNotNull(aName: instance.DAMPERGlute_R, some: constraintsHolderRoot).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				stretchToR.stretchToConfig = stretchToConfig;
				stretchToR.dampedTrackConfig = dampedTrackConfig;
				glutenControlL = ExtTransform.GetChildNotNull(aName: instance.GluteControl_L, some: constraintsHolderRoot).GetComponentNotNull<FollowRotationMianUserForSkeleton>();
				glutenControlL.weight = glutenControlWeight;
				string gluteControl_R = instance.GluteControl_R;
				glutenControlR = constraintsHolderRoot.GetChildNotNull(gluteControl_R).GetComponentNotNull<FollowRotationMianUserForSkeleton>();
				glutenControlR.weight = glutenControlWeight;
			}

			protected override void OnInit(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				string cENTEROFMASSGlute_L = instance.CENTEROFMASSGlute_L;
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton = stretchToL;
				stretchToPhysicsUserForSkeleton.Init(skeleton, stretchToPhysicsUserForSkeleton.name, cENTEROFMASSGlute_L);
				string cENTEROFMASSGlute_R = instance.CENTEROFMASSGlute_R;
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton2 = stretchToR;
				stretchToPhysicsUserForSkeleton2.Init(skeleton, stretchToPhysicsUserForSkeleton2.name, cENTEROFMASSGlute_R);
				string thigh_L = instance.Thigh_L;
				FollowRotationMianUserForSkeleton followRotationMianUserForSkeleton = glutenControlL;
				followRotationMianUserForSkeleton.Init(skeleton, followRotationMianUserForSkeleton.name, thigh_L);
				string thigh_R = instance.Thigh_R;
				FollowRotationMianUserForSkeleton followRotationMianUserForSkeleton2 = glutenControlR;
				followRotationMianUserForSkeleton2.Init(skeleton, followRotationMianUserForSkeleton2.name, thigh_R);
			}
		}

		[Serializable]
		public class SenosConstraintsV2 : ConstraintsGroupV2
		{
			public float senosPositiveVolumenVariation = 1f;

			public float senosNegativeVolumenVariation = 1.25f;

			public float ribsPositiveVolumenVariation = 0.33f;

			public float ribsNegativeVolumenVariation = 0.33f;

			public StretchToPhysicsUserForSkeleton ribsStretchToL;

			public StretchToPhysicsUserForSkeleton ribsStretchToR;

			public StretchToPhysicsUserForSkeleton baseStretchToL;

			public StretchToPhysicsUserForSkeleton baseStretchToR;

			public StretchToPhysicsUserForSkeleton medioStretchToL;

			public StretchToPhysicsUserForSkeleton medioStretchToR;

			public CopyLocalScalePhysicsUserForSkeleton baseDeSenoCopyLocalScaleL;

			public CopyLocalScalePhysicsUserForSkeleton baseDeSenoCopyLocalScaleR;

			protected override void OnCrear(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				StretchToConfig stretchToConfig = new StretchToConfig
				{
					positiveVolumeVariation = senosPositiveVolumenVariation,
					negativeVolumeVariation = senosNegativeVolumenVariation,
					upwardAxis = Vector3.up
				};
				DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
				{
					forwardAxis = Vector3.forward
				};
				StretchToConfig stretchToConfig2 = new StretchToConfig
				{
					positiveVolumeVariation = ribsPositiveVolumenVariation,
					negativeVolumeVariation = ribsNegativeVolumenVariation,
					upwardAxis = Vector3.up
				};
				string ribs_L = instance.Ribs_L;
				string pHYSICSPecho_L = instance.PHYSICSPecho_L;
				string pHYSICSPecho_L_ = instance.PHYSICSPecho_L_001;
				ribsStretchToL = constraintsHolderRoot.GetChildNotNull(ribs_L).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				baseStretchToL = constraintsHolderRoot.GetChildNotNull(pHYSICSPecho_L).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				medioStretchToL = constraintsHolderRoot.GetChildNotNull(pHYSICSPecho_L_).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				ribsStretchToL.stretchToConfig = stretchToConfig2;
				baseStretchToL.stretchToConfig = (medioStretchToL.stretchToConfig = stretchToConfig);
				ribsStretchToL.dampedTrackConfig = (baseStretchToL.dampedTrackConfig = (medioStretchToL.dampedTrackConfig = dampedTrackConfig));
				string ribs_R = instance.Ribs_R;
				string pHYSICSPecho_R = instance.PHYSICSPecho_R;
				string pHYSICSPecho_R_ = instance.PHYSICSPecho_R_001;
				ribsStretchToR = constraintsHolderRoot.GetChildNotNull(ribs_R).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				baseStretchToR = constraintsHolderRoot.GetChildNotNull(pHYSICSPecho_R).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				medioStretchToR = constraintsHolderRoot.GetChildNotNull(pHYSICSPecho_R_).GetComponentNotNull<StretchToPhysicsUserForSkeleton>();
				ribsStretchToR.stretchToConfig = stretchToConfig2;
				baseStretchToR.stretchToConfig = (medioStretchToR.stretchToConfig = stretchToConfig);
				ribsStretchToR.dampedTrackConfig = (baseStretchToR.dampedTrackConfig = (medioStretchToR.dampedTrackConfig = dampedTrackConfig));
				CopyLocalScaleConfig copyLocalScaleConfig = new CopyLocalScaleConfig
				{
					copyX = true,
					copyY = true,
					copyZ = false
				};
				baseDeSenoCopyLocalScaleL = ExtTransform.GetChildNotNull(aName: instance.PeChoBase_L, some: constraintsHolderRoot).GetComponentNotNull<CopyLocalScalePhysicsUserForSkeleton>();
				baseDeSenoCopyLocalScaleL.copyLocalScaleConfig = copyLocalScaleConfig;
				string peChoBase_R = instance.PeChoBase_R;
				baseDeSenoCopyLocalScaleR = constraintsHolderRoot.GetChildNotNull(peChoBase_R).GetComponentNotNull<CopyLocalScalePhysicsUserForSkeleton>();
				baseDeSenoCopyLocalScaleR.copyLocalScaleConfig = copyLocalScaleConfig;
			}

			protected override void OnInit(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton = ribsStretchToL;
				stretchToPhysicsUserForSkeleton.Init(target: instance.PHYSICSPecho_L, skeleton: skeleton, constrained: stretchToPhysicsUserForSkeleton.name);
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton2 = ribsStretchToR;
				stretchToPhysicsUserForSkeleton2.Init(target: instance.PHYSICSPecho_R, skeleton: skeleton, constrained: stretchToPhysicsUserForSkeleton2.name);
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton3 = baseStretchToL;
				stretchToPhysicsUserForSkeleton3.Init(target: instance.PHYSICSPecho_L_001, skeleton: skeleton, constrained: stretchToPhysicsUserForSkeleton3.name);
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton4 = baseStretchToR;
				stretchToPhysicsUserForSkeleton4.Init(target: instance.PHYSICSPecho_R_001, skeleton: skeleton, constrained: stretchToPhysicsUserForSkeleton4.name);
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton5 = medioStretchToL;
				stretchToPhysicsUserForSkeleton5.Init(target: instance.PHYSICSPecho_L_002, skeleton: skeleton, constrained: stretchToPhysicsUserForSkeleton5.name);
				StretchToPhysicsUserForSkeleton stretchToPhysicsUserForSkeleton6 = medioStretchToR;
				stretchToPhysicsUserForSkeleton6.Init(target: instance.PHYSICSPecho_R_002, skeleton: skeleton, constrained: stretchToPhysicsUserForSkeleton6.name);
				CopyLocalScalePhysicsUserForSkeleton copyLocalScalePhysicsUserForSkeleton = baseDeSenoCopyLocalScaleL;
				copyLocalScalePhysicsUserForSkeleton.Init(target: instance.Ribs_L, skeleton: skeleton, constrained: copyLocalScalePhysicsUserForSkeleton.name);
				CopyLocalScalePhysicsUserForSkeleton copyLocalScalePhysicsUserForSkeleton2 = baseDeSenoCopyLocalScaleR;
				string ribs_R = instance.Ribs_R;
				copyLocalScalePhysicsUserForSkeleton2.Init(skeleton, copyLocalScalePhysicsUserForSkeleton2.name, ribs_R);
			}
		}

		[Serializable]
		public class BodyConstraintsV2 : ConstraintsGroupV2
		{
			public float dualQua01ArmsWeight = 0.333f;

			public float dualQua02ArmsWeight = 0.333f;

			public float dualQua01LegsWeight = 0.333f;

			public float dualQua02LegsWeight = 0.333f;

			public float semiTrackElbowWeight = 0.45f;

			public float semiTrackKneeWeight = 0.45f;

			public DualQuaternionMainUserForSkeleton dualQuaArmL;

			public DualQuaternionMainUserForSkeleton dualQuaArmR;

			public DualQuaternionMainUserForSkeleton dualQuaForeArmL;

			public DualQuaternionMainUserForSkeleton dualQuaForeArmR;

			public DualQuaternionMainUserForSkeleton dualQuaLegL;

			public DualQuaternionMainUserForSkeleton dualQuaLegR;

			public DualQuaternionMainUserForSkeleton dualQuaCalfL;

			public DualQuaternionMainUserForSkeleton dualQuaCalfR;

			public DampedTrackMainUserForSkeleton fixerLegL;

			public DampedTrackMainUserForSkeleton fixerLegR;

			public DampedTrackMainUserForSkeleton fixerCalfL;

			public DampedTrackMainUserForSkeleton fixerCalfR;

			public DampedTrackMainUserForSkeleton fixerClaiveL;

			public DampedTrackMainUserForSkeleton fixerClaiveR;

			public LimitAxisRotationMainUserForSkeleton limitShoulderR;

			public LimitAxisRotationMainUserForSkeleton limitShoulderL;

			public LimitAxisRotationMainUserForSkeleton limitFemurR;

			public LimitAxisRotationMainUserForSkeleton limitFemurL;

			public SemiTrackMainUserForSkeleton semiTrackElbowL;

			public SemiTrackMainUserForSkeleton semiTrackElbowR;

			public SemiTrackMainUserForSkeleton semiTrackKneeL;

			public SemiTrackMainUserForSkeleton semiTrackKneeR;

			protected override void OnCrear(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				DualQuaternionConfig dualQuaternionConfig = new DualQuaternionConfig();
				DualQuaternionConfig dualQuaternionConfig2 = new DualQuaternionConfig();
				dualQuaternionConfig.forwardAxis = (dualQuaternionConfig2.forwardAxis = Vector3.forward);
				dualQuaternionConfig.weights.x = dualQua01ArmsWeight;
				dualQuaternionConfig.weights.y = dualQua02ArmsWeight;
				dualQuaternionConfig2.weights.x = dualQua01LegsWeight;
				dualQuaternionConfig2.weights.y = dualQua02LegsWeight;
				DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
				{
					forwardAxis = Vector3.forward
				};
				LimitAxisRotationConfig limitAxisRotationConfig = new LimitAxisRotationConfig
				{
					maxAngle = 110f,
					rotationAxis = Vector3.forward
				};
				LimitAxisRotationConfig limitAxisRotationConfig2 = new LimitAxisRotationConfig
				{
					maxAngle = 70f,
					rotationAxis = Vector3.forward
				};
				string upperarm_L = instance.Upperarm_L;
				string forearm_L = instance.Forearm_L;
				string thigh_L = instance.Thigh_L;
				string calf_L = instance.Calf_L;
				dualQuaArmL = constraintsHolderRoot.GetChildNotNull(upperarm_L).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaForeArmL = constraintsHolderRoot.GetChildNotNull(forearm_L).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaLegL = constraintsHolderRoot.GetChildNotNull(thigh_L).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaCalfL = constraintsHolderRoot.GetChildNotNull(calf_L).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaArmL.dualQuaternionConfig = (dualQuaForeArmL.dualQuaternionConfig = dualQuaternionConfig);
				dualQuaLegL.dualQuaternionConfig = (dualQuaCalfL.dualQuaternionConfig = dualQuaternionConfig2);
				string upperarm_R = instance.Upperarm_R;
				string forearm_R = instance.Forearm_R;
				string thigh_R = instance.Thigh_R;
				string calf_R = instance.Calf_R;
				dualQuaArmR = constraintsHolderRoot.GetChildNotNull(upperarm_R).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaForeArmR = constraintsHolderRoot.GetChildNotNull(forearm_R).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaLegR = constraintsHolderRoot.GetChildNotNull(thigh_R).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaCalfR = constraintsHolderRoot.GetChildNotNull(calf_R).GetComponentNotNull<DualQuaternionMainUserForSkeleton>();
				dualQuaArmR.dualQuaternionConfig = (dualQuaForeArmR.dualQuaternionConfig = dualQuaternionConfig);
				dualQuaLegR.dualQuaternionConfig = (dualQuaCalfR.dualQuaternionConfig = dualQuaternionConfig2);
				string tavoUpLegFix_L = instance.TavoUpLegFix_L;
				string tavoKneeFix_L = instance.TavoKneeFix_L;
				string dEFClavicle_L_ = instance.DEFClavicle_L_001;
				fixerLegL = constraintsHolderRoot.GetChildNotNull(tavoUpLegFix_L).GetComponentNotNull<DampedTrackMainUserForSkeleton>();
				fixerCalfL = constraintsHolderRoot.GetChildNotNull(tavoKneeFix_L).GetComponentNotNull<DampedTrackMainUserForSkeleton>();
				fixerClaiveL = constraintsHolderRoot.GetChildNotNull(dEFClavicle_L_).GetComponentNotNull<DampedTrackMainUserForSkeleton>();
				fixerLegL.dampedTrackConfig = (fixerCalfL.dampedTrackConfig = (fixerClaiveL.dampedTrackConfig = dampedTrackConfig));
				string tavoUpLegFix_R = instance.TavoUpLegFix_R;
				string tavoKneeFix_R = instance.TavoKneeFix_R;
				string dEFClavicle_R_ = instance.DEFClavicle_R_001;
				fixerLegR = constraintsHolderRoot.GetChildNotNull(tavoUpLegFix_R).GetComponentNotNull<DampedTrackMainUserForSkeleton>();
				fixerCalfR = constraintsHolderRoot.GetChildNotNull(tavoKneeFix_R).GetComponentNotNull<DampedTrackMainUserForSkeleton>();
				fixerClaiveR = constraintsHolderRoot.GetChildNotNull(dEFClavicle_R_).GetComponentNotNull<DampedTrackMainUserForSkeleton>();
				fixerLegR.dampedTrackConfig = (fixerCalfR.dampedTrackConfig = (fixerClaiveR.dampedTrackConfig = dampedTrackConfig));
				limitShoulderR = ExtTransform.GetChildNotNull(aName: instance.Upperarm_R, some: constraintsHolderRoot).GetComponentNotNull<LimitAxisRotationMainUserForSkeleton>();
				limitShoulderR.limitAxisRotationConfig = limitAxisRotationConfig;
				limitShoulderL = ExtTransform.GetChildNotNull(aName: instance.Upperarm_L, some: constraintsHolderRoot).GetComponentNotNull<LimitAxisRotationMainUserForSkeleton>();
				limitShoulderL.limitAxisRotationConfig = limitAxisRotationConfig;
				limitFemurR = ExtTransform.GetChildNotNull(aName: instance.Thigh_R, some: constraintsHolderRoot).GetComponentNotNull<LimitAxisRotationMainUserForSkeleton>();
				limitFemurR.limitAxisRotationConfig = limitAxisRotationConfig2;
				limitFemurL = ExtTransform.GetChildNotNull(aName: instance.Thigh_L, some: constraintsHolderRoot).GetComponentNotNull<LimitAxisRotationMainUserForSkeleton>();
				limitFemurL.limitAxisRotationConfig = limitAxisRotationConfig2;
				string elbow_L = instance.Elbow_L;
				string knee_L = instance.Knee_L;
				semiTrackElbowL = constraintsHolderRoot.GetChildNotNull(elbow_L).GetComponentNotNull<SemiTrackMainUserForSkeleton>();
				semiTrackKneeL = constraintsHolderRoot.GetChildNotNull(knee_L).GetComponentNotNull<SemiTrackMainUserForSkeleton>();
				semiTrackElbowL.weight = semiTrackElbowWeight;
				semiTrackKneeL.weight = semiTrackKneeWeight;
				string elbow_R = instance.Elbow_R;
				string knee_R = instance.Knee_R;
				semiTrackElbowR = constraintsHolderRoot.GetChildNotNull(elbow_R).GetComponentNotNull<SemiTrackMainUserForSkeleton>();
				semiTrackKneeR = constraintsHolderRoot.GetChildNotNull(knee_R).GetComponentNotNull<SemiTrackMainUserForSkeleton>();
				semiTrackElbowR.weight = semiTrackElbowWeight;
				semiTrackKneeR.weight = semiTrackKneeWeight;
			}

			protected override void OnInit(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton = dualQuaArmL;
				dualQuaternionMainUserForSkeleton.Init(target: instance.Forearm_L, _01: instance.UpperarmTwist01_L, _02: instance.UpperarmTwist02_L, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton.name);
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton2 = dualQuaArmR;
				dualQuaternionMainUserForSkeleton2.Init(target: instance.Forearm_R, _01: instance.UpperarmTwist01_R, _02: instance.UpperarmTwist02_R, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton2.name);
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton3 = dualQuaForeArmL;
				dualQuaternionMainUserForSkeleton3.Init(target: instance.Hand_L, _01: instance.ForearmTwist01_L, _02: instance.ForearmTwist02_L, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton3.name);
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton4 = dualQuaForeArmR;
				dualQuaternionMainUserForSkeleton4.Init(target: instance.Hand_R, _01: instance.ForearmTwist01_R, _02: instance.ForearmTwist02_R, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton4.name);
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton5 = dualQuaLegL;
				dualQuaternionMainUserForSkeleton5.Init(target: instance.Calf_L, _01: instance.ThighTwist01_L, _02: instance.ThighTwist02_L, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton5.name);
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton6 = dualQuaLegR;
				dualQuaternionMainUserForSkeleton6.Init(target: instance.Calf_R, _01: instance.ThighTwist01_R, _02: instance.ThighTwist02_R, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton6.name);
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton7 = dualQuaCalfL;
				dualQuaternionMainUserForSkeleton7.Init(target: instance.Foot_L, _01: instance.CalfTwist01_L, _02: instance.CalfTwist02_L, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton7.name);
				DualQuaternionMainUserForSkeleton dualQuaternionMainUserForSkeleton8 = dualQuaCalfR;
				dualQuaternionMainUserForSkeleton8.Init(target: instance.Foot_R, _01: instance.CalfTwist01_R, _02: instance.CalfTwist02_R, skeleton: skeleton, constrained: dualQuaternionMainUserForSkeleton8.name);
				DampedTrackMainUserForSkeleton dampedTrackMainUserForSkeleton = fixerLegL;
				dampedTrackMainUserForSkeleton.Init(target: instance.Calf_L, skeleton: skeleton, constrained: dampedTrackMainUserForSkeleton.name);
				DampedTrackMainUserForSkeleton dampedTrackMainUserForSkeleton2 = fixerLegR;
				dampedTrackMainUserForSkeleton2.Init(target: instance.Calf_R, skeleton: skeleton, constrained: dampedTrackMainUserForSkeleton2.name);
				DampedTrackMainUserForSkeleton dampedTrackMainUserForSkeleton3 = fixerCalfL;
				dampedTrackMainUserForSkeleton3.Init(target: instance.Foot_L, skeleton: skeleton, constrained: dampedTrackMainUserForSkeleton3.name);
				DampedTrackMainUserForSkeleton dampedTrackMainUserForSkeleton4 = fixerCalfR;
				dampedTrackMainUserForSkeleton4.Init(target: instance.Foot_R, skeleton: skeleton, constrained: dampedTrackMainUserForSkeleton4.name);
				DampedTrackMainUserForSkeleton dampedTrackMainUserForSkeleton5 = fixerClaiveL;
				dampedTrackMainUserForSkeleton5.Init(target: instance.Upperarm_L, skeleton: skeleton, constrained: dampedTrackMainUserForSkeleton5.name);
				DampedTrackMainUserForSkeleton dampedTrackMainUserForSkeleton6 = fixerClaiveR;
				dampedTrackMainUserForSkeleton6.Init(target: instance.Upperarm_R, skeleton: skeleton, constrained: dampedTrackMainUserForSkeleton6.name);
				LimitAxisRotationMainUserForSkeleton limitAxisRotationMainUserForSkeleton = limitShoulderR;
				limitAxisRotationMainUserForSkeleton.Init(skeleton, limitAxisRotationMainUserForSkeleton.name);
				LimitAxisRotationMainUserForSkeleton limitAxisRotationMainUserForSkeleton2 = limitShoulderL;
				limitAxisRotationMainUserForSkeleton2.Init(skeleton, limitAxisRotationMainUserForSkeleton2.name);
				LimitAxisRotationMainUserForSkeleton limitAxisRotationMainUserForSkeleton3 = limitFemurR;
				limitAxisRotationMainUserForSkeleton3.Init(skeleton, limitAxisRotationMainUserForSkeleton3.name);
				LimitAxisRotationMainUserForSkeleton limitAxisRotationMainUserForSkeleton4 = limitFemurL;
				limitAxisRotationMainUserForSkeleton4.Init(skeleton, limitAxisRotationMainUserForSkeleton4.name);
				SemiTrackMainUserForSkeleton semiTrackMainUserForSkeleton = semiTrackElbowL;
				semiTrackMainUserForSkeleton.Init(target: instance.Upperarm_L, skeleton: skeleton, constrained: semiTrackMainUserForSkeleton.name);
				SemiTrackMainUserForSkeleton semiTrackMainUserForSkeleton2 = semiTrackElbowR;
				semiTrackMainUserForSkeleton2.Init(target: instance.Upperarm_R, skeleton: skeleton, constrained: semiTrackMainUserForSkeleton2.name);
				SemiTrackMainUserForSkeleton semiTrackMainUserForSkeleton3 = semiTrackKneeL;
				semiTrackMainUserForSkeleton3.Init(target: instance.Thigh_L, skeleton: skeleton, constrained: semiTrackMainUserForSkeleton3.name);
				SemiTrackMainUserForSkeleton semiTrackMainUserForSkeleton4 = semiTrackKneeR;
				string thigh_R = instance.Thigh_R;
				semiTrackMainUserForSkeleton4.Init(skeleton, semiTrackMainUserForSkeleton4.name, thigh_R);
			}
		}

		public abstract class ConstraintsGroupV2 : IConstraintsInitializer
		{
			public Transform constraintsHolderRoot;

			public bool created { get; private set; }

			public bool initiated { get; private set; }

			public event Action OnConstraintsCreated;

			public event Action OnConstraintsInitiated;

			void IConstraintsInitializer.Crear(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				constraintsHolderRoot = character.transform.GetChildNotNull("Constraints").CreateChild(GetType().Name);
				OnCrear(character, skeleton);
				created = true;
				this.OnConstraintsCreated?.Invoke();
				this.OnConstraintsCreated = null;
			}

			void IConstraintsInitializer.Init(IKCharacter character, ConstrainedSkeleton skeleton)
			{
				OnInit(character, skeleton);
				initiated = true;
				this.OnConstraintsInitiated?.Invoke();
				this.OnConstraintsInitiated = null;
			}

			protected abstract void OnCrear(IKCharacter character, ConstrainedSkeleton skeleton);

			protected abstract void OnInit(IKCharacter character, ConstrainedSkeleton skeleton);
		}

		private interface IConstraintsInitializer
		{
			void Crear(IKCharacter character, ConstrainedSkeleton skeleton);

			void Init(IKCharacter character, ConstrainedSkeleton skeleton);
		}

		[SerializeField]
		private bool m_addConstraints = true;

		[SerializeField]
		private Vector3 m_boneForward;

		[SerializeField]
		private Vector3 m_boneUp;

		[SerializeField]
		private Vector3 m_localEarFormHeadR;

		[SerializeField]
		private Vector3 m_localEarFormHeadL;

		private FemaleSkins m_ArmatureSkins;

		private RootBone m_RootBone;

		private Transform m_rootTransform;

		[SerializeField]
		private ConstrainedSkeleton m_ConstrainedSkeleton;

		[SerializeField]
		private GlutenConstraintsV2 m_GlutenConstraintsV2 = new GlutenConstraintsV2();

		[SerializeField]
		private SenosConstraintsV2 m_SenosConstraintsV2 = new SenosConstraintsV2();

		[SerializeField]
		private BodyConstraintsV2 m_BodyConstraintsV2 = new BodyConstraintsV2();

		public const float femaleMeshAltura = 1.816f;

		public const float femaleMeshHandwidth = 0.0565f;

		public const float femaleMeshHandHeight = 0.0264f;

		private ForcedUpdateId m_lastScaleUpdate;

		private float m_escala;

		private Vagi m_vagi;

		private Anus m_Anus;

		private Boca m_Boca;

		private NarizPhyscis m_NarizPhyscis;

		private bool m_animIsActiveInAwake;

		public ICharacter self => this;

		public IFemaleSkins skins => m_ArmatureSkins;

		public sealed override ICharacter master => null;

		public sealed override Vector3 localEarFormHeadR => m_localEarFormHeadR;

		public sealed override Vector3 localEarFormHeadL => m_localEarFormHeadL;

		public sealed override Vector3 boneForward => m_boneForward;

		public sealed override Vector3 boneUp => m_boneUp;

		public override Vector3 worldViewDirection => (base.bones.eyeL.currentForward + base.bones.eyeR.currentForward) / 2f;

		public override Transform rootBoneTransform => m_rootTransform;

		public RootBone rootBone => m_RootBone;

		public override bool isAlive => true;

		public override float defaultEstatura => 1.816f;

		public override float defaultHandWidth => 0.0565f;

		public override float defaultHandHeight => 0.0264f;

		public override float altura => 1.816f * escala;

		public override float escala
		{
			get
			{
				if (!base.isAwaken)
				{
					string boneRoot = Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.boneRoot;
					m_rootTransform = bodyAnimator.transform.FindDeepChild(boneRoot);
					if (m_rootTransform == null)
					{
						throw new ArgumentNullException("m_rootTransform", "m_rootTransform null reference.");
					}
					m_RootBone = rootBoneTransform.GetComponentNotNull<RootBone>();
				}
				if (!m_lastScaleUpdate.IsCurrent())
				{
					m_escala = Mathf.Clamp(m_RootBone.transform.lossyScale.y, Mathf.Epsilon, 1000f);
					m_lastScaleUpdate = ForcedUpdateId.current;
				}
				return m_escala;
			}
		}

		public override Sexo sexo => Sexo.femenino;

		public BodyConstraintsV2 bodyConstraints => m_BodyConstraintsV2;

		public GlutenConstraintsV2 glutenConstraints => m_GlutenConstraintsV2;

		public SenosConstraintsV2 senosConstraints => m_SenosConstraintsV2;

		public FemaleSkins femaleSkins => m_ArmatureSkins;

		public Vagi vag => m_vagi;

		public Anus anus => m_Anus;

		public Boca boca => m_Boca;

		public List<Collider> vagColliders
		{
			get
			{
				if (vag == null)
				{
					return null;
				}
				return vag.allVagColliders;
			}
		}

		public List<Collider> anusColliders
		{
			get
			{
				if (anus == null)
				{
					return null;
				}
				return anus.allColliders;
			}
		}

		public List<Collider> bocaColliders
		{
			get
			{
				if (boca == null)
				{
					return null;
				}
				return boca.allColliders;
			}
		}

		public Circular8BoneChain vagHole
		{
			get
			{
				if (m_vagi == null)
				{
					return null;
				}
				return m_vagi.hole;
			}
		}

		public Circular8BoneChain anusHole
		{
			get
			{
				if (m_Anus == null)
				{
					return null;
				}
				return m_Anus.hole;
			}
		}

		public BoneStretchedChain bocaHole
		{
			get
			{
				if (m_Boca == null)
				{
					return null;
				}
				return m_Boca.hole;
			}
		}

		public override Transform animatorRootMotionTransform => bodyAnimator.transform;

		public override Vector3 posicion => animatorRootMotionTransform.position;

		public override Quaternion rotacion => animatorRootMotionTransform.rotation;

		public override Animator bodyAnimator => base.animator;

		public override Animator headAnimator => base.animator;

		public override IMapaDeHuesosDeCharacter mapaDeHuesos => MapaSingleton<MapaSingletonDeFemaleBones>.instance;

		IHole IFemaleChar.vagHole => vagHole;

		IHole IFemaleChar.anusHole => anusHole;

		IHole IFemaleChar.bocaHole => bocaHole;

		IReadOnlyList<Collider> IFemaleChar.vagColliders => vagColliders;

		IReadOnlyList<Collider> IFemaleChar.anusColliders => anusColliders;

		IReadOnlyList<Collider> IFemaleChar.bocaColliders => bocaColliders;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_vagi = GetComponentInChildren<Vagi>();
			m_vagi?.SetManualStart();
			m_Anus = GetComponentInChildren<Anus>();
			m_Anus?.SetManualStart();
			m_Boca = GetComponentInChildren<Boca>();
			m_Boca?.SetManualStart();
			m_NarizPhyscis = GetComponentInChildren<NarizPhyscis>();
			m_NarizPhyscis?.SetManualStart();
			m_ArmatureSkins = GetComponent<FemaleSkins>();
			m_ArmatureSkins.SetManualStart();
			if (!m_ArmatureSkins.isAwaken)
			{
				m_ArmatureSkins.ManualAwake();
			}
			m_animIsActiveInAwake = bodyAnimator.enabled;
			bodyAnimator.enabled = false;
			if (m_rootTransform == null)
			{
				string boneRoot = Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.boneRoot;
				m_rootTransform = m_Animator.transform.FindDeepChild(boneRoot);
				if (m_rootTransform == null)
				{
					throw new ArgumentNullException("m_rootTransform", "m_rootTransform null reference.");
				}
			}
			if (m_ConstrainedSkeleton == null)
			{
				m_ConstrainedSkeleton = m_rootTransform.GetComponentNotNull<ConstrainedSkeleton>();
			}
			if (m_ConstrainedSkeleton == null)
			{
				throw new ArgumentNullException("m_ConstrainedSkeleton", "m_ConstrainedSkeleton null reference.");
			}
			if (!m_ConstrainedSkeleton.initiated)
			{
				m_ConstrainedSkeleton.Init(from s in m_ArmatureSkins.mainSkins
					select s.skinnedMeshRenderer into r
					where r != null
					select r);
			}
			if (m_RootBone == null)
			{
				m_RootBone = rootBoneTransform.GetComponentNotNull<RootBone>();
			}
			m_RootBone.isVisibleHandler = () => m_ArmatureSkins.areMainSkinsVisible;
			m_RootBone.Init(m_ConstrainedSkeleton, m_Animator, m_boneForward, m_boneUp);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Debug.LogWarning("TODO things physics, crear kinematicos los cuales van a ser target de constraints");
			if (m_addConstraints)
			{
				((IConstraintsInitializer)m_GlutenConstraintsV2).Crear((IKCharacter)this, m_ConstrainedSkeleton);
				((IConstraintsInitializer)m_SenosConstraintsV2).Crear((IKCharacter)this, m_ConstrainedSkeleton);
				((IConstraintsInitializer)m_BodyConstraintsV2).Crear((IKCharacter)this, m_ConstrainedSkeleton);
				((IConstraintsInitializer)m_GlutenConstraintsV2).Init((IKCharacter)this, m_ConstrainedSkeleton);
				((IConstraintsInitializer)m_SenosConstraintsV2).Init((IKCharacter)this, m_ConstrainedSkeleton);
				((IConstraintsInitializer)m_BodyConstraintsV2).Init((IKCharacter)this, m_ConstrainedSkeleton);
			}
			m_vagi?.ManualStart();
			m_Anus?.ManualStart();
			m_Boca?.ManualStart();
			m_NarizPhyscis?.ManualStart();
			m_ArmatureSkins.ManualStart();
			if (m_animIsActiveInAwake)
			{
				m_Animator.enabled = true;
			}
		}

		public virtual void IgnoreCollisions(IList<Collider> others, bool ignore = true)
		{
			m_ArmatureSkins.hitSkins.IgnoreCollisions(others, ignore);
		}

		public virtual void IgnoreCollisionsAgaintsVagLabia(IList<Collider> others, bool ignore = true)
		{
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.labiosVaginales.l.skinColliders, others, ignore);
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.labiosVaginales.r.skinColliders, others, ignore);
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.labioVaginaleBack.skinColliders, others, ignore);
		}

		public virtual void IgnoreCollisionsAgaintsGlutenAperture(IList<Collider> others, bool ignore = true)
		{
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.nalgaAperturas.l.skinColliders, others, ignore);
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.nalgaAperturas.r.skinColliders, others, ignore);
		}

		public virtual void IgnoreCollisionsAgaintsVag(IList<Collider> others, bool ignore = true)
		{
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.vagParedes.skinColliders, others, ignore);
		}

		public virtual void IgnoreCollisionsAgaintsAnus(IList<Collider> others, bool ignore = true)
		{
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.anusParedes.skinColliders, others, ignore);
		}

		public void IgnoreCollisionsAgaintsLabios(IReadOnlyList<Collider> others, bool ignore = true)
		{
			ExtendedMonoBehaviour.IgnorarCollisionesV2(m_ArmatureSkins.hitSkins.partes.labios.skinColliders, others, ignore);
		}

		public void IgnoreCollisionsAgaintsBoca(IList<Collider> others, bool ignore = true)
		{
			ExtendedMonoBehaviour.IgnorarCollisiones(m_ArmatureSkins.hitSkins.partes.bocaParedes.skinColliders, others, ignore);
		}

		public virtual void IgnoreCollisions(Collider other, bool ignore = true)
		{
			m_ArmatureSkins.hitSkins.IgnoreCollisions(other, ignore);
		}

		public override bool ObjetoEsMiPierna(Collider col)
		{
			if (m_ArmatureSkins.hitSkins.partes.piernas.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.piernas.r.skinCollidersSet.Contains(col))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.canillas.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.canillas.r.skinCollidersSet.Contains(col))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.pies.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.pies.r.skinCollidersSet.Contains(col))
			{
				return true;
			}
			return base.ObjetoEsMiPierna(col);
		}

		public override bool ObjetoEsMiPierna(Rigidbody obj)
		{
			if (m_ArmatureSkins.hitSkins.partes.piernas.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.piernas.r.rigid == obj)
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.canillas.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.canillas.r.rigid == obj)
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.pies.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.pies.r.rigid == obj)
			{
				return true;
			}
			return base.ObjetoEsMiPierna(obj);
		}

		public override bool ObjetoEsMiPierna(Transform obj)
		{
			if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.piernas.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.piernas.r.rigid.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.canillas.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.canillas.r.rigid.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.pies.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.pies.r.rigid.transform))
			{
				return true;
			}
			return base.ObjetoEsMiPierna(obj);
		}

		public override bool ObjetoEsMiTorzo(Collider col)
		{
			if (m_ArmatureSkins.hitSkins.partes.torzo.skinCollidersSet.Contains(col))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.senos000.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.senos000.r.skinCollidersSet.Contains(col))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.senos001.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.senos001.r.skinCollidersSet.Contains(col))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.senos002.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.senos002.r.skinCollidersSet.Contains(col))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(col);
		}

		public override bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			if (m_ArmatureSkins.hitSkins.partes.torzo.rigid == obj)
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.senos000.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.senos000.r.rigid == obj)
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.senos001.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.senos001.r.rigid == obj)
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.partes.senos002.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.senos002.r.rigid == obj)
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public override bool ObjetoEsMiTorzo(Transform obj)
		{
			if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.torzo.rigid.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.senos000.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.senos000.r.rigid.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.senos001.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.senos001.r.rigid.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.senos002.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.senos002.r.rigid.transform))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public override bool ObjetoEsMiMano(Collider col)
		{
			if (base.ObjetoEsMiMano(col))
			{
				return true;
			}
			if (!m_ArmatureSkins.hitSkins.partes.manos.l.skinCollidersSet.Contains(col))
			{
				return m_ArmatureSkins.hitSkins.partes.manos.r.skinCollidersSet.Contains(col);
			}
			return true;
		}

		public override bool ObjetoEsMiMano(Rigidbody rigid)
		{
			if (base.ObjetoEsMiMano(rigid))
			{
				return true;
			}
			if (!(m_ArmatureSkins.hitSkins.partes.manos.l.rigid == rigid))
			{
				return m_ArmatureSkins.hitSkins.partes.manos.r.rigid == rigid;
			}
			return true;
		}

		public override bool ObjetoEsMiMano(Transform obj)
		{
			if (base.ObjetoEsMiMano(obj))
			{
				return true;
			}
			if (!obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.manos.l.rigid.transform))
			{
				return obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.manos.r.rigid.transform);
			}
			return true;
		}

		public override bool ObjetoEsMiAnteBrazo(Transform obj)
		{
			if (base.ObjetoEsMiAnteBrazo(obj))
			{
				return true;
			}
			if (!obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.anteBrazos.l.rigid.transform))
			{
				return obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.anteBrazos.r.rigid.transform);
			}
			return true;
		}

		public override void IgnorarCollosionesConManos(Collider other, bool ignore)
		{
			m_ArmatureSkins.hitSkins.partes.manos.l.IgnorarCollisiones(other, ignore);
			m_ArmatureSkins.hitSkins.partes.manos.r.IgnorarCollisiones(other, ignore);
		}

		public override void IgnorarCollosionesConMano(Collider other, Side side, bool ignore)
		{
			switch (side)
			{
			case Side.L:
				m_ArmatureSkins.hitSkins.partes.manos.l.IgnorarCollisiones(other, ignore);
				break;
			case Side.R:
				m_ArmatureSkins.hitSkins.partes.manos.r.IgnorarCollisiones(other, ignore);
				break;
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		public sealed override bool ObjetoEsMiPene(Collider obj)
		{
			return false;
		}

		public sealed override bool ObjetoEsMiPene(Rigidbody obj)
		{
			return false;
		}

		public sealed override bool ObjetoEsMiPene(Transform obj)
		{
			return false;
		}

		public sealed override bool ObjetoEsMiPene(Component obj)
		{
			return false;
		}

		public override bool ObjetoEsMiDedo(Component obj)
		{
			return false;
		}

		public override Rigidbody TryObtenerPartePhysica(HumanBodyBones boneEnum)
		{
			return null;
		}

		public override Rigidbody TryObtenerPartePhysica(Transform characterBone)
		{
			return null;
		}
	}
}
