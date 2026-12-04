using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class ParpadeoDeOjosAI : CustomUpdatedMonobehaviourBase
	{
		public float minProbabilidadPorSegundo = 10f;

		public float maxProbabilidadPorSegundo = 50f;

		public float probabilidadDeActivarCoolDown = 66f;

		public float coolDownTime = 2f;

		public float direcctionAngleParaParpadear = 20f;

		public float coolDownTimePorDireccion = 0.333f;

		private ControlDeParpadeo m_ControlDeParpadeo;

		private CoolDown m_CoolDownParpadeo = new CoolDown();

		private CoolDown m_CoolDownCheckDirectionParpadeo = new CoolDown();

		[NonSerialized]
		private Vector3 m_lastDireccionLocalDesdeCabeza = Vector3.forward;

		private AnimatorCharacter m_character;

		private CoolDown m_FrecuenciaDeCheckeoDeDireccion = new CoolDown();

		private Personalidad m_Personalidad;

		private float m_lastProcTime;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onAI1;

		public float ResequedadMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.eyesResequedad);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.5f, 
					HumanTraitScore.muyAlto => 2f, 
					HumanTraitScore.bajo => 2f / 3f, 
					HumanTraitScore.muyBajo => 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlDeParpadeo = this.GetComponentEnRoot<ControlDeParpadeo>();
			m_character = this.GetComponentEnRoot<AnimatorCharacter>();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_ControlDeParpadeo == null)
			{
				throw new ArgumentNullException("m_ControlDeParpadeo", "m_ControlDeParpadeo null reference.");
			}
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			float resequedadMod = ResequedadMod;
			if (!m_CoolDownParpadeo.isOn && proc(resequedadMod))
			{
				m_ControlDeParpadeo.parpadearFlag = true;
				if (probabilidadDeActivarCoolDown.ProcPorcentaje())
				{
					m_CoolDownParpadeo.ApplyNextRandomMod(coolDownTime, 0.666f);
				}
			}
			else
			{
				if (m_FrecuenciaDeCheckeoDeDireccion.isOn)
				{
					return;
				}
				m_FrecuenciaDeCheckeoDeDireccion.ApplyNext(0.1f);
				if (m_CoolDownCheckDirectionParpadeo.isOn || !proc(resequedadMod * 2f))
				{
					return;
				}
				Quaternion currentWorldRotation = m_character.bones.head.currentWorldRotation;
				Vector3 vector = (m_character.bones.eyeL.currentForward + m_character.bones.eyeR.currentForward) / 2f;
				Vector3 vector2 = Math3d.InverseTransformDirectionMath(currentWorldRotation, vector);
				if (Vector3.Angle(vector2, m_lastDireccionLocalDesdeCabeza) >= direcctionAngleParaParpadear)
				{
					m_lastDireccionLocalDesdeCabeza = vector2;
					if (m_lastDireccionLocalDesdeCabeza == Vector3.zero)
					{
						m_lastDireccionLocalDesdeCabeza = Vector3.forward;
					}
					m_ControlDeParpadeo.parpadearFlag = true;
					m_CoolDownCheckDirectionParpadeo.ApplyNextRandomMod(coolDownTimePorDireccion, 0.666f);
				}
			}
		}

		protected bool proc(float mod = 1f)
		{
			bool flag = false;
			try
			{
				float num = Mathf.Clamp(UnityEngine.Random.Range(minProbabilidadPorSegundo, maxProbabilidadPorSegundo) * mod, 0f, 100f);
				float value = Time.time - m_lastProcTime;
				float num2 = ((coolDownTime < 1f) ? coolDownTime : 1f);
				float num3;
				if (Mathf.Clamp(value, 0f, num2) == num2)
				{
					num3 = num * num2;
					m_lastProcTime = Time.time;
				}
				else
				{
					num3 = num * Time.deltaTime;
				}
				if (num3 >= 100f)
				{
					flag = true;
					return flag;
				}
				if (num3 <= 0f)
				{
					flag = false;
					return flag;
				}
				flag = num3 > UnityEngine.Random.value * 100f;
				return flag;
			}
			finally
			{
				if (flag)
				{
					m_lastProcTime = Time.time;
				}
			}
		}
	}
}
