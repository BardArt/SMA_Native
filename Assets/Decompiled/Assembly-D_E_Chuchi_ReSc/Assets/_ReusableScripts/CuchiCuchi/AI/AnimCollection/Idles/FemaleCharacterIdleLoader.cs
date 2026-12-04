using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Animations;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.Globales.Updater;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.AnimCollection.Idles
{
	[RequireComponent(typeof(FemaleAnimController))]
	public class FemaleCharacterIdleLoader : AplicableCustomMonobehaviour
	{
		[Serializable]
		public class Emociones
		{
			public float extro;

			public float grosera;

			public float pervert;

			public float timida;

			public float asustada;

			public void Clear()
			{
				extro = 0f;
				grosera = 0f;
				pervert = 0f;
				timida = 0f;
				asustada = 0f;
			}
		}

		[SerializeField]
		private float m_overrideIdlePoseStyle = -1f;

		private FemaleAnimController m_AnimController;

		private Character m_Character;

		private Personalidad m_personalidad;

		private GlobalUpdater.Corrutina m_updatePoseEmoWeightsCorutina;

		private GlobalUpdater.Corrutina m_updatePoseEmoCorutina;

		[ReadOnlyUI]
		[SerializeField]
		private Emociones m_targets = new Emociones();

		[ReadOnlyUI]
		[SerializeField]
		private Emociones m_currents = new Emociones();

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastModelajeAnimValue;

		[ReadOnlyUI]
		[SerializeField]
		private Emociones m_targetsFingers = new Emociones();

		[ReadOnlyUI]
		[SerializeField]
		private Emociones m_currentsFingers = new Emociones();

		[ConstraintType(typeof(IFemeninityWeightProducer), true)]
		[SerializeField]
		private List<UnityEngine.Object> m_weigthsV2 = new List<UnityEngine.Object>();

		private Emociones vels = new Emociones();

		private Emociones FingersVel = new Emociones();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AnimController = GetComponent<FemaleAnimController>();
			m_Character = this.GetComponentEnRoot<Character>();
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_Character.charMemoryLoaded += M_Character_memoryLoaded;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updatePoseEmoWeightsCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, UpdatePoseEmoWeightsRutina());
			m_updatePoseEmoCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, UpdatePoseEmoRutina());
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updatePoseEmoWeightsCorutina != null)
			{
				GlobalUpdater.instancia.StopCorrutina(m_updatePoseEmoWeightsCorutina);
			}
			if (m_updatePoseEmoCorutina != null)
			{
				GlobalUpdater.instancia.StopCorrutina(m_updatePoseEmoCorutina);
			}
			m_targets.Clear();
			m_currents.Clear();
			m_targetsFingers.Clear();
			m_currentsFingers.Clear();
		}

		private void M_Character_memoryLoaded(Character obj)
		{
			UpdatePose();
		}

		public void UpdatePose()
		{
			m_weigthsV2 = this.GetComponentsEnRoot<IFemeninityWeightProducer>().Cast<UnityEngine.Object>().ToList();
			UpdateIdlePoseStyle();
			UpdatePoseEmoWeights();
			UpdatePoseEmo();
			m_AnimController.currentPose = TipoDePose.dePieRigida;
		}

		public void UpdateIdlePoseStyle()
		{
			if (m_overrideIdlePoseStyle < 0f)
			{
				if (m_weigthsV2.Count == 0)
				{
					float weigthDeScore = m_personalidad.GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
					m_lastModelajeAnimValue = weigthDeScore;
					m_lastModelajeAnimValue = m_lastModelajeAnimValue.InInOutOutPow(2f, 2f, 0.3333f);
					m_lastModelajeAnimValue = 1f - Mathf.Clamp01(m_lastModelajeAnimValue);
					Debug.LogWarning("No femeninity w getter found in character");
				}
				else
				{
					m_lastModelajeAnimValue = 1f - m_weigthsV2.CalculeFemeninityFrom();
				}
				m_AnimController.SetIdlePoseStyle(m_lastModelajeAnimValue);
			}
			else
			{
				m_AnimController.SetIdlePoseStyle(m_overrideIdlePoseStyle);
			}
		}

		public void UpdatePoseEmoWeights()
		{
			float a = m_personalidad.extroversionExgeradoPorEmociones.InPow(2f);
			float b = m_personalidad.iRespetoExgeradoPorEmociones.InPow(2f);
			float c = Mathf.Max(m_personalidad.perverticidadExgeradoPorEmociones, m_personalidad.exhibicionismoExgeradoPorEmociones).InPow(2f);
			float d = m_personalidad.timidezExgeradoPorEmociones.InPow(2f);
			float e = m_personalidad.terrorExgeradoPorEmociones.InPow(2f);
			float weigthDeScore = m_personalidad.GetTraitScore(TraitHumano.mimicas).GetWeigthDeScore();
			MathfExtension.ExagerarWeigths(ref a, ref b, ref c, ref d, ref e, 2f);
			float num = MathfExtension.LerpConMedio(0.7f, 0.85f, 1f, weigthDeScore);
			float num2 = MathfExtension.LerpConMedio(0.5f, 0.75f, 1f, weigthDeScore);
			float num3 = MathfExtension.LerpConMedio(0.5f, 0.75f, 1f, weigthDeScore);
			float num4 = MathfExtension.LerpConMedio(0.5f, 0.75f, 1f, weigthDeScore);
			float num5 = MathfExtension.LerpConMedio(0.5f, 0.75f, 1f, weigthDeScore);
			m_targets.extro = a * num;
			m_targets.grosera = b * num2;
			m_targets.pervert = c * num3;
			m_targets.timida = d * num4;
			m_targets.asustada = e * num5;
			m_targetsFingers.extro = m_personalidad.extroversionExgeradoPorEmociones.OutPow(2f);
			m_targetsFingers.grosera = m_personalidad.iRespetoExgeradoPorEmociones.OutPow(2f);
			m_targetsFingers.pervert = Mathf.Max(m_personalidad.perverticidadExgeradoPorEmociones, m_personalidad.exhibicionismoExgeradoPorEmociones).OutPow(2f);
			m_targetsFingers.timida = m_personalidad.timidezExgeradoPorEmociones.OutPow(2f);
			m_targetsFingers.asustada = m_personalidad.terrorExgeradoPorEmociones.OutPow(2f);
			MathfExtension.ExagerarWeigths(ref m_targetsFingers.extro, ref m_targetsFingers.grosera, ref m_targetsFingers.pervert, ref m_targetsFingers.timida, ref m_targetsFingers.asustada, 2f);
		}

		public void UpdatePoseEmo()
		{
			m_currents.extro = MathfExtension.SmoothDamp(m_currents.extro, m_targets.extro, ref vels.extro, 0.333f, 1f);
			m_currents.grosera = MathfExtension.SmoothDamp(m_currents.grosera, m_targets.grosera, ref vels.grosera, 0.333f, 1f);
			m_currents.pervert = MathfExtension.SmoothDamp(m_currents.pervert, m_targets.pervert, ref vels.pervert, 0.333f, 1f);
			m_currents.timida = MathfExtension.SmoothDamp(m_currents.timida, m_targets.timida, ref vels.timida, 0.333f, 1f);
			m_currents.asustada = MathfExtension.SmoothDamp(m_currents.asustada, m_targets.asustada, ref vels.asustada, 0.333f, 1f);
			m_AnimController.SetIdlePoseEmos(m_currents.extro, m_currents.grosera, m_currents.pervert, m_currents.timida, m_currents.asustada);
			m_currentsFingers.extro = MathfExtension.SmoothDamp(m_currentsFingers.extro, m_targetsFingers.extro, ref FingersVel.extro, 0.333f, 1f);
			m_currentsFingers.grosera = MathfExtension.SmoothDamp(m_currentsFingers.grosera, m_targetsFingers.grosera, ref FingersVel.grosera, 0.333f, 1f);
			m_currentsFingers.pervert = MathfExtension.SmoothDamp(m_currentsFingers.pervert, m_targetsFingers.pervert, ref FingersVel.pervert, 0.333f, 1f);
			m_currentsFingers.timida = MathfExtension.SmoothDamp(m_currentsFingers.timida, m_targetsFingers.timida, ref FingersVel.timida, 0.333f, 1f);
			m_currentsFingers.asustada = MathfExtension.SmoothDamp(m_currentsFingers.asustada, m_targetsFingers.asustada, ref FingersVel.asustada, 0.333f, 1f);
			m_AnimController.SetFingersIdlePoseEmos(m_currentsFingers.extro, m_currentsFingers.grosera, m_currentsFingers.pervert, m_currentsFingers.timida, m_currentsFingers.asustada);
		}

		private IEnumerator UpdatePoseEmoWeightsRutina()
		{
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(2f.Random(0.1f));
			while (true)
			{
				yield return w;
				UpdatePoseEmoWeights();
			}
		}

		private IEnumerator UpdatePoseEmoRutina()
		{
			while (true)
			{
				yield return null;
				UpdatePoseEmo();
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			UpdatePose();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Re aplicar"
			};
		}
	}
}
