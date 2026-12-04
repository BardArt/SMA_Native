using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime.Anims;
using Assets.Base.Plugins.Runtime;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Poses;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses
{
	public sealed class SimpleFemalePoseLoader : Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Poses.BaseFemalePoseLoader
	{
		[Serializable]
		public class EstadosSegundarios
		{
			public bool estaSentada;
		}

		[Obsolete]
		public new class AnimatorVariables
		{
			[Obsolete("", true)]
			public int L0MotionPhase;

			public int EstaSentada;

			public int WalkLegsStyle;

			[Obsolete("", true)]
			public int RotationDirection;

			public int Horizontal;

			public int Vertical;

			public int Magnitude;

			public int IsRightLegUp;

			public int LegSwitch;

			public int PoseNormal;

			public int PoseExtrovertida;

			public int PoseGrosera;

			public int PosePervertida;

			public int PoseTimida;

			public int PoseAsustada;

			public int PoseNormalFingers;

			public int PoseExtrovertidaFingers;

			public int PoseGroseraFingers;

			public int PosePervertidaFingers;

			public int PoseTimidaFingers;

			public int PoseAsustadaFingers;

			public int TurnMagnitude;

			public int TurnTypeAngle;

			public int PoseEstimuladaWeight;

			public int AnimPoseID;

			public int HeroineScale;

			public int SuperficieRecostadaAlturaMod;

			public void Init(SimpleFemalePoseLoader loader)
			{
				EstaSentada = Animator.StringToHash("EstaSentada");
				WalkLegsStyle = Animator.StringToHash("WalkLegsStyle");
				Horizontal = Animator.StringToHash("Horizontal");
				Vertical = Animator.StringToHash("Vertical");
				Magnitude = Animator.StringToHash("Magnitude");
				IsRightLegUp = Animator.StringToHash("IsRightLegUp");
				LegSwitch = Animator.StringToHash("LegSwitch");
				PoseNormal = Animator.StringToHash("PoseNormal");
				PoseExtrovertida = Animator.StringToHash("PoseExtrovertida");
				PoseGrosera = Animator.StringToHash("PoseGrosera");
				PosePervertida = Animator.StringToHash("PosePervertida");
				PoseTimida = Animator.StringToHash("PoseTimida");
				PoseAsustada = Animator.StringToHash("PoseAsustada");
				PoseNormalFingers = Animator.StringToHash("PoseNormalFingers");
				PoseExtrovertidaFingers = Animator.StringToHash("PoseExtrovertidaFingers");
				PoseGroseraFingers = Animator.StringToHash("PoseGroseraFingers");
				PosePervertidaFingers = Animator.StringToHash("PosePervertidaFingers");
				PoseTimidaFingers = Animator.StringToHash("PoseTimidaFingers");
				PoseAsustadaFingers = Animator.StringToHash("PoseAsustadaFingers");
				TurnMagnitude = Animator.StringToHash("TurnMagnitude");
				TurnTypeAngle = Animator.StringToHash("TurnTypeAngle");
				PoseEstimuladaWeight = Animator.StringToHash("PoseEstimuladaWeight");
				AnimPoseID = Animator.StringToHash("AnimatedPoseValue");
				HeroineScale = Animator.StringToHash("HeroineScale");
				SuperficieRecostadaAlturaMod = Animator.StringToHash("SuperficieSentarAlturaMod");
			}
		}

		public bool updatePose = true;

		public EstadosSegundarios estadosSegundarios = new EstadosSegundarios();

		private Animator m_Animator;

		private Coroutine m_SyncRootConSillaCoroutine;

		private Coroutine m_EsperarDesSentarseCoroutine;

		private Coroutine m_FollowDinamicOffSetDeSillaCoroutine;

		public TipoDePose tipoDePose = TipoDePose.dePieRigida;

		[NonSerialized]
		private TipoDePose m_currentTipoPose;

		[SerializeField]
		private FemaleAnimatedPoseIDs m_FemaleAnimatedPoseIDs;

		[NonSerialized]
		private FemaleAnimatedPoseIDs m_currentFemaleAnimatedPoseIDs;

		[NonSerialized]
		private FemaleAnimatedPoseIDs m_lastFemaleAnimatedPoseIDs;

		private Vector2 lastInputStrafeDirection;

		private float lastInputStrafeDirectionPolarity = 1f;

		[Obsolete]
		private AnimatorVariables m_AnimatorVariables = new AnimatorVariables();

		private int[] m_layerToChangeW;

		private ModificadorDeFloat m_GrounderIkWeigthModificador;

		public const float magnitudeToStop = 0.1f;

		public const float magnitudeToMove = 0.2f;

		public const float maxMagnitude = 1f;

		private const float maxRotationInput = 180f;

		[Header("Debug")]
		[SerializeField]
		private SillaGenerica m_sillaTEST;

		public override bool conControlSobreElPersonaje => true;

		public override TipoDePose currentPose
		{
			get
			{
				return m_currentTipoPose;
			}
			set
			{
				tipoDePose = value;
			}
		}

		public override int updateEvent1Index => 1;

		public override int updateEvent2Index => 7;

		public override Animator animator => m_Animator;

		public override FemaleAnimatedPoseIDs animatedPoseID
		{
			get
			{
				return m_currentFemaleAnimatedPoseIDs;
			}
			set
			{
				m_FemaleAnimatedPoseIDs = value;
			}
		}

		[Obsolete]
		public AnimatorVariables animatorVariables => m_AnimatorVariables;

		public override bool forzandoPelvisAltura => false;

		public override string aplicarButtonString => "Aplicar Position Config";

		public override event Action<AnimController> poseChanged;

		protected override void AwakeUnityEvent()
		{
			m_AnimatorVariables.Init(this);
			base.AwakeUnityEvent();
			m_Animator = GetComponentInChildren<Animator>();
			List<int> list = new List<int>();
			for (int i = 0; i < animator.layerCount; i++)
			{
				string layerName = animator.GetLayerName(i);
				if (!layerName.Contains("face", StringComparison.OrdinalIgnoreCase) && !layerName.Contains("facial", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(i);
				}
			}
			m_layerToChangeW = list.ToArray();
		}

		protected override void AfterStartUnityEvent()
		{
			base.AfterStartUnityEvent();
			m_GrounderIkWeigthModificador = this.GetComponentEnRoot<ICharacterHighHeelable>().grounderIkWeigthModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_currentTipoPose = TipoDePose.None;
			m_lastFemaleAnimatedPoseIDs = (m_currentFemaleAnimatedPoseIDs = FemaleAnimatedPoseIDs.None);
			m_GrounderIkWeigthModificador.valor.valor = 1f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_GrounderIkWeigthModificador.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			bool flag = false;
			m_Animator.SetFloat(FemaleAnimatorVariables.HeroineScale, m_FemaleChar.escala);
			if (m_FemaleChar.isStared && m_currentFemaleAnimatedPoseIDs != m_FemaleAnimatedPoseIDs)
			{
				flag = true;
				m_lastFemaleAnimatedPoseIDs = m_currentFemaleAnimatedPoseIDs;
				m_currentFemaleAnimatedPoseIDs = m_FemaleAnimatedPoseIDs;
				m_Animator.SetInteger(FemaleAnimatorVariables.AnimPoseID, (int)m_currentFemaleAnimatedPoseIDs);
				tipoDePose = m_currentFemaleAnimatedPoseIDs.GetTipoDePoseDeAnimPose();
				UpdatePoseConfigClearing(force: true);
				UpdateSegundario();
				UpdatePoseConfig(force: true);
			}
			if (updatePose && !flag)
			{
				UpdateTipoDePose();
			}
			float target = ((m_currentFemaleAnimatedPoseIDs == FemaleAnimatedPoseIDs.None && EstaEnLocomotion()) ? 1f : 0f);
			for (int i = 1; i < m_layerToChangeW.Length; i++)
			{
				float weight = Mathf.MoveTowards(animator.GetLayerWeight(i), target, 3f * Time.deltaTime);
				animator.SetLayerWeight(i, weight);
			}
		}

		public override void ForceIdleState()
		{
			base.ForceIdleState();
			m_GrounderIkWeigthModificador.valor.valor = 1f;
		}

		public override bool EstaEnRecostadaState()
		{
			return animator.GetBool(FemaleAnimatorVariables.Recostada);
		}

		public override bool EstaRecostada()
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(0);
			bool flag = animator.IsInTransition(0);
			foreach (FemaleAnimatedRecostarseIDs item in typeof(FemaleAnimatedRecostarseIDs).GetEnumValoresLimpiosObject())
			{
				if (item != FemaleAnimatedRecostarseIDs.None)
				{
					string text = item.ToString();
					if ((!flag && currentAnimatorStateInfo.IsTag(text)) || (flag && nextAnimatorStateInfo.IsTag(text)))
					{
						return true;
					}
				}
			}
			return false;
		}

		public override bool EstaRecostada(FemaleAnimatedRecostarseIDs tipoDeRecostamiento)
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(0);
			string text = tipoDeRecostamiento.ToString();
			if (animator.IsInTransition(0) || !currentAnimatorStateInfo.IsTag(text))
			{
				if (animator.IsInTransition(0))
				{
					return nextAnimatorStateInfo.IsTag(text);
				}
				return false;
			}
			return true;
		}

		public override void RecostarseEnCurrentRecostable(FemaleAnimatedRecostarseIDs tipoDeRecostamiento)
		{
			if (animatedPoseID == (FemaleAnimatedPoseIDs)tipoDeRecostamiento)
			{
				return;
			}
			if (tipoDeRecostamiento == FemaleAnimatedRecostarseIDs.None)
			{
				LevantarseDeCurrentRecostable();
				return;
			}
			IRecostable recostable = base.currentRecostableOnRange;
			if (recostable != null)
			{
				UpdateSuperficieRecostadaValue(recostable, tipoDeRecostamiento);
				recostable.UpdateGoto(character);
				animatedPoseID = (FemaleAnimatedPoseIDs)tipoDeRecostamiento;
				if (m_SyncRootConSillaCoroutine != null)
				{
					StopCoroutine(m_SyncRootConSillaCoroutine);
				}
				m_SyncRootConSillaCoroutine = null;
				if (m_EsperarDesSentarseCoroutine != null)
				{
					StopCoroutine(m_EsperarDesSentarseCoroutine);
				}
				m_EsperarDesSentarseCoroutine = null;
				if (m_FollowDinamicOffSetDeSillaCoroutine != null)
				{
					StopCoroutine(m_FollowDinamicOffSetDeSillaCoroutine);
				}
				m_FollowDinamicOffSetDeSillaCoroutine = null;
				if (!EstaRecostada())
				{
					m_SyncRootConSillaCoroutine = StartCoroutine(SyncRootConRecostableRutine(recostable));
				}
				else
				{
					m_FollowDinamicOffSetDeSillaCoroutine = StartCoroutine(FollowDinamicOffSetDeSellaRutine(recostable));
				}
				m_EsperarDesSentarseCoroutine = StartCoroutine(EsperarDesRecostarseRutine(recostable));
			}
		}

		public override void LevantarseDeCurrentRecostable()
		{
			if (animatedPoseID == FemaleAnimatedPoseIDs.None)
			{
				return;
			}
			IRecostable recostable = base.currentRecostableOnRange;
			bool flag = animatedPoseID.EsRecostadaAnim();
			if (recostable == null)
			{
				if (flag)
				{
					animatedPoseID = FemaleAnimatedPoseIDs.None;
				}
			}
			else if (flag)
			{
				if (m_EsperarDesSentarseCoroutine == null)
				{
					m_EsperarDesSentarseCoroutine = StartCoroutine(EsperarDesRecostarseRutine(recostable));
				}
				if (flag)
				{
					animatedPoseID = FemaleAnimatedPoseIDs.None;
				}
			}
		}

		public void UpdateSuperficieRecostadaValue(IRecostable recostable, FemaleAnimatedRecostarseIDs tipoDeRecostamiento)
		{
			float num = m_FemaleChar.estatura * 0.5506608f;
			float value = recostable.worldAltura / num;
			m_Animator.SetFloat(FemaleAnimatorVariables.SuperficieRecostadaAlturaMod, value);
		}

		private IEnumerator SyncRootConRecostableRutine(IRecostable recostable)
		{
			Vector3 startPos = animator.transform.position;
			Quaternion startRot = animator.transform.rotation;
			AnimatorStateInfo animatorStateInfo;
			do
			{
				yield return null;
				animatorStateInfo = animator.GetNextAnimatorStateInfo(0);
			}
			while (!animatorStateInfo.IsTag("MainEntry"));
			bool flag = recostable.IsOnGotoPosition(character, 2f);
			while (animatorStateInfo.normalizedTime < 1f && animatorStateInfo.IsTag("MainEntry") && flag)
			{
				if (!animatedPoseID.EsRecostadaAnim())
				{
					yield break;
				}
				float num = Mathf.InverseLerp(0f, 0.45f, animatorStateInfo.normalizedTime).InPow(6f);
				Vector3 position = Vector3.Lerp(startPos, recostable.idleRootWorldPositon + (recostable.usaDinamicOffset ? recostable.dinamicOffset : Vector3.zero), num);
				Quaternion rotation = Quaternion.Slerp(startRot, recostable.worldRotation, num);
				animator.transform.SetPositionAndRotation(position, rotation);
				m_GrounderIkWeigthModificador.valor.valor = 1f - num;
				yield return null;
				animatorStateInfo = ((!animator.IsInTransition(0)) ? animator.GetCurrentAnimatorStateInfo(0) : animator.GetNextAnimatorStateInfo(0));
				flag = recostable.IsOnGotoPosition(character, 2f);
			}
			if (flag)
			{
				animator.transform.SetPositionAndRotation(recostable.idleRootWorldPositon + (recostable.usaDinamicOffset ? recostable.dinamicOffset : Vector3.zero), recostable.worldRotation);
				m_GrounderIkWeigthModificador.valor.valor = 0f;
			}
			m_SyncRootConSillaCoroutine = null;
			if (m_FollowDinamicOffSetDeSillaCoroutine != null)
			{
				StopCoroutine(m_FollowDinamicOffSetDeSillaCoroutine);
			}
			m_FollowDinamicOffSetDeSillaCoroutine = StartCoroutine(FollowDinamicOffSetDeSellaRutine(recostable));
		}

		private IEnumerator FollowDinamicOffSetDeSellaRutine(IRecostable recostable)
		{
			yield return null;
			while (EstaEnRecostadaState())
			{
				if (recostable.usaDinamicOffset)
				{
					animator.transform.position = recostable.idleRootWorldPositon + recostable.dinamicOffset;
				}
				yield return null;
			}
			m_FollowDinamicOffSetDeSillaCoroutine = null;
		}

		private IEnumerator EsperarDesRecostarseRutine(IRecostable recostable)
		{
			bool estabaRecostada = false;
			bool recostada;
			do
			{
				recostada = m_FemaleAnimatedPoseIDs.EsRecostadaAnim() || m_currentFemaleAnimatedPoseIDs.EsRecostadaAnim();
				estabaRecostada = estabaRecostada || recostada;
				yield return null;
			}
			while (recostada);
			if (estabaRecostada)
			{
				AnimatorStateInfo animatorStateInfo;
				do
				{
					yield return null;
					animatorStateInfo = animator.GetNextAnimatorStateInfo(0);
				}
				while (!animatorStateInfo.IsTag("MainExit"));
				if (m_FollowDinamicOffSetDeSillaCoroutine != null)
				{
					StopCoroutine(m_FollowDinamicOffSetDeSillaCoroutine);
				}
				m_FollowDinamicOffSetDeSillaCoroutine = null;
				bool flag = recostable.IsOnGotoPosition(character, 2f);
				while (animatorStateInfo.normalizedTime < 1f && animatorStateInfo.IsTag("MainExit") && flag)
				{
					float num = Mathf.InverseLerp(0.666f, 1f, animatorStateInfo.normalizedTime).OutPow(3f);
					Vector3 position = Vector3.Lerp(recostable.idleRootWorldPositon + (recostable.usaDinamicOffset ? recostable.dinamicOffset : Vector3.zero), recostable.gotoWorldPositon, num);
					m_GrounderIkWeigthModificador.valor.valor = num;
					animator.transform.position = position;
					yield return null;
					animatorStateInfo = ((!animator.IsInTransition(0)) ? animator.GetCurrentAnimatorStateInfo(0) : animator.GetNextAnimatorStateInfo(0));
					flag = recostable.IsOnGotoPosition(character, 2f);
				}
				if (flag)
				{
					animator.transform.position = recostable.gotoWorldPositon;
					m_GrounderIkWeigthModificador.valor.valor = 1f;
				}
			}
			m_EsperarDesSentarseCoroutine = null;
		}

		public void UpdateTipoDePose()
		{
			if (m_FemaleChar.isStared)
			{
				UpdatePoseConfigClearing();
				UpdateSegundario();
				UpdatePoseConfig();
			}
		}

		public override void OnPose()
		{
			m_current?.OnPose(m_AtadurasDePuppet);
		}

		private void UpdateSegundario()
		{
			m_Animator.SetBool(FemaleAnimatorVariables.EstaSentada, estadosSegundarios.estaSentada);
		}

		private void UpdatePoseConfigClearing(bool force = false)
		{
			if ((force || tipoDePose != m_currentTipoPose) && m_current != null)
			{
				m_current.ClearPose(m_AtadurasDePuppet);
				m_current = null;
			}
		}

		public override void UpdatePoseConfig(bool force = false)
		{
			if (!force && tipoDePose == m_currentTipoPose)
			{
				return;
			}
			if (!Singleton<FemalePosesConfigs>.instance.ContieneConfig(tipoDePose))
			{
				Debug.LogError("No se puede cambiar la pose a " + tipoDePose.ToString() + ", no existe configuracion.", this);
				tipoDePose = m_currentTipoPose;
				return;
			}
			m_currentTipoPose = tipoDePose;
			if (m_current != null)
			{
				m_current.ClearPose(m_AtadurasDePuppet);
			}
			m_current = new Pose(this, m_PuppetMaster, m_AtadurasDePuppet, m_FemaleChar.bodyAnimator, tipoDePose, m_lastFemaleAnimatedPoseIDs.EsRecostadaAnim() || m_currentFemaleAnimatedPoseIDs.EsRecostadaAnim());
			for (int i = 0; i < m_PuppetMaster.behaviours.Length; i++)
			{
				m_PuppetMaster.behaviours[i].enabled = m_currentTipoPose == TipoDePose.dePieRigida;
			}
			poseChanged?.Invoke(this);
		}

		public override void OnUpdateEvent2()
		{
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			UpdatePoseConfig(force: true);
		}

		public override void SetDefaultPose()
		{
			tipoDePose = TipoDePose.dePieRigida;
		}

		public override void SetIdlePoseStyle(float value)
		{
			try
			{
				m_Animator.SetFloat(FemaleAnimatorVariables.WalkLegsStyle, value);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exception ahead", base.gameObject);
				throw ex;
			}
		}

		public override void SetIdlePoseEmos(float extro, float grosera, float pervert, float timida, float asustada)
		{
			try
			{
				float value = 1f - Mathf.Clamp01(extro + grosera + pervert + timida + asustada);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseExtrovertida, extro);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseGrosera, grosera);
				m_Animator.SetFloat(FemaleAnimatorVariables.PosePervertida, pervert);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseTimida, timida);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseNormal, value);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseAsustada, asustada);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exception ahead", base.gameObject);
				throw ex;
			}
		}

		public override void SetFingersIdlePoseEmos(float extro, float grosera, float pervert, float timida, float asustada)
		{
			try
			{
				float value = 1f - Mathf.Clamp01(extro + grosera + pervert + timida + asustada);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseExtrovertidaFingers, extro);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseGroseraFingers, grosera);
				m_Animator.SetFloat(FemaleAnimatorVariables.PosePervertidaFingers, pervert);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseTimidaFingers, timida);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseNormalFingers, value);
				m_Animator.SetFloat(FemaleAnimatorVariables.PoseAsustadaFingers, asustada);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exception ahead", base.gameObject);
				throw ex;
			}
		}

		public override void Strafe(float horizontal, float vertical, float magnitude)
		{
			Vector2 vector = new Vector2(horizontal, vertical);
			if (vector.sqrMagnitude > 0f)
			{
				lastInputStrafeDirection = vector.normalized;
				lastInputStrafeDirectionPolarity = ((!(horizontal < 0f)) ? 1 : (-1));
			}
			float num = Mathf.Lerp(0.2f, 1f, magnitude);
			float value = lastInputStrafeDirection.x * num;
			float value2 = lastInputStrafeDirection.y * num;
			m_Animator.SetFloat(FemaleAnimatorVariables.Horizontal, value);
			m_Animator.SetFloat(FemaleAnimatorVariables.Vertical, value2);
			m_Animator.SetFloat(FemaleAnimatorVariables.Magnitude, (magnitude > 0f) ? num : magnitude);
		}

		public override void Walk(float horizontal, float vertical, float magnitude)
		{
			Strafe(horizontal, vertical, magnitude);
		}

		public override void Turn90(float weightPolarizado)
		{
			float x = m_Animator.GetFloat(FemaleAnimatorVariables.WalkLegsStyle);
			float value = Mathf.Lerp(0.5f, 0f, x.InPow(2f));
			m_Animator.SetFloat(FemaleAnimatorVariables.TurnTypeAngle, value);
			weightPolarizado = Mathf.Clamp(weightPolarizado, -1f, 1f);
			m_Animator.SetFloat(FemaleAnimatorVariables.TurnMagnitude, weightPolarizado);
		}

		public override void Turn180(float weightPolarizado)
		{
			float x = m_Animator.GetFloat(FemaleAnimatorVariables.WalkLegsStyle);
			float value = Mathf.Lerp(1f, 0f, x.InPow(2f));
			m_Animator.SetFloat(FemaleAnimatorVariables.TurnTypeAngle, value);
			weightPolarizado = Mathf.Clamp(weightPolarizado, -1f, 1f);
			m_Animator.SetFloat(FemaleAnimatorVariables.TurnMagnitude, weightPolarizado);
		}

		public override void StopMoving()
		{
			m_Animator.SetFloat(FemaleAnimatorVariables.Magnitude, 0f);
			m_Animator.SetFloat(FemaleAnimatorVariables.TurnMagnitude, 0f);
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "TEST Sentarse",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
			if (!animatedPoseID.EsRecostadaAnim())
			{
				ForzarRecostarseEn(FemaleAnimatedRecostarseIDs.sentarse, m_sillaTEST);
			}
			else
			{
				UpdateSuperficieRecostadaValue(m_sillaTEST, FemaleAnimatedRecostarseIDs.sentarse);
			}
		}
	}
}
