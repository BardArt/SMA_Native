using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.CustomPoses;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.UI;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers
{
	public class ScenaConFemaleChar : ScenaCharacteresManager
	{
		[Serializable]
		public class OpcionesDeDona
		{
			public GameObject donaPrefab;

			public List<UnityEngine.Object> opcionesPrefabs = new List<UnityEngine.Object>();
		}

		[Serializable]
		public class ConfigDeConversaciones
		{
			public bool loadConversaciones;
		}

		[Serializable]
		public class LimitarEmocionesEnConversacion
		{
		}

		[Serializable]
		public class NoReducirMaxEmocionValueHastaSalirDeConversacion
		{
			public bool activar = true;
		}

		[Serializable]
		public class DeshabilitarCalculadoresDeEstimulosEnConversacion
		{
			public bool activar = true;

			public List<DireccionDeEstimulo> ignorarDirecciones = new List<DireccionDeEstimulo>();

			public List<TipoDeEstimulo> ignorarTipos = new List<TipoDeEstimulo>();

			public List<ReaccionHumana> ignorarReacciones = new List<ReaccionHumana>();
		}

		[Serializable]
		public class DeshabilitarCalculadoresDeEstimulosEnEdicionPose
		{
			public bool activar = true;

			[Tooltip("en lugar de ignorar, lo que hace es que solo se aplican a los establecidos")]
			public bool invertido;

			public List<DireccionDeEstimulo> ignorarDirecciones = new List<DireccionDeEstimulo>();

			public List<TipoDeEstimulo> ignorarTipos = new List<TipoDeEstimulo>();

			public List<ReaccionHumana> ignorarReacciones = new List<ReaccionHumana>();
		}

		[Serializable]
		public class Overrides
		{
			[Serializable]
			public class PersonalidadRasgos : PersonalidadDinamica
			{
				[Header("Activacion Override")]
				public bool activar;
			}

			[Serializable]
			public class Traits
			{
				[Serializable]
				public struct TraitPar
				{
					public TraitHumano trait;

					public HumanTraitScore score;
				}

				[Header("Activacion Override")]
				public bool activar;

				public List<TraitPar> items = new List<TraitPar>();
			}

			public PersonalidadRasgos personalidadRasgos = new PersonalidadRasgos();

			public Traits traits = new Traits();
		}

		[Header("-> Scena Con Female Characteres Manager <-")]
		public ConfigDeConversaciones configDeConversaciones = new ConfigDeConversaciones();

		[SerializeField]
		private FemaleChar femaleCharacterPrefab;

		[SerializeField]
		private FemaleChar femaleCharacterEnScena;

		[SerializeField]
		[ReadOnlyUI]
		private CharacterPuedeConversar femaleCharacterPuedeConversar;

		[SerializeField]
		private List<ConversationTrigger> m_conversaciones = new List<ConversationTrigger>();

		[SerializeField]
		private OpcionesDeDona m_opcionesDeInteraccionDeInterface = new OpcionesDeDona();

		[SerializeField]
		private LimitarEmocionesEnConversacion m_LimitarEmocionesEnConversacion = new LimitarEmocionesEnConversacion();

		[SerializeField]
		private NoReducirMaxEmocionValueHastaSalirDeConversacion m_NoReducirMaxEmocionValueHastaSalirDeConversacion = new NoReducirMaxEmocionValueHastaSalirDeConversacion();

		[Tooltip("la razon por la q hay glitches es q algunas penticiones o forzamients se ejecutan justo despues de la conversacion y otros en medio de esta, por eso hay q ignorarlos")]
		[SerializeField]
		private DeshabilitarCalculadoresDeEstimulosEnConversacion m_DeshabilitarCalculadoresDeEstimulosEnConversacion = new DeshabilitarCalculadoresDeEstimulosEnConversacion();

		[Tooltip("si esta editando pose, es mejor des activar algunos AI")]
		[SerializeField]
		private DeshabilitarCalculadoresDeEstimulosEnEdicionPose m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose = new DeshabilitarCalculadoresDeEstimulosEnEdicionPose();

		[Header("Overrides")]
		[SerializeField]
		private Overrides m_Overrides = new Overrides();

		[Header("Extra Objects")]
		[SerializeField]
		private List<GameObject> m_extraObjectsPrefabs = new List<GameObject>();

		private List<ICharacterPuedeConversar> m_femaleCharacterPuedeConversarDelegados = new List<ICharacterPuedeConversar>();

		[NonSerialized]
		private Personalidad femaleCharacterPersonalidad;

		[NonSerialized]
		private MemoriaDeCharacterGeneralTemporal femaleCharacterMemoriaTemporal;

		[NonSerialized]
		private MemoriaDeCharacterGeneralPermanente femaleCharacterMemoriaPermanente;

		[NonSerialized]
		private AlteradoresDeAparienciaFemenina femaleCharacterAlteradoresApariencia;

		[NonSerialized]
		private AlteradoresDePersonalidadFemenina femaleCharacterAlteradoresPersonalidad;

		public FemaleChar currentFemaleCharacter => femaleCharacterEnScena;

		public bool currentFemalePuedeConversar
		{
			get
			{
				for (int i = 0; i < m_femaleCharacterPuedeConversarDelegados.Count; i++)
				{
					if (!m_femaleCharacterPuedeConversarDelegados[i].puedeConversar)
					{
						return false;
					}
				}
				return true;
			}
		}

		public ModificableDeBool puedeConversarModificable => femaleCharacterPuedeConversar.puedeConversarModificable;

		public Personalidad currentFemaleCharacterPersonalidad => femaleCharacterPersonalidad;

		public MemoriaDeCharacterGeneralTemporal currentFemaleCharacterMemoriaTemporal => femaleCharacterMemoriaTemporal;

		public MemoriaDeCharacterGeneralPermanente currentFemaleCharacterMemoriaPermanente => femaleCharacterMemoriaPermanente;

		public AlteradoresDeAparienciaFemenina currentFemaleCharacterAlteradoresApariencia => femaleCharacterAlteradoresApariencia;

		public AlteradoresDePersonalidadFemenina currentFemaleCharacterAlteradoresPersonalidad => femaleCharacterAlteradoresPersonalidad;

		public event Action<FemaleChar, ScenaConFemaleChar> onScenaAndFemaleCharacterLoaded;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void OnGameOverPorMax(Emocion emo)
		{
			Singleton<GameOverPanel>.instance?.ChangeState(show: true);
		}

		protected sealed override void Onload(LoadSceneMode loadSceneMode)
		{
			if (femaleCharacterPrefab == null)
			{
				throw new ArgumentNullException("femaleCharacterPrefab", "femaleCharacterPrefab null reference.");
			}
			LoadCharacter();
			AddConversaciones();
			Transform childNotNull = femaleCharacterEnScena.transform.GetChildNotNull("ScenaManagersLogic");
			OnScenaAndFemaleCharacterLoaded(loadSceneMode, femaleCharacterEnScena, childNotNull);
			this.onScenaAndFemaleCharacterLoaded?.Invoke(femaleCharacterEnScena, this);
		}

		protected virtual void OnScenaAndFemaleCharacterLoaded(LoadSceneMode loadSceneMode, FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
		}

		protected override void OnUnload()
		{
		}

		protected void LoadCharacter()
		{
			try
			{
				if (femaleCharacterEnScena == null || femaleCharacterEnScena.isBinded)
				{
					if (femaleCharacterEnScena != null)
					{
						UnityEngine.Object.Destroy(femaleCharacterEnScena.gameObject);
					}
					femaleCharacterEnScena = UnityEngine.Object.Instantiate(femaleCharacterPrefab, base.transform, worldPositionStays: false);
					femaleCharacterEnScena.transform.SetParent(null);
				}
				Transform childNotNull = femaleCharacterEnScena.transform.GetChildNotNull("ScenaManagersLogic");
				femaleCharacterPuedeConversar = childNotNull.GetComponentNotNull<CharacterPuedeConversar>();
				femaleCharacterPersonalidad = femaleCharacterEnScena.GetComponentInChildren<Personalidad>();
				femaleCharacterMemoriaTemporal = femaleCharacterEnScena.GetComponentInChildren<MemoriaDeCharacterGeneralTemporal>();
				femaleCharacterMemoriaPermanente = femaleCharacterEnScena.GetComponentInChildren<MemoriaDeCharacterGeneralPermanente>();
				femaleCharacterAlteradoresApariencia = femaleCharacterEnScena.GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
				femaleCharacterAlteradoresPersonalidad = femaleCharacterEnScena.GetComponentInChildren<AlteradoresDePersonalidadFemenina>();
				if (!femaleCharacterPersonalidad.isStared)
				{
					femaleCharacterPersonalidad.stared += OnFemalePersonalidadCargada;
				}
				else
				{
					OnFemalePersonalidadCargada(femaleCharacterPersonalidad);
				}
				Transform boneTransform = femaleCharacterEnScena.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
				if (m_opcionesDeInteraccionDeInterface.donaPrefab != null)
				{
					GameObject obj = UnityEngine.Object.Instantiate(m_opcionesDeInteraccionDeInterface.donaPrefab, femaleCharacterEnScena.transform.position, femaleCharacterEnScena.transform.rotation, femaleCharacterEnScena.transform);
					ActivadorDeTHSDona componentInChildren = obj.GetComponentInChildren<ActivadorDeTHSDona>();
					BaseFolowTransform componentInChildren2 = obj.GetComponentInChildren<BaseFolowTransform>();
					componentInChildren2.transform.SetPositionAndRotation(boneTransform.position, boneTransform.rotation);
					if (componentInChildren2.isStared)
					{
						componentInChildren2.ResetOffsets();
					}
					else
					{
						componentInChildren2.ManualStart();
					}
					for (int i = 0; i < m_opcionesDeInteraccionDeInterface.opcionesPrefabs.Count; i++)
					{
						UnityEngine.Object.Instantiate(m_opcionesDeInteraccionDeInterface.opcionesPrefabs[i], femaleCharacterEnScena.transform.position, femaleCharacterEnScena.transform.rotation, componentInChildren.ownOpciones.transform);
					}
				}
				if (m_NoReducirMaxEmocionValueHastaSalirDeConversacion.activar)
				{
					ReductorDeEmocionValueEnMaxEmocionValue[] componentsInChildren = femaleCharacterEnScena.GetComponentsInChildren<ReductorDeEmocionValueEnMaxEmocionValue>();
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						componentsInChildren[j].GetComponentNotNull<BlockearReduccionDeEmocionMaxValueEnConversacion>();
					}
				}
				if (m_DeshabilitarCalculadoresDeEstimulosEnConversacion.activar)
				{
					ICalculadorDeEstimuloClasificable[] componentsInChildren2 = femaleCharacterEnScena.GetComponentsInChildren<ICalculadorDeEstimuloClasificable>();
					foreach (ICalculadorDeEstimuloClasificable calculadorDeEstimuloClasificable in componentsInChildren2)
					{
						if (!m_DeshabilitarCalculadoresDeEstimulosEnConversacion.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable.direccionDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnConversacion.ignorarTipos.Contains(calculadorDeEstimuloClasificable.tipoDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnConversacion.ignorarReacciones.Contains(calculadorDeEstimuloClasificable.reaccion))
						{
							CalculoDeEstimuloEnFrame calculoDeEstimuloEnFrame = calculadorDeEstimuloClasificable as CalculoDeEstimuloEnFrame;
							if (calculoDeEstimuloEnFrame != null)
							{
								calculoDeEstimuloEnFrame.GetComponentNotNull<BlockearActualizacionDeCalculoDeEstimuloEnConversacion>();
								calculoDeEstimuloEnFrame.UpdateCheckers();
							}
						}
					}
				}
				if (m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.activar)
				{
					ICalculadorDeEstimuloClasificable[] componentsInChildren2 = femaleCharacterEnScena.GetComponentsInChildren<ICalculadorDeEstimuloClasificable>();
					foreach (ICalculadorDeEstimuloClasificable calculadorDeEstimuloClasificable2 in componentsInChildren2)
					{
						if (!m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.invertido)
						{
							if (m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable2.direccionDeEstimulo) || m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarTipos.Contains(calculadorDeEstimuloClasificable2.tipoDeEstimulo) || m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarReacciones.Contains(calculadorDeEstimuloClasificable2.reaccion))
							{
								continue;
							}
						}
						else if (!m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable2.direccionDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarTipos.Contains(calculadorDeEstimuloClasificable2.tipoDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarReacciones.Contains(calculadorDeEstimuloClasificable2.reaccion))
						{
							continue;
						}
						CalculoDeEstimuloEnFrame calculoDeEstimuloEnFrame2 = calculadorDeEstimuloClasificable2 as CalculoDeEstimuloEnFrame;
						if (calculoDeEstimuloEnFrame2 != null)
						{
							if (calculoDeEstimuloEnFrame2.tipoDeEstimulo == TipoDeEstimulo.visual)
							{
								calculoDeEstimuloEnFrame2.GetComponentNotNull<BlockearActualizacionDeCalculoDeEstimuloEnEditarPose>();
							}
							calculoDeEstimuloEnFrame2.UpdateCheckers();
						}
					}
				}
				foreach (GameObject extraObjectsPrefab in m_extraObjectsPrefabs)
				{
					UnityEngine.Object.Instantiate(extraObjectsPrefab, femaleCharacterEnScena.transform.position, femaleCharacterEnScena.transform.rotation, childNotNull).SetActive(value: true);
				}
			}
			finally
			{
				femaleCharacterEnScena.GetComponentsInChildren(m_femaleCharacterPuedeConversarDelegados);
				if (!m_femaleCharacterPuedeConversarDelegados.Contains(femaleCharacterPuedeConversar))
				{
					m_femaleCharacterPuedeConversarDelegados.Add(femaleCharacterPuedeConversar);
				}
				OnCharacterLoaded();
			}
		}

		protected void AddConversaciones()
		{
			Animator bodyAnimator = femaleCharacterEnScena.bodyAnimator;
			Transform boneTransform = femaleCharacterEnScena.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			if (!configDeConversaciones.loadConversaciones)
			{
				return;
			}
			foreach (ConversationTrigger conversacione in m_conversaciones)
			{
				InstantiateConversationTrigger(conversacione, boneTransform.position, bodyAnimator.transform.rotation, femaleCharacterEnScena.transform.FindChildNotNull("Conversaciones"), boneTransform.lossyScale, bodyAnimator.transform);
			}
		}

		protected void OnFemalePersonalidadCargada(object sender)
		{
			if (m_Overrides.personalidadRasgos.activar)
			{
				if (!femaleCharacterPersonalidad.mapaSonClones)
				{
					Debug.LogError("No se puede dar Override a personalidades q no son clones.");
				}
				else if (Application.isEditor || Debug.isDebugBuild)
				{
					femaleCharacterPersonalidad.currentPersonalidad.personalidad.rasgos = m_Overrides.personalidadRasgos;
				}
				else
				{
					Debug.LogError("-desactivar Overrides personalidadBasica");
				}
			}
			if (!m_Overrides.traits.activar)
			{
				return;
			}
			if (!femaleCharacterPersonalidad.mapaSonClones)
			{
				Debug.LogError("No se puede dar Override a personalidades q no son clones.");
				return;
			}
			if (Application.isEditor || Debug.isDebugBuild)
			{
				foreach (Overrides.Traits.TraitPar item in m_Overrides.traits.items)
				{
					femaleCharacterPersonalidad.SetTraitScore(item.trait, item.score);
				}
				return;
			}
			Debug.LogError("-desactivar Overrides personalidadBasica");
		}

		protected virtual void OnCharacterLoaded()
		{
		}
	}
}
