using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime.IK;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	[RequireComponent(typeof(GizmoDeBone))]
	[RequireComponent(typeof(GizmoDeBoneRMInfo))]
	public class BoneGuiable : CustomUpdatedMonobehaviourBase, IMovidoEnBonesEnFrameDataCollector
	{
		public bool debugLog;

		private GizmoDeBone m_gizmoDeBone;

		private GizmoDeBoneRMInfo m_boneInfo;

		private SiendoGuiadoEnBonesPorCharacter m_SiendoGuiadoEnBonesPorCharacter;

		private SiendoManipuladoEnBonesPorCharacter m_SiendoManipuladoEnBonesPorCharacter;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		private Character m_character;

		private ConsentNecesario m_ConsentNecesario;

		private ConsentCorrupted m_ConsentForzado;

		private PeticionEstadoDeInteraccionesConAI m_PeticionEstadoDeInteraccionesConAI;

		private CambiarEstadoDeInteraccionesConAI m_CambiarEstadoDeInteraccionesConAI;

		private List<ManipulacionDeBoneData> m_guiadosEnFrameV2 = new List<ManipulacionDeBoneData>();

		private List<ManipulacionDeBoneData> m_manipuladoEnFrameV2 = new List<ManipulacionDeBoneData>();

		private PoseQueExponePartesVestidas m_PoseQueExponePartesVestidas;

		private IInteraccionesDeCharacter m_InteraccionesDeCharacter;

		[SerializeField]
		[ReadOnlyUI]
		private InteraccionPrimariaName m_customInter;

		private PrepararCustomPoseOnEditMode m_PrepararCustomPoseOnEditMode;

		private IStepVelocitySaverEmulated m_selfSaver;

		private IStepVelocitySaverEmulated[] m_childernSaver;

		public override int updateEvent1Index => 69;

		public override int updateEvent2Index => 0;

		public GizmoDeBoneRMInfo boneInfo => m_boneInfo;

		public GizmoDeBone gizmoDeBone => m_gizmoDeBone;

		public IReadOnlyList<ManipulacionDeBoneData> guiadosEnFrame => m_guiadosEnFrameV2;

		public IReadOnlyList<ManipulacionDeBoneData> manipuladosEnFrame => m_manipuladoEnFrameV2;

		public Character character => m_character;

		public SiendoGuiadoEnBonesPorCharacter siendoGuiadoEnBonesPorCharacter => m_SiendoGuiadoEnBonesPorCharacter;

		public SiendoManipuladoEnBonesPorCharacter siendoManipuladoEnBonesPorCharacter => m_SiendoManipuladoEnBonesPorCharacter;

		public PoseQueExponePartesVestidas poseQueExponePartesVestidas => m_PoseQueExponePartesVestidas;

		public IStepVelocitySaverEmulated selfSaver => m_selfSaver;

		public IReadOnlyList<IStepVelocitySaverEmulated> childernSaver => m_childernSaver;

		public static void ActivateSkeletonEditorMode(Character c, bool fastSwitch, bool invisibleMode)
		{
			bool ejecutandose;
			GizmosDeSkeleton skeleton = c.GetComponentInChildren<CustomPosesDeFemaleCharacter>().ObtenerCurrentGizmosDeSkeleton(out ejecutandose);
			Singleton<SkeletonEditorMode>.instance.ActivarEnSkeleton(skeleton, fastSwitch, invisibleMode);
			PostEditActivation(skeleton);
		}

		private static void PostEditActivation(GizmosDeSkeleton skeleton)
		{
			skeleton.GetComponentInParent<PoseQueExponePartesVestidas>()?.UpdateInitialPartsBeingExposed();
			skeleton.GetComponentInParent<PrepararCustomPoseOnEditMode>()?.GetComponentsInChildren<LimbIKDeCustomPose>().ForEach(delegate(LimbIKDeCustomPose ik)
			{
				ik.FollowBones();
			});
		}

		public static void ActivateSkeletonEditorModeAsync(Character c)
		{
			bool ejecutandose;
			GizmosDeSkeleton skeleton = c.GetComponentInChildren<CustomPosesDeFemaleCharacter>().ObtenerCurrentGizmosDeSkeleton(out ejecutandose);
			Singleton<SkeletonEditorMode>.instance.ActivarEnSkeletonAsync(skeleton, PostEditActivation);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_boneInfo = GetComponent<GizmoDeBoneRMInfo>();
			m_gizmoDeBone = GetComponent<GizmoDeBone>();
			m_character = this.GetComponentEnRoot<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
			m_PeticionEstadoDeInteraccionesConAI = this.GetComponentEnRoot<PeticionEstadoDeInteraccionesConAI>();
			if (m_PeticionEstadoDeInteraccionesConAI == null)
			{
				throw new ArgumentNullException("m_PeticionEstadoDeInteraccionesConAI", "m_PeticionEstadoDeInteraccionesConAI null reference.");
			}
			m_CambiarEstadoDeInteraccionesConAI = this.GetComponentEnRoot<CambiarEstadoDeInteraccionesConAI>();
			if (m_CambiarEstadoDeInteraccionesConAI == null)
			{
				throw new ArgumentNullException("m_CambiarEstadoDeInteraccionesConAI", "m_CambiarEstadoDeInteraccionesConAI null reference.");
			}
			m_PoseQueExponePartesVestidas = GetComponentInParent<PoseQueExponePartesVestidas>();
			if (m_PoseQueExponePartesVestidas == null)
			{
				throw new ArgumentNullException("m_PoseQueExponePartesVestidas", "m_PoseQueExponePartesVestidas null reference.");
			}
			m_InteraccionesDeCharacter = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_InteraccionesDeCharacter == null)
			{
				throw new ArgumentNullException("m_InteraccionesDeCharacter", "m_InteraccionesDeCharacter null reference.");
			}
			m_SiendoGuiadoEnBonesPorCharacter = new SiendoGuiadoEnBonesPorCharacter(this, m_PrioridadesDeObjetoEstimulado);
			m_SiendoManipuladoEnBonesPorCharacter = new SiendoManipuladoEnBonesPorCharacter(this, m_PrioridadesDeObjetoEstimulado);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			CustomPosesDeFemaleCharacter componentInParent = GetComponentInParent<CustomPosesDeFemaleCharacter>();
			m_customInter = componentInParent.CustomInteraccionDeSkeleton(m_gizmoDeBone.gizmosDeSkeleton);
			m_PrepararCustomPoseOnEditMode = componentInParent.ObtenerPrepararCustomPoseOnEditMode(m_customInter.GetInteractionID());
			if (!m_gizmoDeBone.isStared)
			{
				m_gizmoDeBone.ManualStart();
			}
			m_selfSaver = this.GetComponentNotNull<IStepVelocitySaverEmulated, EmulatedStepVelocitySaver>();
			m_childernSaver = m_gizmoDeBone.children.Select((GizmoDeBone c) => c.GetComponentNotNull<IStepVelocitySaverEmulated, EmulatedStepVelocitySaver>()).ToArray();
		}

		public override void OnUpdateEvent2()
		{
			if (m_gizmoDeBone.boneFueMovido)
			{
				m_PoseQueExponePartesVestidas.StartOrStaySession();
				RegistrarGuiandoBoneEnAI();
			}
			else
			{
				m_PoseQueExponePartesVestidas.TryEndSession(force: false);
			}
		}

		public float CalculeVelocidadRelativaEmulada()
		{
			Vector3 metrosPorSegundo = selfSaver.metrosPorSegundo;
			if (childernSaver.Count == 0)
			{
				return metrosPorSegundo.magnitude;
			}
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < childernSaver.Count; i++)
			{
				Vector3 metrosPorSegundo2 = childernSaver[i].metrosPorSegundo;
				if (metrosPorSegundo2.sqrMagnitude > vector.sqrMagnitude)
				{
					vector = metrosPorSegundo2;
				}
			}
			if (ExtendedMonoBehaviour.AlmostEqual(metrosPorSegundo, vector))
			{
				return metrosPorSegundo.magnitude;
			}
			vector = Vector3.Lerp(metrosPorSegundo, vector, 0.2f);
			return (vector - metrosPorSegundo).magnitude;
		}

		public void RegistrarManipulandoBoneEnAI()
		{
			if (m_customInter == InteraccionPrimariaName.None)
			{
				throw new InvalidOperationException();
			}
			if (!m_boneInfo.humanBone.TryParceToParteDelCuerpoHumano(out var parteDelCuerpo))
			{
				throw new InvalidOperationException();
			}
			if (m_PoseQueExponePartesVestidas.sessionPartsBeingExposed.Count > 0)
			{
				float menosOffsetMod;
				ParteDelCuerpoHumano menosConsentidaParte;
				float? masNoConsentidaOffsetMod;
				ParteDelCuerpoHumano? masNoConsentida;
				bool fueConsentido = m_ConsentNecesario.TodosConsentidosConJerarquia(ConsentNecesario.Contextos.All, m_PoseQueExponePartesVestidas.sessionPartsBeingExposed, TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.manos, out menosOffsetMod, out menosConsentidaParte, out masNoConsentidaOffsetMod, out masNoConsentida);
				m_CambiarEstadoDeInteraccionesConAI.IDFlag = m_customInter.GetInteractionID();
				m_CambiarEstadoDeInteraccionesConAI.RegistrarToggle(MainChar.current, unaSolaVez: false, ParteQuePuedeEstimular.manos, fueConsentido, ejecutarAnimacionForzando: false, CalculeVelocidadRelativaEmulada(), CambiaPoseActual: false);
			}
			else
			{
				float offsetMod;
				float necesario;
				bool fueConsentido2 = m_ConsentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteDelCuerpo, ParteQuePuedeEstimular.boca, out offsetMod, out necesario);
				ManipulacionDeBoneData item = new ManipulacionDeBoneData(MainChar.current, m_boneInfo.characterBone, fueConsentido2, ForzandoMovimientoDeBone: true, parteDelCuerpo);
				m_manipuladoEnFrameV2.Add(item);
			}
		}

		private void RegistrarGuiandoBoneEnAI()
		{
			if (m_customInter == InteraccionPrimariaName.None)
			{
				throw new InvalidOperationException();
			}
			if (!m_boneInfo.humanBone.TryParceToParteDelCuerpoHumano(out var parteDelCuerpo))
			{
				throw new InvalidOperationException();
			}
			Personalidad.Tipo tipo = m_ConsentNecesario.personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
			if (m_PoseQueExponePartesVestidas.sessionPartsBeingExposed.Count > 0)
			{
				float menosOffsetMod;
				ParteDelCuerpoHumano menosConsentidaParte;
				float? masNoConsentidaOffsetMod;
				ParteDelCuerpoHumano? masNoConsentida;
				bool flag = m_ConsentNecesario.TodosConsentidosConJerarquia(ConsentNecesario.Contextos.All, m_PoseQueExponePartesVestidas.sessionPartsBeingExposed, TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.boca, out menosOffsetMod, out menosConsentidaParte, out masNoConsentidaOffsetMod, out masNoConsentida);
				bool flag2 = false;
				for (int i = 0; i < m_PoseQueExponePartesVestidas.sessionPartsBeingExposed.Count; i++)
				{
					if (m_ConsentForzado.EsCorrupted(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, m_PoseQueExponePartesVestidas.sessionPartsBeingExposed[i], ParteQuePuedeEstimular.boca, null))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2 && !flag && tipo != Personalidad.Tipo.sumiso)
				{
					m_gizmoDeBone.CancelarUltimoMovimiento();
				}
				m_PeticionEstadoDeInteraccionesConAI.IDFlag = m_customInter.GetInteractionID();
				m_PeticionEstadoDeInteraccionesConAI.RegistrarToggle(MainChar.current, unaSolaVez: false, ParteQuePuedeEstimular.boca, flag, ejecutarAnimacionForzando: false, CalculeVelocidadRelativaEmulada(), CambiaPoseActual: false);
			}
			else
			{
				float offsetMod;
				float necesario;
				bool flag3 = m_ConsentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteDelCuerpo, ParteQuePuedeEstimular.boca, out offsetMod, out necesario);
				if (!m_ConsentForzado.EsCorrupted(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteDelCuerpo, ParteQuePuedeEstimular.boca, null) && !flag3 && tipo != Personalidad.Tipo.sumiso)
				{
					m_gizmoDeBone.CancelarUltimoMovimiento();
				}
				ManipulacionDeBoneData item = new ManipulacionDeBoneData(MainChar.current, m_boneInfo.characterBone, flag3, ForzandoMovimientoDeBone: false, parteDelCuerpo);
				m_guiadosEnFrameV2.Add(item);
			}
		}

		public override void OnUpdateEvent1()
		{
			bool activada = m_PrepararCustomPoseOnEditMode.activada;
			if (m_selfSaver.enabled != activada)
			{
				m_selfSaver.enabled = activada;
			}
			try
			{
				if (activada)
				{
					m_SiendoGuiadoEnBonesPorCharacter.Update_();
					m_SiendoManipuladoEnBonesPorCharacter.Update_();
				}
			}
			finally
			{
				m_guiadosEnFrameV2.Clear();
				m_manipuladoEnFrameV2.Clear();
			}
		}
	}
}
