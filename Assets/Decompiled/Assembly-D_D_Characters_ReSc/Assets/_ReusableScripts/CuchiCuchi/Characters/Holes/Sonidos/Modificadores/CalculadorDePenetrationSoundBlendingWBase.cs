using System;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.CuchiCuchi.Holes.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public abstract class CalculadorDePenetrationSoundBlendingWBase : CustomUpdatedMonobehaviourBase
	{
		private ReporductorDeSonidosConstantesDeHolePenetracion m_reproductor;

		private BoneStretchedChain m_hole;

		private ParteDelCuerpoHumano m_parte;

		public ReporductorDeSonidosConstantesDeHolePenetracion reproductor => m_reproductor;

		public BoneStretchedChain hole => m_hole;

		public ParteDelCuerpoHumano parte => m_parte;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = GetComponentInParent<BoneStretchedChain>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			if (hole is AnusHole)
			{
				m_parte = ParteDelCuerpoHumano.ano;
				return;
			}
			if (hole is VagHole)
			{
				m_parte = ParteDelCuerpoHumano.vag;
				return;
			}
			if (hole is BocaHole)
			{
				m_parte = ParteDelCuerpoHumano.bocaInterno;
				return;
			}
			throw new NotSupportedException();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reproductor = GetComponent<ReporductorDeSonidosConstantesDeHolePenetracion>();
		}

		public static float Lerp(float valueToMin, float valueToMax, float min, float max, float outPower, float currentValue)
		{
			float x = Mathf.InverseLerp(valueToMin, valueToMax, currentValue);
			x = x.OutPow(outPower);
			return Mathf.Lerp(min, max, x);
		}

		public static float LerpAlMedio(float valueToMin, float valueToMedio, float valueToMax, float min, float medio, float max, float outPower, float inPower, float currentValue)
		{
			float x = MathfExtension.InverseLerpConMedio(valueToMin, valueToMedio, valueToMax, currentValue);
			x = x.OutPow(outPower);
			x = x.InPow(inPower);
			return MathfExtension.LerpConMedio(min, medio, max, x);
		}

		public static float Lerp(float valueToMin, float valueToMax, float min, float max, float outPower, float inPower, float currentValue)
		{
			float x = Mathf.InverseLerp(valueToMin, valueToMax, currentValue);
			x = x.OutPow(outPower);
			x = x.InPow(inPower);
			return Mathf.Lerp(min, max, x);
		}
	}
}
