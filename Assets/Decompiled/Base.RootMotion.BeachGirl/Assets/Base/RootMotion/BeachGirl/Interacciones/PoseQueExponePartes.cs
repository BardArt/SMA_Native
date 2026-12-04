using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.AI;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Interacciones
{
	[RequireComponent(typeof(InteraccionPrimariaBase))]
	public class PoseQueExponePartes : AplicableCustomMonobehaviour
	{
		public static class ConfigDeAngles
		{
			public static float angleMinAgaintsGravityToExposeHole = 45f;

			public static float angleAgaintsNegativeGravityToExposeNalga = 45f;

			public static float alturaMaxParaPoderExponerBoca = 1.1f;

			public static float alturaMinParaPoderExponerNalgas = 0.65f;

			public static float anguloEnNormalForwardParaExponerAxila = 10f;

			public static float anguloConvinadoEnNormalRightDePiernasParaExponerAno = 60f;

			public static float anguloEnNormalRightDePiernasParaExponerNalgas = 45f;

			public static float anguloEnNormalRightDePelvisParaExponerNalgas = 15f;

			public static float anguloConvinadoPositivoEnNormalRightDePiernasParaExponerVag = 100f;

			public static float anguloConvinadoNegativoEnNormalRightDePiernasParaExponerVag = 40f;

			public static float anguloConvinadoEnNormalForwardDePiernasParaExponerVag = 40f;

			public static float anguloEnNormalRightDeChestParaExponerSenos = 15f;
		}

		private InteraccionPrimariaBase m_interaccion;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseHips;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseSpine;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseChest;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseHead;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseHombroL;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseHombroR;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseBrazoL;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_poseBrazoR;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_posePiernaL;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_posePiernaR;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_poseVagLocalPositionOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_poseVagLocalForward;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_poseAnusLocalPositionOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_poseAnusLocalForward;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_poseBocaLocalPositionOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_poseBocaLocalForward;

		private ExponiendoPartesSegunCurrentPose.Poses m_pose = new ExponiendoPartesSegunCurrentPose.Poses();

		private ExponiendoPartesSegunCurrentPose m_ExponiendoPartesSegunCurrentPose;

		[SerializeField]
		private List<ParteDelCuerpoHumano> m_exponiendoPartes = new List<ParteDelCuerpoHumano>();

		private HashSet<int> m_lastExponiendoPartesSet = new HashSet<int>();

		[SerializeField]
		private List<Side> m_exponiendoSides = new List<Side>();

		public IReadOnlyList<ParteDelCuerpoHumano> exponiendoPartes => m_exponiendoPartes;

		public IReadOnlyCollection<int> exponiendoPartesSet => m_lastExponiendoPartesSet;

		public IReadOnlyList<Side> exponiendoSides => m_exponiendoSides;

		public Transform poseRoot => m_interaccion.interactionRootBone;

		public Transform poseHips => m_poseHips;

		public Transform poseSpine => m_poseSpine;

		public Transform poseChest => m_poseChest;

		public Transform poseHombroL => m_poseHombroL;

		public Transform poseHombroR => m_poseHombroR;

		public Transform poseBrazoL => m_poseBrazoL;

		public Transform poseBrazoR => m_poseBrazoR;

		public Transform posePiernaL => m_posePiernaL;

		public Transform posePiernaR => m_posePiernaR;

		public event Action<ParteDelCuerpoHumano, PoseQueExponePartes> onNuevaParteExpuesta;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interaccion = GetComponent<InteraccionPrimariaBase>();
			if (m_interaccion.owner == null)
			{
				SetInicializable();
				SetManualStart();
				m_interaccion.addedTo += M_interaccion_addedTo;
			}
			else
			{
				SetInicializable();
				SetManualStart();
				m_interaccion.owner.character.stared += Character_stared;
			}
		}

		private void M_interaccion_addedTo(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			m_interaccion.addedTo -= M_interaccion_addedTo;
			if (!m_interaccion.owner.character.isStared)
			{
				m_interaccion.owner.character.stared += Character_stared;
			}
			else
			{
				Character_stared(m_interaccion.owner.character);
			}
		}

		private void Character_stared(object sender)
		{
			Initialize();
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ExponiendoPartesSegunCurrentPose = m_interaccion.owner?.character?.GetComponentEnRoot<ExponiendoPartesSegunCurrentPose>();
			if (m_ExponiendoPartesSegunCurrentPose == null)
			{
				throw new ArgumentNullException("m_cm_ExponiendoPartesSegunCurrentPoseharacter", "m_ExponiendoPartesSegunCurrentPose null reference.");
			}
			ICharacter obj = m_interaccion.owner?.character ?? throw new ArgumentNullException("m_character", "m_character null reference.");
			Animator bodyAnimator = obj.bodyAnimator;
			IFemaleChar femaleChar = (IFemaleChar)obj;
			Transform boneTransform = bodyAnimator.GetBoneTransform(HumanBodyBones.Hips);
			Transform boneTransform2 = bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			m_poseVagLocalPositionOffset = boneTransform.InverseTransformPoint(femaleChar.vagHole.entrada.position);
			m_poseVagLocalForward = boneTransform.InverseTransformDirection(femaleChar.vagHole.worldOutHoleDirection);
			m_poseAnusLocalPositionOffset = boneTransform.InverseTransformPoint(femaleChar.anusHole.entrada.position);
			m_poseAnusLocalForward = boneTransform.InverseTransformDirection(femaleChar.anusHole.worldOutHoleDirection);
			m_poseBocaLocalPositionOffset = boneTransform2.InverseTransformPoint(femaleChar.bocaHole.entrada.position);
			m_poseBocaLocalForward = boneTransform2.InverseTransformDirection(femaleChar.bocaHole.worldOutHoleDirection);
			m_poseHips = m_interaccion.interactionRootBone.FindDeepChild(boneTransform.name);
			m_poseSpine = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.Spine).name);
			m_poseChest = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.Chest).name);
			m_poseHombroL = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.LeftShoulder).name);
			m_poseHombroR = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.RightShoulder).name);
			m_poseBrazoL = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.LeftUpperArm).name);
			m_poseBrazoR = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.RightUpperArm).name);
			m_posePiernaL = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.LeftUpperLeg).name);
			m_posePiernaR = m_interaccion.interactionRootBone.FindDeepChild(bodyAnimator.GetBoneTransform(HumanBodyBones.RightUpperLeg).name);
			m_poseHead = m_interaccion.interactionRootBone.FindDeepChild(boneTransform2.name);
			m_pose.hips = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_poseHips,
				medidoDesde = m_poseSpine
			};
			m_pose.chest = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_poseChest,
				medidoDesde = m_poseSpine
			};
			m_pose.head = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_poseHead,
				medidoDesde = m_poseChest
			};
			m_pose.hombroL = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_poseHombroL,
				medidoDesde = m_poseChest
			};
			m_pose.hombroR = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_poseHombroR,
				medidoDesde = m_poseChest
			};
			m_pose.brazoL = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_poseBrazoL,
				medidoDesde = m_poseChest
			};
			m_pose.brazoR = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_poseBrazoR,
				medidoDesde = m_poseChest
			};
			m_pose.piernaL = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_posePiernaL,
				medidoDesde = m_poseHips
			};
			m_pose.piernaR = new ExponiendoPartesSegunCurrentPose.BonePose
			{
				bone = m_posePiernaR,
				medidoDesde = m_poseHips
			};
		}

		public ExponiendoPartesSegunCurrentPose.Poses ObtenerCurrentPoses()
		{
			UpdatePose();
			return m_pose;
		}

		public ExponiendoPartesSegunCurrentPose.Poses ObtenerFinalPoses()
		{
			UpdatePoseFromAnimatedIKConstrainedPose();
			return m_pose;
		}

		public void UpdatePoseFromAnimatedIKConstrainedPose()
		{
			if (!base.isStared)
			{
				throw new InvalidOperationException("exponiendo partes de interaccion: " + base.name + ", no ha inicializado");
			}
			AnimatorCharacter animatorCharacter = m_interaccion.owner?.character as AnimatorCharacter;
			if (animatorCharacter == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_pose.hips.UpdateFromPose(animatorCharacter.bones.spine.localToWorldFinal, animatorCharacter.bones.spine.rotacionFinal, animatorCharacter.bones.hips.posicionFinal, animatorCharacter.bones.hips.rotacionFinal);
			m_pose.chest.UpdateFromPose(animatorCharacter.bones.spine.localToWorldFinal, animatorCharacter.bones.spine.rotacionFinal, animatorCharacter.bones.hips.posicionFinal, animatorCharacter.bones.hips.rotacionFinal);
			m_pose.hombroL.UpdateFromPose(animatorCharacter.bones.chest.localToWorldFinal, animatorCharacter.bones.chest.rotacionFinal, animatorCharacter.bones.shoulderL.posicionFinal, animatorCharacter.bones.shoulderL.rotacionFinal);
			m_pose.hombroR.UpdateFromPose(animatorCharacter.bones.chest.localToWorldFinal, animatorCharacter.bones.chest.rotacionFinal, animatorCharacter.bones.shoulderR.posicionFinal, animatorCharacter.bones.shoulderR.rotacionFinal);
			m_pose.brazoL.UpdateFromPose(animatorCharacter.bones.chest.localToWorldFinal, animatorCharacter.bones.chest.rotacionFinal, animatorCharacter.bones.armsL.posicionFinal, animatorCharacter.bones.armsL.rotacionFinal);
			m_pose.brazoR.UpdateFromPose(animatorCharacter.bones.chest.localToWorldFinal, animatorCharacter.bones.chest.rotacionFinal, animatorCharacter.bones.armsR.posicionFinal, animatorCharacter.bones.armsR.rotacionFinal);
			m_pose.piernaL.UpdateFromPose(animatorCharacter.bones.hips.localToWorldFinal, animatorCharacter.bones.hips.rotacionFinal, animatorCharacter.bones.legL.posicionFinal, animatorCharacter.bones.legL.rotacionFinal);
			m_pose.piernaR.UpdateFromPose(animatorCharacter.bones.hips.localToWorldFinal, animatorCharacter.bones.hips.rotacionFinal, animatorCharacter.bones.legR.posicionFinal, animatorCharacter.bones.legR.rotacionFinal);
		}

		public void UpdatePose()
		{
			if (!base.isStared)
			{
				throw new InvalidOperationException("exponiendo partes de interaccion: " + base.name + ", no ha inicializado");
			}
			m_pose.hips.Update();
			m_pose.chest.Update();
			m_pose.hombroL.Update();
			m_pose.hombroR.Update();
			m_pose.brazoL.Update();
			m_pose.brazoR.Update();
			m_pose.piernaL.Update();
			m_pose.piernaR.Update();
		}

		public void UpdateCurrentExposingPartes()
		{
			UpdatePose();
			LoadListaDePartesExpuesta();
		}

		public void UpdateFinalExposingPartes()
		{
			UpdatePoseFromAnimatedIKConstrainedPose();
			LoadListaDePartesExpuesta();
		}

		private void LoadListaDePartesExpuesta()
		{
			Character character = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character;
			float escala = m_interaccion.owner.character.escala;
			float escala2 = character.escala;
			Vector3 localScale = m_interaccion.interactionRootBone.localScale;
			m_interaccion.interactionRootBone.localScale = Vector3.one * escala;
			try
			{
				m_exponiendoPartes.Clear();
				m_exponiendoSides.Clear();
				Vector3 posicion = m_interaccion.owner.character.posicion;
				Vector3 vector = m_interaccion.owner.character.rotacion * Vector3.up;
				Vector3 posicion2 = character.posicion;
				Vector3 vector2 = character.rotacion * Vector3.up;
				Vector3 sueloPoint = (posicion + posicion2) / 2f;
				Vector3 normalized = (vector + vector2).normalized;
				EstaExponiendoAnoVaginaNalgas(escala, escala2, sueloPoint, normalized, out var expuestaAno, out var expuestaVagina, out var expuestaNalgaL, out var expuestaNalgaR);
				if (expuestaAno)
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.ano);
					m_exponiendoSides.Add(Side.none);
				}
				if (expuestaVagina)
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.vag);
					m_exponiendoSides.Add(Side.none);
				}
				if (expuestaNalgaL)
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.nalgas);
					m_exponiendoSides.Add(Side.L);
				}
				if (expuestaNalgaR)
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.nalgas);
					m_exponiendoSides.Add(Side.R);
				}
				if (EstaExponiendoSenos(escala, sueloPoint, normalized))
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.senos);
					m_exponiendoSides.Add(Side.L);
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.senos);
					m_exponiendoSides.Add(Side.R);
				}
				EstaExponiendoAxilas(escala, sueloPoint, normalized, out var expuestaAxilaL, out var expuestaAxilaR);
				if (expuestaAxilaL)
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.axilas);
					m_exponiendoSides.Add(Side.L);
				}
				if (expuestaAxilaR)
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.axilas);
					m_exponiendoSides.Add(Side.R);
				}
				if (EstaExponiendoBoca(escala, escala2, sueloPoint, normalized))
				{
					m_exponiendoPartes.Add(ParteDelCuerpoHumano.bocaInterno);
					m_exponiendoSides.Add(Side.none);
				}
			}
			finally
			{
				m_interaccion.interactionRootBone.localScale = localScale;
				for (int i = 0; i < m_exponiendoPartes.Count; i++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano = m_exponiendoPartes[i];
					if (m_lastExponiendoPartesSet.Add((int)parteDelCuerpoHumano))
					{
						OnNuevaParteExpuesta(parteDelCuerpoHumano);
					}
				}
				m_lastExponiendoPartesSet.Clear();
				for (int j = 0; j < m_exponiendoPartes.Count; j++)
				{
					m_lastExponiendoPartesSet.Add((int)m_exponiendoPartes[j]);
				}
			}
		}

		private void OnNuevaParteExpuesta(ParteDelCuerpoHumano parte)
		{
			this.onNuevaParteExpuesta?.Invoke(parte, this);
		}

		private void EstaExponiendoAnoVaginaNalgas(float scalaFemale, float scalaMale, Vector3 sueloPoint, Vector3 sueloNormal, out bool expuestaAno, out bool expuestaVagina, out bool expuestaNalgaL, out bool expuestaNalgaR)
		{
			Vector3 vector = m_poseHips.TransformDirection(m_poseVagLocalForward);
			Vector3 vector2 = m_poseHips.TransformDirection(m_poseAnusLocalForward);
			Vector3 vector3 = m_poseHips.TransformPoint(m_poseAnusLocalPositionOffset);
			Vector3 b = Math3d.ProjectPointOnPlane(sueloNormal, sueloPoint, vector3);
			float num = Vector3.Distance(vector3, b);
			Vector3 vector4 = m_poseHips.TransformDirection(-m_ExponiendoPartesSegunCurrentPose.posesIniciales.hips.spaceForward);
			Vector3 normalized = Physics.gravity.normalized;
			bool flag = Vector3.Angle(vector, normalized) > ConfigDeAngles.angleMinAgaintsGravityToExposeHole;
			bool flag2 = Vector3.Angle(vector2, normalized) > ConfigDeAngles.angleMinAgaintsGravityToExposeHole;
			bool flag3 = Vector3.Angle(vector4, -normalized) < ConfigDeAngles.angleAgaintsNegativeGravityToExposeNalga;
			bool num2 = flag3 || num > ConfigDeAngles.alturaMinParaPoderExponerNalgas;
			Vector3 vector5 = m_pose.piernaL.localRotation * Vector3.forward;
			Vector3 vector6 = m_pose.piernaR.localRotation * Vector3.forward;
			Vector3 vector7 = m_pose.hips.localRotation * Vector3.forward;
			Vector3 vector8 = m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaL.localRotation * Vector3.forward;
			Vector3 vector9 = m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaR.localRotation * Vector3.forward;
			Vector3 vector10 = m_ExponiendoPartesSegunCurrentPose.posesIniciales.hips.localRotation * Vector3.forward;
			Vector3 vector11 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaL.spaceForward, vector5);
			Vector3 vector12 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaR.spaceForward, vector6);
			Vector3 vector13 = Math3d.ProjectVectorOnPlane(-m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaL.spaceRight, vector5);
			Vector3 vector14 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaR.spaceRight, vector6);
			Vector3 vector15 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.hips.spaceRight, vector7);
			Vector3 vector16 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaL.spaceForward, vector8);
			Vector3 vector17 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaR.spaceForward, vector9);
			Vector3 vector18 = Math3d.ProjectVectorOnPlane(-m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaL.spaceRight, vector8);
			Vector3 vector19 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaR.spaceRight, vector9);
			Vector3 vector20 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.hips.spaceRight, vector10);
			float value = Vector3.Angle(vector16, vector11);
			float value2 = Vector3.Angle(vector17, vector12);
			Polarizar(ref value, vector11, -m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaL.rightNormal);
			Polarizar(ref value2, vector12, m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaR.rightNormal);
			float value3 = Vector3.Angle(vector18, vector13);
			float value4 = Vector3.Angle(vector19, vector14);
			Polarizar(ref value3, vector13, m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaL.forwardNormal);
			Polarizar(ref value4, vector14, m_ExponiendoPartesSegunCurrentPose.posesIniciales.piernaR.forwardNormal);
			float value5 = Vector3.Angle(vector20, vector15);
			Polarizar(ref value5, vector15, m_ExponiendoPartesSegunCurrentPose.posesIniciales.hips.forwardNormal);
			expuestaAno = flag2 && Mathf.Max(0f, value3) + Mathf.Max(0f, value4) > ConfigDeAngles.anguloConvinadoEnNormalRightDePiernasParaExponerAno;
			expuestaVagina = flag && Mathf.Max(0f, value3) + Mathf.Max(0f, value4) > ConfigDeAngles.anguloConvinadoPositivoEnNormalRightDePiernasParaExponerVag;
			expuestaVagina = expuestaVagina || (flag && Mathf.Max(0f, value3 * -1f) + Mathf.Max(0f, value4 * -1f) > ConfigDeAngles.anguloConvinadoNegativoEnNormalRightDePiernasParaExponerVag);
			expuestaVagina = expuestaVagina || Mathf.Max(0f, value) + Mathf.Max(0f, value2) > ConfigDeAngles.anguloConvinadoEnNormalForwardDePiernasParaExponerVag;
			if (num2)
			{
				expuestaNalgaL = (expuestaNalgaR = flag3 || Mathf.Max(0f, value5) > ConfigDeAngles.anguloEnNormalRightDePelvisParaExponerNalgas);
				expuestaNalgaL = expuestaNalgaL || Mathf.Max(0f, value3) > ConfigDeAngles.anguloEnNormalRightDePiernasParaExponerNalgas;
				expuestaNalgaR = expuestaNalgaR || Mathf.Max(0f, value4) > ConfigDeAngles.anguloEnNormalRightDePiernasParaExponerNalgas;
			}
			else
			{
				expuestaNalgaL = (expuestaNalgaR = false);
			}
		}

		private void EstaExponiendoAxilas(float scalaFemale, Vector3 sueloPoint, Vector3 sueloNormal, out bool expuestaAxilaL, out bool expuestaAxilaR)
		{
			Vector3 vector = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoL.spaceForward, m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoL.localRotation * Vector3.forward);
			Vector3 vector2 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoR.spaceForward, m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoR.localRotation * Vector3.forward);
			Vector3 vector3 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoL.spaceForward, m_pose.brazoL.localRotation * Vector3.forward);
			Vector3 vector4 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoR.spaceForward, m_pose.brazoR.localRotation * Vector3.forward);
			float value = Vector3.Angle(vector, vector3);
			float value2 = Vector3.Angle(vector2, vector4);
			Polarizar(ref value, vector3, m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoL.upNormal);
			Polarizar(ref value2, vector4, m_ExponiendoPartesSegunCurrentPose.posesIniciales.brazoR.upNormal);
			expuestaAxilaL = value > ConfigDeAngles.anguloEnNormalForwardParaExponerAxila;
			expuestaAxilaR = value2 > ConfigDeAngles.anguloEnNormalForwardParaExponerAxila;
		}

		private bool EstaExponiendoSenos(float scalaFemale, Vector3 sueloPoint, Vector3 sueloNormal)
		{
			Vector3 vector = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.chest.spaceRight, m_ExponiendoPartesSegunCurrentPose.posesIniciales.chest.localRotation * Vector3.forward);
			Vector3 vector2 = Math3d.ProjectVectorOnPlane(m_ExponiendoPartesSegunCurrentPose.posesIniciales.chest.spaceRight, m_pose.chest.localRotation * Vector3.forward);
			float value = Vector3.Angle(vector, vector2);
			Polarizar(ref value, vector2, -m_ExponiendoPartesSegunCurrentPose.posesIniciales.chest.forwardNormal);
			return value > ConfigDeAngles.anguloEnNormalRightDeChestParaExponerSenos;
		}

		private bool EstaExponiendoBoca(float scalaFemale, float scalaMale, Vector3 sueloPoint, Vector3 sueloNormal)
		{
			Vector3 vector = m_poseHead.TransformPoint(m_poseBocaLocalPositionOffset);
			Vector3 b = Math3d.ProjectPointOnPlane(sueloNormal, sueloPoint, vector);
			return Vector3.Distance(vector, b) * scalaMale < ConfigDeAngles.alturaMaxParaPoderExponerBoca;
		}

		private void Polarizar(ref float value, Vector3 direccion, Vector3 normal)
		{
			if (Vector3.Dot(normal.normalized, direccion.normalized) < 0f)
			{
				value *= -1f;
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Actualizar Current Exponiendo Partes"
			};
		}

		protected override void OnAplicar2()
		{
			UpdateCurrentExposingPartes();
		}
	}
}
