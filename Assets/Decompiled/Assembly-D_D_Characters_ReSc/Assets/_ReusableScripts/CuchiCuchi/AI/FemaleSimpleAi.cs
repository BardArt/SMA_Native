using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class FemaleSimpleAi : CharAi
	{
		public class HoleTraitsAdmin
		{
			[Serializable]
			public struct TraitsHumano
			{
				public TraitHumano tightness;

				public TraitHumano tightnessEndurance;

				public TraitHumano endurance;
			}

			[ReadOnlyUI]
			[SerializeField]
			private bool m_isInit;

			private TraitsHumano m_traitsHumano;

			private HoleController m_holeController;

			private IHoleDesgastable m_organController;

			private ModificadorDeFloat m_TightnessMod;

			private ModificadorDeFloat m_TightnessModTime;

			private ModificadorDeFloat m_TightnessEnduranceMod;

			private ModificadorDeFloat m_EnduranceMotionMod;

			private ModificadorDeFloat m_EnduranceProfunidadMod;

			private ModificadorDeFloat m_EnduranceAnchuraMod;

			public void Init(FemaleSimpleAi owner, TraitsHumano traitsHumano, HoleController holeController, IHoleDesgastable organController)
			{
				if (holeController == null)
				{
					throw new ArgumentNullException("holeController", "holeController null reference.");
				}
				if (organController == null)
				{
					throw new ArgumentNullException("organController", "organController null reference.");
				}
				m_holeController = holeController;
				m_organController = organController;
				m_TightnessMod = holeController.modificableDePenetracionDamper.ObtenerModificadorNotNull(owner);
				m_TightnessModTime = holeController.timeTryingToOpenHoleModificable.ObtenerModificadorNotNull(owner);
				m_TightnessEnduranceMod = holeController.modificableDeDamperOnWeigth.ObtenerModificadorNotNull(owner);
				m_EnduranceMotionMod = organController.motion.modificable.ObtenerModificadorNotNull(owner);
				m_EnduranceProfunidadMod = organController.profundidad.modificable.ObtenerModificadorNotNull(owner);
				m_EnduranceAnchuraMod = organController.anchura.modificable.ObtenerModificadorNotNull(owner);
				if (traitsHumano.tightness == TraitHumano.none || traitsHumano.tightnessEndurance == TraitHumano.none || traitsHumano.endurance == TraitHumano.none)
				{
					throw new InvalidOperationException();
				}
				m_traitsHumano = traitsHumano;
				m_isInit = true;
			}

			public void Apply(FemaleSimpleAi owner)
			{
				if (m_isInit)
				{
					ApplyTightness(owner.m_Personalidad.GetTraitScore(m_traitsHumano.tightness));
					ApplyTightnessEndurance(owner.m_Personalidad.GetTraitScore(m_traitsHumano.tightnessEndurance));
					ApplyEndurance(owner.m_Personalidad.GetTraitScore(m_traitsHumano.endurance));
				}
			}

			private void ApplyTightness(HumanTraitScore score)
			{
				switch (score)
				{
				case HumanTraitScore.normal:
					m_TightnessMod.valor.valor = 1f;
					m_TightnessModTime.valor.valor = 1f;
					break;
				case HumanTraitScore.alto:
					m_TightnessMod.valor.valor = 1.5f;
					m_TightnessModTime.valor.valor = 2f;
					break;
				case HumanTraitScore.muyAlto:
					m_TightnessMod.valor.valor = 2f;
					m_TightnessModTime.valor.valor = 3f;
					break;
				case HumanTraitScore.bajo:
					m_TightnessMod.valor.valor = 0.75f;
					m_TightnessModTime.valor.valor = 0.5f;
					break;
				case HumanTraitScore.muyBajo:
					m_TightnessMod.valor.valor = 0.5f;
					m_TightnessModTime.valor.valor = 0.25f;
					break;
				default:
					throw new ArgumentOutOfRangeException(score.ToString());
				}
			}

			private void ApplyTightnessEndurance(HumanTraitScore score)
			{
				switch (score)
				{
				case HumanTraitScore.normal:
					m_TightnessEnduranceMod.valor.valor = 1f;
					break;
				case HumanTraitScore.alto:
					m_TightnessEnduranceMod.valor.valor = 1.25f;
					break;
				case HumanTraitScore.muyAlto:
					m_TightnessEnduranceMod.valor.valor = 1.5f;
					break;
				case HumanTraitScore.bajo:
					m_TightnessEnduranceMod.valor.valor = 0.7f;
					break;
				case HumanTraitScore.muyBajo:
					m_TightnessEnduranceMod.valor.valor = 0.4f;
					break;
				default:
					throw new ArgumentOutOfRangeException(score.ToString());
				}
			}

			private void ApplyEndurance(HumanTraitScore score)
			{
				switch (score)
				{
				case HumanTraitScore.normal:
					m_EnduranceMotionMod.valor.valor = (m_EnduranceProfunidadMod.valor.valor = (m_EnduranceAnchuraMod.valor.valor = 1f));
					break;
				case HumanTraitScore.alto:
					m_EnduranceMotionMod.valor.valor = (m_EnduranceProfunidadMod.valor.valor = (m_EnduranceAnchuraMod.valor.valor = 0.875f));
					break;
				case HumanTraitScore.muyAlto:
					m_EnduranceMotionMod.valor.valor = (m_EnduranceProfunidadMod.valor.valor = (m_EnduranceAnchuraMod.valor.valor = 0.75f));
					break;
				case HumanTraitScore.bajo:
					m_EnduranceMotionMod.valor.valor = (m_EnduranceProfunidadMod.valor.valor = (m_EnduranceAnchuraMod.valor.valor = 1.25f));
					break;
				case HumanTraitScore.muyBajo:
					m_EnduranceMotionMod.valor.valor = (m_EnduranceProfunidadMod.valor.valor = (m_EnduranceAnchuraMod.valor.valor = 1.5f));
					break;
				default:
					throw new ArgumentOutOfRangeException(score.ToString());
				}
			}

			public void Destroy()
			{
				m_holeController = null;
				m_organController = null;
				m_TightnessMod?.TryRemoverDeOwner();
				m_TightnessModTime?.TryRemoverDeOwner();
				m_TightnessEnduranceMod?.TryRemoverDeOwner();
				m_EnduranceMotionMod?.TryRemoverDeOwner();
				m_EnduranceProfunidadMod?.TryRemoverDeOwner();
				m_EnduranceAnchuraMod?.TryRemoverDeOwner();
			}
		}

		private FemaleChar m_FemaleChar;

		private Personalidad m_Personalidad;

		private EmocionesFemeninas m_EmocionesHumanas;

		private ControlladorDeGestosFacialesEmocionales m_ControlladorDeGestosFaciales;

		private ControladoresBasicosDeFemale m_ControladoresBasicosDeFemale;

		private Animator m_Animator;

		private RespiracionEngine m_RespiracionEngine;

		private HoleTraitsAdmin m_anus = new HoleTraitsAdmin();

		private HoleTraitsAdmin m_vag = new HoleTraitsAdmin();

		private HoleTraitsAdmin m_boca = new HoleTraitsAdmin();

		[SerializeField]
		private ModificadorDeFloat m_demandaDeOxigenoMod;

		[SerializeField]
		private ModificableDeBool m_IsInteractingWithHerHandLMassageOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificableDeBool m_IsInteractingWithHerHandRMassageOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificableDeBool m_IsInteractingWithHerHandLSexOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificableDeBool m_IsInteractingWithHerHandRSexOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleChar = GetComponentInParent<FemaleChar>();
			if (m_FemaleChar == null)
			{
				throw new ArgumentNullException("m_FemaleChar", "m_FemaleChar null reference.");
			}
			m_Animator = m_FemaleChar.GetComponentInChildren<Animator>();
			m_Personalidad = GetComponentInChildren<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_EmocionesHumanas = GetComponentInChildren<EmocionesFemeninas>();
			if (m_EmocionesHumanas == null)
			{
				throw new ArgumentNullException("m_EmocionesHumanas", "m_EmocionesHumanas null reference.");
			}
			m_ControladoresBasicosDeFemale = m_FemaleChar.GetComponentInChildren<ControladoresBasicosDeFemale>();
			m_ControlladorDeGestosFaciales = m_FemaleChar.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
			m_RespiracionEngine = m_FemaleChar.GetComponentInChildren<RespiracionEngine>();
			m_Personalidad.stared += M_Personalidad_stared;
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		private void M_Personalidad_stared(object obj)
		{
			if (m_ControladoresBasicosDeFemale?.anusController?.anusHoleController != null)
			{
				m_anus.Init(this, new HoleTraitsAdmin.TraitsHumano
				{
					tightness = TraitHumano.anusTightness,
					tightnessEndurance = TraitHumano.anusTightnessEndurance,
					endurance = TraitHumano.anusEndurance
				}, m_ControladoresBasicosDeFemale.anusController.anusHoleController, m_ControladoresBasicosDeFemale.anusController);
			}
			if (m_ControladoresBasicosDeFemale?.vagController?.vagHoleController != null)
			{
				m_vag.Init(this, new HoleTraitsAdmin.TraitsHumano
				{
					tightness = TraitHumano.vagTightness,
					tightnessEndurance = TraitHumano.vagTightnessEndurance,
					endurance = TraitHumano.vagEndurance
				}, m_ControladoresBasicosDeFemale.vagController.vagHoleController, m_ControladoresBasicosDeFemale.vagController);
			}
			if (m_ControladoresBasicosDeFemale?.bocaController?.bocaHoleController != null)
			{
				m_boca.Init(this, new HoleTraitsAdmin.TraitsHumano
				{
					tightness = TraitHumano.bocaTightness,
					tightnessEndurance = TraitHumano.bocaTightnessEndurance,
					endurance = TraitHumano.bocaEndurance
				}, m_ControladoresBasicosDeFemale.bocaController.bocaHoleController, m_ControladoresBasicosDeFemale.bocaController);
			}
			Apply(force: true);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_demandaDeOxigenoMod?.TryRemoverDeOwner();
			m_anus?.Destroy();
			m_vag?.Destroy();
			m_boca?.Destroy();
		}

		public ModificableDeBool GetIsInteractingWithHerHandsMassageModificable(Side side)
		{
			return side switch
			{
				Side.L => m_IsInteractingWithHerHandLMassageOR, 
				Side.R => m_IsInteractingWithHerHandRMassageOR, 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}

		public ModificableDeBool GetIsInteractingWithHerHandsSexModificable(Side side)
		{
			return side switch
			{
				Side.L => m_IsInteractingWithHerHandLSexOR, 
				Side.R => m_IsInteractingWithHerHandRSexOR, 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}

		public bool GetIsInteractingWithHerHandsMassage(Side side)
		{
			return side switch
			{
				Side.L => m_IsInteractingWithHerHandLMassageOR.Or(valor: false), 
				Side.R => m_IsInteractingWithHerHandRMassageOR.Or(valor: false), 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}

		public bool GetIsInteractingWithHerHandsSex(Side side)
		{
			return side switch
			{
				Side.L => m_IsInteractingWithHerHandLSexOR.Or(valor: false), 
				Side.R => m_IsInteractingWithHerHandRSexOR.Or(valor: false), 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}

		public void Apply(bool force)
		{
			ApplyTraits();
			ApplyFacialDirections(force);
		}

		public void ApplyTraits()
		{
			ApplyGestosTraits();
			m_anus.Apply(this);
			m_vag.Apply(this);
			ApplyRespiracionFrecuencia();
		}

		public void ApplyFacialDirections(bool force)
		{
			ControlladorDeGestosFacialesEmocionales componentEnCharacter = this.GetComponentEnCharacter<ControlladorDeGestosFacialesEmocionales>();
			if (!(componentEnCharacter == null))
			{
				if (m_Personalidad.currentPersonalidad.personalidad.facialDirection == Vector2.zero)
				{
					Debug.LogWarning("facialDirection es vector zero", base.gameObject);
				}
				if (m_Personalidad.currentPersonalidad.personalidad.bocalDirection == Vector2.zero)
				{
					Debug.LogWarning("bocalDirection es vector zero", base.gameObject);
				}
				componentEnCharacter.expresionsXYValues.userTargetFacialDirection = m_Personalidad.currentPersonalidad.personalidad.facialDirection;
				componentEnCharacter.expresionsXYValues.userTargetBocalDirection = m_Personalidad.currentPersonalidad.personalidad.bocalDirection;
				if (force)
				{
					componentEnCharacter.expresionsXYValues.currentFacialDirection = m_Personalidad.currentPersonalidad.personalidad.facialDirection;
					componentEnCharacter.expresionsXYValues.currentBocalDirection = m_Personalidad.currentPersonalidad.personalidad.bocalDirection;
				}
			}
		}

		private void ApplyRespiracionFrecuencia()
		{
			if (!(m_RespiracionEngine == null))
			{
				m_demandaDeOxigenoMod?.TryRemoverDeOwner();
				m_demandaDeOxigenoMod = m_RespiracionEngine.demandaDeOxigenoAntesDeCansanrseModificable.ObtenerModificadorNotNull(this);
				float valor = 1f;
				switch (m_Personalidad.GetTraitScore(TraitHumano.estadoFisico))
				{
				case HumanTraitScore.alto:
					valor = 2f / 3f;
					break;
				case HumanTraitScore.muyAlto:
					valor = 4f / 9f;
					break;
				case HumanTraitScore.bajo:
					valor = 1.5f;
					break;
				case HumanTraitScore.muyBajo:
					valor = 2.25f;
					break;
				}
				m_demandaDeOxigenoMod.valor.valor = valor;
			}
		}

		private void ApplyGestosTraits()
		{
			if (!(m_ControlladorDeGestosFaciales == null))
			{
				float num = 1f;
				float modDeExagerarPower = 1f;
				switch (m_Personalidad.GetTraitScore(TraitHumano.muecas))
				{
				case HumanTraitScore.alto:
					num = 1.5f;
					modDeExagerarPower = 1.25f;
					break;
				case HumanTraitScore.muyAlto:
					num = 3f;
					modDeExagerarPower = 1.5f;
					break;
				case HumanTraitScore.bajo:
					num = 0.55f;
					modDeExagerarPower = 0.8f;
					break;
				case HumanTraitScore.muyBajo:
					num = 0.25f;
					modDeExagerarPower = 0.666f;
					break;
				}
				m_ControlladorDeGestosFaciales.bocaConfig.avarageTimeOpen *= num;
				m_ControlladorDeGestosFaciales.config.modDeExagerarPower = modDeExagerarPower;
			}
		}

		public sealed override Vector3 ConvertirParteEnumEnWorldPosition(PartesHumanasParaAi parte)
		{
			switch (parte)
			{
			case PartesHumanasParaAi.cuerpo:
			case PartesHumanasParaAi.extremidades:
			case PartesHumanasParaAi.extremidades_r:
			case PartesHumanasParaAi.extremidades_l:
				return WorldPositionOnBone(HumanBodyBones.Hips);
			case PartesHumanasParaAi.cara:
			case PartesHumanasParaAi.cabeza:
				return WorldPositionOnBone(HumanBodyBones.Head);
			case PartesHumanasParaAi.cuello:
				return WorldPositionOnBone(HumanBodyBones.Neck);
			case PartesHumanasParaAi.espalda_alta:
			case PartesHumanasParaAi.pecho:
			case PartesHumanasParaAi.senos:
			case PartesHumanasParaAi.brazos:
			case PartesHumanasParaAi.manos:
				return WorldPositionOnBone(HumanBodyBones.Chest);
			case PartesHumanasParaAi.espalda_baja:
			case PartesHumanasParaAi.estomago:
			case PartesHumanasParaAi.hombligo:
			case PartesHumanasParaAi.cintura:
				return WorldPositionOnBone(HumanBodyBones.Spine);
			case PartesHumanasParaAi.vientre:
			case PartesHumanasParaAi.cadera:
			case PartesHumanasParaAi.gluteos:
			case PartesHumanasParaAi.piernas:
			case PartesHumanasParaAi.entrepierna:
				return WorldPositionOnBone(HumanBodyBones.Hips);
			case PartesHumanasParaAi.pierna_interna_r:
			case PartesHumanasParaAi.pierna_externa_r:
				return WorldPositionOnBone(HumanBodyBones.RightUpperLeg);
			case PartesHumanasParaAi.pierna_interna_l:
			case PartesHumanasParaAi.pierna_externa_l:
				return WorldPositionOnBone(HumanBodyBones.LeftUpperLeg);
			case PartesHumanasParaAi.rodilla_r:
			case PartesHumanasParaAi.canilla_r:
				return WorldPositionOnBone(HumanBodyBones.RightLowerLeg);
			case PartesHumanasParaAi.rodilla_l:
			case PartesHumanasParaAi.canilla_l:
				return WorldPositionOnBone(HumanBodyBones.LeftLowerLeg);
			case PartesHumanasParaAi.pie_r:
				return WorldPositionOnBone(HumanBodyBones.RightFoot);
			case PartesHumanasParaAi.pie_l:
				return WorldPositionOnBone(HumanBodyBones.LeftFoot);
			case PartesHumanasParaAi.hombro_r:
			case PartesHumanasParaAi.axila_r:
			case PartesHumanasParaAi.brazo_r:
				return WorldPositionOnBone(HumanBodyBones.RightUpperArm);
			case PartesHumanasParaAi.hombro_l:
			case PartesHumanasParaAi.axila_l:
			case PartesHumanasParaAi.brazo_l:
				return WorldPositionOnBone(HumanBodyBones.LeftUpperArm);
			case PartesHumanasParaAi.antebrazo_r:
				return WorldPositionOnBone(HumanBodyBones.RightLowerArm);
			case PartesHumanasParaAi.antebrazo_l:
				return WorldPositionOnBone(HumanBodyBones.LeftLowerArm);
			case PartesHumanasParaAi.mano_r:
				return WorldPositionOnBone(HumanBodyBones.RightHand);
			case PartesHumanasParaAi.mano_l:
				return WorldPositionOnBone(HumanBodyBones.LeftHand);
			case PartesHumanasParaAi.cara_r:
			case PartesHumanasParaAi.cara_l:
			case PartesHumanasParaAi.cabeza_r:
			case PartesHumanasParaAi.cabeza_l:
			case PartesHumanasParaAi.labiosDeBoca:
			case PartesHumanasParaAi.boca:
			case PartesHumanasParaAi.lengua:
			case PartesHumanasParaAi.ojos:
			case PartesHumanasParaAi.ojo_r:
			case PartesHumanasParaAi.ojo_l:
			case PartesHumanasParaAi.mejilla_r:
			case PartesHumanasParaAi.mejilla_l:
			case PartesHumanasParaAi.nariz:
				return WorldPositionOnBone(HumanBodyBones.Head);
			case PartesHumanasParaAi.garganta:
				return WorldPositionOnBone(HumanBodyBones.Neck);
			case PartesHumanasParaAi.pecho_r:
			case PartesHumanasParaAi.pecho_l:
			case PartesHumanasParaAi.seno_r:
			case PartesHumanasParaAi.seno_l:
			case PartesHumanasParaAi.pezon_r:
			case PartesHumanasParaAi.pezon_l:
				return WorldPositionOnBone(HumanBodyBones.Chest);
			case PartesHumanasParaAi.cintura_r:
			case PartesHumanasParaAi.cintura_l:
				return WorldPositionOnBone(HumanBodyBones.Spine);
			case PartesHumanasParaAi.cadera_r:
			case PartesHumanasParaAi.cadera_l:
			case PartesHumanasParaAi.gluteo_r:
			case PartesHumanasParaAi.gluteo_l:
			case PartesHumanasParaAi.ano:
			case PartesHumanasParaAi.ano_hole:
			case PartesHumanasParaAi.vagina_cerca_clitoris:
			case PartesHumanasParaAi.clitoris:
			case PartesHumanasParaAi.labioVag_r:
			case PartesHumanasParaAi.labioVag_l:
			case PartesHumanasParaAi.vag_entrada:
			case PartesHumanasParaAi.vag_hole:
				return WorldPositionOnBone(HumanBodyBones.Hips);
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public Vector3 WorldPositionOnBone(HumanBodyBones bone)
		{
			return m_Animator.GetBoneTransform(bone).position;
		}
	}
}
