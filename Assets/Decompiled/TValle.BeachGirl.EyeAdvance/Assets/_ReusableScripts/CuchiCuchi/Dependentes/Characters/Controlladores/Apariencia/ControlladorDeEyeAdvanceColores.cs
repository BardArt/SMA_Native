using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Apariencia
{
	public class ControlladorDeEyeAdvanceColores : AplicableBehaviour
	{
		private Transform m_eyeL;

		private Transform m_eyeR;

		[ReadOnlyUI]
		[SerializeField]
		private Renderer m_eyeLRenderer;

		[ReadOnlyUI]
		[SerializeField]
		private Renderer m_eyeRRenderer;

		private Animator m_anim;

		private ICharacter m_character;

		public ValorDeColorHSV colorDeOjoL = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeOjoR = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeScleraL = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeScleraR = new ValorDeColorHSV();

		private int m_OjoColorField;

		private int m_ScleraColorField;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_anim = m_character.bodyAnimator;
			if (m_anim == null)
			{
				throw new ArgumentNullException("m_anim", "m_anim null reference.");
			}
			m_eyeL = m_anim.GetBoneTransform(HumanBodyBones.LeftEye);
			m_eyeR = m_anim.GetBoneTransform(HumanBodyBones.RightEye);
			m_eyeLRenderer = m_eyeL.GetComponentInChildren<Renderer>();
			m_eyeRRenderer = m_eyeR.GetComponentInChildren<Renderer>();
			m_character.loadingApareienciaFisica += M_character_stared;
		}

		private void M_character_stared(ICharacter obj)
		{
			_ = m_character.bodyAnimator;
			m_OjoColorField = Shader.PropertyToID("_irisColor");
			m_ScleraColorField = Shader.PropertyToID("_scleraColor");
			LoadDefaults();
			ActualizarOjos();
		}

		private void LoadDefaults()
		{
			ValoresFlotantesMateriales.LoadDefaultColor(m_eyeLRenderer.sharedMaterial, m_OjoColorField, colorDeOjoL, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_eyeLRenderer.sharedMaterial, m_ScleraColorField, colorDeScleraL, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_eyeRRenderer.sharedMaterial, m_OjoColorField, colorDeOjoR, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_eyeRRenderer.sharedMaterial, m_ScleraColorField, colorDeScleraR, this);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "ActualizarPiel"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			ActualizarOjos();
		}

		public void ActualizarOjos()
		{
			ActualizarOjoL();
			ActualizarOjoR();
		}

		public void ActualizarOjoL()
		{
			ValoresFlotantesMateriales.Set(m_eyeLRenderer.sharedMaterial, m_OjoColorField, colorDeOjoL.colorCalculado, this);
			ValoresFlotantesMateriales.Set(m_eyeLRenderer.sharedMaterial, m_ScleraColorField, colorDeScleraL.colorCalculado, this);
		}

		public void ActualizarOjoR()
		{
			ValoresFlotantesMateriales.Set(m_eyeRRenderer.sharedMaterial, m_OjoColorField, colorDeOjoR.colorCalculado, this);
			ValoresFlotantesMateriales.Set(m_eyeRRenderer.sharedMaterial, m_ScleraColorField, colorDeScleraR.colorCalculado, this);
		}
	}
}
