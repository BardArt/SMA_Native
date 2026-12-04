using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Trabajos;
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
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Miscellaneous;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class ActividadConMaleAndFemaleCharacter : TValleActividadSavedWithinTheScene
	{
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
		public class NoReducirMaxEmocionValueHastaSalirDeConversacion
		{
			public bool activar = true;
		}

		[Serializable]
		public class OpcionesDeDona
		{
			public GameObject donaPrefab;

			[NonSerialized]
			[Obsolete("", true)]
			public List<UnityEngine.Object> opcionesPrefabs = new List<UnityEngine.Object>();

			[ConstraintType(typeof(IModeloDeTHSDonaProductorDeItemInfo))]
			public List<UnityEngine.Object> opcionesPrefabsV2 = new List<UnityEngine.Object>();

			[ConstraintType(typeof(IModeloDeTHSDonaProductorDeItemInfo))]
			public List<UnityEngine.Object> opcionesPrefabsEDITORTESTING = new List<UnityEngine.Object>();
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
		[ReadOnlyUI]
		[SerializeField]
		private FemaleChar femaleCharacterEnScena;

		[ReadOnlyUI]
		[SerializeField]
		private MaleChar m_maleCharacter;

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

		private ICharacterConversador m_ICharacterConversador;

		[SerializeField]
		[ReadOnlyUI]
		private CharacterPuedeConversar femaleCharacterPuedeConversar;

		[SerializeField]
		[ReadOnlyUI]
		private ActividadConMaleAndFemaleCharacterConfigAndData m_ActividadConMaleAndFemaleCharacterConfigAndData;

		public FemaleChar currentFemaleCharacter => femaleCharacterEnScena;

		public MaleChar currentMaleCharacter => m_maleCharacter;

		public ICharacterConversador currentFemaleCharacterConversador => m_ICharacterConversador;

		public ModificableDeBool puedeConversarModificable => femaleCharacterPuedeConversar.puedeConversarModificable;

		public Personalidad currentFemaleCharacterPersonalidad => femaleCharacterPersonalidad;

		public MemoriaDeCharacterGeneralTemporal currentFemaleCharacterMemoriaTemporal => femaleCharacterMemoriaTemporal;

		public MemoriaDeCharacterGeneralPermanente currentFemaleCharacterMemoriaPermanente => femaleCharacterMemoriaPermanente;

		public AlteradoresDeAparienciaFemenina currentFemaleCharacterAlteradoresApariencia => femaleCharacterAlteradoresApariencia;

		public AlteradoresDePersonalidadFemenina currentFemaleCharacterAlteradoresPersonalidad => femaleCharacterAlteradoresPersonalidad;

		public sealed override Character mainPlayerCharacter => m_maleCharacter;

		public sealed override Character mainNonPlayerCharacter => femaleCharacterEnScena;

		protected abstract bool generateFemaleRopa { get; }

		public event Action<FemaleChar, ActividadConMaleAndFemaleCharacter> onScenaAndFemaleCharacterLoaded;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ActividadConMaleAndFemaleCharacterConfigAndData = GetComponentInChildren<ActividadConMaleAndFemaleCharacterConfigAndData>();
			if (m_ActividadConMaleAndFemaleCharacterConfigAndData == null)
			{
				throw new ArgumentNullException("m_ActividadConMaleAndFemaleCharacterConfigAndData", "m_ActividadConMaleAndFemaleCharacterConfigAndData null reference.");
			}
		}

		protected override IEnumerator OnStart()
		{
			base.gameObject.AddComponent<CheckRegistroDeFuncionesDeTrabajosDeModelaje>();
			if (CurrentMainCharacter<CurrentMainChar, MainChar>.current.character == null)
			{
				yield return InstantiateMaleCharacter(delegate(MaleChar c)
				{
					m_maleCharacter = c;
				});
			}
			else
			{
				m_maleCharacter = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character as MaleChar;
				Transform positionAndRotation = Singleton<GoToScenaManager>.instance.Obtener("MainOriginal_GoTo").transform;
				Transform transform = Singleton<GoToScenaManager>.instance.Obtener("Original_GoTo").transform;
				if (ExtendedMonoBehaviour.AlmostEqual(m_maleCharacter.rootBoneTransform.position, transform.position, 0.1f))
				{
					m_maleCharacter.SetPositionAndRotation(positionAndRotation);
				}
			}
			if (m_maleCharacter == null)
			{
				throw new ArgumentNullException("m_maleCharacter", "m_maleCharacter null reference.");
			}
			OnMainPlayerChanged(m_maleCharacter, null);
			if (CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character == null)
			{
				yield return InstantiateFemaleCharacter(delegate(FemaleChar c)
				{
					femaleCharacterEnScena = c;
				});
			}
			else
			{
				femaleCharacterEnScena = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character as FemaleChar;
			}
			if (femaleCharacterEnScena == null)
			{
				throw new ArgumentNullException("femaleCharacterEnScena", "femaleCharacterEnScena null reference.");
			}
			OnMainNonPlayerChanged(femaleCharacterEnScena, null);
			LoadCharacter();
			Transform childNotNull = femaleCharacterEnScena.transform.GetChildNotNull("ScenaManagersLogic");
			OnScenaAndFemaleCharacterLoaded(femaleCharacterEnScena, childNotNull);
			this.onScenaAndFemaleCharacterLoaded?.Invoke(femaleCharacterEnScena, this);
			IRopaDeCharacterAdmin admin = femaleCharacterEnScena.GetComponentInChildren<IRopaDeCharacterAdmin>();
			if (generateFemaleRopa)
			{
				if (!admin.estaGenerando && admin.manager.loadedConjunto == null)
				{
					admin.onGenerated += Admin_onGenerated;
					yield return null;
					float num = 1f - femaleCharacterPersonalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
					float exhibicionismoPorPersonalidad = femaleCharacterPersonalidad.exhibicionismoPorPersonalidad;
					float perverticidadPorPersonalidad = femaleCharacterPersonalidad.perverticidadPorPersonalidad;
					float t = num * 0.7f + exhibicionismoPorPersonalidad * 0.2f + perverticidadPorPersonalidad * 0.1f;
					ItemQuality lookingFor = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(4f, 11f, t));
					StartCoroutine(admin.Generar(lookingFor, 33f));
				}
			}
			else
			{
				admin.manager.conjuntoLoaded += Manager_conjuntoLoaded;
			}
		}

		private void Manager_conjuntoLoaded(IRopaManager obj)
		{
			obj.conjuntoLoaded -= Manager_conjuntoLoaded;
			currentFemaleCharacterMemoriaTemporal.RegistrarInitialOutfitWasLoaded();
			EscribirFemaleRopaToMemory(obj.loadedConjunto);
		}

		private void Admin_onGenerated(IRopaDeCharacterAdmin obj)
		{
			obj.onGenerated -= Admin_onGenerated;
			currentFemaleCharacterMemoriaTemporal.RegistrarInitialOutfitWasLoaded();
			EscribirFemaleRopaToMemory(obj.manager.loadedConjunto);
		}

		protected abstract void EscribirFemaleRopaToMemory(IConjuntoDeRopa loadedConjunto);

		protected void LoadCharacter()
		{
			try
			{
				Transform childNotNull = femaleCharacterEnScena.transform.GetChildNotNull("ScenaManagersLogic");
				femaleCharacterPuedeConversar = childNotNull.GetComponentNotNull<CharacterPuedeConversar>();
				m_ICharacterConversador = femaleCharacterEnScena.GetComponentInChildren<ICharacterConversador>();
				m_ICharacterConversador.UpdateDelegados();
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
				OpcionesDeDona opcionesDeInteraccionDeInterface = m_ActividadConMaleAndFemaleCharacterConfigAndData.opcionesDeInteraccionDeInterface;
				if (opcionesDeInteraccionDeInterface.donaPrefab != null)
				{
					GameObject obj = UnityEngine.Object.Instantiate(opcionesDeInteraccionDeInterface.donaPrefab, femaleCharacterEnScena.transform.position, femaleCharacterEnScena.transform.rotation, femaleCharacterEnScena.transform);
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
					for (int i = 0; i < opcionesDeInteraccionDeInterface.opcionesPrefabsV2.Count; i++)
					{
						UnityEngine.Object.Instantiate(opcionesDeInteraccionDeInterface.opcionesPrefabsV2[i], femaleCharacterEnScena.transform.position, femaleCharacterEnScena.transform.rotation, componentInChildren.ownOpciones.transform);
					}
				}
				if (m_ActividadConMaleAndFemaleCharacterConfigAndData.noReducirMaxEmocionValueHastaSalirDeConversacion.activar)
				{
					ReductorDeEmocionValueEnMaxEmocionValue[] componentsInChildren = femaleCharacterEnScena.GetComponentsInChildren<ReductorDeEmocionValueEnMaxEmocionValue>();
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						componentsInChildren[j].GetComponentNotNull<BlockearReduccionDeEmocionMaxValueEnConversacion>();
					}
				}
				DeshabilitarCalculadoresDeEstimulosEnConversacion deshabilitarCalculadoresDeEstimulosEnConversacion = m_ActividadConMaleAndFemaleCharacterConfigAndData.deshabilitarCalculadoresDeEstimulosEnConversacion;
				if (deshabilitarCalculadoresDeEstimulosEnConversacion.activar)
				{
					ICalculadorDeEstimuloClasificable[] componentsInChildren2 = femaleCharacterEnScena.GetComponentsInChildren<ICalculadorDeEstimuloClasificable>();
					foreach (ICalculadorDeEstimuloClasificable calculadorDeEstimuloClasificable in componentsInChildren2)
					{
						if (!deshabilitarCalculadoresDeEstimulosEnConversacion.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable.direccionDeEstimulo) && !deshabilitarCalculadoresDeEstimulosEnConversacion.ignorarTipos.Contains(calculadorDeEstimuloClasificable.tipoDeEstimulo) && !deshabilitarCalculadoresDeEstimulosEnConversacion.ignorarReacciones.Contains(calculadorDeEstimuloClasificable.reaccion))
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
				DeshabilitarCalculadoresDeEstimulosEnEdicionPose deshabilitarCalculadoresDeEstimulosEnEdicionPose = m_ActividadConMaleAndFemaleCharacterConfigAndData.deshabilitarCalculadoresDeEstimulosEnEdicionPose;
				if (deshabilitarCalculadoresDeEstimulosEnEdicionPose.activar)
				{
					ICalculadorDeEstimuloClasificable[] componentsInChildren2 = femaleCharacterEnScena.GetComponentsInChildren<ICalculadorDeEstimuloClasificable>();
					foreach (ICalculadorDeEstimuloClasificable calculadorDeEstimuloClasificable2 in componentsInChildren2)
					{
						if (!deshabilitarCalculadoresDeEstimulosEnEdicionPose.invertido)
						{
							if (deshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable2.direccionDeEstimulo) || deshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarTipos.Contains(calculadorDeEstimuloClasificable2.tipoDeEstimulo) || deshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarReacciones.Contains(calculadorDeEstimuloClasificable2.reaccion))
							{
								continue;
							}
						}
						else if (!deshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable2.direccionDeEstimulo) && !deshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarTipos.Contains(calculadorDeEstimuloClasificable2.tipoDeEstimulo) && !deshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarReacciones.Contains(calculadorDeEstimuloClasificable2.reaccion))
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
				foreach (GameObject extraObjectsPrefab in m_ActividadConMaleAndFemaleCharacterConfigAndData.extraObjectsPrefabs)
				{
					UnityEngine.Object.Instantiate(extraObjectsPrefab, femaleCharacterEnScena.transform.position, femaleCharacterEnScena.transform.rotation, childNotNull).SetActive(value: true);
				}
			}
			finally
			{
				OnCharacterLoaded();
			}
		}

		protected abstract IEnumerator InstantiateMaleCharacter(Action<MaleChar> result);

		protected abstract IEnumerator InstantiateFemaleCharacter(Action<FemaleChar> result);

		protected abstract void OnCharacterLoaded();

		protected abstract void OnScenaAndFemaleCharacterLoaded(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter);

		protected void OnFemalePersonalidadCargada(object sender)
		{
			Overrides overrides = m_ActividadConMaleAndFemaleCharacterConfigAndData.overrides;
			if (overrides.personalidadRasgos.activar)
			{
				if (!femaleCharacterPersonalidad.mapaSonClones)
				{
					Debug.LogError("No se puede dar Override a personalidades q no son clones.");
				}
				else if (Application.isEditor || Debug.isDebugBuild)
				{
					femaleCharacterPersonalidad.currentPersonalidad.personalidad.rasgos = overrides.personalidadRasgos;
				}
				else
				{
					Debug.LogError("-desactivar Overrides personalidadBasica");
				}
			}
			if (!overrides.traits.activar)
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
				foreach (Overrides.Traits.TraitPar item in overrides.traits.items)
				{
					femaleCharacterPersonalidad.SetTraitScore(item.trait, item.score);
				}
				return;
			}
			Debug.LogError("-desactivar Overrides personalidadBasica");
		}
	}
}
