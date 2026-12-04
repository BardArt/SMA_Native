using System;
using Assets.Base.Bones.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Implementation;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Implementation.Constraints;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Constraints.Bocas
{
	public class LabiosJawConstraintsAdder : ConstraintsAdder
	{
		public ChildOfMainUserForSkeletonProxyBone inner;

		public ChildOfMainUserForSkeleton inner_Up;

		public ChildOfMainUserForSkeleton inner_Down;

		public ChildOfMainUserForSkeleton inner_Up_R;

		public ChildOfMainUserForSkeleton inner_Up_L;

		public ChildOfMainUserForSkeleton inner_Down_R;

		public ChildOfMainUserForSkeleton inner_Down_L;

		public ChildOfMainUserForSkeleton inner_R;

		public ChildOfMainUserForSkeleton inner_L;

		public ChildOfMainUserForSkeleton outter_Up;

		public ChildOfMainUserForSkeleton outter_Down;

		public ChildOfMainUserForSkeleton outter_Up_R;

		public ChildOfMainUserForSkeleton outter_Up_L;

		public ChildOfMainUserForSkeleton outter_Down_R;

		public ChildOfMainUserForSkeleton outter_Down_L;

		public ChildOfMainUserForSkeleton outter_R;

		public ChildOfMainUserForSkeleton outter_L;

		public ChildOfConfig config_inner = new ChildOfConfig
		{
			weight = 0.15f
		};

		public ChildOfConfig config_inner_Up = new ChildOfConfig
		{
			weight = 0.05f
		};

		public ChildOfConfig config_inner_Down = new ChildOfConfig
		{
			weight = 0.975f
		};

		public ChildOfConfig config_inner_Up_RL = new ChildOfConfig
		{
			weight = 0.125f
		};

		public ChildOfConfig config_inner_Down_RL = new ChildOfConfig
		{
			weight = 0.97f
		};

		public ChildOfConfig config_inner_RL = new ChildOfConfig
		{
			weight = 0.5f
		};

		public ChildOfConfig config_outter_Up = new ChildOfConfig
		{
			weight = 0f
		};

		public ChildOfConfig config_outter_Down = new ChildOfConfig
		{
			weight = 1f
		};

		public ChildOfConfig config_outter_Up_RL = new ChildOfConfig
		{
			weight = 0.25f
		};

		public ChildOfConfig config_outter_Down_RL = new ChildOfConfig
		{
			weight = 0.7f
		};

		public ChildOfConfig config_outter_RL = new ChildOfConfig
		{
			weight = 0.5f
		};

		private TransformSmoothLocalCopier m_innerCopier;

		protected override void OnInit()
		{
			AddOfInner();
			AddOfOutter();
			Singleton<SystemaMainChildOf>.instance.completedCalled += Instance_completedCalled;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<SystemaMainChildOf>.IsInScene)
			{
				Singleton<SystemaMainChildOf>.instance.completedCalled -= Instance_completedCalled;
			}
		}

		private void Instance_completedCalled(SystemaMainChildOf obj)
		{
			m_innerCopier.DoUpdate();
		}

		private void AddOfOutter()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string jawRoot = instance.JawRoot;
			string labioOutDown = instance.LabioOutDown;
			string labioOutUp_L = instance.LabioOutUp_L;
			string labioOutUp_R = instance.LabioOutUp_R;
			string labioOutDown_R = instance.LabioOutDown_R;
			string labioOutDown_L = instance.LabioOutDown_L;
			string labioOutSide_R = instance.LabioOutSide_R;
			string labioOutSide_L = instance.LabioOutSide_L;
			CreateAndInitConstraint(ref outter_Down, labioOutDown, jawRoot, config_outter_Down);
			CreateAndInitConstraint(ref outter_Up_R, labioOutUp_L, jawRoot, config_outter_Up_RL);
			CreateAndInitConstraint(ref outter_Up_L, labioOutUp_R, jawRoot, config_outter_Up_RL);
			CreateAndInitConstraint(ref outter_Down_R, labioOutDown_R, jawRoot, config_outter_Down_RL);
			CreateAndInitConstraint(ref outter_Down_L, labioOutDown_L, jawRoot, config_outter_Down_RL);
			CreateAndInitConstraint(ref outter_R, labioOutSide_R, jawRoot, config_outter_RL);
			CreateAndInitConstraint(ref outter_L, labioOutSide_L, jawRoot, config_outter_RL);
		}

		private void AddOfInner()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string jawRoot = instance.JawRoot;
			string labiosEntrada = instance.LabiosEntrada;
			Transform transform = BaseConstraint.ObtenerBone(constrainedSkeleton, labiosEntrada);
			Transform transform2 = transform.Copy(transform.name + "_Constrained");
			m_innerCopier = transform.gameObject.AddComponent<TransformSmoothLocalCopier>();
			m_innerCopier.toCopyFrom = transform2;
			m_innerCopier.config.velocity = 5f;
			string labioInUp = instance.LabioInUp;
			string labioInDown = instance.LabioInDown;
			string labioInUp_L = instance.LabioInUp_L;
			string labioInUp_R = instance.LabioInUp_R;
			string labioInDown_R = instance.LabioInDown_R;
			string labioInDown_L = instance.LabioInDown_L;
			string labioInSide_R = instance.LabioInSide_R;
			string labioInSide_L = instance.LabioInSide_L;
			CreateAndInitConstraint(ref inner, transform2, labiosEntrada, jawRoot, config_inner);
			CreateAndInitConstraint(ref inner_Up, labioInUp, jawRoot, config_inner_Up);
			CreateAndInitConstraint(ref inner_Down, labioInDown, jawRoot, config_inner_Down);
			CreateAndInitConstraint(ref inner_Up_R, labioInUp_L, jawRoot, config_inner_Up_RL);
			CreateAndInitConstraint(ref inner_Up_L, labioInUp_R, jawRoot, config_inner_Up_RL);
			CreateAndInitConstraint(ref inner_Down_R, labioInDown_R, jawRoot, config_inner_Down_RL);
			CreateAndInitConstraint(ref inner_Down_L, labioInDown_L, jawRoot, config_inner_Down_RL);
			CreateAndInitConstraint(ref inner_R, labioInSide_R, jawRoot, config_inner_RL);
			CreateAndInitConstraint(ref inner_L, labioInSide_L, jawRoot, config_inner_RL);
		}

		private void CreateAndInitConstraint(ref ChildOfMainUserForSkeleton constraint, string constrained, string target, ChildOfConfig config)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained);
			constraint.config = config;
			constraint.Init(constrainedSkeleton, constrained, target);
		}

		private void CreateAndInitConstraint(ref ChildOfMainUserForSkeletonProxyBone constraint, Transform constrained, string constrainedProxy, string target, ChildOfConfig config)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrainedProxy);
			constraint.config = config;
			constraint.Init(constrainedSkeleton, constrained, constrainedProxy, target);
		}
	}
}
