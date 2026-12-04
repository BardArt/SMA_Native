using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Battlehub.RTCommon;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Emociones
{
	public class ReactorCambioDeConsentPorFotoDespuesDeMoverBones : ReactorACalculoDeEstimulo<ICalculoDeEstimuloVisual>
	{
		private ConsentNecesario m_ConsentNecesario;

		private ConsentToHero m_ConsentToHero;

		private Personalidad m_Personalidad;

		private ConsentPorInteraciones m_ConsentPorInteraciones;

		private BoneGuiable[] m_customPoseBones;

		private Dictionary<ExposeToEditor, BoneGuiable> m_guaibleDeSelectable;

		private Dictionary<int, int> m_indexDeHumanBodyBones;

		[ReadOnlyUI]
		[SerializeField]
		private HumanBodyBones[] m_bonesGuiables;

		[SerializeField]
		private float[] m_currentSession;

		[SerializeField]
		private float[] m_overall;

		private Character m_Char;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ConsentToHero = this.GetComponentEnRoot<ConsentToHero>();
			if (m_ConsentToHero == null)
			{
				throw new ArgumentNullException("m_ConsentToHero", "m_ConsentToHero null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_ConsentPorInteraciones = this.GetComponentEnRoot<ConsentPorInteraciones>();
			if (m_ConsentPorInteraciones == null)
			{
				throw new ArgumentNullException("m_ConsentPorInteraciones", "m_ConsentPorInteraciones null reference.");
			}
			m_Char = this.GetComponentEnRoot<Character>();
			if (m_Char == null)
			{
				throw new ArgumentNullException("m_Char", "m_Char null reference.");
			}
			m_customPoseBones = this.GetComponentsEnRoot<BoneGuiable>();
			if (m_customPoseBones == null || m_customPoseBones.Length == 0)
			{
				throw new ArgumentNullException("m_customPoseBones", "m_customPoseBones null reference.");
			}
			m_guaibleDeSelectable = new Dictionary<ExposeToEditor, BoneGuiable>(m_customPoseBones.Length);
			BoneGuiable[] customPoseBones = m_customPoseBones;
			foreach (BoneGuiable boneGuiable in customPoseBones)
			{
				GizmoDeBone gizmoDeBone = boneGuiable.gizmoDeBone;
				if (!gizmoDeBone.isStared)
				{
					gizmoDeBone.ManualStart();
				}
				m_guaibleDeSelectable.Add(gizmoDeBone.selectable, boneGuiable);
			}
			m_bonesGuiables = m_customPoseBones.Select((BoneGuiable g) => g.boneInfo.humanBone).Distinct().ToArray();
			m_indexDeHumanBodyBones = new Dictionary<int, int>(m_bonesGuiables.Length);
			m_currentSession = new float[m_bonesGuiables.Length];
			m_overall = new float[m_bonesGuiables.Length];
			for (int num = 0; num < m_bonesGuiables.Length; num++)
			{
				m_indexDeHumanBodyBones.Add((int)m_bonesGuiables[num], num);
			}
			Subscribe();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subscribe();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Unsubscribe();
		}

		private void Subscribe()
		{
			BoneGuiable[] customPoseBones = m_customPoseBones;
			for (int i = 0; i < customPoseBones.Length; i++)
			{
				customPoseBones[i].gizmoDeBone.selectable.transformMoved += Selectable_transformMoved;
			}
		}

		private void Unsubscribe()
		{
			BoneGuiable[] customPoseBones = m_customPoseBones;
			foreach (BoneGuiable boneGuiable in customPoseBones)
			{
				if (boneGuiable?.gizmoDeBone?.selectable != null)
				{
					boneGuiable.gizmoDeBone.selectable.transformMoved -= Selectable_transformMoved;
				}
			}
		}

		private bool YaAceptoModelajePosando()
		{
			return MemoriaDeSMAModelosFemeninas.AceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, m_Char.ID_UnicoString);
		}

		private void Selectable_transformMoved(ExposeToEditor obj)
		{
			if (YaAceptoModelajePosando() && m_guaibleDeSelectable.TryGetValue(obj, out var value))
			{
				HumanBodyBones humanBone = value.boneInfo.humanBone;
				if (m_indexDeHumanBodyBones.TryGetValue((int)humanBone, out var value2))
				{
					obj.CalcularWeigthDeMovimiento(out var traslacionWeigth, out var rotacionWeigth);
					float num = Mathf.InverseLerp(0f, 3f, traslacionWeigth + rotacionWeigth);
					m_currentSession[value2] += num;
				}
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			if (calculo.estimulo.tipoDeEstimuloVisual != TipoDeEstimuloVisual.fotografiada)
			{
				return false;
			}
			if (calculo.emocion.reaccion != ReaccionHumana.placer)
			{
				return false;
			}
			if (!YaAceptoModelajePosando())
			{
				return false;
			}
			m_ConsentNecesario.EsConsentidoMaximoConJerarquia(calculo, out var offsetMod);
			if (offsetMod < 0.5f)
			{
				return false;
			}
			return true;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloVisual calculo)
		{
			if (m_ConsentPorInteraciones.alMaximo || m_ConsentToHero.valueAtMax)
			{
				return false;
			}
			MapaDePersonalidad personalidad = m_Personalidad.currentPersonalidad.personalidad;
			if (personalidad == null)
			{
				return false;
			}
			float num = personalidad.CurrentMaxConsentPorInteraciones() / 1.5f / (float)m_bonesGuiables.Length;
			float num2 = 0f;
			for (int i = 0; i < m_currentSession.Length; i++)
			{
				float num3 = m_overall[i];
				if (!(num3 >= 1f))
				{
					float num4 = Mathf.Clamp01(m_currentSession[i]) * num;
					m_overall[i] = Mathf.Clamp01(num3 + m_currentSession[i]);
					m_currentSession[i] = 0f;
					num2 += num4;
				}
			}
			if (num2 > 0f)
			{
				m_ConsentPorInteraciones.Cambiar(num2, calculo);
				return true;
			}
			return false;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}
	}
}
