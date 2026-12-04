using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public sealed class InteractuarSuavizarYEstirarTetas : InteraccionObjectReducirMappingDeMusculosDeAvatarBase
	{
		[Tooltip("OJO, este valor mas el start time debe ser menor a pause time")]
		public float inTetasDurationNormalized = 0.1f;

		[Tooltip("OJO, este valor menos el termina time debe ser menor a pause time")]
		public float outTetasDurationNormalized = 0.1f;

		public float apretandoPezonDistanceMod = 0.65f;

		public float apretandoSpringMod = 6f;

		public float apretandoDamperMod = 6f;

		private BaseDeTetaSkin r;

		private BaseDeTetaSkin l;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastSmoothTetas;

		protected override void OnStaring(InteractionSystem interactionSystem)
		{
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("@character", "@character null reference.");
			}
			componentInParent.GetComponentEnCharacter<FemaleSkins>().stared += FSkins_stared;
		}

		private void FSkins_stared(object obj)
		{
			FemaleSkins femaleSkins = (FemaleSkins)obj;
			r = femaleSkins.hitSkins.partes.senos000.r;
			l = femaleSkins.hitSkins.partes.senos000.l;
		}

		protected override void OnComienza()
		{
			base.OnComienza();
			m_lastSmoothTetas = -1f;
			m_InteractionObject.applyed += InteractionObject_Applyed;
		}

		private void DoSmooth(float progress)
		{
			float num = comienzaTime;
			float b = terminaTime;
			float num2 = num + inTetasDurationNormalized;
			float num3 = terminaTime - outTetasDurationNormalized;
			int num4;
			float num5;
			if (progress >= num2 && progress <= num3)
			{
				num4 = 0;
				num5 = 1f;
			}
			else if (progress < num2)
			{
				num4 = 1;
				num5 = Mathf.InverseLerp(num, num2, progress);
			}
			else
			{
				if (!(progress > num3))
				{
					throw new ArgumentOutOfRangeException();
				}
				num4 = 2;
				num5 = 1f - Mathf.InverseLerp(num3, b, progress);
			}
			if (!Mathf.Approximately(num5, m_lastSmoothTetas))
			{
				m_lastSmoothTetas = num5;
				if (r != null && l != null)
				{
					float t = num4 switch
					{
						0 => num5, 
						1 => num5.InPow(3f), 
						2 => num5.OutPow(3f), 
						_ => throw new ArgumentOutOfRangeException(num4.ToString()), 
					};
					float springMod = Mathf.Lerp(1f, apretandoSpringMod, t);
					float damperMod = Mathf.Lerp(1f, apretandoDamperMod, t);
					float pezonDistanceMod = Mathf.Lerp(1f, apretandoPezonDistanceMod, t);
					r.ModCurrentBraState(springMod, damperMod, pezonDistanceMod, this);
					l.ModCurrentBraState(springMod, damperMod, pezonDistanceMod, this);
					r.FixTetasSuavizacionYEstiramiento();
					l.FixTetasSuavizacionYEstiramiento();
				}
			}
		}

		private void InteractionObject_Applyed(IKSolverFullBodyBiped solver, InteractionEffector interactionEffector, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
		{
			DoSmooth(interactionEffector.progress);
		}

		protected override void OnTermina()
		{
			base.OnTermina();
			m_lastSmoothTetas = -1f;
			m_InteractionObject.applyed -= InteractionObject_Applyed;
			if (r != null && l != null)
			{
				r.ModCurrentBraState(1f, 1f, 1f, this);
				l.ModCurrentBraState(1f, 1f, 1f, this);
				r.FixTetasSuavizacionYEstiramiento();
				l.FixTetasSuavizacionYEstiramiento();
			}
		}
	}
}
