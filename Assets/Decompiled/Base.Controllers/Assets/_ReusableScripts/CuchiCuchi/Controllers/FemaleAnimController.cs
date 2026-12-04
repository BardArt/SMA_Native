using System.Runtime.CompilerServices;
using Assets.Base.Plugins.Runtime;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public abstract class FemaleAnimController : AnimController
	{
		public static class FemaleAnimatorVariables
		{
			public static readonly int L0MotionPhase = Animator.StringToHash("L0MotionPhase");

			public static readonly int EstaSentada = Animator.StringToHash("EstaSentada");

			public static readonly int WalkLegsStyle = Animator.StringToHash("WalkLegsStyle");

			public static readonly int RotationDirection = Animator.StringToHash("RotationDirection");

			public static readonly int Horizontal = Animator.StringToHash("Horizontal");

			public static readonly int Vertical = Animator.StringToHash("Vertical");

			public static readonly int Magnitude = Animator.StringToHash("Magnitude");

			public static readonly int IsRightLegUp = Animator.StringToHash("IsRightLegUp");

			public static readonly int LegSwitch = Animator.StringToHash("LegSwitch");

			public static readonly int PoseNormal = Animator.StringToHash("PoseNormal");

			public static readonly int PoseExtrovertida = Animator.StringToHash("PoseExtrovertida");

			public static readonly int PoseGrosera = Animator.StringToHash("PoseGrosera");

			public static readonly int PosePervertida = Animator.StringToHash("PosePervertida");

			public static readonly int PoseTimida = Animator.StringToHash("PoseTimida");

			public static readonly int PoseAsustada = Animator.StringToHash("PoseAsustada");

			public static readonly int PoseNormalFingers = Animator.StringToHash("PoseNormalFingers");

			public static readonly int PoseExtrovertidaFingers = Animator.StringToHash("PoseExtrovertidaFingers");

			public static readonly int PoseGroseraFingers = Animator.StringToHash("PoseGroseraFingers");

			public static readonly int PosePervertidaFingers = Animator.StringToHash("PosePervertidaFingers");

			public static readonly int PoseTimidaFingers = Animator.StringToHash("PoseTimidaFingers");

			public static readonly int PoseAsustadaFingers = Animator.StringToHash("PoseAsustadaFingers");

			public static readonly int TurnMagnitude = Animator.StringToHash("TurnMagnitude");

			public static readonly int TurnTypeAngle = Animator.StringToHash("TurnTypeAngle");

			public static readonly int PoseEstimuladaWeight = Animator.StringToHash("PoseEstimuladaWeight");

			public static readonly int AnimPoseID = Animator.StringToHash("AnimatedPoseValue");

			public static readonly int HeroineScale = Animator.StringToHash("HeroineScale");

			public static readonly int SuperficieRecostadaAlturaMod = Animator.StringToHash("SuperficieSentarAlturaMod");

			public static readonly int Recostada = Animator.StringToHash("Recostada");
		}

		public const string LocomotionTag = "Locomotion";

		public const string idleStateName = "Idling";

		public const float sentadaAlturaBaja = 0.333f;

		public const float sentadaAlturaMed = 0.49693f;

		public const float sentadaAlturaAlta = 0.7f;

		public const float sentadaAlturaMuyAlta = 1f;

		public static readonly Vector3 sentadaSuperficieVsHipBoneOffset = new Vector3(0f, 0.1613927f, 0f);

		private ConditionalWeakTable<object, object> m_data = new ConditionalWeakTable<object, object>();

		[ConstraintType(typeof(IRecostable), true)]
		[SerializeField]
		private Object m_currentRecostableOnRange;

		public IRecostable currentRecostableOnRange
		{
			get
			{
				return m_currentRecostableOnRange as IRecostable;
			}
			private set
			{
				m_currentRecostableOnRange = value as Object;
			}
		}

		public abstract FemaleAnimatedPoseIDs animatedPoseID { get; set; }

		public void SetData(object key, object data)
		{
			m_data.AddOrUpdate(key, data);
		}

		public void RemoveData(object key)
		{
			m_data.Remove(key);
		}

		public object GetData(object key)
		{
			if (m_data.TryGetValue(key, out var value))
			{
				return value;
			}
			return null;
		}

		public bool EstaEnLocomotion()
		{
			if (animator.GetCurrentAnimatorStateInfo(0).IsTag("Locomotion"))
			{
				return !animator.IsInTransition(0);
			}
			return false;
		}

		public abstract void SetIdlePoseStyle(float value);

		public abstract void SetIdlePoseEmos(float extro, float grosera, float pervert, float timida, float asustada);

		public abstract void SetFingersIdlePoseEmos(float extro, float grosera, float pervert, float timida, float asustada);

		public virtual bool CanAnimatedTraslate()
		{
			return animatedPoseID == FemaleAnimatedPoseIDs.None;
		}

		public abstract void Strafe(float horizontal, float vertical, float magnitude);

		public abstract void Walk(float horizontal, float vertical, float magnitude);

		public abstract void Turn90(float weightPolarizado);

		public abstract void Turn180(float weightPolarizado);

		public abstract void StopMoving();

		public virtual void ForceIdleState()
		{
			animatedPoseID = FemaleAnimatedPoseIDs.None;
			animator.Play("Idling", 0, 0f);
		}

		public virtual void SetOnRecostableRange(IRecostable silla)
		{
			if (silla == null)
			{
				ClearRecostable();
				return;
			}
			if (currentRecostableOnRange != null)
			{
				ClearRecostable();
			}
			currentRecostableOnRange = silla;
		}

		public virtual void SetOffRecostableRange(IRecostable silla)
		{
			if (currentRecostableOnRange == silla)
			{
				ClearRecostable();
			}
		}

		public virtual void ClearRecostable()
		{
			currentRecostableOnRange = null;
		}

		public abstract bool EstaEnRecostadaState();

		public abstract bool EstaRecostada();

		public abstract bool EstaRecostada(FemaleAnimatedRecostarseIDs tipoDeRecostamiento);

		public abstract void RecostarseEnCurrentRecostable(FemaleAnimatedRecostarseIDs tipoDeRecostamiento);

		public abstract void LevantarseDeCurrentRecostable();

		public void ForzarRecostarseEn(FemaleAnimatedRecostarseIDs tipoDeRecostamiento, IRecostable silla)
		{
			SetOnRecostableRange(silla);
			RecostarseEnCurrentRecostable(tipoDeRecostamiento);
		}

		protected override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Turn Around 180"
			};
		}

		protected override void OnAplicar6()
		{
			base.OnAplicar6();
			Turn180(1f);
		}
	}
}
