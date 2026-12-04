using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	public class CamillaGineMedica : AplicableCustomMonobehaviour
	{
		public enum Estado
		{
			None,
			iniciando,
			operando
		}

		private const float acordeonInitialScale = 0.8512779f;

		private const float sillaInitialAlturaOffset = -0.000546382f;

		private const float acordeonMaxScale = 1.75f;

		private const float sillaMaxAlturaOffset = 0.0035f;

		private const float muyAlta_reposadorPiernaAngle = 8.871f;

		private const float muyAlta_reposadorPiernaAlturaOffset = -0.000988385f;

		private const float alta_reposadorPiernaAngle = 33f;

		private const float alta_reposadorPiernaAlturaOffset = -5E-05f;

		private const float med_reposadorPiernaAngle = 35.626f;

		private const float med_reposadorPiernaAlturaOffset = 0.001953615f;

		[SerializeField]
		private Transform m_acordeonBone;

		[SerializeField]
		private Transform m_sillaBone;

		[SerializeField]
		private Transform m_pernaReposoR;

		[SerializeField]
		private Transform m_pernaReposoL;

		[SerializeField]
		private Transform m_pernaReposoTipR;

		[SerializeField]
		private Transform m_pernaReposoTipL;

		[SerializeField]
		private Transform m_lampPivot;

		[SerializeField]
		private CamillaGineRecostable m_mainSentadero;

		[Range(0f, 1f)]
		public float alturaW;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentAlturaW;

		private float m_lastAlturaW;

		[SerializeField]
		private Estado m_Estado;

		[SerializeField]
		private float m_operatingSpeed = 1f;

		[SerializeField]
		private AudioSource m_audioSource;

		private Vector3 m_defaultReposoRPos;

		private Vector3 m_defaultReposoLPos;

		private Vector3 m_defaultSillaPos;

		private Coroutine m_iniciando;

		private Coroutine m_operando;

		private Coroutine m_calibrandoReposos;

		[Range(0f, 1f)]
		public float lampPosW;

		private Vector3 m_defLampRot;

		private float m_lampOffAngle = -140f;

		private CoroutineCapsule m_lampControl;

		public float currentAlturaW => m_currentAlturaW;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_mainSentadero == null)
			{
				throw new ArgumentNullException("m_mainSentadero", "m_mainSentadero null reference.");
			}
			m_defLampRot = m_lampPivot.localEulerAngles;
			m_lampControl = new CoroutineCapsule(LampControlRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_mainSentadero.updatedGoto += M_mainSentadero_updatedGoto;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_defaultSillaPos = m_sillaBone.localPosition;
			m_defaultReposoRPos = m_pernaReposoR.localPosition;
			m_defaultReposoLPos = m_pernaReposoL.localPosition;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_mainSentadero == null)
			{
				m_mainSentadero.updatedGoto -= M_mainSentadero_updatedGoto;
			}
		}

		private void M_mainSentadero_updatedGoto(ICharacter obj)
		{
			float value = obj.GetComponentEnRoot<FemaleAnimController>().animator.GetFloat(FemaleAnimController.FemaleAnimatorVariables.SuperficieRecostadaAlturaMod);
			float num = MathfExtension.InverseLerpConMedio(0.49693f, 0.7f, 1f, value);
			if (m_calibrandoReposos != null)
			{
				StopCoroutine(m_calibrandoReposos);
			}
			m_calibrandoReposos = StartCoroutine(CalibrarRutine(num));
		}

		private IEnumerator LampControlRutine()
		{
			while (true)
			{
				yield return null;
				float target = Mathf.Lerp(m_lampOffAngle, 0f, lampPosW);
				float z = Mathf.MoveTowardsAngle(m_lampPivot.localEulerAngles.z, target, Time.deltaTime * 90f);
				Vector3 defLampRot = m_defLampRot;
				defLampRot.z = z;
				m_lampPivot.localEulerAngles = defLampRot;
			}
		}

		private IEnumerator CalibrarRutine(float alturaW)
		{
			float num = MathfExtension.LerpConMedio(0.001953615f, -5E-05f, -0.000988385f, alturaW);
			float num2 = MathfExtension.LerpConMedio(35.626f, 33f, 8.871f, alturaW);
			Vector3 m_pernaReposoRInitialRot = m_pernaReposoR.localEulerAngles;
			Vector3 m_pernaReposoLInitialRot = m_pernaReposoL.localEulerAngles;
			Vector3 vector = new Vector3(0f, 0f, num);
			Vector3 reposoPosRTarget = m_defaultReposoRPos + vector;
			Vector3 reposoPosLTarget = m_defaultReposoLPos + vector;
			float reposoZTarget = m_defaultReposoRPos.z + num;
			Vector3 reposoRotRTarget = new Vector3(0f, 0f, num2);
			Vector3 reposoRotLTarget = new Vector3(0f, 0f, 0f - num2);
			while (true)
			{
				m_pernaReposoR.localPosition = Vector3.MoveTowards(m_pernaReposoR.localPosition, reposoPosRTarget, m_operatingSpeed * Time.deltaTime * 0.01f * 2f);
				m_pernaReposoL.localPosition = Vector3.MoveTowards(m_pernaReposoL.localPosition, reposoPosLTarget, m_operatingSpeed * Time.deltaTime * 0.01f * 2f);
				float t = Mathf.InverseLerp(m_defaultReposoRPos.z, reposoZTarget, m_pernaReposoR.localPosition.z);
				Vector3 localEulerAngles = Vector3.Lerp(m_pernaReposoRInitialRot, reposoRotRTarget, t);
				Vector3 localEulerAngles2 = Vector3.Lerp(m_pernaReposoLInitialRot, reposoRotLTarget, t);
				m_pernaReposoR.localEulerAngles = localEulerAngles;
				m_pernaReposoL.localEulerAngles = localEulerAngles2;
				if (MathfExtension.Approximately(m_pernaReposoR.localPosition * 100f, reposoPosRTarget * 100f) && MathfExtension.Approximately(m_pernaReposoL.localPosition * 100f, reposoPosLTarget * 100f))
				{
					break;
				}
				yield return null;
			}
			m_pernaReposoR.localPosition = reposoPosRTarget;
			m_pernaReposoL.localPosition = reposoPosLTarget;
			m_pernaReposoR.localEulerAngles = reposoRotRTarget;
			m_pernaReposoL.localEulerAngles = reposoRotLTarget;
			m_calibrandoReposos = null;
		}

		private IEnumerator IniciarRutine(bool operate)
		{
			if (m_operando != null)
			{
				StopCoroutine(m_operando);
			}
			m_operando = null;
			Vector3 acorInitialScale = m_acordeonBone.localScale;
			m_Estado = Estado.iniciando;
			Vector3 acordeonTarget = new Vector3(1f, 0.8512779f, 1f);
			Vector3 sillaTarget = m_defaultSillaPos + new Vector3(0f, 0f, -0.000546382f);
			float sillaZTarget = m_defaultSillaPos.z + -0.000546382f;
			while (true)
			{
				m_sillaBone.localPosition = Vector3.MoveTowards(m_sillaBone.localPosition, sillaTarget, m_operatingSpeed * Time.deltaTime * 0.01f);
				float t = (m_currentAlturaW = Mathf.InverseLerp(m_defaultSillaPos.z, sillaZTarget, m_sillaBone.localPosition.z));
				m_acordeonBone.localScale = Vector3.Lerp(acorInitialScale, acordeonTarget, t);
				bool reproducir = !MathfExtension.Approximately(m_currentAlturaW, m_lastAlturaW);
				m_lastAlturaW = m_currentAlturaW;
				PlaySonido(reproducir);
				if (MathfExtension.Approximately(m_sillaBone.localPosition * 100f, sillaTarget * 100f))
				{
					break;
				}
				yield return null;
			}
			m_sillaBone.localPosition = sillaTarget;
			m_acordeonBone.localScale = acordeonTarget;
			m_currentAlturaW = 0f;
			m_iniciando = null;
			if (operate)
			{
				if (m_operando != null)
				{
					StopCoroutine(m_operando);
				}
				m_operando = StartCoroutine(OperandoRutine());
			}
		}

		private IEnumerator OperandoRutine()
		{
			if (m_iniciando != null)
			{
				StopCoroutine(m_iniciando);
			}
			m_iniciando = null;
			m_Estado = Estado.operando;
			Vector3 acordeonMin = new Vector3(1f, 0.8512779f, 1f);
			Vector3 sillaMin = m_defaultSillaPos + new Vector3(0f, 0f, -0.000546382f);
			float sillaZMin = m_defaultSillaPos.z + -0.000546382f;
			Vector3 acordeonMax = new Vector3(1f, 1.75f, 1f);
			Vector3 sillaMax = m_defaultSillaPos + new Vector3(0f, 0f, 0.0035f);
			float sillaZMax = m_defaultSillaPos.z + 0.0035f;
			while (true)
			{
				Vector3 target = Vector3.Lerp(sillaMin, sillaMax, alturaW);
				m_sillaBone.localPosition = Vector3.MoveTowards(m_sillaBone.localPosition, target, m_operatingSpeed * Time.deltaTime * 0.01f);
				float t = (m_currentAlturaW = MathfExtension.InverseLerpConMedio(sillaZMin, m_defaultSillaPos.z, sillaZMax, m_sillaBone.localPosition.z));
				m_acordeonBone.localScale = MathfExtension.LerpConMedio(acordeonMin, Vector3.one, acordeonMax, t);
				m_mainSentadero.alturaOffset = (m_sillaBone.localPosition.z - sillaZMin) * 100f;
				bool reproducir = !MathfExtension.Approximately(m_currentAlturaW, m_lastAlturaW);
				m_lastAlturaW = m_currentAlturaW;
				PlaySonido(reproducir);
				yield return null;
			}
		}

		private void PlaySonido(bool reproducir)
		{
			if (reproducir)
			{
				if (!m_audioSource.isPlaying)
				{
					m_audioSource.Play();
				}
			}
			else if (m_audioSource.isPlaying)
			{
				m_audioSource.Pause();
			}
		}

		public void StartOperation()
		{
			if (m_iniciando != null)
			{
				StopCoroutine(m_iniciando);
			}
			m_iniciando = StartCoroutine(IniciarRutine(operate: true));
		}

		public void StopOperation()
		{
			if (m_iniciando != null)
			{
				StopCoroutine(m_iniciando);
			}
			m_iniciando = StartCoroutine(IniciarRutine(operate: false));
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Comenzar Operacion"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			StartOperation();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Detener Operacion"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			StopOperation();
		}
	}
}
