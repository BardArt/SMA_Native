using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Controllers.Runtime;
using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.AI.Estimulos.ObjetosEstimulantes;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets.TValle.BeachGirl.Runtime.XRays.Inputs;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Trabajos;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.Menus.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Penes;
using Assets.TValle.Pro.Entrevista.Runtime.Penes.BuffAndDebuff;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.LookAt;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.UI;
using PixelCrushers.DialogueSystem;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs
{
	public class StandardizedPatientJob : TValleSMAJob_Ext, ISMAJob
	{
		private class LuaListener : RegistroDeFuncionesDeTrabajosDeModelaje.ISPListiner
		{
			public bool seleccionoExamen;

			[SerializeField]
			private int m_quiereEspiar = -1;

			public bool envioACamilla;

			public bool diagnosticada;

			public RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnostico diagnostico;

			public string ComoCondicionMedicaID;

			public RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo recetaModo;

			public RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta recetas;

			public List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta> recetasSinFlags = new List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta>();

			public int examenID;

			public bool? quiereEspiar => m_quiereEspiar switch
			{
				-1 => null, 
				0 => false, 
				1 => true, 
				_ => throw new ArgumentOutOfRangeException(m_quiereEspiar.ToString()), 
			};

			public void EnvioACamilla(RegistroDeFuncionesDeTrabajosDeModelaje sender)
			{
				envioACamilla = true;
			}

			public void SeleccionoEspionaje(bool quiereEspiar, RegistroDeFuncionesDeTrabajosDeModelaje sender)
			{
				m_quiereEspiar = (quiereEspiar ? 1 : 0);
			}

			public void SeleccionoExamen(int examenID, RegistroDeFuncionesDeTrabajosDeModelaje sender)
			{
				seleccionoExamen = true;
				this.examenID = examenID;
			}

			public void HizoDiagnostico(RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnostico diagnostico, string ComoCondicionMedicaID, RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo recetaModo, RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta recetas, RegistroDeFuncionesDeTrabajosDeModelaje sender)
			{
				diagnosticada = true;
				if (diagnostico == RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnostico.inconcluso)
				{
					recetas |= RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic;
				}
				this.diagnostico = diagnostico;
				this.ComoCondicionMedicaID = ComoCondicionMedicaID;
				this.recetaModo = recetaModo;
				this.recetas = recetas;
			}

			public void ProcesarResetasFlags()
			{
				recetasSinFlags = new List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta>();
				CheckAndAdd(recetas, recetasSinFlags);
			}

			private static void CheckAndAdd(RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta recetasFlags, List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta> recetasSinFlags)
			{
				foreach (RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta item in typeof(RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta).GetEnumValoresLimpiosObject())
				{
					if (recetasFlags.HasFlag(item))
					{
						recetasSinFlags.Add(item);
					}
				}
			}
		}

		public enum GamePlayEstadoEspecifico
		{
			None,
			introduciendo,
			seleccionandoExamen,
			esperandoEspiar,
			esperandoCambioDeRopa,
			esperandoRopaYCamilla,
			examinando_general,
			examinando_AbdominalRadiographicExamination,
			examinando_ClinicalBreastExamination,
			examinando_MammographicExamination,
			examinando_RectalTemperatureMeasurement,
			examinando_DigitalRectalExamination,
			examinando_DigitalVaginalExamination,
			examinando_Anoscopy,
			examinando_VaginalWallInspection,
			examinando_Proctoscopy,
			examinando_CervicalInspection,
			examinando_Rectoscopy,
			examinando_VaginalFornixInspection,
			examinando_VideoRectoscopy,
			examinando_VideoVaginoscopy,
			autoDespachadoPorEmoNegativa,
			despachandoPorExmenFinalizado,
			retirando
		}

		public enum Examen
		{
			General = 0,
			AbdominalRadiographicExamination = 1,
			ClinicalBreastExamination = 2,
			MammographicExamination = 4,
			RectalTemperatureMeasurement = 5,
			DigitalRectalExamination = 6,
			DigitalVaginalExamination = 7,
			Anoscopy = 8,
			VaginalWallInspection = 9,
			Proctoscopy = 10,
			CervicalInspection = 11,
			Rectoscopy = 12,
			VaginalFornixInspection = 13,
			VideoRectoscopy = 14,
			VideoVaginoscopy = 15
		}

		public enum GamePlayEstadoGeneral
		{
			None,
			introduciendo,
			seleccionandoExamen,
			esperandoRopaYCamilla,
			examinando,
			autoDespachando,
			despachando,
			retirando
		}

		[SerializeField]
		private bool m_yaPreguntoSintomas;

		[Obsolete("", true)]
		private bool m_yaDiagnostico;

		[SerializeField]
		private float m_doctorLvl;

		[SerializeField]
		private GameObject m_luzDeDoc;

		[SerializeField]
		private float m_sillaGineAlturaTarget = 1f;

		[SerializeField]
		private bool m_flagUpdateSillaAlturaDeInmediato;

		private CoolDown m_SillaControlCoolDown = new CoolDown();

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraAmigdalitis = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antibiotic,
				0.5f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.3f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.2f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraConstipation = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> { 
		{
			RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Laxative,
			1f
		} };

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraIrritableBowelSyndrome = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antispasmodic,
				0.75f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.25f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraFibrocysticBreast = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.75f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.25f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraFiebre = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antipyretic,
				0.8f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antibiotic,
				0.2f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraMucosalVascularProminence = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.4f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.3f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Vasoconstrictor,
				0.3f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraVaginalCyst = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.5f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.5f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraHemorrhoids = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.4f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.2f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Vasoconstrictor,
				0.4f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraNabothianCysts = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.5f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.25f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antibiotic,
				0.25f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraMucosalIrregularity = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.3f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.7f
			}
		};

		private static readonly Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContraPosteriorFornixSwelling = new Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float>
		{
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory,
				0.5f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic,
				0.25f
			},
			{
				RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Diuretic,
				0.25f
			}
		};

		private const string buffIDEmoGains = "Tvalle.Buff.EmotionGainMod";

		private const string buffIDPlacerSec = "SP.Exam.Placer";

		private const string buffIDDecepSec = "SP.Exam.Placer";

		[SerializeField]
		[ReadOnlyUI]
		private bool isDebugging;

		[SerializeField]
		[ReadOnlyUI]
		private StandardizedPatientDebugger m_Debugger;

		[SerializeField]
		private GamePlayEstadoGeneral m_estadoGeneral;

		[SerializeField]
		private GamePlayEstadoEspecifico m_estadoEspecifico;

		[SerializeField]
		[ReadOnlyUI]
		private int m_selectedExamId;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_inyectando;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_inyecto;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_diagnosticoCorrecto;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_tratamientoCorrecto;

		[SerializeField]
		[ReadOnlyUI]
		private LuaListener m_LuaListener;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_yaInstancioObjetosDeExamen;

		private GlobalUpdater.Corrutina m_introduciendo;

		private GlobalUpdater.Corrutina m_introduciendoNavegandoASilla;

		private GlobalUpdater.Corrutina m_seleccionandoExam;

		private GlobalUpdater.Corrutina m_esperandoSpyOr;

		private GlobalUpdater.Corrutina m_esperandoCambioDeRopa;

		private GlobalUpdater.Corrutina m_esperandoNavaCamilla;

		private GlobalUpdater.Corrutina m_esperandoExaminen;

		private GlobalUpdater.Corrutina m_despachadoPorEmoNegativa;

		[NonSerialized]
		private float m_lastDolorAnus;

		[NonSerialized]
		private float m_lastDolorVag;

		[NonSerialized]
		private float m_lastDolorBreast;

		[NonSerialized]
		private float m_lastDolorBelly;

		[NonSerialized]
		private float m_lastDolorGen;

		[SerializeField]
		private List<GameplayObjectives.Objective> m_actividadObjectivesRequired = new List<GameplayObjectives.Objective>();

		[SerializeField]
		private List<GameplayObjectives.Objective> m_actividadObjectivesOptional = new List<GameplayObjectives.Objective>();

		public override bool requiresModelingContract => false;

		public override bool alwaysDoModelingPractice => false;

		public override bool showModelingExpGainProgress => false;

		public override bool showModelingExpGainProgressOnlyIfGameObjectivesIsShowing => false;

		public override float maxModelingExpGainPerSession => 0.1f;

		public override string modelingPracticeGotoID => string.Empty;

		protected override bool tryToKeepScenesAlive => true;

		public float doctorLvl => m_doctorLvl;

		public override bool nonPlayerCharacterWillRememberPlayerCharacter => false;

		protected override SceneLoadOrder initialLoadOrder => SceneLoadOrder.Pre_Main_Lighting_Post;

		protected override float phoneAndCameraScreenEmissionModifier => 1f;

		protected override string dispatchDialogueID => "SP.dispatch";

		private void AwakeDebugger()
		{
			if (Application.isEditor)
			{
				m_Debugger = UnityEngine.Object.FindAnyObjectByType<StandardizedPatientDebugger>();
			}
			isDebugging = m_Debugger?.activado == true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			AwakeDebugger();
		}

		private void OnHeroineLoading_DEBUG(SceneCharacter heroineLoading)
		{
		}

		private void OnHeroineLoaded_DEBUG()
		{
		}

		private void OnHeroLoaded_DEBUG()
		{
		}

		private void Update_DEBUG()
		{
		}

		private void OnDoctorLVL_DEBUG(ref float docLvl)
		{
		}

		public override IEnumerator DoStart()
		{
			base.gameObject.AddComponent<CheckRegistroDeFuncionesDeAI>();
			base.gameObject.AddComponent<CheckRegistroDeFuncionesDeTrabajosDeModelaje>();
			m_LuaListener = new LuaListener();
			CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>().AddListiner(m_LuaListener);
			GoToScenaManager.GoTo femGOTO = Singleton<GoToScenaManager>.instance.Obtener(GetPatientGotoID(base.lvl));
			yield return ResetMainCamera(GetDoctorGotoID(base.lvl));
			CameraFade.FadeOutMain(0.0001f);
			LoaderDeNpcMasculinos.RandomGeneratorOverrider randomGeneratorOverrider = new LoaderDeNpcMasculinos.RandomGeneratorOverrider
			{
				height = Mathf.Lerp(0.25f, 0.75f, UnityEngine.Random.value)
			};
			Action<SceneCharacter> beforeAwake = delegate(SceneCharacter sc)
			{
				CharacterWallet componentEnRoot2 = sc.GetComponentEnRoot<CharacterWallet>();
				if (componentEnRoot2 != null)
				{
					componentEnRoot2.msgChanges = false;
				}
				Transform boneTransform = (sc.GetComponentEnRoot<ICharacter>()?.bodyAnimator).GetBoneTransform(HumanBodyBones.Head);
				GameObject gameObject7 = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.MedicLuz");
				Vector3 position = gameObject7.transform.position;
				m_luzDeDoc = UnityEngine.Object.Instantiate(gameObject7, boneTransform.TransformPoint(position), boneTransform.rotation, sc.transform);
				m_luzDeDoc.GetComponentInChildren<BaseFolowTransform>().afterFollowedFixes = delegate(Transform luzTRans)
				{
					Transform transform = Singleton<CurrentMainChar>.instance?.camara?.cameraTransform;
					if (transform != null)
					{
						luzTRans.SetPositionAndRotation(transform.position, transform.rotation);
					}
				};
				m_luzDeDoc.SetActive(value: true);
			};
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener(GetDoctorGotoID(base.lvl));
			yield return GenerarMaleCharacter(goTo.transform.position, goTo.transform.forward, randomGeneratorOverrider, null, beforeAwake, setAsMain: true, "sp.MaleMedical");
			m_doctorLvl = UnityEngine.Random.value;
			OnDoctorLVL_DEBUG(ref m_doctorLvl);
			yield return LoadFemaleCharacter(m_mainNonPlayerCharacterID, femGOTO.transform.position, femGOTO.transform.forward, null, setAsMain: true, OnHeroineLoading_DEBUG);
			yield return null;
			OnHeroLoaded_DEBUG();
			Singleton<ActividadesManager>.instance.AddExtraComponentsAndConfigToCharacters();
			RecopiladorDeCalculosParaReactores componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<RecopiladorDeCalculosParaReactores>();
			componentEnRoot.puedeIgnorarCalculosParaReactores = true;
			componentEnRoot.Ignorar(new RecopiladorDeCalculosParaReactores.IgnoracionesDeEmocion
			{
				emocion = ReaccionHumana.placer,
				maxValue = false,
				enabled = true
			});
			componentEnRoot.Ignorar(new RecopiladorDeCalculosParaReactores.IgnoracionesDeEmocion
			{
				emocion = ReaccionHumana.decepcion,
				maxValue = false,
				enabled = true
			});
			base.mainNonPlayerCharacter.GetComponentEnRoot<ShowXRaysUserController>().puedeMostrarXRaysAND.ObtenerModificadorNotNull(this).valor.valor = false;
			OnHeroineLoaded_DEBUG();
			GameObject gameObject = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.LuzCamilla");
			GameObject gameObject2 = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.LuzOficina");
			GameObject gameObject3 = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.LuzSillaGine");
			GameObject gameObject4 = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.LuzOficinaGine");
			GameObject gameObject5 = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.Camilla");
			GameObject gameObject6 = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.SillaGine");
			gameObject6.GetComponentInChildren<IUsable>().onUsado += UsableDeSilla_onUsado;
			if (EsExamenGinecologico())
			{
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: false);
				gameObject3.SetActive(value: true);
				gameObject4.SetActive(value: true);
				gameObject5.SetActive(value: false);
				gameObject6.SetActive(value: true);
			}
			else
			{
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: true);
				gameObject3.SetActive(value: false);
				gameObject4.SetActive(value: false);
				gameObject5.SetActive(value: true);
				gameObject6.SetActive(value: false);
			}
			m_jobManager.objectives.StartSession();
			m_jobManager.UI.showMenuKeyReleased += base.UI_showMenuKeyReleased;
		}

		private void UsableDeSilla_onUsado(Transform obj)
		{
			if (!m_SillaControlCoolDown.isOn)
			{
				if (m_sillaGineAlturaTarget > 0f)
				{
					m_sillaGineAlturaTarget = 0f;
				}
				else
				{
					m_sillaGineAlturaTarget = 1f;
				}
				m_flagUpdateSillaAlturaDeInmediato = true;
				m_SillaControlCoolDown.ApplyNext(1.5f);
			}
		}

		protected bool EsExamenGinecologico()
		{
			return base.lvl > 3;
		}

		protected static bool EsExamenGinecologico(int lvl)
		{
			return lvl > 3;
		}

		public override IEnumerator Introduce()
		{
			if (isDebugging && m_Debugger.forceExamen)
			{
				Character femChar = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter;
				DialogueLua.SetVariable("TVALLE.SP.EXAMEN_SELECTED", (int)m_Debugger.examen);
				string patientCamillaGotoID = GetPatientCamillaGotoID(base.lvl);
				FemaleAnimController componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<FemaleAnimController>();
				TeleportToGOTO(femChar, patientCamillaGotoID, turnedAround: true);
				componentEnRoot.animatedPoseID = FemaleAnimatedPoseIDs.None;
				femChar.bodyAnimator.Play("Idling", 0, 0f);
				ConsentToHero componentEnRoot2 = femChar.GetComponentEnRoot<ConsentToHero>();
				Arousal componentEnRoot3 = femChar.GetComponentEnRoot<Arousal>();
				Personalidad componentEnRoot4 = femChar.GetComponentEnRoot<Personalidad>();
				ConjuntoSegunExamen(m_Debugger.examen, componentEnRoot2, componentEnRoot3, componentEnRoot4, out var preCorrerEn, out var quitarEn, out var quitarEnPosition, out var conjuntoACargar, out var postCorrerEn);
				ConjuntoDeRopaLoader loader = femChar.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
				if (string.IsNullOrEmpty(conjuntoACargar))
				{
					List<string> piezasaQuitarDeConjuntoActual = new List<string>();
					if (preCorrerEn != null && preCorrerEn.Count > 0)
					{
						preCorrerEn.Select((ParteDelCuerpoHumano p) => p.Parce()).Distinct().ForEach(delegate(RopaCubre c)
						{
							loader.CantidadPiezasCubriendo(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
						});
					}
					if (quitarEn != null && quitarEn.Count > 0)
					{
						quitarEn.ForEach(delegate(RopaCubre c)
						{
							loader.CantidadPiezasCubriendo(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
						});
					}
					if (quitarEnPosition != null && quitarEnPosition.Count > 0)
					{
						quitarEnPosition.ForEach(delegate(RopaPosicion c)
						{
							loader.CantidadPiezas(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
						});
					}
					if (postCorrerEn != null && postCorrerEn.Count > 0)
					{
						postCorrerEn.Select((ParteDelCuerpoHumano p) => p.Parce()).Distinct().ForEach(delegate(RopaCubre c)
						{
							loader.CantidadPiezasCubriendo(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
						});
					}
					piezasaQuitarDeConjuntoActual = piezasaQuitarDeConjuntoActual.Distinct().ToList();
					for (int i = 0; i < piezasaQuitarDeConjuntoActual.Count; i++)
					{
						loader.RemovePieza(piezasaQuitarDeConjuntoActual[i], destroy: true, femChar);
						yield return null;
					}
					CameraFade.FadeInMain(0.75f);
				}
				else
				{
					MapaConjuntoDeRopa conjunto = AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto(conjuntoACargar);
					yield return Singleton<ActividadesManager>.instance.SetOutfitAndWait(m_mainNonPlayerCharacterID, conjunto);
					CameraFade.FadeInMain(0.75f);
					if (postCorrerEn != null && postCorrerEn.Count > 0)
					{
						DesvestirseInteractuandoConRopa helper = new DesvestirseInteractuandoConRopa();
						helper.Init(femChar, femChar);
						helper.Mover(this, postCorrerEn, puedeDesvestirse: true, forzar: false);
						while (helper.ejecutandose)
						{
							yield return null;
						}
					}
				}
				m_esperandoNavaCamilla = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, WaitNavToCamillaRutine(m_Debugger.examen, null), base.OnEndedRutine);
			}
			else
			{
				m_introduciendoNavegandoASilla = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, IntroducePatienNavToSilla(), base.OnEndedRutine);
				m_introduciendo = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, IntroduceToNewPatientRutine(), base.OnEndedRutine);
			}
		}

		public override IEnumerator Conclude()
		{
			m_jobManager.UI.ShowCurrentJobSessionObjetives(show: false, force: true);
			base.isAborted = base.isAborted || Actividad.running.aborted || !m_jobManager.objectives.CheckCompleted();
			m_jobManager.interactions.FinalizeTakingPlaceInteractions();
			ICharactersSceneInteractionsArchived mainArchivedInteractions = m_jobManager.interactions.GetMainArchivedInteractions(m_jobManager.current.mainPlayerCharacter.ID, m_jobManager.current.mainNonPlayerCharacter.ID);
			float fatigueGain = CalcularFatiga(mainArchivedInteractions) * 0.333f;
			float num = m_jobManager.CalculeModelingExp(maxModelingExpGainPerSession);
			m_jobManager.interactions.DefaultBuffAndDebuffGenerateOnlyFemale(m_jobManager.current.mainPlayerCharacter.ID, m_jobManager.current.mainNonPlayerCharacter, base.isAborted, base.date, out var femaleBuffByInteractions);
			MemoriaDeSMAJobs.RegistrarNewSesionesLaboralDeCharacter(AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(this, AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter));
			m_jobManager.objectives.SessionStatus(out var totalRequiredObjectives, out var completedRequiredObjectives, out var totalOptionalObjectives, out var completedOptionalObjectives);
			float expGain = DefaultExpGainCalcule(base.lvl, totalRequiredObjectives, completedRequiredObjectives, totalOptionalObjectives, (base.lvl == 0) ? 0f : 0.6666f, 1, 4, 4, 4, 4, 4, 4, 4);
			SetExpToMainCharacters(expGain, num, out var activityExpGain, out var activityExp, out var modelingExpTotal, out var managerExpTotal, 0f);
			SetFatigueToMainCharacters(ref fatigueGain, out var modelFatigue, base.lvl, 3f, 3f, 5f, 5f, 8f, 8f, 8f, 8f);
			SetFatigueToJob(0f, out var _);
			SetFatigueToMainNonPlayerInJob(50f, out var _);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			float income = m_jobManager.PayMoneyToManager((base.isAborted ? 0.333f : 1f) * ((float)(completedRequiredObjectives + completedOptionalObjectives) * 0.05f + 1f), 0f);
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: true);
			yield return m_jobManager.UI.ShowDefaultEndSessionPanel(base.isAborted, income, activityExpGain, activityExp, num, modelingExpTotal, num, managerExpTotal, fatigueGain, modelFatigue, null, femaleBuffByInteractions);
			RemoverBuffDeContrato();
			femaleBuffByInteractions.Apply();
		}

		public override IEnumerator End()
		{
			CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>().RemoveListiner(m_LuaListener);
			m_jobManager.UI.showMenuKeyReleased -= base.UI_showMenuKeyReleased;
			if (!m_jobManager.TrySaveFemaleCharacterApparenceToMemory(base.mainNonPlayerCharacter))
			{
				Debug.LogError("no se puedo gardar la apariencia del personaje, buff de apariencia fisica no se aplicaran o no se limpiaran");
			}
			m_jobManager.UpdateCharacterMemory(base.mainNonPlayerCharacter);
			m_jobManager.DeleteAndDestroyCharacter(m_mainPlayerCharacterID);
			m_jobManager.objectives.EndSession();
			m_LuaListener = null;
			yield break;
		}

		private static MesitaParaHerramientasConSlots GetMesaDeObjetos(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				return InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.mesaParaObjetosGine").GetComponent<MesitaParaHerramientasConSlots>();
			}
			return InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.mesaParaObjetos").GetComponent<MesitaParaHerramientasConSlots>();
		}

		private static string GetMesaDeObjetosGoto(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				return "MesitaGineTarget_GoTo";
			}
			return "MesitaTarget_GoTo";
		}

		private static string GetMesaDeObjetosGotoInverted(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				throw new NotSupportedException("en ginecologia, no es necesario tener la mesita invertida o al otro lado");
			}
			return "MesitaTargetInvert_GoTo";
		}

		private static string GetDoctorGotoID(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				return "WelcomeMedicGine_GoTo";
			}
			return "WelcomeMedic_GoTo";
		}

		private static string GetPatientGotoID(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				return "WelcomePatientGine_GoTo";
			}
			return "WelcomePatient_GoTo";
		}

		private static string GetPatientSillaGotoID(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				return "WelcomePatientSillaGine_GoTo";
			}
			return "WelcomePatientSilla_GoTo";
		}

		private static string GetPatientCambiadorGotoID(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				return "PatientCambiarRopaGine_GoTo";
			}
			return "PatientCambiarRopa_GoTo";
		}

		private static string GetPatientCamillaGotoID(int lvl)
		{
			if (EsExamenGinecologico(lvl))
			{
				return "GOTO.SP.CamillaGineMain.FemSentar";
			}
			return "GOTO.SP.CamillaMain.FemSentar";
		}

		private static FemaleAnimatedRecostarseIDs GetDefaultPose(Examen examen)
		{
			switch (examen)
			{
			case Examen.General:
			case Examen.AbdominalRadiographicExamination:
			case Examen.ClinicalBreastExamination:
			case Examen.MammographicExamination:
				return FemaleAnimatedRecostarseIDs.sentarseEnCamilla;
			case Examen.RectalTemperatureMeasurement:
			case Examen.DigitalRectalExamination:
			case Examen.DigitalVaginalExamination:
				return FemaleAnimatedRecostarseIDs.acostarseEnCamilla;
			case Examen.Anoscopy:
			case Examen.VaginalWallInspection:
			case Examen.Proctoscopy:
			case Examen.CervicalInspection:
			case Examen.Rectoscopy:
			case Examen.VaginalFornixInspection:
			case Examen.VideoRectoscopy:
			case Examen.VideoVaginoscopy:
				return FemaleAnimatedRecostarseIDs.sentarse;
			default:
				throw new ArgumentOutOfRangeException(examen.ToString());
			}
		}

		private static string GetDoctorCamillaExamenGotoID(Examen examen)
		{
			switch (examen)
			{
			case Examen.General:
			case Examen.AbdominalRadiographicExamination:
			case Examen.ClinicalBreastExamination:
			case Examen.MammographicExamination:
				return "DoctorExamen_GoTo";
			case Examen.RectalTemperatureMeasurement:
			case Examen.DigitalRectalExamination:
			case Examen.DigitalVaginalExamination:
				return "DoctorExamenInvert_GoTo";
			case Examen.Anoscopy:
			case Examen.VaginalWallInspection:
			case Examen.Proctoscopy:
			case Examen.CervicalInspection:
			case Examen.Rectoscopy:
			case Examen.VaginalFornixInspection:
			case Examen.VideoRectoscopy:
			case Examen.VideoVaginoscopy:
				return "DoctorExamenGine_GoTo";
			default:
				throw new ArgumentOutOfRangeException(examen.ToString());
			}
		}

		private void UpdateMenus()
		{
			RemoveMenus();
			AddMenus();
		}

		private void RemoveMenus()
		{
			RadialMenusForActivities instance = AsyncSingleton<RadialMenusForActivities>.instance;
			Character component = m_jobManager.current.mainNonPlayerCharacter.GetComponent<Character>();
			instance.RemoveAllRadialMenus(component);
		}

		private void AddMenus()
		{
			RadialMenusForActivities instance = AsyncSingleton<RadialMenusForActivities>.instance;
			Character component = m_jobManager.current.mainNonPlayerCharacter.GetComponent<Character>();
			((IGreyableTHSDonaItem)instance.AddRadialMenu(component, "GOTOS")).onCheckGreyOutEvent.AddListener(MenuGOTOIsGrayOut);
			if (m_estadoGeneral == GamePlayEstadoGeneral.examinando)
			{
				IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem = instance.AddRadialMenu(component, "FAST_GUIDEHER");
				clickableSelectableTHSDonaItem.onOpcionClicked.AddListener(OnMenuGuideHerClicked);
				((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem).onCheckGreyOutEvent.AddListener(MenuGuideHerIsGrayOut);
				IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem2 = instance.AddRadialMenu(component, "FAST_RELAX");
				clickableSelectableTHSDonaItem2.onOpcionClicked.AddListener(OnMenuRelaxClicked);
				((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem2).onCheckGreyOutEvent.AddListener(MenuRelaxIsGrayOut);
				IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem3 = instance.AddRadialMenu(component, "OPEN_BOCA");
				clickableSelectableTHSDonaItem3.onOpcionClicked.AddListener(OnMenuOpenBocaClicked);
				((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem3).onCheckGreyOutEvent.AddListener(MenuOpenBocaIsGrayOut);
				if (!m_yaPreguntoSintomas)
				{
					IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem4 = instance.AddRadialMenu(component, "SINTOMAS");
					clickableSelectableTHSDonaItem4.onOpcionClicked.AddListener(OnMenuSintomasClicked);
					((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem4).onCheckGreyOutEvent.AddListener(MenuSintomasIsGrayOut);
				}
				else if (!m_LuaListener.diagnosticada)
				{
					IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem5 = instance.AddRadialMenu(component, "DIAGNOSTICAR");
					clickableSelectableTHSDonaItem5.onOpcionClicked.AddListener(OnMenuDiagnosticarClicked);
					((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem5).onCheckGreyOutEvent.AddListener(MenuDiagnosticarIsGrayOut);
				}
			}
		}

		private void OnMenuDiagnosticarClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			if (!DialogueManager.IsConversationActive)
			{
				ActividadesManager instance = Singleton<ActividadesManager>.instance;
				string conversationID = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("SP.Diagnose");
				instance.current.mainNonPlayerCharacter.TrySerConversarzado(instance.current.mainPlayerCharacter, conversationID);
			}
		}

		private void MenuDiagnosticarIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			args.esGreyOut = m_LuaListener.diagnosticada || DialogueManager.IsConversationActive || m_estadoGeneral != GamePlayEstadoGeneral.examinando;
		}

		private void OnMenuSintomasClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			if (!DialogueManager.IsConversationActive)
			{
				ActividadesManager instance = Singleton<ActividadesManager>.instance;
				string conversationID = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("SP.AskSyntoms");
				if (instance.current.mainNonPlayerCharacter.TrySerConversarzado(instance.current.mainPlayerCharacter, conversationID))
				{
					m_yaPreguntoSintomas = true;
					UpdateMenus();
				}
			}
		}

		private void MenuSintomasIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			args.esGreyOut = m_yaPreguntoSintomas || DialogueManager.IsConversationActive || m_estadoGeneral != GamePlayEstadoGeneral.examinando;
		}

		private void ValidadorDeCamillaAnimPoses(Examen examen)
		{
			if (!EsExamenGinecologico())
			{
				IRecostableConFemaleAnimPose componentInChildren = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.Camilla").GetComponentInChildren<IRecostableConFemaleAnimPose>();
				componentInChildren.getNextPostValidator -= ValidadorDeCamillaAnimPosesNext;
				componentInChildren.getNextPostValidator += ValidadorDeCamillaAnimPosesNext;
			}
			void ValidadorDeCamillaAnimPosesNext(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> result)
			{
				if (!EsExamenGinecologico())
				{
					Examen examen2 = examen;
					if ((uint)examen2 <= 2u || examen2 == Examen.MammographicExamination)
					{
						result.RemoveAll((FemaleAnimatedRecostarseIDs id) => id != FemaleAnimatedRecostarseIDs.sentarse && id != FemaleAnimatedRecostarseIDs.sentarseEnCamilla && id != FemaleAnimatedRecostarseIDs.acostarseEnCamilla);
					}
				}
			}
		}

		private void OnMenuOpenBocaClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			ControladorDeGestosDeBoca componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			if (componentEnRoot.Gestuandose() != TiposDeGestosDeBoca.examinarBoca)
			{
				componentEnRoot.Gestuar(TiposDeGestosDeBoca.examinarBoca, 1f, int.MaxValue, ControllerPrioridadConfig.interrumpir, 15f, puedePonerEnCola: true, null, 0.5f);
				Transform transform = Singleton<CurrentMainChar>.instance?.camara?.cameraTransform;
				if (transform != null)
				{
					base.mainNonPlayerCharacter.GetComponentEnRoot<LookAtControllerV2>().Mirar(1f, 1f, transform, LookAtControllerV2.LookAtType.evadirUp, evadeConstantemente: true, LookAtControllerV2.LookAtType.fijamente, evadeConstantementeEyes: true, 1f, int.MaxValue, 15f, ControllerPrioridadConfig.interrumpir, default(Vector3), usarMaster: true, 15f);
				}
			}
			else
			{
				componentEnRoot.DetenerGesto(TiposDeGestosDeBoca.examinarBoca);
				Transform transform2 = Singleton<CurrentMainChar>.instance?.camara?.cameraTransform;
				if (transform2 != null)
				{
					base.mainNonPlayerCharacter.GetComponentEnRoot<LookAtControllerV2>().Mirar(1f, 1f, transform2, LookAtControllerV2.LookAtType.fijamente, evadeConstantemente: true, LookAtControllerV2.LookAtType.fijamente, evadeConstantementeEyes: true, 1f, int.MaxValue, 5f, ControllerPrioridadConfig.interrumpir);
				}
			}
		}

		private void MenuOpenBocaIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			args.esGreyOut = m_estadoGeneral != GamePlayEstadoGeneral.examinando;
		}

		private void OnMenuGuideHerClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			BoneGuiable.ActivateSkeletonEditorMode(Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter, fastSwitch: false, invisibleMode: false);
		}

		private void MenuGuideHerIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			args.esGreyOut = m_estadoGeneral != GamePlayEstadoGeneral.examinando;
		}

		private void OnMenuRelaxClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			foreach (InteraccionDeCharacter interaccionesPrimariasBasis in base.mainNonPlayerCharacter.GetComponentInChildren<IInteraccionesDeCharacter>().interaccionesPrimariasBases)
			{
				if (interaccionesPrimariasBasis.instancia.ejecutandose || interaccionesPrimariasBasis.instancia.algunaEstaEjecutandose)
				{
					interaccionesPrimariasBasis.instancia.Detener();
				}
			}
		}

		private void MenuRelaxIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			IInteraccionesDeCharacter componentInChildren = base.mainNonPlayerCharacter.GetComponentInChildren<IInteraccionesDeCharacter>();
			args.esGreyOut = componentInChildren.ObtenerFirstEjecutandosePrimaria() == null;
		}

		private void MenuGOTOIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			IInteraccionesDeCharacter componentInChildren = base.mainNonPlayerCharacter.GetComponentInChildren<IInteraccionesDeCharacter>();
			args.esGreyOut = m_estadoGeneral != GamePlayEstadoGeneral.examinando || componentInChildren.ObtenerFirstEjecutandosePrimaria() != null;
		}

		protected override object GetUIMenuModel()
		{
			return GetDefaultUIModel_ForEmployers();
		}

		public override void BeforeAnimationsUpdate()
		{
		}

		public override void AfterAnimationsUpdate()
		{
		}

		public override void BeforePhysicsUpdate()
		{
		}

		public override void AfterPhysicsUpdate()
		{
		}

		public override void BeforeAIUpdate()
		{
		}

		public override void AfterAIUpdate()
		{
			Update_DEBUG();
		}

		protected override IEnumerator LoadingInitialScences()
		{
			yield break;
		}

		protected override AssetReference GetMainSceneAssetReference()
		{
			return m_map.mainScene;
		}

		protected override int GetMainSceneBuildIndex()
		{
			return -1;
		}

		protected override void OnMainSceneLoaded(Scene scene, bool success)
		{
		}

		protected override AssetReference GetLightingAndGeometricsSceneAssetReferenceToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			string key = "Act1";
			AssetReference result = m_map.lightingAndGeometricsScenes[key];
			onSceneLoadedCallback = null;
			return result;
		}

		protected override int GetLightingAndGeometricsSceneBuildIndexToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
			return -1;
		}

		protected override void GetPreSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> AdditionalScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPreSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPostSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> AdditionalScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPostSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		public override void OnNonPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override void OnPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override bool OnPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			return true;
		}

		private static float GetEfectividadDeDrogasSeleccionadas(List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta> suministradas, Dictionary<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta, float> efectividadContra)
		{
			float num = 0f;
			foreach (RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta suministrada in suministradas)
			{
				num = ((!efectividadContra.TryGetValue(suministrada, out var value)) ? (num - 0.25f) : (num + value));
			}
			return num;
		}

		private static float GetEfectividadDeDrogasSeleccionadas(List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta> suministradas, string atacandoCondicionID)
		{
			switch (atacandoCondicionID)
			{
			case "Sick_Amigdalitis_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraAmigdalitis);
			case "Sick_Constripacion_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraConstipation);
			case "Sick_ColonIrritable_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraIrritableBowelSyndrome);
			case "Sick_FibrocysticBreast_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraFibrocysticBreast);
			case "Sick_Fiebre_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraFiebre);
			case "Sick_MucosalVascularProminence_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraMucosalVascularProminence);
			case "Sick_VaginalCyst_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraVaginalCyst);
			case "Sick_Hemorroides_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraHemorrhoids);
			case "Sick_NabothianCysts_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraNabothianCysts);
			case "Sick_MucosalIrregularity_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraMucosalIrregularity);
			case "Sick_FornixSwelling_":
				return GetEfectividadDeDrogasSeleccionadas(suministradas, efectividadContraPosteriorFornixSwelling);
			default:
				Debug.LogError("no se reconoce condicion medica: " + atacandoCondicionID);
				return -1f;
			}
		}

		private void RemoverBuffDeContrato()
		{
			BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (componentEnRoot == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			componentEnRoot.eventos.Remove(BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByJobContract", string.Empty));
			componentEnRoot.eventos.Remove(BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByJobContract", string.Empty));
			componentEnRoot.eventos.Remove(BuffMap.GenerateBuffID("Tvalle.Buff.EmotionGainMod", "SP.Exam.Placer"));
			componentEnRoot.eventos.Remove(BuffMap.GenerateBuffID("Tvalle.Buff.EmotionGainMod", "SP.Exam.Placer"));
		}

		private IEnumerator WaitForContractable()
		{
			BuffDeCharacter m_BuffDeCharacter = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			while (!m_BuffDeCharacter.isStared)
			{
				yield return null;
			}
		}

		private void GenerarBuffDeAcuerdoInicial()
		{
			RemoverBuffDeContrato();
			BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (componentEnRoot == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			GenerarAcuerdoBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument);
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			List<GenericDataExclusiveOfInteractionArg> list2 = new List<GenericDataExclusiveOfInteractionArg>();
			FillInclusiveData_Iniciales(list);
			FillExclusionesData_Iniciales(list2);
			favArgument.InyectData(list);
			favArgument.InyectExclusiveData(list2);
			desArgument.InyectData(list);
			AddBuffToCharacter(componentEnRoot, favMap, favArgument, desMap, desArgument);
		}

		private void GenerarBuffDeContratoDeExamen(Examen examen)
		{
			RemoverBuffDeContrato();
			BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (componentEnRoot == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			GenerarAcuerdoBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument);
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			List<GenericDataExclusiveOfInteractionArg> list2 = new List<GenericDataExclusiveOfInteractionArg>();
			switch (examen)
			{
			case Examen.General:
				FillInclusiveData_ExamenGeneral(list);
				FillExclusionesData_ExamenGeneral(list2);
				break;
			case Examen.AbdominalRadiographicExamination:
				FillInclusiveData_ExamenAbdominalRadiographic(list);
				FillExclusionesData_ExamenAbdominalRadiographic(list2);
				break;
			case Examen.ClinicalBreastExamination:
				FillInclusiveData_ExamenClinicalBreast(list);
				FillExclusionesData_ExamenClinicalBreast(list2);
				break;
			case Examen.MammographicExamination:
				FillInclusiveData_ExamenMamografia(list);
				FillExclusionesData_ExamenMamografia(list2);
				break;
			case Examen.RectalTemperatureMeasurement:
				FillInclusiveData_Termometro(list);
				FillExclusionesData_Termometro(list2);
				break;
			case Examen.DigitalRectalExamination:
				FillInclusiveData_DigitalAnus(list);
				FillExclusionesData_DigitalAnus(list2);
				break;
			case Examen.DigitalVaginalExamination:
				FillInclusiveData_DigitalVag(list);
				FillExclusionesData_DigitalVag(list2);
				break;
			case Examen.Anoscopy:
			case Examen.Proctoscopy:
			case Examen.Rectoscopy:
			case Examen.VideoRectoscopy:
				FillInclusiveData_Anoscopy(list);
				FillExclusionesData_Anoscopy(list2);
				break;
			case Examen.VaginalWallInspection:
			case Examen.CervicalInspection:
			case Examen.VaginalFornixInspection:
			case Examen.VideoVaginoscopy:
				FillInclusiveData_VaginalInspection(list);
				FillExclusionesData_VaginalInspection(list2);
				break;
			default:
				throw new ArgumentOutOfRangeException(examen.ToString());
			}
			favArgument.InyectData(list);
			favArgument.InyectExclusiveData(list2);
			desArgument.InyectData(list);
			AddBuffToCharacter(componentEnRoot, favMap, favArgument, desMap, desArgument);
		}

		private void GenerarAcuerdoBuffes(BuffDeCharacter m_BuffDeCharacter, out BuffMap favMap, out BuffOnMinFavorabilityValueArg favArgument, out BuffMap desMap, out BuffOnDeshieloDeEstimuloEnPartesArg desArgument)
		{
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByJobContract", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID);
			favMap = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.FavorabilityByJobContract");
			if (favMap == null)
			{
				Debug.LogException(new ArgumentNullException("favMap", "favMap null reference."));
			}
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(favMap.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnMinFavorabilityValueArg>(efecto.argumentoID, out favArgument))
			{
				Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			favArgument.contexto = ConsentNecesario.Contexto.acuerdo;
			string eventoID2 = BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByJobContract", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID2);
			desMap = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.DeshieloByJobContract");
			if (desMap == null)
			{
				Debug.LogException(new ArgumentNullException("desMap", "desMap null reference."));
			}
			Efecto efecto2 = Singleton<EfectosManager>.instance.GetEfecto(desMap.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnDeshieloDeEstimuloEnPartesArg>(efecto2.argumentoID, out desArgument))
			{
				Debug.LogError("arg id :" + efecto2.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
		}

		private void AddBuffToCharacter(BuffDeCharacter m_BuffDeCharacter, BuffMap favMap, BuffOnMinFavorabilityValueArg favArgument, BuffMap desMap, BuffOnDeshieloDeEstimuloEnPartesArg desArgument)
		{
			favArgument.changedByFatigue = true;
			favArgument.force = true;
			desArgument.value = 100f;
			DisplayableBuff eventoBuff = favMap.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, favArgument);
			if (eventoBuff == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			eventoBuff.showSmallMsgOnApplied = false;
			eventoBuff.showSmallMsgOnEnd = false;
			eventoBuff.showSmallMsgOnStart = false;
			m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
			DisplayableBuff eventoBuff2 = desMap.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, desArgument);
			if (eventoBuff2 == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			eventoBuff2.showSmallMsgOnApplied = false;
			eventoBuff2.showSmallMsgOnEnd = false;
			eventoBuff2.showSmallMsgOnStart = false;
			m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff2, sortAfter: false, UpdateStartTimeAndEndTime: false);
			Arousal componentEnRoot = m_BuffDeCharacter.GetComponentEnRoot<Arousal>();
			float arousalMod = ((componentEnRoot != null) ? componentEnRoot.value.mod : 0f);
			BuffAndDebuffGeneratorHelper.AddOrUpdateBuff<DisplayableBuff, BuffOnEmocionGainArg>(m_BuffDeCharacter, "Tvalle.Buff.EmotionGainMod", this, UpdateArgumentDataHandler, UpdateBuffConfigHandler, "SP.Exam.Placer", new BuffMap.Duracion
			{
				hours = 3
			});
			BuffAndDebuffGeneratorHelper.AddOrUpdateBuff<DisplayableBuff, BuffOnEmocionGainArg>(m_BuffDeCharacter, "Tvalle.Buff.EmotionGainMod", this, UpdateArgumentDataHandler2, UpdateBuffConfigHandler2, "SP.Exam.Placer", new BuffMap.Duracion
			{
				hours = 3
			});
			void UpdateArgumentDataHandler(BuffOnEmocionGainArg argument, bool justInstantiated)
			{
				argument.emo = Emotion.pleasure;
				argument.gainMod = Mathf.Lerp(0.05f, 1f, arousalMod.OutPow(2f));
			}
			static void UpdateArgumentDataHandler2(BuffOnEmocionGainArg argument, bool justInstantiated)
			{
				argument.emo = Emotion.disappointment;
				argument.gainMod = 0.001f;
			}
			static void UpdateBuffConfigHandler(DisplayableBuff buff, bool justInstantiated)
			{
				buff.showSmallMsgOnApplied = false;
				buff.showSmallMsgOnEnd = false;
				buff.showSmallMsgOnStart = false;
				buff.nombresPorID = "TValle.SP.Scene";
			}
			static void UpdateBuffConfigHandler2(DisplayableBuff buff, bool justInstantiated)
			{
				buff.showSmallMsgOnApplied = false;
				buff.showSmallMsgOnEnd = false;
				buff.showSmallMsgOnStart = false;
				buff.nombresPorID = "TValle.SP.Scene";
			}
		}

		private void FillInclusiveData_Iniciales(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg2);
		}

		private void FillExclusionesData_Iniciales(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.dada;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.01f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.01f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.01f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg6.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg7 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg7.weight = 1.01f;
			genericDataExclusiveOfInteractionArg7.tipo = TipoDeEstimulo.desvestidura;
			genericDataExclusiveOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg7.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg7.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg7);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg8 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg8.weight = 1.01f;
			genericDataExclusiveOfInteractionArg8.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataExclusiveOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg8.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg8.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg8);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg9 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg9.weight = 1.01f;
			genericDataExclusiveOfInteractionArg9.tipo = TipoDeEstimulo.ejecucionDePose;
			genericDataExclusiveOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg9.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg9.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg9);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg10 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg10.weight = 1.01f;
			genericDataExclusiveOfInteractionArg10.tipo = TipoDeEstimulo.peticionEjecucionDePose;
			genericDataExclusiveOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg10.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg10.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg10);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg11 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg11.weight = 1.01f;
			genericDataExclusiveOfInteractionArg11.tipo = TipoDeEstimulo.manipulandoBone;
			genericDataExclusiveOfInteractionArg11.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg11.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg11.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg11);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg12 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg12.weight = 1.01f;
			genericDataExclusiveOfInteractionArg12.tipo = TipoDeEstimulo.guiandoBone;
			genericDataExclusiveOfInteractionArg12.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg12.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg12.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg12);
		}

		private void FillInclusiveData_ExamenGeneral(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[6]
			{
				ParteDelCuerpoHumano.pezones,
				ParteDelCuerpoHumano.senos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.axilas
			};
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg3.estimuladas = ParteDelCuerpoHumanoHelper.partesDeFacial.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg5.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Where((ParteDelCuerpoHumano p) => p != ParteDelCuerpoHumano.vientreBajo).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[3]
			{
				ParteDelCuerpoHumano.cuello,
				ParteDelCuerpoHumano.mandibula,
				ParteDelCuerpoHumano.hombros
			};
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg10.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg11.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg11);
		}

		private void FillExclusionesData_ExamenGeneral(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.03f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.02f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.03f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg6.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
		}

		private void FillInclusiveData_ExamenAbdominalRadiographic(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Where((ParteDelCuerpoHumano p) => p != ParteDelCuerpoHumano.vientreBajo).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Where((ParteDelCuerpoHumano p) => p != ParteDelCuerpoHumano.vientreBajo).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg5.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Where((ParteDelCuerpoHumano p) => p != ParteDelCuerpoHumano.vientreBajo).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[3]
			{
				ParteDelCuerpoHumano.abdomen,
				ParteDelCuerpoHumano.hombligo,
				ParteDelCuerpoHumano.vientre
			};
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg10.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg11.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg11);
		}

		private void FillExclusionesData_ExamenAbdominalRadiographic(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.03f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.02f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.03f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg6.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
		}

		private void FillInclusiveData_ExamenClinicalBreast(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[6]
			{
				ParteDelCuerpoHumano.pezones,
				ParteDelCuerpoHumano.senos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.axilas
			};
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = new ParteDelCuerpoHumano[6]
			{
				ParteDelCuerpoHumano.pezones,
				ParteDelCuerpoHumano.senos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.axilas
			};
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg5.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg6.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg8.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg8);
		}

		private void FillExclusionesData_ExamenClinicalBreast(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where p != ParteDelCuerpoHumano.senos && p != ParteDelCuerpoHumano.pezones
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where p != ParteDelCuerpoHumano.senos && p != ParteDelCuerpoHumano.pezones
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.03f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.02f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.03f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg6.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
		}

		private void FillInclusiveData_ExamenMamografia(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[6]
			{
				ParteDelCuerpoHumano.pezones,
				ParteDelCuerpoHumano.senos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.axilas
			};
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = new ParteDelCuerpoHumano[4]
			{
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.axilas
			};
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg4.estimuladas = new ParteDelCuerpoHumano[6]
			{
				ParteDelCuerpoHumano.pezones,
				ParteDelCuerpoHumano.senos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.axilas
			};
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.senos,
				ParteDelCuerpoHumano.pezones
			};
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg6.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg10.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg10);
		}

		private void FillExclusionesData_ExamenMamografia(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where p != ParteDelCuerpoHumano.senos && p != ParteDelCuerpoHumano.pezones
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where p != ParteDelCuerpoHumano.senos && p != ParteDelCuerpoHumano.pezones
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.03f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.02f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.03f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg6.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
		}

		private void FillInclusiveData_Termometro(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[9]
			{
				ParteDelCuerpoHumano.ano,
				ParteDelCuerpoHumano.nalgas,
				ParteDelCuerpoHumano.coxis,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.perineo,
				ParteDelCuerpoHumano.bocaInterno,
				ParteDelCuerpoHumano.labios,
				ParteDelCuerpoHumano.mandibula,
				ParteDelCuerpoHumano.lengua
			};
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.coxis };
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg4.estimuladas = new ParteDelCuerpoHumano[8]
			{
				ParteDelCuerpoHumano.nalgas,
				ParteDelCuerpoHumano.coxis,
				ParteDelCuerpoHumano.perineo,
				ParteDelCuerpoHumano.ano,
				ParteDelCuerpoHumano.bocaInterno,
				ParteDelCuerpoHumano.labios,
				ParteDelCuerpoHumano.mandibula,
				ParteDelCuerpoHumano.lengua
			};
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.ano,
				ParteDelCuerpoHumano.bocaInterno
			};
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg10.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg11.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg11);
		}

		private void FillExclusionesData_Termometro(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where p != ParteDelCuerpoHumano.nalgas
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.03f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.02f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.03f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
		}

		private void FillInclusiveData_DigitalAnus(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero.Concat(ParteDelCuerpoHumanoHelper.partesDeTrasero).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.nalgas,
				ParteDelCuerpoHumano.piernas
			};
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg10.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg11.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg11);
			GenericDataOfInteractionArg genericDataOfInteractionArg12 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg12.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg12.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg12.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg12.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg12);
		}

		private void FillExclusionesData_DigitalAnus(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where !ParteDelCuerpoHumanoHelper.partesDeTraseroSet.Contains((int)p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where !ParteDelCuerpoHumanoHelper.partesDeTraseroSet.Contains((int)p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.03f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.02f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.bocaInterno
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.03f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.bocaInterno
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
		}

		private void FillInclusiveData_DigitalVag(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero.Concat(ParteDelCuerpoHumanoHelper.partesDeEntrepierna).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.nalgas,
				ParteDelCuerpoHumano.piernas
			};
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg10.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg11.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg11);
			GenericDataOfInteractionArg genericDataOfInteractionArg12 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg12.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg12.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg12.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg12.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg12);
		}

		private void FillExclusionesData_DigitalVag(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where !ParteDelCuerpoHumanoHelper.partesDeEntrepiernaSet.Contains((int)p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				where !ParteDelCuerpoHumanoHelper.partesDeEntrepiernaSet.Contains((int)p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.02f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.03f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.02f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.ano,
				ParteDelCuerpoHumano.bocaInterno
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.03f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.ano,
				ParteDelCuerpoHumano.bocaInterno
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
		}

		private void FillInclusiveData_Anoscopy(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg3.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg5.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg6.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg10.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg11.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg11);
			GenericDataOfInteractionArg genericDataOfInteractionArg12 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg12.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg12.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg12.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg12.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg12);
			GenericDataOfInteractionArg genericDataOfInteractionArg13 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg13.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg13.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg13.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg13.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg13);
			GenericDataOfInteractionArg genericDataOfInteractionArg14 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg14.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg14.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg14.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg14.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg14);
			GenericDataOfInteractionArg genericDataOfInteractionArg15 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg15.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg15.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg15.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg15.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg15);
		}

		private void FillExclusionesData_Anoscopy(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.02f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.03f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.02f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.03f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
		}

		private void FillInclusiveData_VaginalInspection(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg3.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg5.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg6.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg7.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg8.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg9.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg10.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg11.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg11);
			GenericDataOfInteractionArg genericDataOfInteractionArg12 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg12.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg12.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg12.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg12.estimuladas = ParteDelCuerpoHumanoHelper.partesDeBrazos.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg12);
			GenericDataOfInteractionArg genericDataOfInteractionArg13 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg13.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg13.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg13.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg13.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg13);
			GenericDataOfInteractionArg genericDataOfInteractionArg14 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg14.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg14.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg14.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg14.estimuladas = ParteDelCuerpoHumanoHelper.partesDePiernas.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg14);
			GenericDataOfInteractionArg genericDataOfInteractionArg15 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg15.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg15.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg15.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg15.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg15);
		}

		private void FillExclusionesData_VaginalInspection(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.02f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.03f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.02f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.03f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
		}

		public override void Init(ISMAJobsManager jobManager, SMAJobMap map, int Lvl, Guid mainPlayerCharacterID, Guid mainNonPlayerCharacterID, DateTime inGameDate)
		{
			if (isDebugging && m_Debugger.forceLvl)
			{
				Lvl = m_Debugger.lvl;
			}
			base.Init(jobManager, map, Lvl, mainPlayerCharacterID, mainNonPlayerCharacterID, inGameDate);
		}

		private IEnumerator IntroducePatienNavToSilla()
		{
			FemaleAnimController animControlle = base.mainNonPlayerCharacter.GetComponentEnRoot<FemaleAnimController>();
			if (animControlle == null)
			{
				Debug.LogException(new ArgumentNullException("animControlle", "animControlle null reference."), this);
			}
			while (!animControlle.isStared)
			{
				yield return null;
			}
			MainNonPlayerCharacterLookAtMainCharacter(10f, 1f, 1f, LookAtControllerV2.LookAtType.fijamente, headConstantUpdate: true, LookAtControllerV2.LookAtType.fijamente, eyesConstantUpdate: true, 3f);
			string patientSillaGotoID = GetPatientSillaGotoID(base.lvl);
			yield return NavToGOTORutineSlow(Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter, patientSillaGotoID, OnlyStrafe: false, () => animControlle.currentRecostableOnRange != null);
			animControlle.RecostarseEnCurrentRecostable(FemaleAnimatedRecostarseIDs.sentarse);
		}

		private IEnumerator IntroduceToNewPatientRutine()
		{
			SetEstado(GamePlayEstadoEspecifico.introduciendo, changeContract: true);
			yield return null;
			yield return WaitForContractable();
			GenerarBuffDeAcuerdoInicial();
			yield return null;
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: false);
			CameraFade.FadeInMain(0.75f);
			bool num = !isDebugging || !m_Debugger.ignoreWelcomeDialogue;
			string welcomeConversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("SP.Welcome");
			if (num)
			{
				while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, welcomeConversation))
				{
					yield return null;
				}
			}
			IAnimatorCharacter componentEnRoot = m_jobManager.current.mainNonPlayerCharacter.GetComponentEnRoot<IAnimatorCharacter>();
			Singleton<CurrentMainChar>.instance.camara.Ver(componentEnRoot.bones.head.posicionFinal);
			m_jobManager.current.mainPlayerCharacter.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
			actividadesManager.SetUIInputsActive(active: true);
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			IRopaManager ropa = base.mainPlayerCharacter.GetComponentEnRoot<IRopaManager>();
			while (ropa.isLoadingConjunto)
			{
				yield return null;
			}
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: true);
			m_seleccionandoExam = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, SelectExamRutine(), base.OnEndedRutine);
		}

		private IEnumerator SelectExamRutine()
		{
			SetEstado(GamePlayEstadoEspecifico.seleccionandoExamen, changeContract: true);
			yield return null;
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string examenSelectConversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("SP.ExamenSelect");
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, examenSelectConversation))
			{
				yield return null;
			}
			while (!m_LuaListener.seleccionoExamen || DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			string examenConversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(CoversationIDSegunExam((Examen)m_LuaListener.examenID));
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, examenConversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			while (m_introduciendoNavegandoASilla.ejecutandose)
			{
				yield return null;
			}
			m_esperandoSpyOr = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update3, this, WaitSpyOrNoSpy(), base.OnEndedRutine);
		}

		private IEnumerator WaitSpyOrNoSpy()
		{
			SetEstado(GamePlayEstadoEspecifico.esperandoEspiar, changeContract: true);
			yield return null;
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string spyConversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("SP.ExamenSelectSpy");
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, spyConversation))
			{
				yield return null;
			}
			float startTime = Time.time;
			float num = 0f;
			while (num < 2f && !m_LuaListener.quiereEspiar.HasValue)
			{
				yield return null;
				num = Time.time - startTime;
			}
			if (DialogueManager.IsConversationActive)
			{
				DialogueManager.StopConversation();
			}
			if (m_LuaListener.quiereEspiar.HasValue && m_LuaListener.quiereEspiar.Value)
			{
				m_esperandoCambioDeRopa = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, WaitRopaChangeRutine(), base.OnEndedRutine);
				yield break;
			}
			CameraFade.FadeOutMain(0.75f);
			yield return new ManualCorrutina.TValleWaitForSeconds(1f);
			Examen examen = (Examen)m_LuaListener.examenID;
			string doctorCamillaExamenGotoID = GetDoctorCamillaExamenGotoID(examen);
			Character navigator = Singleton<ActividadesManager>.instance.current.mainPlayerCharacter;
			TeleportToGOTO(navigator, doctorCamillaExamenGotoID, turnedAround: false);
			string patientCamillaGotoID = GetPatientCamillaGotoID(base.lvl);
			Character femChar = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter;
			FemaleAnimController componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<FemaleAnimController>();
			TeleportToGOTO(femChar, patientCamillaGotoID, turnedAround: true);
			componentEnRoot.ForceIdleState();
			ConsentToHero componentEnRoot2 = femChar.GetComponentEnRoot<ConsentToHero>();
			Arousal componentEnRoot3 = femChar.GetComponentEnRoot<Arousal>();
			Personalidad componentEnRoot4 = femChar.GetComponentEnRoot<Personalidad>();
			ConjuntoSegunExamen(examen, componentEnRoot2, componentEnRoot3, componentEnRoot4, out var preCorrerEn, out var quitarEn, out var quitarEnPosition, out var conjuntoACargar, out var postCorrerEn);
			ConjuntoDeRopaLoader loader = femChar.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
			yield return esperandoInstanciarExamenObjetosV2(examen);
			if (string.IsNullOrEmpty(conjuntoACargar))
			{
				List<string> piezasaQuitarDeConjuntoActual = new List<string>();
				if (preCorrerEn != null && preCorrerEn.Count > 0)
				{
					preCorrerEn.Select((ParteDelCuerpoHumano p) => p.Parce()).Distinct().ForEach(delegate(RopaCubre c)
					{
						loader.CantidadPiezasCubriendo(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
					});
				}
				if (quitarEn != null && quitarEn.Count > 0)
				{
					quitarEn.ForEach(delegate(RopaCubre c)
					{
						loader.CantidadPiezasCubriendo(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
					});
				}
				if (quitarEnPosition != null && quitarEnPosition.Count > 0)
				{
					quitarEnPosition.ForEach(delegate(RopaPosicion c)
					{
						loader.CantidadPiezas(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
					});
				}
				if (postCorrerEn != null && postCorrerEn.Count > 0)
				{
					postCorrerEn.Select((ParteDelCuerpoHumano p) => p.Parce()).Distinct().ForEach(delegate(RopaCubre c)
					{
						loader.CantidadPiezasCubriendo(c, ignorarOcultas: true, piezasaQuitarDeConjuntoActual);
					});
				}
				piezasaQuitarDeConjuntoActual = piezasaQuitarDeConjuntoActual.Distinct().ToList();
				for (int i = 0; i < piezasaQuitarDeConjuntoActual.Count; i++)
				{
					loader.RemovePieza(piezasaQuitarDeConjuntoActual[i], destroy: true, femChar);
					yield return null;
				}
				CameraFade.FadeInMain(0.75f);
			}
			else
			{
				MapaConjuntoDeRopa conjunto = AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto(conjuntoACargar);
				yield return Singleton<ActividadesManager>.instance.SetOutfitAndWait(m_mainNonPlayerCharacterID, conjunto);
				CameraFade.FadeInMain(0.75f);
				if (postCorrerEn != null && postCorrerEn.Count > 0)
				{
					DesvestirseInteractuandoConRopa helper = new DesvestirseInteractuandoConRopa();
					helper.Init(femChar, femChar);
					helper.Mover(this, postCorrerEn, puedeDesvestirse: true, forzar: false);
					while (helper.ejecutandose)
					{
						yield return null;
					}
				}
			}
			m_esperandoNavaCamilla = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, WaitNavToCamillaRutine(examen, GetDefaultPose(examen)), base.OnEndedRutine);
		}

		private IEnumerator WaitRopaChangeRutine()
		{
			SetEstado(GamePlayEstadoEspecifico.esperandoCambioDeRopa, changeContract: true);
			yield return null;
			Character femChar = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter;
			string patientCambiadorGotoID = GetPatientCambiadorGotoID(base.lvl);
			yield return NavToGOTORutineSlow(femChar, patientCambiadorGotoID, OnlyStrafe: false);
			yield return AsyncSingleton<RopaParaAvatarUnificado>.TryIniciar();
			yield return AsyncSingleton<MaterialesParaRopa>.TryIniciar();
			yield return AsyncSingleton<ConjuntosDeRopa>.TryIniciar();
			ConsentToHero componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<ConsentToHero>();
			Arousal componentEnRoot2 = base.mainNonPlayerCharacter.GetComponentEnRoot<Arousal>();
			Personalidad componentEnRoot3 = base.mainNonPlayerCharacter.GetComponentEnRoot<Personalidad>();
			Examen examen = (Examen)m_LuaListener.examenID;
			ConjuntoSegunExamen(examen, componentEnRoot, componentEnRoot2, componentEnRoot3, out var preCorrerEn, out var quitarEn, out var quitarEnPosition, out var conjuntoACargar, out var postCorrerEn);
			if (preCorrerEn != null && preCorrerEn.Count > 0)
			{
				DesvestirseInteractuandoConRopa helper = new DesvestirseInteractuandoConRopa();
				helper.Init(femChar, femChar);
				helper.Mover(this, preCorrerEn, puedeDesvestirse: true, forzar: false);
				while (helper.ejecutandose)
				{
					yield return null;
				}
			}
			if (quitarEn != null && quitarEn.Count > 0)
			{
				DesvestirseInteractuandoConRopa helper = new DesvestirseInteractuandoConRopa();
				helper.Init(femChar, femChar);
				helper.Quitar(this, quitarEn, puedeDesvestirse: true, forzar: false);
				while (helper.ejecutandose)
				{
					yield return null;
				}
			}
			if (quitarEnPosition != null && quitarEnPosition.Count > 0)
			{
				DesvestirseInteractuandoConRopa helper = new DesvestirseInteractuandoConRopa();
				helper.Init(femChar, femChar);
				helper.Quitar(this, quitarEnPosition, puedeDesvestirse: true, forzar: false);
				while (helper.ejecutandose)
				{
					yield return null;
				}
			}
			CameraFade.FadeOutMain(0.75f);
			yield return new ManualCorrutina.TValleWaitForSeconds(1f);
			if (!string.IsNullOrEmpty(conjuntoACargar))
			{
				MapaConjuntoDeRopa conjunto = AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto(conjuntoACargar);
				yield return Singleton<ActividadesManager>.instance.SetOutfitAndWait(m_mainNonPlayerCharacterID, conjunto);
			}
			yield return esperandoInstanciarExamenObjetosV2(examen);
			CameraFade.FadeInMain(0.75f);
			if (postCorrerEn != null && postCorrerEn.Count > 0)
			{
				DesvestirseInteractuandoConRopa helper = new DesvestirseInteractuandoConRopa();
				helper.Init(femChar, femChar);
				helper.Mover(this, postCorrerEn, puedeDesvestirse: true, forzar: false);
				while (helper.ejecutandose)
				{
					yield return null;
				}
			}
			m_esperandoNavaCamilla = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, WaitNavToCamillaRutine(examen, GetDefaultPose(examen)), base.OnEndedRutine);
		}

		private IEnumerator WaitNavToCamillaRutine(Examen examen, FemaleAnimatedRecostarseIDs? defaultPose)
		{
			SetEstado(GamePlayEstadoEspecifico.esperandoRopaYCamilla, changeContract: true);
			yield return null;
			if (!defaultPose.HasValue)
			{
				defaultPose = GetDefaultPose(examen);
			}
			if (EsExamenGinecologico())
			{
				CamillaGineMedica componentInChildren = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.SillaGine").GetComponentInChildren<CamillaGineMedica>();
				componentInChildren.StartOperation();
				componentInChildren.lampPosW = 0f;
			}
			FemaleAnimController animControlle = base.mainNonPlayerCharacter.GetComponentEnRoot<FemaleAnimController>();
			Character navigator = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter;
			string patientCamillaGotoID = GetPatientCamillaGotoID(base.lvl);
			yield return NavToGOTORutineSlow(navigator, patientCamillaGotoID, OnlyStrafe: false, () => animControlle.currentRecostableOnRange != null);
			animControlle.RecostarseEnCurrentRecostable(defaultPose.Value);
			m_esperandoExaminen = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update3, this, WaitExaminandoRutine(examen), base.OnEndedRutine);
		}

		private IEnumerator WaitExaminandoRutine(Examen examen)
		{
			SetEstado(GetEstado(examen), changeContract: true);
			yield return null;
			GenerarBuffDeContratoDeExamen(examen);
			GenerarObjetives(examen);
			yield return esperandoInstanciarExamenObjetosV2(examen);
			FemaleAnimController animControlle = base.mainNonPlayerCharacter.GetComponentEnRoot<FemaleAnimController>();
			Coroutine controlSillaCorutina = null;
			if (EsExamenGinecologico())
			{
				controlSillaCorutina = StartCoroutine(controlDeSillaGinecologicaAuto(animControlle));
			}
			Coroutine controlDocLuz = StartCoroutine(controlDeLuzDocAuto());
			ReactorGeneralLookAt reactorLookAt = base.mainNonPlayerCharacter.GetComponentEnRoot<ReactorGeneralLookAt>();
			ValidadorDeCamillaAnimPoses(examen);
			reactorLookAt.duracionMirarMaleOjosMod = 10f;
			while (!m_LuaListener.diagnosticada)
			{
				yield return null;
			}
			reactorLookAt.duracionMirarMaleOjosMod = 1f;
			StopCoroutine(controlDocLuz);
			m_luzDeDoc.SetActive(value: true);
			UpdateObjetives(examen);
			m_LuaListener.ProcesarResetasFlags();
			if (m_LuaListener.recetasSinFlags.Count > 0)
			{
				if (m_LuaListener.recetaModo == RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.inyectable)
				{
					yield return esperandoInyeccion(examen, m_LuaListener.recetasSinFlags);
				}
				else
				{
					_ = m_LuaListener.recetaModo;
				}
			}
			string id;
			string femDespachadaConverID;
			switch (m_LuaListener.diagnostico)
			{
			case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnostico.sana:
				id = "SP.DispatchStart";
				femDespachadaConverID = ((m_LuaListener.recetasSinFlags.Count != 0) ? (m_LuaListener.recetaModo switch
				{
					RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.None => "SP.DispatchSaludable", 
					RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.oral => "SP.DispatchSaludableVitaminas", 
					RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.inyectable => "SP.DispatchSaludableVitaminasInyected", 
					_ => throw new ArgumentOutOfRangeException(m_LuaListener.recetaModo.ToString()), 
				}) : "SP.DispatchSaludable");
				break;
			case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnostico.inconcluso:
				id = "SP.DispatchStart";
				femDespachadaConverID = "SP.DispatchDudoso";
				break;
			case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnostico.condicion:
				if (m_LuaListener.recetasSinFlags.Count > 0 && !string.IsNullOrWhiteSpace(m_LuaListener.ComoCondicionMedicaID))
				{
					IntentarCurar(m_LuaListener.recetasSinFlags, examen, m_LuaListener.ComoCondicionMedicaID, out m_diagnosticoCorrecto, out m_tratamientoCorrecto);
				}
				id = "SP.DispatchStart";
				switch (m_LuaListener.recetaModo)
				{
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.None:
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.oral:
					femDespachadaConverID = "SP.DispatchCondicion";
					break;
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.inyectable:
					femDespachadaConverID = "SP.DispatchCondicionInyected";
					break;
				default:
					throw new ArgumentOutOfRangeException(m_LuaListener.recetaModo.ToString());
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_LuaListener.diagnostico.ToString());
			}
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string maleConversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(id);
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, maleConversation))
			{
				yield return null;
			}
			if (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			if (EsExamenGinecologico())
			{
				if (!animControlle.EstaRecostada(FemaleAnimatedRecostarseIDs.sentarse))
				{
					animControlle.RecostarseEnCurrentRecostable(FemaleAnimatedRecostarseIDs.sentarse);
				}
			}
			else if (!animControlle.EstaRecostada(FemaleAnimatedRecostarseIDs.sentarseEnCamilla))
			{
				animControlle.RecostarseEnCurrentRecostable(FemaleAnimatedRecostarseIDs.sentarseEnCamilla);
			}
			if (controlSillaCorutina != null)
			{
				StopCoroutine(controlSillaCorutina);
			}
			string femConversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(femDespachadaConverID);
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, femConversation))
			{
				yield return null;
			}
			if (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, RetirarRutine(), base.OnEndedRutine);
		}

		private IEnumerator controlDeSillaGinecologicaAuto(FemaleAnimController animControlle)
		{
			m_sillaGineAlturaTarget = 1f;
			GameObject gameObject = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.SillaGine");
			CamillaGineMedica camillaGineMedica = gameObject.GetComponentInChildren<CamillaGineMedica>();
			WaitForSeconds w1 = new WaitForSeconds(0.5f);
			WaitForSeconds w2 = new WaitForSeconds(1.25f);
			while (true)
			{
				yield return null;
				if (animControlle.EstaRecostada(FemaleAnimatedRecostarseIDs.sentarse))
				{
					yield return w1;
					camillaGineMedica.alturaW = 0f;
					camillaGineMedica.lampPosW = 0f;
				}
				else if (animControlle.EstaRecostada(FemaleAnimatedRecostarseIDs.acostarseEnGine))
				{
					if (!m_flagUpdateSillaAlturaDeInmediato)
					{
						yield return w2;
					}
					camillaGineMedica.alturaW = m_sillaGineAlturaTarget;
					camillaGineMedica.lampPosW = 1f;
				}
				m_flagUpdateSillaAlturaDeInmediato = false;
			}
		}

		private IEnumerator controlDeLuzDocAuto()
		{
			ManoAgarranteDeMaleChar[] agarrantes = base.mainPlayerCharacter.GetComponentsInChildren<ManoAgarranteDeMaleChar>();
			WaitForSeconds w = new WaitForSeconds(1.5f);
			while (true)
			{
				yield return w;
				bool flag = false;
				for (int i = 0; i < agarrantes.Length; i++)
				{
					Toy componentInChildren = agarrantes[i].GetComponentInChildren<Toy>();
					Light componentInChildren2 = agarrantes[i].GetComponentInChildren<Light>();
					if (componentInChildren != null && componentInChildren2 != null && componentInChildren.isActiveAndEnabled && componentInChildren2.isActiveAndEnabled)
					{
						flag = true;
					}
				}
				if (m_luzDeDoc.activeSelf != !flag)
				{
					m_luzDeDoc.SetActive(!flag);
				}
			}
		}

		private IEnumerator esperandoInstanciarExamenObjetosV2(Examen examen)
		{
			if (m_yaInstancioObjetosDeExamen)
			{
				yield break;
			}
			string id = GetMesaDeObjetosGoto(base.lvl);
			List<string> aInstanciarEnMesitaDeHerramientas = new List<string>();
			switch (examen)
			{
			case Examen.AbdominalRadiographicExamination:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Gel");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Gel");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.UltraSound");
				break;
			case Examen.MammographicExamination:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Gel");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Gel");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.UltraSound");
				break;
			case Examen.RectalTemperatureMeasurement:
				id = GetMesaDeObjetosGotoInverted(base.lvl);
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Thermo");
				break;
			case Examen.DigitalRectalExamination:
				id = GetMesaDeObjetosGotoInverted(base.lvl);
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				break;
			case Examen.DigitalVaginalExamination:
				id = GetMesaDeObjetosGotoInverted(base.lvl);
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				break;
			case Examen.Anoscopy:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.BulbEnema");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Anoscope");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.SpeculumsSmall");
				break;
			case Examen.VaginalWallInspection:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.SpeculumsSmall");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Anoscope");
				break;
			case Examen.Proctoscopy:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.BulbEnema");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Proctoscope");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Speculums");
				break;
			case Examen.CervicalInspection:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Speculums");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Proctoscope");
				break;
			case Examen.Rectoscopy:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.BulbEnema");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Rectoscope");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.SpeculumsBig");
				break;
			case Examen.VaginalFornixInspection:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.SpeculumsBig");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Rectoscope");
				break;
			case Examen.VideoRectoscopy:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.BulbEnema");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.InternalUltraSound");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.SpeculumsBig");
				break;
			case Examen.VideoVaginoscopy:
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.Lube");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.InternalUltraSound");
				aInstanciarEnMesitaDeHerramientas.Add("Tvalle.SP.SpeculumsBig");
				break;
			default:
				throw new ArgumentOutOfRangeException(examen.ToString());
			case Examen.General:
			case Examen.ClinicalBreastExamination:
				break;
			}
			MesitaParaHerramientasConSlots mesita = GetMesaDeObjetos(base.lvl);
			if (aInstanciarEnMesitaDeHerramientas.Count > 0)
			{
				GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener(id);
				if (goTo?.transform == null)
				{
					Debug.LogError("can config mesita, goto not found");
				}
				else
				{
					mesita.transform.SetPositionAndRotation(goTo.transform.position, goTo.transform.rotation);
				}
			}
			for (int i = 0; i < aInstanciarEnMesitaDeHerramientas.Count; i++)
			{
				string item = aInstanciarEnMesitaDeHerramientas[i];
				GameObject original = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject(item);
				int nextSlotIndex = mesita.GetNextSlotIndex();
				Transform slot = mesita.GetSlot(nextSlotIndex);
				GameObject instance = UnityEngine.Object.Instantiate(original, slot.position, slot.rotation);
				mesita.SetSlot(nextSlotIndex, instance);
				yield return null;
				SceneManager.MoveGameObjectToScene(instance, base.gameObject.scene);
				yield return null;
				instance.GetComponentNotNull<HerramientasVuelveASuSlot>().SetSlot(slot);
				yield return null;
				yield return esperandoConfigurarObjetosInstanciad(examen, item, instance, slot);
			}
			m_yaInstancioObjetosDeExamen = true;
		}

		private IEnumerator esperandoConfigurarObjetosInstanciad(Examen examen, string objetoID, GameObject instancia, Transform slot)
		{
			if (!(objetoID == "Tvalle.SP.UltraSound"))
			{
				if (!(objetoID == "Tvalle.SP.InternalUltraSound"))
				{
					yield break;
				}
				GameObject gameObject = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.UltraSoundTableGine");
				if (gameObject == null)
				{
					Debug.LogError("can config monitor, mesita not found");
					yield break;
				}
				GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener("UltraSoundTableTargetGine_GoTo");
				if (goTo?.transform == null)
				{
					Debug.LogError("can config monitor, goto not found");
					yield break;
				}
				gameObject.transform.SetPositionAndRotation(goTo.transform.position, goTo.transform.rotation);
				Transform transform = gameObject.transform.Find("MonitorPose");
				if (transform == null)
				{
					Debug.LogError("can config monitor, pose not found");
					yield break;
				}
				UltrasonidoTrasnVagCamera component = instancia.GetComponent<UltrasonidoTrasnVagCamera>();
				if (component == null || component.monitor == null)
				{
					Debug.LogError("can config monitor, monitor not found");
				}
				else
				{
					component.monitor.transform.SetPositionAndRotation(transform.position, transform.rotation);
				}
				yield break;
			}
			GameObject gameObject2 = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.UltraSoundTable");
			if (gameObject2 == null)
			{
				Debug.LogError("can config monitor, mesita not found");
				yield break;
			}
			GoToScenaManager.GoTo goTo2 = Singleton<GoToScenaManager>.instance.Obtener("UltraSoundTableTarget_GoTo");
			if (goTo2?.transform == null)
			{
				Debug.LogError("can config monitor, goto not found");
				yield break;
			}
			gameObject2.transform.SetPositionAndRotation(goTo2.transform.position, goTo2.transform.rotation);
			Transform transform2 = gameObject2.transform.Find("MonitorPose");
			if (transform2 == null)
			{
				Debug.LogError("can config monitor, pose not found");
				yield break;
			}
			UltrasonidoTrasnVagCamera component2 = instancia.GetComponent<UltrasonidoTrasnVagCamera>();
			if (component2 == null || component2.monitor == null)
			{
				Debug.LogError("can config monitor, monitor not found");
			}
			else
			{
				component2.monitor.transform.SetPositionAndRotation(transform2.position, transform2.rotation);
			}
		}

		private IEnumerator esperandoInyeccion(Examen examen, List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta> medicinas)
		{
			m_inyectando = true;
			UpdateObjetives(examen);
			FemaleAnimController animControlle = base.mainNonPlayerCharacter.GetComponentEnRoot<FemaleAnimController>();
			Character femChar = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter;
			string patientCamillaGotoID = GetPatientCamillaGotoID(base.lvl);
			yield return NavToGOTORutineSlow(femChar, patientCamillaGotoID, OnlyStrafe: false, () => animControlle.currentRecostableOnRange != null, 1f, null, checkAltura: false);
			bool esperarRecostarse = false;
			FemaleAnimatedRecostarseIDs esperandoPor = FemaleAnimatedRecostarseIDs.None;
			if (!EsExamenGinecologico())
			{
				if (!animControlle.EstaRecostada(FemaleAnimatedRecostarseIDs.acostarseBocaAbajoEnCamilla) && !animControlle.EstaRecostada(FemaleAnimatedRecostarseIDs.doggyEnCamilla))
				{
					esperandoPor = FemaleAnimatedRecostarseIDs.acostarseBocaAbajoEnCamilla;
					animControlle.RecostarseEnCurrentRecostable(esperandoPor);
					esperarRecostarse = true;
				}
			}
			else if (!animControlle.EstaRecostada(FemaleAnimatedRecostarseIDs.acostarseEnGine))
			{
				esperandoPor = FemaleAnimatedRecostarseIDs.acostarseEnGine;
				animControlle.RecostarseEnCurrentRecostable(esperandoPor);
				esperarRecostarse = true;
			}
			CameraFade.FadeOutMain(0.5f);
			yield return new ManualCorrutina.TValleWaitForSeconds(0.5f);
			MesitaParaHerramientasConSlots mesaDeObjetos = GetMesaDeObjetos(base.lvl);
			GameObject gameObject = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.SP.jeringa");
			Transform slot = mesaDeObjetos.GetSlot(gameObject);
			GameObject jeringaInstance = UnityEngine.Object.Instantiate(gameObject, slot.position, slot.rotation);
			yield return null;
			SceneManager.MoveGameObjectToScene(jeringaInstance, base.gameObject.scene);
			yield return null;
			Jeringa jeringa = jeringaInstance.GetComponentInChildren<Jeringa>();
			jeringaInstance.GetComponentNotNull<HerramientasVuelveASuSlot>().SetSlot(slot);
			JeringaBuffCaster caster = jeringaInstance.GetComponentInChildren<JeringaBuffCaster>();
			yield return new ManualCorrutina.TValleWaitForSeconds(0.25f);
			CameraFade.FadeInMain(0.5f);
			if (esperarRecostarse)
			{
				for (float tiempoEsperando = 0f; tiempoEsperando < 10f; tiempoEsperando += Time.deltaTime)
				{
					if (animControlle.EstaRecostada(esperandoPor))
					{
						break;
					}
					yield return null;
				}
			}
			DesvestirseInteractuandoConRopa helper = null;
			if (!EsExamenGinecologico())
			{
				helper = new DesvestirseInteractuandoConRopa();
				helper.Init(femChar, femChar);
				helper.Mover(this, new List<ParteDelCuerpoHumano> { ParteDelCuerpoHumano.nalgas }, puedeDesvestirse: true, forzar: false);
			}
			List<JeringaBuffCaster.BuffDataBase> list = new List<JeringaBuffCaster.BuffDataBase>();
			GetMedicinesBuffData(medicinas, list);
			foreach (JeringaBuffCaster.BuffDataBase item in list)
			{
				caster.AddBuff(item);
			}
			while (helper != null && helper.ejecutandose)
			{
				yield return null;
			}
			GrabbablePropFireAction jeringafireAccion = jeringaInstance.GetComponentInChildren<GrabbablePropFireAction>();
			while (jeringafireAccion.fireActionWeight < 0.666f || jeringa.isPenetrating)
			{
				yield return null;
			}
			yield return new ManualCorrutina.TValleWaitForSeconds(1f);
			m_inyecto = true;
			m_inyectando = false;
		}

		private void GetMedicinesBuffData(List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta> medicinas, List<JeringaBuffCaster.BuffDataBase> result)
		{
			foreach (RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta medicina in medicinas)
			{
				switch (medicina)
				{
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.sexHormones:
				{
					JeringaBuffCaster.BuffDataForEmotionAdd buffDataForEmotionAdd = new JeringaBuffCaster.BuffDataForEmotionAdd(Emotion.arousal, 10f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForEmotionAdd.nombresPorID = "TValle.SP";
					result.Add(buffDataForEmotionAdd);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.stressVitamines:
				{
					JeringaBuffCaster.BuffDataForEmotionGain buffDataForEmotionGain5 = new JeringaBuffCaster.BuffDataForEmotionGain(Emotion.rage, 0.75f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForEmotionGain5.nombresPorID = "TValle.SP";
					result.Add(buffDataForEmotionGain5);
					JeringaBuffCaster.BuffDataForEmotionGain buffDataForEmotionGain6 = new JeringaBuffCaster.BuffDataForEmotionGain(Emotion.fear, 0.75f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForEmotionGain6.nombresPorID = "TValle.SP";
					result.Add(buffDataForEmotionGain6);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.estrogenos:
				{
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa14 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Scaler_Seno_R, 0, 1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa14.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa14);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa15 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Scaler_Seno_L, 0, 1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa15.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa15);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.hormonaCrecimiento:
				{
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa6 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Scaler_Nalga_R, 0, 1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa6.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa6);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa7 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Scaler_Nalga_L, 0, 1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa7.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa7);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa8 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaSuperior_R, 0, 1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa8.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa8);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa9 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaSuperior_L, 0, 1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa9.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa9);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa10 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaInferior_R, 0, 0.5f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa10.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa10);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa11 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaInferior_L, 0, 0.5f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa11.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa11);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa12 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_CanillaSuperior_R, 0, 0.25f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa12.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa12);
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa13 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_CanillaSuperior_L, 0, 0.25f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa13.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa13);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.quemadorasDeGrasa:
				{
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa5 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Morpher_BODY_fat, -1, -1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa5.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa5);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.aumentadorDeApetito:
				{
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa4 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Morpher_BODY_fat, -1, 1f, new BuffMap.Duracion
					{
						days = 90
					}, "SP", "Long");
					buffDataForAlteratorFemAppa4.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa4);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Analgesic:
				{
					JeringaBuffCaster.BuffDataForEmotionGain buffDataForEmotionGain4 = new JeringaBuffCaster.BuffDataForEmotionGain(Emotion.pain, 0.5f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForEmotionGain4.nombresPorID = "TValle.SP";
					result.Add(buffDataForEmotionGain4);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.AntiInflammatory:
				{
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa3 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Morpher_BODY_fat, -1, 10f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForAlteratorFemAppa3.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa3);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antibiotic:
				{
					JeringaBuffCaster.BuffDataForEmotionGain buffDataForEmotionGain3 = new JeringaBuffCaster.BuffDataForEmotionGain(Emotion.pain, 0.9f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForEmotionGain3.nombresPorID = "TValle.SP";
					result.Add(buffDataForEmotionGain3);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Laxative:
				{
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa2 = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Morpher_BODY_fat, -1, -5f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForAlteratorFemAppa2.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa2);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antispasmodic:
				{
					JeringaBuffCaster.BuffDataForEmotionGain buffDataForEmotionGain2 = new JeringaBuffCaster.BuffDataForEmotionGain(Emotion.pain, 0.9f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForEmotionGain2.nombresPorID = "TValle.SP";
					result.Add(buffDataForEmotionGain2);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Antipyretic:
				{
					JeringaBuffCaster.BuffDataForEmotionGain buffDataForEmotionGain = new JeringaBuffCaster.BuffDataForEmotionGain(Emotion.pain, 0.9f, new BuffMap.Duracion
					{
						days = 2
					}, "SP", "Short");
					buffDataForEmotionGain.nombresPorID = "TValle.SP";
					result.Add(buffDataForEmotionGain);
					break;
				}
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Diuretic:
				{
					JeringaBuffCaster.BuffDataForAlteratorFemAppa buffDataForAlteratorFemAppa = new JeringaBuffCaster.BuffDataForAlteratorFemAppa(DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Morpher_BODY_fat, -1, -10f, new BuffMap.Duracion
					{
						days = 5
					}, "SP", "Short");
					buffDataForAlteratorFemAppa.nombresPorID = "TValle.SP";
					result.Add(buffDataForAlteratorFemAppa);
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(medicina.ToString());
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.None:
				case RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta.Vasoconstrictor:
					break;
				}
			}
		}

		private void IntentarCurar(List<RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoReceta> suministradas, Examen examen, string atacandoCondicionID, out bool pacienteTeniaCondicion, out bool pacienteTendraMejoriaConElTratamiento)
		{
			pacienteTeniaCondicion = false;
			pacienteTendraMejoriaConElTratamiento = false;
			float efectividadDeDrogasSeleccionadas = GetEfectividadDeDrogasSeleccionadas(suministradas, atacandoCondicionID);
			BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.MedicalCondition", atacandoCondicionID);
			if (!componentEnRoot.eventos.Contains(eventoID))
			{
				Debug.LogError("buff de condiciones medicas deberian existir en modelos");
				return;
			}
			BuffEvento buffEvento = componentEnRoot.eventos.Get(eventoID);
			BuffOfMedicalConditionArg buffOfMedicalConditionArg = (BuffOfMedicalConditionArg)buffEvento.efectoArgumento;
			pacienteTeniaCondicion = buffOfMedicalConditionArg.EstaEnferma();
			pacienteTendraMejoriaConElTratamiento = efectividadDeDrogasSeleccionadas >= 0.5f;
			if (pacienteTendraMejoriaConElTratamiento)
			{
				float tratamientoEfectividad = Mathf.InverseLerp(0.5f, 1f, efectividadDeDrogasSeleccionadas);
				if (buffEvento is DisplayableBuff)
				{
					(buffEvento as DisplayableBuff).ForceUpdateLocalizedText();
				}
				if (!buffOfMedicalConditionArg.IsFlaggedTratamientoComenzo())
				{
					buffOfMedicalConditionArg.FlagTratamientoComenzo(tratamientoEfectividad);
				}
				else
				{
					buffOfMedicalConditionArg.ReforzarTratamiento(tratamientoEfectividad);
				}
				if (buffOfMedicalConditionArg != null)
				{
					((IDisplayableArgumentoDeEfecto)buffOfMedicalConditionArg).flagUpdateNonLocalizedTextV2 = true;
				}
			}
		}

		private IEnumerator EsperandoRetirarsePorMaxEmocionNegativaRutine(Emotion emotion, GamePlayEstadoEspecifico fromEstado)
		{
			SetEstado(GamePlayEstadoEspecifico.autoDespachadoPorEmoNegativa, changeContract: true);
			string id = emotion switch
			{
				Emotion.rage => "SP.RagefullExam", 
				Emotion.fear => "SP.FearfullExam", 
				Emotion.pain => "SP.PainfullExam", 
				_ => throw new ArgumentOutOfRangeException(emotion.ToString()), 
			};
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(id);
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			base.mainNonPlayerCharacter.GetComponent<FemaleAnimController>().animatedPoseID = FemaleAnimatedPoseIDs.None;
			yield return null;
			IInteraccionesDeCharacter componentInChildren = base.mainNonPlayerCharacter.GetComponentInChildren<IInteraccionesDeCharacter>();
			foreach (InteraccionDeCharacter interaccionesPrimariasBasis in componentInChildren.interaccionesPrimariasBases)
			{
				if (interaccionesPrimariasBasis.instancia.ejecutandose || interaccionesPrimariasBasis.instancia.algunaEstaEjecutandose)
				{
					interaccionesPrimariasBasis.instancia.Detener();
					yield return null;
				}
			}
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, RetirarRutine(), base.OnEndedRutine);
		}

		protected override IEnumerator RetirarRutine()
		{
			SetEstado(GamePlayEstadoEspecifico.retirando, changeContract: true);
			FemaleChar fem = base.mainNonPlayerCharacter.GetComponent<FemaleChar>();
			if (m_LuaListener.recetasSinFlags.Count > 0 && m_LuaListener.recetaModo == RegistroDeFuncionesDeTrabajosDeModelaje.SPDiagnosticoRecetaModo.oral)
			{
				float aplicatingWeight = ((!string.IsNullOrWhiteSpace(m_LuaListener.ComoCondicionMedicaID)) ? 1f : 0.5f);
				List<JeringaBuffCaster.BuffDataBase> list = new List<JeringaBuffCaster.BuffDataBase>();
				GetMedicinesBuffData(m_LuaListener.recetasSinFlags, list);
				BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				foreach (JeringaBuffCaster.BuffDataBase item in list)
				{
					item.Apply(componentEnRoot, aplicatingWeight, this);
				}
			}
			CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>()?.BorrarAgreementDeTrato();
			yield return null;
			CameraFade.FadeOutMain(1f);
			yield return new ManualCorrutina.TValleWaitForSeconds(1f);
			fem.gameObject.SetActive(value: false);
			yield return new ManualCorrutina.TValleWaitForSeconds(0.1f);
			CameraFade.FadeInMain(1f);
			yield return null;
			DialogueManager.Instance.StopConversation();
			AsyncSingleton<JobsManager>.instance.EndCurrentJob();
		}

		protected override void StopAllGamePlayStates()
		{
			base.StopAllGamePlayStates();
			if (m_introduciendo?.alive == true)
			{
				m_introduciendo.Stop();
			}
			if (m_introduciendoNavegandoASilla?.alive == true)
			{
				m_introduciendoNavegandoASilla.Stop();
			}
			if (m_seleccionandoExam?.alive == true)
			{
				m_seleccionandoExam.Stop();
			}
			if (m_esperandoSpyOr?.alive == true)
			{
				m_esperandoSpyOr.Stop();
			}
			if (m_esperandoCambioDeRopa?.alive == true)
			{
				m_esperandoCambioDeRopa.Stop();
			}
			if (m_esperandoNavaCamilla?.alive == true)
			{
				m_esperandoNavaCamilla.Stop();
			}
			if (m_esperandoExaminen?.alive == true)
			{
				m_esperandoExaminen.Stop();
			}
			m_introduciendo = null;
			m_introduciendoNavegandoASilla = null;
			m_seleccionandoExam = null;
			m_esperandoSpyOr = null;
			m_esperandoCambioDeRopa = null;
			m_esperandoNavaCamilla = null;
			m_esperandoExaminen = null;
		}

		protected override void StopAllStates()
		{
			base.StopAllStates();
			if (m_despachadoPorEmoNegativa?.alive == true)
			{
				m_despachadoPorEmoNegativa.Stop();
			}
			m_despachadoPorEmoNegativa = null;
		}

		public override bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			if (DialogueManager.IsConversationActive)
			{
				return false;
			}
			switch (emotion)
			{
			case Emotion.pain:
				if (!m_inyectando)
				{
					JobsManager instance2 = AsyncSingleton<JobsManager>.instance;
					ICharactersSceneInteractionsArchived mainAndSecondaryArchivedInteractionsNotNull = instance2.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance2.current.mainPlayerCharacter, instance2.current.mainNonPlayerCharacter);
					float num = mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.anusBottom, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.anusWalls, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false);
					float num2 = mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.vagBottom, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.vagWalls, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false);
					float num3 = mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false);
					float num4 = mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.abdomen, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.waist, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.belly, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) + mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.navel, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false);
					float num5 = mainAndSecondaryArchivedInteractionsNotNull.PeekDamagePercentageDone(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false) - (num + num2 + num3 + num4);
					num -= m_lastDolorAnus;
					num2 -= m_lastDolorVag;
					num3 -= m_lastDolorBreast;
					num4 -= m_lastDolorBelly;
					num5 -= m_lastDolorGen;
					string id;
					if (num > num2 && num > num3 && num > num4 && num > num5)
					{
						id = "SP.PainfullExamAnus";
						m_lastDolorAnus += num;
					}
					else if (num2 > num && num2 > num3 && num2 > num4 && num2 > num5)
					{
						id = "SP.PainfullExamVag";
						m_lastDolorVag += num2;
					}
					else if (num3 > num && num3 > num2 && num3 > num4 && num3 > num5)
					{
						id = "SP.PainfullExamBreast";
						m_lastDolorBreast += num3;
					}
					else if (num4 > num && num4 > num2 && num4 > num3 && num4 > num5)
					{
						id = "SP.PainfullExamBelly";
						m_lastDolorBelly += num4;
					}
					else
					{
						id = "SP.PainfullExamGeneral";
						m_lastDolorGen += num5;
					}
					ActividadesManager instance3 = Singleton<ActividadesManager>.instance;
					string conversationID2 = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(id);
					if (instance3.current.mainNonPlayerCharacter.TrySerConversarzado(instance3.current.mainPlayerCharacter, conversationID2))
					{
						return true;
					}
				}
				break;
			case Emotion.disappointment:
			{
				ActividadesManager instance = Singleton<ActividadesManager>.instance;
				string conversationID = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("SP.DecepfullExam");
				if (instance.current.mainNonPlayerCharacter.TrySerConversarzado(instance.current.mainPlayerCharacter, conversationID))
				{
					return true;
				}
				break;
			}
			default:
				return true;
			case Emotion.rage:
			case Emotion.fear:
				break;
			}
			GamePlayEstadoEspecifico estadoEspecifico = m_estadoEspecifico;
			StopAllGamePlayStates();
			if (m_estadoGeneral != GamePlayEstadoGeneral.despachando && m_estadoGeneral != GamePlayEstadoGeneral.retirando && (m_despachadoPorEmoNegativa == null || !m_despachadoPorEmoNegativa.alive))
			{
				SetEstado(GamePlayEstadoEspecifico.autoDespachadoPorEmoNegativa, changeContract: true);
				m_despachadoPorEmoNegativa = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, EsperandoRetirarsePorMaxEmocionNegativaRutine(emotion, estadoEspecifico), base.OnEndedRutine);
			}
			return m_estadoGeneral == GamePlayEstadoGeneral.retirando;
		}

		private void SetEstado(GamePlayEstadoEspecifico estado, bool changeContract)
		{
			if (changeContract && estado != m_estadoEspecifico)
			{
				try
				{
				}
				catch (Exception)
				{
					throw;
				}
			}
			m_estadoEspecifico = estado;
			switch (estado)
			{
			case GamePlayEstadoEspecifico.None:
				m_estadoGeneral = GamePlayEstadoGeneral.None;
				break;
			case GamePlayEstadoEspecifico.introduciendo:
				m_estadoGeneral = GamePlayEstadoGeneral.introduciendo;
				break;
			case GamePlayEstadoEspecifico.seleccionandoExamen:
				m_estadoGeneral = GamePlayEstadoGeneral.seleccionandoExamen;
				break;
			case GamePlayEstadoEspecifico.esperandoEspiar:
				m_estadoGeneral = GamePlayEstadoGeneral.esperandoRopaYCamilla;
				break;
			case GamePlayEstadoEspecifico.esperandoCambioDeRopa:
			case GamePlayEstadoEspecifico.esperandoRopaYCamilla:
				m_estadoGeneral = GamePlayEstadoGeneral.esperandoRopaYCamilla;
				break;
			case GamePlayEstadoEspecifico.examinando_general:
			case GamePlayEstadoEspecifico.examinando_AbdominalRadiographicExamination:
			case GamePlayEstadoEspecifico.examinando_ClinicalBreastExamination:
			case GamePlayEstadoEspecifico.examinando_MammographicExamination:
			case GamePlayEstadoEspecifico.examinando_RectalTemperatureMeasurement:
			case GamePlayEstadoEspecifico.examinando_DigitalRectalExamination:
			case GamePlayEstadoEspecifico.examinando_DigitalVaginalExamination:
			case GamePlayEstadoEspecifico.examinando_Anoscopy:
			case GamePlayEstadoEspecifico.examinando_VaginalWallInspection:
			case GamePlayEstadoEspecifico.examinando_Proctoscopy:
			case GamePlayEstadoEspecifico.examinando_CervicalInspection:
			case GamePlayEstadoEspecifico.examinando_Rectoscopy:
			case GamePlayEstadoEspecifico.examinando_VaginalFornixInspection:
			case GamePlayEstadoEspecifico.examinando_VideoRectoscopy:
			case GamePlayEstadoEspecifico.examinando_VideoVaginoscopy:
				m_estadoGeneral = GamePlayEstadoGeneral.examinando;
				break;
			case GamePlayEstadoEspecifico.autoDespachadoPorEmoNegativa:
				m_estadoGeneral = GamePlayEstadoGeneral.autoDespachando;
				break;
			case GamePlayEstadoEspecifico.despachandoPorExmenFinalizado:
				m_estadoGeneral = GamePlayEstadoGeneral.despachando;
				break;
			case GamePlayEstadoEspecifico.retirando:
				m_estadoGeneral = GamePlayEstadoGeneral.retirando;
				break;
			default:
				throw new ArgumentOutOfRangeException(estado.ToString());
			}
			UpdateMenus();
		}

		private static string CoversationIDSegunExam(Examen examen)
		{
			return examen switch
			{
				Examen.General => "SP.ExamenSelected.LVL0", 
				Examen.AbdominalRadiographicExamination => "SP.ExamenSelected.LVL1.Belly", 
				Examen.ClinicalBreastExamination => "SP.ExamenSelected.LVL1.Breast", 
				Examen.MammographicExamination => "SP.ExamenSelected.LVL2.Mammographic", 
				Examen.RectalTemperatureMeasurement => "SP.ExamenSelected.LVL2.TemperatureMeasurement", 
				Examen.DigitalRectalExamination => "SP.ExamenSelected.LVL3.DigitalRectalExaminatio", 
				Examen.DigitalVaginalExamination => "SP.ExamenSelected.LVL3.DigitalVaginalExamination", 
				Examen.Anoscopy => "SP.ExamenSelected.LVL4.Anoscopy", 
				Examen.VaginalWallInspection => "SP.ExamenSelected.LVL4.VaginalWallInspection", 
				Examen.Proctoscopy => "SP.ExamenSelected.LVL5.Proctoscopy", 
				Examen.CervicalInspection => "SP.ExamenSelected.LVL5.CervicalInspection", 
				Examen.Rectoscopy => "SP.ExamenSelected.LVL6.Rectoscopy", 
				Examen.VaginalFornixInspection => "SP.ExamenSelected.LVL6.VaginalFornixInspection", 
				Examen.VideoRectoscopy => "SP.ExamenSelected.LVL7.VideoRectoscopy", 
				Examen.VideoVaginoscopy => "SP.ExamenSelected.LVL7.VideoVaginoscopy", 
				_ => throw new ArgumentOutOfRangeException(examen.ToString()), 
			};
		}

		private static void ConjuntoSegunExamen(Examen examen, ConsentToHero heroinaConsent, Arousal arousal, Personalidad personalidad, out List<ParteDelCuerpoHumano> preCorrerEn, out List<RopaCubre> quitarEn, out List<RopaPosicion> quitarEnPosition, out string conjuntoACargar, out List<ParteDelCuerpoHumano> postCorrerEn)
		{
			conjuntoACargar = null;
			preCorrerEn = null;
			quitarEnPosition = null;
			quitarEn = null;
			postCorrerEn = null;
			switch (examen)
			{
			case Examen.General:
				preCorrerEn = new List<ParteDelCuerpoHumano>
				{
					ParteDelCuerpoHumano.abdomen,
					ParteDelCuerpoHumano.senos,
					ParteDelCuerpoHumano.pezones,
					ParteDelCuerpoHumano.hombros
				};
				quitarEnPosition = new List<RopaPosicion> { RopaPosicion.torzo };
				break;
			case Examen.AbdominalRadiographicExamination:
				preCorrerEn = new List<ParteDelCuerpoHumano> { ParteDelCuerpoHumano.abdomen };
				postCorrerEn = new List<ParteDelCuerpoHumano> { ParteDelCuerpoHumano.vientre };
				break;
			case Examen.ClinicalBreastExamination:
				preCorrerEn = new List<ParteDelCuerpoHumano>
				{
					ParteDelCuerpoHumano.senos,
					ParteDelCuerpoHumano.pezones
				};
				quitarEnPosition = new List<RopaPosicion> { RopaPosicion.torzo };
				break;
			case Examen.MammographicExamination:
				preCorrerEn = new List<ParteDelCuerpoHumano>
				{
					ParteDelCuerpoHumano.senos,
					ParteDelCuerpoHumano.pezones
				};
				quitarEnPosition = new List<RopaPosicion> { RopaPosicion.torzo };
				break;
			case Examen.RectalTemperatureMeasurement:
				postCorrerEn = new List<ParteDelCuerpoHumano>
				{
					ParteDelCuerpoHumano.ano,
					ParteDelCuerpoHumano.vientreBajo,
					ParteDelCuerpoHumano.bocaInterno
				};
				break;
			case Examen.DigitalRectalExamination:
				postCorrerEn = new List<ParteDelCuerpoHumano>
				{
					ParteDelCuerpoHumano.ano,
					ParteDelCuerpoHumano.vientreBajo
				};
				break;
			case Examen.DigitalVaginalExamination:
				postCorrerEn = new List<ParteDelCuerpoHumano>
				{
					ParteDelCuerpoHumano.vag,
					ParteDelCuerpoHumano.vientreBajo
				};
				break;
			case Examen.Anoscopy:
			case Examen.VaginalWallInspection:
			case Examen.Proctoscopy:
			case Examen.CervicalInspection:
			case Examen.Rectoscopy:
			case Examen.VaginalFornixInspection:
			case Examen.VideoRectoscopy:
			case Examen.VideoVaginoscopy:
				quitarEn = typeof(RopaCubre).GetEnumValoresLimpiosObject().Cast<RopaCubre>().ToList();
				conjuntoACargar = ((heroinaConsent.valorNoLimitado * (1f + arousal.value.mod) > 24f || personalidad.pervertido || personalidad.exhibicionista) ? "sp.toga" : "sp.gown");
				postCorrerEn = new List<ParteDelCuerpoHumano> { ParteDelCuerpoHumano.nalgas };
				break;
			default:
				throw new ArgumentOutOfRangeException(examen.ToString());
			}
			if (quitarEnPosition == null)
			{
				quitarEnPosition = new List<RopaPosicion>();
			}
			quitarEnPosition.Add(RopaPosicion.pies);
			if (quitarEn == null)
			{
				quitarEn = new List<RopaCubre>();
			}
			quitarEn.Add(RopaCubre.pies);
		}

		private static GamePlayEstadoEspecifico GetEstado(Examen examen)
		{
			return examen switch
			{
				Examen.General => GamePlayEstadoEspecifico.examinando_general, 
				Examen.AbdominalRadiographicExamination => GamePlayEstadoEspecifico.examinando_AbdominalRadiographicExamination, 
				Examen.ClinicalBreastExamination => GamePlayEstadoEspecifico.examinando_ClinicalBreastExamination, 
				Examen.MammographicExamination => GamePlayEstadoEspecifico.examinando_MammographicExamination, 
				Examen.RectalTemperatureMeasurement => GamePlayEstadoEspecifico.examinando_RectalTemperatureMeasurement, 
				Examen.DigitalRectalExamination => GamePlayEstadoEspecifico.examinando_DigitalRectalExamination, 
				Examen.DigitalVaginalExamination => GamePlayEstadoEspecifico.examinando_DigitalVaginalExamination, 
				Examen.Anoscopy => GamePlayEstadoEspecifico.examinando_Anoscopy, 
				Examen.VaginalWallInspection => GamePlayEstadoEspecifico.examinando_VaginalWallInspection, 
				Examen.Proctoscopy => GamePlayEstadoEspecifico.examinando_Proctoscopy, 
				Examen.CervicalInspection => GamePlayEstadoEspecifico.examinando_CervicalInspection, 
				Examen.Rectoscopy => GamePlayEstadoEspecifico.examinando_Rectoscopy, 
				Examen.VaginalFornixInspection => GamePlayEstadoEspecifico.examinando_VaginalFornixInspection, 
				Examen.VideoRectoscopy => GamePlayEstadoEspecifico.examinando_VideoRectoscopy, 
				Examen.VideoVaginoscopy => GamePlayEstadoEspecifico.examinando_VideoVaginoscopy, 
				_ => throw new ArgumentOutOfRangeException(examen.ToString()), 
			};
		}

		private void GenerarGeneralExaObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.ExamBocaVisual", checkAfterCompleted: false, delegate
				{
					float num = currentInteractions.PeekDuration(TriggeringBodyPart.eyes, SensitiveBodyPart.tongue, InterationReceivedType.lookAt, Emotion.All, reachedMaxValue: false);
					float num2 = pastInteractions.PeekDuration(TriggeringBodyPart.eyes, SensitiveBodyPart.tongue, InterationReceivedType.lookAt, Emotion.All, reachedMaxValue: false);
					return num + num2 > 1f;
				}, ObjectiveCheckFrequency.delayed);
				ISMAJobObjective objective2 = CreateObjective(0, "tvalle.SPJob.ExamBreastVisual", checkAfterCompleted: false, delegate
				{
					float num = currentInteractions.PeekDuration(TriggeringBodyPart.eyes, SensitiveBodyPart.nipples, InterationReceivedType.lookAt, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.eyes, SensitiveBodyPart.nipples, InterationReceivedType.lookAt, Emotion.All, reachedMaxValue: false);
					float num2 = currentInteractions.PeekDuration(TriggeringBodyPart.eyes, SensitiveBodyPart.breasts, InterationReceivedType.lookAt, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.eyes, SensitiveBodyPart.breasts, InterationReceivedType.lookAt, Emotion.All, reachedMaxValue: false);
					return num + num2 > 1f;
				}, ObjectiveCheckFrequency.delayed);
				ISMAJobObjective objective3 = CreateObjective(0, "tvalle.SPJob.ExamBellyTactil", checkAfterCompleted: false, delegate
				{
					float num = currentInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.belly, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.belly, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false);
					float num2 = currentInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.abdomen, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.abdomen, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false);
					float num3 = currentInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.waist, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.waist, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false);
					float num4 = currentInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.navel, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.navel, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 > 1f;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				AddObjective(objective2, required: false, msgOnComplete: true);
				AddObjective(objective3, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void AbdominalRadiographicExaObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.ApplyGelBelly", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.belly, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.belly, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.abdomen, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.abdomen, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.waist, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.waist, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num4 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.navel, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.navel, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.ExamAbdominalRadiographic", checkAfterCompleted: false, delegate
				{
					float num = currentInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.belly, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.belly, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					float num2 = currentInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.abdomen, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.abdomen, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					float num3 = currentInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.waist, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.waist, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					float num4 = currentInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.navel, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.navel, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 > 1f;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void ClinicalBreastExaObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.ExamClinicalBreast", checkAfterCompleted: false, delegate
				{
					float num = currentInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					float num2 = currentInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					float num3 = currentInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.hand, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					float num4 = currentInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 > 1f;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void MammographicExaObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.MammographicGel", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.ExamMammographic", checkAfterCompleted: false, delegate
				{
					float num = currentInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.breasts, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					float num2 = currentInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.tool, SensitiveBodyPart.nipples, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 > 1f;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void TemperatureMeasurementExaObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.TemperatureMeasurement", checkAfterCompleted: false, delegate
				{
					float num = currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false);
					float num2 = currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.throat, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.throat, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false);
					return num + num2 > 2f;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void DigitalRectalExaminatioObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.DigitalRectalLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.DigitalRectalExaminatio", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.anus, InterationReceivedType.fingering, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.anus, InterationReceivedType.fingering, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void DigitalVaginalExaminationObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.DigitalVaginalLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num4 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.DigitalVaginalExamination", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.vag, InterationReceivedType.fingering, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.finger, SensitiveBodyPart.vag, InterationReceivedType.fingering, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void AnoscopyExaminatioObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.AnoscopylLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				AddObjetivesEnema(currentInteractions, pastInteractions);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.Anoscopy", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void VaginalWallInspectionExaminationObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.VaginalWallInspectionlLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num4 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.VaginalWallInspection", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void ProctoscopyExaminatioObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.ProctoscopyLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				AddObjetivesEnema(currentInteractions, pastInteractions);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.Proctoscopy", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void CervicalInspectionExaminationObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.CervicalInspectionLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num4 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.CervicalInspection", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void RectoscopyExaminatioObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.RectoscopyLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				AddObjetivesEnema(currentInteractions, pastInteractions);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.Rectoscopy", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void VaginalFornixInspectionExaminationObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.VaginalFornixInspectionLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num4 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.VaginalFornixInspection", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void VideoRectoscopyExaminatioObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.VideoRectoscopyLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.anus, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.perineum, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.coccyx, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				AddObjetivesEnema(currentInteractions, pastInteractions);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.VideoRectoscopy", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.anus, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void VideoVaginoscopyExaminationObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractions currentInteractions = instance.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractionsArchived pastInteractions = instance.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			if (!m_LuaListener.diagnosticada)
			{
				ISMAJobObjective objective = CreateObjective(base.lvl, "tvalle.SPJob.VideoVaginoscopyLube", checkAfterCompleted: false, delegate
				{
					int num = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vag, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num2 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num3 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.crotch, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					int num4 = currentInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.lubricant, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.All, Emotion.All, reachedMaxValue: false);
					return num + num2 + num3 + num4 >= 1;
				}, ObjectiveCheckFrequency.delayed);
				AddObjective(objective, required: false, msgOnComplete: true);
				ISMAJobObjective objective2 = CreateObjective(base.lvl, "tvalle.SPJob.VideoVaginoscopy", checkAfterCompleted: false, () => currentInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekDuration(TriggeringBodyPart.toy, SensitiveBodyPart.vag, InterationReceivedType.propped, Emotion.All, reachedMaxValue: false) > 2f, ObjectiveCheckFrequency.delayed);
				AddObjective(objective2, required: false, msgOnComplete: true);
			}
			AddObjetivesDiagnostico();
		}

		private void AddObjetivesEnema(ICharactersSceneInteractions currentInteractions, ICharactersSceneInteractionsArchived pastInteractions)
		{
			ISMAJobObjective objective = CreateObjective(-1, "tvalle.SPJob.Enema", checkAfterCompleted: false, () => currentInteractions.PeekTimes(TriggeringBodyPart.water, SensitiveBodyPart.anus, InterationReceivedType.pouringIn, Emotion.All, reachedMaxValue: false) + pastInteractions.PeekTimes(TriggeringBodyPart.water, SensitiveBodyPart.anus, InterationReceivedType.pouringIn, Emotion.All, reachedMaxValue: false) >= 1, ObjectiveCheckFrequency.delayed);
			AddObjective(objective, required: false, msgOnComplete: true);
		}

		private void AddObjetivesDiagnostico()
		{
			_ = AsyncSingleton<JobsManager>.instance;
			ISMAJobObjective objective = CreateObjective(-1, "tvalle.SPJob.Sintomas", checkAfterCompleted: false, () => m_yaPreguntoSintomas, ObjectiveCheckFrequency.delayed);
			ISMAJobObjective objective2 = CreateObjective(-1, "tvalle.SPJob.Diagnosticar", checkAfterCompleted: false, () => m_LuaListener.diagnosticada, ObjectiveCheckFrequency.delayed);
			ISMAJobObjective objective3 = CreateObjective(-1, "tvalle.SPJob.DiagnosticarCorrectamente", checkAfterCompleted: false, () => m_diagnosticoCorrecto, ObjectiveCheckFrequency.delayed);
			ISMAJobObjective objective4 = CreateObjective(-1, "tvalle.SPJob.CurarPaciente", checkAfterCompleted: false, () => m_tratamientoCorrecto, ObjectiveCheckFrequency.delayed);
			AddObjective(objective, required: true, msgOnComplete: true);
			AddObjective(objective2, required: true, msgOnComplete: true);
			AddObjective(objective3, required: false, msgOnComplete: true);
			AddObjective(objective4, required: false, msgOnComplete: true);
			if (m_inyectando)
			{
				ISMAJobObjective objective5 = CreateObjective(-1, "tvalle.SPJob.Inyect", checkAfterCompleted: false, () => m_inyecto, ObjectiveCheckFrequency.delayed);
				AddObjective(objective5, required: true, msgOnComplete: true);
			}
		}

		private void AddObjective(ISMAJobObjective objective, bool required, bool msgOnComplete)
		{
			m_jobManager.objectives.AddObjective(objective, required, msgOnComplete);
			if (required)
			{
				m_actividadObjectivesRequired.Add((GameplayObjectives.Objective)objective);
			}
			else
			{
				m_actividadObjectivesOptional.Add((GameplayObjectives.Objective)objective);
			}
		}

		private void UpdateObjetives(Examen examen)
		{
			GenerarObjetives(examen);
		}

		private void GenerarObjetives(Examen examen)
		{
			switch (examen)
			{
			case Examen.General:
				GenerarGeneralExaObjetives();
				break;
			case Examen.AbdominalRadiographicExamination:
				AbdominalRadiographicExaObjetives();
				break;
			case Examen.ClinicalBreastExamination:
				ClinicalBreastExaObjetives();
				break;
			case Examen.MammographicExamination:
				MammographicExaObjetives();
				break;
			case Examen.RectalTemperatureMeasurement:
				TemperatureMeasurementExaObjetives();
				break;
			case Examen.DigitalRectalExamination:
				DigitalRectalExaminatioObjetives();
				break;
			case Examen.DigitalVaginalExamination:
				DigitalVaginalExaminationObjetives();
				break;
			case Examen.Anoscopy:
				AnoscopyExaminatioObjetives();
				break;
			case Examen.VaginalWallInspection:
				VaginalWallInspectionExaminationObjetives();
				break;
			case Examen.Proctoscopy:
				ProctoscopyExaminatioObjetives();
				break;
			case Examen.CervicalInspection:
				CervicalInspectionExaminationObjetives();
				break;
			case Examen.Rectoscopy:
				RectoscopyExaminatioObjetives();
				break;
			case Examen.VaginalFornixInspection:
				VaginalFornixInspectionExaminationObjetives();
				break;
			case Examen.VideoRectoscopy:
				VideoRectoscopyExaminatioObjetives();
				break;
			case Examen.VideoVaginoscopy:
				VideoVaginoscopyExaminationObjetives();
				break;
			default:
				throw new ArgumentOutOfRangeException(examen.ToString());
			}
			m_jobManager.objectives.RefreshUI();
		}
	}
}
