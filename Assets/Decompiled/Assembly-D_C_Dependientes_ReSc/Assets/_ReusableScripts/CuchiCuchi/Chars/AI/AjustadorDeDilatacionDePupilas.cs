using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.EyeAdvance;
using Assets._ReusableScripts.Globales;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.AI
{
	public class AjustadorDeDilatacionDePupilas : CustomUpdatedMonobehaviourBase
	{
		public float iluminacionCoolDownV2 = 0.666f;

		public float distanciaFocaCoolDown = 0.2f;

		public float sensibilidadALaLuz = 40f;

		public float sensibilidadALaLuzInPower = 0.1f;

		public float maxDilatacionPorLuzV2 = 0.7f;

		public float maxDilatacionPorPlacerV2 = 0.67f;

		private ControlDeDilatacionDePupila ojoL;

		private ControlDeDilatacionDePupila ojoR;

		private Character m_owner;

		private Placer m_Placer;

		private Arousal m_Arousal;

		private ConsentToHero m_ConsentToHero;

		private CoolDown m_iluminacionCoolDown = new CoolDown();

		private CoolDown m_distanciaFocalCoolDown = new CoolDown();

		[ReadOnlyUI]
		[SerializeField]
		private float m_DistanciaFocalDilatacion;

		[ReadOnlyUI]
		[SerializeField]
		private float m_illuminacionDilatacion;

		[ReadOnlyUI]
		[SerializeField]
		private float m_emocionesMinDialatacion;

		[ReadOnlyUI]
		[SerializeField]
		private float m_intensidadTotal;

		private Light[] m_lucesPropias;

		public bool ignorarDistanciaFocal;

		public bool ignorarIluminacion;

		private static List<LuzEnEscena> lucesIluminando_TEMP = new List<LuzEnEscena>();

		private static List<float> intensidadesMods_TEMP = new List<float>();

		public sealed override int updateEvent1Index => 70;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = GetComponentInParent<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			m_owner.stared += Cha_stared;
		}

		private void Cha_stared(object obj)
		{
			m_Placer = ((MonoBehaviour)obj).GetComponentInChildren<Placer>();
			m_Arousal = ((MonoBehaviour)obj).GetComponentInChildren<Arousal>();
			m_ConsentToHero = ((MonoBehaviour)obj).GetComponentInChildren<ConsentToHero>();
			Animator componentInChildren = ((MonoBehaviour)obj).GetComponentInChildren<Animator>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			ojoL = componentInChildren.GetBoneTransform(HumanBodyBones.LeftEye).GetComponentInChildren<ControlDeDilatacionDePupila>();
			ojoR = componentInChildren.GetBoneTransform(HumanBodyBones.RightEye).GetComponentInChildren<ControlDeDilatacionDePupila>();
			if (ojoL == null)
			{
				throw new ArgumentNullException("ojoL", "ojoL null reference.");
			}
			if (ojoR == null)
			{
				throw new ArgumentNullException("ojoR", "ojoR null reference.");
			}
			m_lucesPropias = ((MonoBehaviour)obj).GetComponentsInChildren<Light>();
		}

		public sealed override void OnUpdateEvent1()
		{
			if (ojoL == null || ojoR == null)
			{
				Debug.LogWarning("No se encontro ojo izq o der", this);
				return;
			}
			m_emocionesMinDialatacion = ObtenerTamañoMinimoDePupilas();
			float num = (ignorarDistanciaFocal ? 1f : ObtenerFactorDilatacionPorDistanciaFocal());
			float b = (ignorarIluminacion ? 1f : ObtenerTamañoPorIluminacion()) * num;
			ojoL.dilatacion = (ojoR.dilatacion = Mathf.Max(m_emocionesMinDialatacion, b));
		}

		private float ObtenerTamañoPorIluminacion()
		{
			if (m_iluminacionCoolDown.isOn)
			{
				return m_illuminacionDilatacion;
			}
			m_iluminacionCoolDown.ApplyNextRandomMod(iluminacionCoolDownV2, 0.33f);
			float a = CalcularIluminParaOjo(ojoL);
			float b = CalcularIluminParaOjo(ojoR);
			m_illuminacionDilatacion = Mathf.Min(a, b);
			return m_illuminacionDilatacion;
		}

		private float CalcularIluminParaOjo(ControlDeDilatacionDePupila ojo)
		{
			if (!ojo.render.isVisible)
			{
				return m_illuminacionDilatacion;
			}
			try
			{
				if (!Singleton<LucesEnEscena>.instance.ObjetoEsIluminado(m_owner.transform, ojo.render, 0.02f * m_owner.escala, ojo.transform.forward, lucesIluminando_TEMP, intensidadesMods_TEMP, null, m_lucesPropias, ojo.posicionDePupilaGlobal))
				{
					return maxDilatacionPorLuzV2;
				}
				m_intensidadTotal = 0f;
				for (int i = 0; i < lucesIluminando_TEMP.Count; i++)
				{
					LuzEnEscena luzEnEscena = lucesIluminando_TEMP[i];
					m_intensidadTotal += luzEnEscena.lightData.intensity * luzEnEscena.influenciaMod * intensidadesMods_TEMP[i];
				}
				float t = 1f - Mathf.InverseLerp(0f, m_intensidadTotal, sensibilidadALaLuz).InPow(sensibilidadALaLuzInPower);
				return Mathf.Lerp(maxDilatacionPorLuzV2, 0f, t);
			}
			finally
			{
				lucesIluminando_TEMP.Clear();
				intensidadesMods_TEMP.Clear();
			}
		}

		private float ObtenerTamañoMinimoDePupilas()
		{
			float x = 0f;
			float x2 = 0f;
			float x3 = 0f;
			if (m_Placer != null)
			{
				x = m_Placer.value.mod;
			}
			if (m_Arousal != null)
			{
				x2 = m_Arousal.value.mod;
			}
			if (m_ConsentToHero != null)
			{
				x3 = m_ConsentToHero.valorNoLimitado / 100f;
			}
			float b = Mathf.Lerp(0f, maxDilatacionPorPlacerV2, x.InPow(2f));
			float a = Mathf.Lerp(0f, maxDilatacionPorPlacerV2, x2.OutPow(2f));
			float a2 = Mathf.Lerp(0f, maxDilatacionPorPlacerV2, x3.InPow(2f));
			return Mathf.Max(a, Mathf.Max(a2, b));
		}

		private float ObtenerFactorDilatacionPorDistanciaFocal()
		{
			if (!m_distanciaFocalCoolDown.isOn)
			{
				m_distanciaFocalCoolDown.ApplyNextRandomMod(distanciaFocaCoolDown, 0.33f);
				Vector3 position = ojoR.transform.position;
				Vector3 position2 = ojoL.transform.position;
				Vector3 forward = ojoR.transform.forward;
				Vector3 forward2 = ojoL.transform.forward;
				Vector3 vector = (position + position2) / 2f;
				Vector3 closestPointLine;
				Vector3 closestPointLine2;
				float value = ((!(Vector3.Angle(forward, forward2) > 2f) || !Math3d.ClosestPointsOnTwoLines(out closestPointLine, out closestPointLine2, position, forward, position2, forward2)) ? 0.6f : Mathf.Clamp(((closestPointLine + closestPointLine2) / 2f - vector).magnitude * 1.05f, 0.1f, 0.6f));
				float t = Mathf.InverseLerp(0.6f, 0.1f, value).InPow(2f);
				m_DistanciaFocalDilatacion = Mathf.Lerp(1f, 0f, t);
			}
			return m_DistanciaFocalDilatacion;
		}
	}
}
