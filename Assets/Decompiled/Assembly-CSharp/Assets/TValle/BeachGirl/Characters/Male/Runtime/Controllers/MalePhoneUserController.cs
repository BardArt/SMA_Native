using System;
using System.Collections.Generic;
using System.Text;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.Base.Behaviours.Runtime.Cameras;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.CustomPoses;
using Assets.Productos.Juegos.Reception;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Modales.Globales;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	[RequireComponent(typeof(CameraRendingTextureTakeAPhoto))]
	public sealed class MalePhoneUserController : CustomUpdatedMonobehaviourBase
	{
		public enum Mode
		{
			femalePortrait,
			posePortrait,
			ropaPortrait,
			gestosPortrait,
			makeoverPortrait
		}

		public bool femalePortraitEnabled = true;

		public bool posePortraitEnabled = true;

		public bool ropaPortraitEnabled = true;

		public bool gestosPortraitEnabled = true;

		public bool makeoverPortraitEnabled = true;

		private CameraRendingTextureTakeAPhoto m_CameraRendingTextureTakeAPhoto;

		[SerializeField]
		private GameObject[] m_PoseRenderingCustomPassObjects;

		[SerializeField]
		private GameObject[] m_RopaRenderingCustomPassObjects;

		[SerializeField]
		private LayerMask m_femalePortraitLayerMask;

		[SerializeField]
		private LayerMask m_posePortraitLayerMask;

		[SerializeField]
		private LayerMask m_ropaPortraitLayerMask;

		[SerializeField]
		private LayerMask m_makeoverPortraitLayerMask;

		[SerializeField]
		private Texture2D m_lastTaken;

		private CoolDown m_coolDown = new CoolDown(1f);

		[SerializeField]
		private Mode m_mode;

		[SerializeField]
		private List<GameObject> m_clonesDeRopa = new List<GameObject>();

		[SerializeField]
		private List<GameObject> m_clonesDePielMakeoer = new List<GameObject>();

		[SerializeField]
		private AudioSource m_ChangeModeSound;

		private static Plane[] m_TempPlanes = new Plane[6];

		private static readonly Plane[] m_TempCenterPlanes = new Plane[6];

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public event Action<Texture2D, MalePhoneUserController> onPortraitAcepted;

		public event Action<MalePhoneUserController> onPortraitCanceled;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CameraRendingTextureTakeAPhoto = GetComponent<CameraRendingTextureTakeAPhoto>();
			if (!m_CameraRendingTextureTakeAPhoto.isAwaken)
			{
				m_CameraRendingTextureTakeAPhoto.ManualAwake();
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			ChangeMode(m_mode, mute: true);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			DisableGizmos();
			DisableRopaOnTop();
			DisableMakeoverOnTop();
			DisableInputHints();
		}

		public override void OnUpdateEvent1()
		{
			if (!femalePortraitEnabled && !posePortraitEnabled && !ropaPortraitEnabled && !gestosPortraitEnabled)
			{
				return;
			}
			if (Singleton<PlayerInputProxy>.instance.toolActions.fire3)
			{
				switch (m_mode)
				{
				case Mode.femalePortrait:
					ChangeMode(Mode.posePortrait, mute: false);
					break;
				case Mode.posePortrait:
					ChangeMode(Mode.ropaPortrait, mute: false);
					break;
				case Mode.ropaPortrait:
					ChangeMode(Mode.gestosPortrait, mute: false);
					break;
				case Mode.gestosPortrait:
					ChangeMode(Mode.makeoverPortrait, mute: false);
					break;
				case Mode.makeoverPortrait:
					ChangeMode(Mode.femalePortrait, mute: false);
					break;
				default:
					throw new ArgumentOutOfRangeException(m_mode.ToString());
				}
			}
			if (m_coolDown.isOn || !Singleton<PlayerInputProxy>.instance.fire1.clickedUp)
			{
				return;
			}
			try
			{
				switch (m_mode)
				{
				case Mode.femalePortrait:
					TakeFemalePortrait();
					break;
				case Mode.posePortrait:
					TakePosePortrait();
					break;
				case Mode.ropaPortrait:
					TakeRopaPortrait();
					break;
				case Mode.gestosPortrait:
					TakeGestosPortrait();
					break;
				case Mode.makeoverPortrait:
					TakeMakeoverPortrait();
					break;
				default:
					throw new ArgumentOutOfRangeException(m_mode.ToString());
				}
			}
			finally
			{
				m_coolDown.Apply();
			}
		}

		private Mode GetMode(Mode targetMode)
		{
			switch (targetMode)
			{
			case Mode.posePortrait:
				if (!posePortraitEnabled)
				{
					targetMode = Mode.ropaPortrait;
				}
				break;
			case Mode.ropaPortrait:
				if (!ropaPortraitEnabled)
				{
					targetMode = Mode.gestosPortrait;
				}
				break;
			case Mode.gestosPortrait:
				if (!gestosPortraitEnabled)
				{
					targetMode = Mode.makeoverPortrait;
				}
				break;
			case Mode.makeoverPortrait:
				if (!makeoverPortraitEnabled)
				{
					targetMode = Mode.femalePortrait;
				}
				break;
			case Mode.femalePortrait:
				if (!femalePortraitEnabled)
				{
					targetMode = Mode.posePortrait;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(targetMode.ToString());
			}
			return targetMode;
		}

		public void ChangeMode(Mode targetMode, bool mute)
		{
			if (!femalePortraitEnabled && !posePortraitEnabled && !ropaPortraitEnabled && !gestosPortraitEnabled)
			{
				return;
			}
			int num = typeof(Mode).GetEnumCount() - 1 - 1;
			for (int i = 0; i < num; i++)
			{
				targetMode = GetMode(targetMode);
			}
			switch (targetMode)
			{
			case Mode.femalePortrait:
				m_mode = Mode.femalePortrait;
				OnModeChanged(mute);
				break;
			case Mode.posePortrait:
			{
				Character character = TargetChar.instance?.character;
				if (character != null)
				{
					InteraccionDeCharacter interaccionDeCharacter = character.GetComponentEnRoot<IInteraccionesDeCharacter>()?.ObtenerFirstEjecutandosePrimaria();
					if (interaccionDeCharacter == null || (interaccionDeCharacter.id != InteraccionPrimariaName.customA.GetInteractionID() && interaccionDeCharacter.id != InteraccionPrimariaName.customB.GetInteractionID()))
					{
						Singleton<MainCanvas>.instance.MostrartMsg("Custom Poses", "Please ensure that the custom pose is activated before attempting to save it.", 3f, waitInFront: false);
						ChangeMode(Mode.ropaPortrait, mute);
					}
					else
					{
						m_mode = Mode.posePortrait;
						OnModeChanged(mute);
					}
				}
				break;
			}
			case Mode.ropaPortrait:
				m_mode = Mode.ropaPortrait;
				OnModeChanged(mute);
				break;
			case Mode.gestosPortrait:
				m_mode = Mode.gestosPortrait;
				OnModeChanged(mute);
				break;
			case Mode.makeoverPortrait:
				m_mode = Mode.makeoverPortrait;
				OnModeChanged(mute);
				break;
			default:
				throw new ArgumentOutOfRangeException(targetMode.ToString());
			}
		}

		public bool TryTakeGenericPortrait(string msg, bool forceToTake)
		{
			if (!Singleton<ModalWindow>.IsInScene || Singleton<ModalWindow>.instance.isShowing)
			{
				return false;
			}
			if (!(TargetChar.instance?.character is IFemaleChar character))
			{
				return false;
			}
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			if ((forceToTake || IsRenderingFemale(character, m_CameraRendingTextureTakeAPhoto.Camara)) && m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken))
			{
				SavingPortraitDialog panel = Singleton<ModalWindow>.instance.MostrarSavingJobPortraitDialog();
				panel.preguntaString = msg;
				panel.portrait.texture = m_lastTaken;
				panel.aceptar.onClick.AddListener(delegate
				{
					this.onPortraitAcepted?.Invoke(m_lastTaken, this);
					Singleton<ModalWindow>.instance.Clear(panel);
				});
				panel.cancelar.onClick.AddListener(delegate
				{
					this.onPortraitCanceled?.Invoke(this);
					Singleton<ModalWindow>.instance.Clear(panel);
				});
				return true;
			}
			return false;
		}

		private void TakeFemalePortrait()
		{
			if (!Singleton<ModalWindow>.IsInScene || Singleton<ModalWindow>.instance.isShowing)
			{
				return;
			}
			Character character = TargetChar.instance?.character;
			IFemaleChar currentFemale = character as IFemaleChar;
			ICharacterIdentificable asICharacterUnico = currentFemale?.self as ICharacterIdentificable;
			if (currentFemale == null || asICharacterUnico == null)
			{
				return;
			}
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			if (!IsRenderingFemale(currentFemale, m_CameraRendingTextureTakeAPhoto.Camara) || !m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken))
			{
				return;
			}
			SavingPortraitDialog panel = Singleton<ModalWindow>.instance.MostrarSavingPortraitDialog();
			panel.nameDeCosaGuardando = "character";
			panel.inputField.text = asICharacterUnico.nombreCompleto;
			panel.portrait.texture = m_lastTaken;
			panel.aceptar.onClick.AddListener(delegate
			{
				this.onPortraitAcepted?.Invoke(m_lastTaken, this);
				MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode> memoriaJsonGenerica = new MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode>();
				SavingFemaleCharacterJsonMemoryNode savingFemaleCharacterJsonMemoryNode = (SavingFemaleCharacterJsonMemoryNode)memoriaJsonGenerica.root;
				ISujetoIdentificableNpc newNPCAssetFromCharacter = LoaderDeNpcFemeninos.GetNewNPCAssetFromCharacter(asICharacterUnico, generateNewNpcID: false);
				try
				{
					if (newNPCAssetFromCharacter == null)
					{
						throw new NotSupportedException("Por ahora solo se puede guardar sujetos de la piscina actual");
					}
					MemoriaDeSujetosNpcFemenina.EscribirNpcAMemoriaCompleto(memoriaJsonGenerica, newNPCAssetFromCharacter);
				}
				finally
				{
					newNPCAssetFromCharacter.Destruir();
				}
				IRopaManager componentInChildren = currentFemale.self.GetComponentInChildren<IRopaManager>();
				if (componentInChildren != null)
				{
					savingFemaleCharacterJsonMemoryNode.ropa = componentInChildren.GenerarConjuntoDePiezasConEstadoActual<ConjuntoDeRopa>();
					savingFemaleCharacterJsonMemoryNode.ropa.name = "Outfit";
					savingFemaleCharacterJsonMemoryNode.ropa.serialVersionPiezas = (savingFemaleCharacterJsonMemoryNode.ropa.serialVersionMateriales = 2);
				}
				string s = memoriaJsonGenerica.root.Save();
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				SaveLoadCharacters.Guardar(panel.inputField.text, m_lastTaken, bytes);
				Singleton<ModalWindow>.instance.Clear(panel);
				TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
				temporalInfoDialog.duration = 0.5f;
				temporalInfoDialog.info.text = "Saved...";
			});
			panel.cancelar.onClick.AddListener(delegate
			{
				this.onPortraitCanceled?.Invoke(this);
				Singleton<ModalWindow>.instance.Clear(panel);
			});
		}

		private void TakePosePortrait()
		{
			if (!Singleton<ModalWindow>.IsInScene || Singleton<ModalWindow>.instance.isShowing)
			{
				return;
			}
			Character currentChar = TargetChar.instance?.character;
			if (!(currentChar is IFemaleChar character))
			{
				return;
			}
			IInteraccionesDeCharacter componentEnRoot = currentChar.GetComponentEnRoot<IInteraccionesDeCharacter>();
			CustomPosesDeFemaleCharacter componentEnRoot2 = currentChar.GetComponentEnRoot<CustomPosesDeFemaleCharacter>();
			InteraccionDeCharacter interaccionDeCharacter = componentEnRoot.ObtenerFirstEjecutandosePrimaria();
			componentEnRoot2.ObtenerCurrent(out var prepararCustomPoseOnEditMode, out var skeletonGizmos, out var _);
			GizmoDeBoneRMInfo[] gizmosDeBonesInfo = skeletonGizmos.GetComponentsInChildren<GizmoDeBoneRMInfo>();
			if (gizmosDeBonesInfo.Length == 0)
			{
				return;
			}
			if (interaccionDeCharacter == null || skeletonGizmos == null)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Custom Poses", "Please ensure that the custom pose is activated before attempting to save it.", 3f, waitInFront: false);
				return;
			}
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			if (IsRenderingFemale(character, m_CameraRendingTextureTakeAPhoto.Camara) && m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken))
			{
				bool currentGoToIsTurnedAround;
				GoToScenaManager.GoTo currentGotoTarget = Singleton<GoToScenaManager>.instance.CurrentGoTo(currentChar.animatorRootMotionTransform, out currentGoToIsTurnedAround);
				SavingPortraitDialog panel = Singleton<ModalWindow>.instance.MostrarSavingPortraitDialog();
				panel.nameDeCosaGuardando = "pose";
				if (currentGotoTarget == null || currentGotoTarget.esDefault)
				{
					panel.inputField.text = "My Custom Pose " + DateTime.Now.ToString("yyyy M dd HH mm ss");
				}
				else
				{
					panel.inputField.text = "My " + currentGotoTarget.nombrable.nombre + " Pose " + DateTime.Now.ToString("yyyy M dd HH mm ss");
				}
				panel.portrait.texture = m_lastTaken;
				panel.aceptar.onClick.AddListener(delegate
				{
					this.onPortraitAcepted?.Invoke(m_lastTaken, this);
					string s = SaveLoadCustomPoses.GenerarSaveData(currentChar, skeletonGizmos, prepararCustomPoseOnEditMode, currentGotoTarget, currentGoToIsTurnedAround, gizmosDeBonesInfo).root.Save();
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					SaveLoadPoses.Guardar(panel.inputField.text, m_lastTaken, bytes);
					Singleton<ModalWindow>.instance.Clear(panel);
					TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
					temporalInfoDialog.duration = 0.5f;
					temporalInfoDialog.info.text = "Saved...";
				});
				panel.cancelar.onClick.AddListener(delegate
				{
					this.onPortraitCanceled?.Invoke(this);
					Singleton<ModalWindow>.instance.Clear(panel);
				});
			}
		}

		private void TakeRopaPortrait()
		{
			if (!Singleton<ModalWindow>.IsInScene || Singleton<ModalWindow>.instance.isShowing || !(TargetChar.instance?.character is IFemaleChar femaleChar))
			{
				return;
			}
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			ConjuntoDeRopaLoader componentInChildren = femaleChar.self.GetComponentInChildren<ConjuntoDeRopaLoader>();
			if (IsRenderingFemale(femaleChar, m_CameraRendingTextureTakeAPhoto.Camara) && m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken) && componentInChildren != null)
			{
				ConjuntoDeRopa conjuntoDeRopaActual = componentInChildren.GenerarConjuntoDePiezasConEstadoActual<ConjuntoDeRopa>();
				conjuntoDeRopaActual.serialVersionPiezas = (conjuntoDeRopaActual.serialVersionMateriales = 2);
				SavingPortraitDialog panel = Singleton<ModalWindow>.instance.MostrarSavingPortraitDialog();
				panel.nameDeCosaGuardando = "outfit";
				panel.inputField.text = "Outfit " + DateTime.Now.ToString("yyyy M dd HH mm ss");
				panel.portrait.texture = m_lastTaken;
				panel.aceptar.onClick.AddListener(delegate
				{
					this.onPortraitAcepted?.Invoke(m_lastTaken, this);
					conjuntoDeRopaActual.name = panel.inputField.text;
					string s = JsonUtility.ToJson(conjuntoDeRopaActual);
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					SaveLoadOutfit.Guardar(panel.inputField.text, m_lastTaken, bytes);
					Singleton<ModalWindow>.instance.Clear(panel);
					TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
					temporalInfoDialog.duration = 0.5f;
					temporalInfoDialog.info.text = "Saved...";
				});
				panel.cancelar.onClick.AddListener(delegate
				{
					this.onPortraitCanceled?.Invoke(this);
					Singleton<ModalWindow>.instance.Clear(panel);
				});
			}
		}

		private void TakeGestosPortrait()
		{
			if (!Singleton<ModalWindow>.IsInScene || Singleton<ModalWindow>.instance.isShowing || !(TargetChar.instance?.character is IFemaleChar femaleChar))
			{
				return;
			}
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			if (!IsRenderingFemale(femaleChar, m_CameraRendingTextureTakeAPhoto.Camara))
			{
				return;
			}
			FemaleSkins femaleSkins = femaleChar.skins as FemaleSkins;
			if (femaleSkins == null)
			{
				return;
			}
			Camera camara = m_CameraRendingTextureTakeAPhoto.Camara;
			if (SkinInFrame(camara, femaleSkins.hitSkins.partes.cabeza, 1f) && SkinInVistaAny(camara.transform.position, femaleSkins.hitSkins.partes.cabeza, out var _, out var _) && m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken))
			{
				ControladorDeCCAnimationBlendShapes componentInChildren = femaleChar.self.GetComponentInChildren<ControladorDeCCAnimationBlendShapes>();
				ControladorDeJawV2 componentInChildren2 = femaleChar.self.GetComponentInChildren<ControladorDeJawV2>();
				GestosFacialesToDisk toSave = new GestosFacialesToDisk();
				GestosFacialesShapesToEdit.LoadFromControllers(toSave.gestos, componentInChildren, componentInChildren2);
				toSave.serialVersionMateriales = 2;
				SavingPortraitDialog panel = Singleton<ModalWindow>.instance.MostrarSavingPortraitDialog();
				panel.nameDeCosaGuardando = "gesture";
				panel.inputField.text = "Gesture " + DateTime.Now.ToString("yyyy M dd HH mm ss");
				panel.portrait.texture = m_lastTaken;
				panel.aceptar.onClick.AddListener(delegate
				{
					this.onPortraitAcepted?.Invoke(m_lastTaken, this);
					toSave.name = panel.inputField.text;
					string s = JsonUtility.ToJson(toSave);
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					SaveLoadGestos.Guardar(panel.inputField.text, m_lastTaken, bytes);
					Singleton<ModalWindow>.instance.Clear(panel);
					TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
					temporalInfoDialog.duration = 0.5f;
					temporalInfoDialog.info.text = "Saved...";
				});
				panel.cancelar.onClick.AddListener(delegate
				{
					this.onPortraitCanceled?.Invoke(this);
					Singleton<ModalWindow>.instance.Clear(panel);
				});
			}
		}

		private void TakeMakeoverPortrait()
		{
			if (!Singleton<ModalWindow>.IsInScene || Singleton<ModalWindow>.instance.isShowing || !(TargetChar.instance?.character is IFemaleChar femaleChar))
			{
				return;
			}
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			if (!IsRenderingFemale(femaleChar, m_CameraRendingTextureTakeAPhoto.Camara))
			{
				return;
			}
			FemaleSkins femaleSkins = femaleChar.skins as FemaleSkins;
			if (femaleSkins == null)
			{
				return;
			}
			Camera camara = m_CameraRendingTextureTakeAPhoto.Camara;
			if (SkinInFrame(camara, femaleSkins.hitSkins.partes.cabeza, 1f) && SkinInVistaAny(camara.transform.position, femaleSkins.hitSkins.partes.cabeza, out var _, out var _) && m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken))
			{
				MakeoverToDisk toSave = new MakeoverToDisk();
				AlteradoresDeAparienciaFemenina componentInChildren = femaleChar.self.GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
				PanelDeEditarMakeover.SetValoresAModel(toSave.makeover, componentInChildren);
				toSave.serialVersionMateriales = 2;
				SavingPortraitDialog panel = Singleton<ModalWindow>.instance.MostrarSavingPortraitDialog();
				panel.nameDeCosaGuardando = "makeover";
				panel.inputField.text = "Makeover " + DateTime.Now.ToString("yyyy M dd HH mm ss");
				panel.portrait.texture = m_lastTaken;
				panel.aceptar.onClick.AddListener(delegate
				{
					this.onPortraitAcepted?.Invoke(m_lastTaken, this);
					toSave.name = panel.inputField.text;
					string s = JsonUtility.ToJson(toSave);
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					SaveLoadMakeover.Guardar(panel.inputField.text, m_lastTaken, bytes);
					Singleton<ModalWindow>.instance.Clear(panel);
					TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
					temporalInfoDialog.duration = 0.5f;
					temporalInfoDialog.info.text = "Saved...";
				});
				panel.cancelar.onClick.AddListener(delegate
				{
					this.onPortraitCanceled?.Invoke(this);
					Singleton<ModalWindow>.instance.Clear(panel);
				});
			}
		}

		private void DisableGizmos()
		{
			if (Singleton<SkeletonEditorMode>.instance.activado)
			{
				return;
			}
			for (int i = 0; i < Singleton<CharacteresActivos>.instance.characteres.Count; i++)
			{
				IReadOnlyList<GizmosDeSkeleton> readOnlyList = Singleton<CharacteresActivos>.instance.characteres[i]?.GetComponentEnRoot<CustomPosesDeFemaleCharacter>()?.gizmosDeSkeletons;
				if (readOnlyList == null)
				{
					continue;
				}
				for (int j = 0; j < readOnlyList.Count; j++)
				{
					GizmosDeSkeleton gizmosDeSkeleton = readOnlyList[j];
					if (gizmosDeSkeleton != null)
					{
						gizmosDeSkeleton.modo = GizmosDeSkeleton.ModoV2.inactivo;
					}
				}
			}
		}

		private void DisableInputHints()
		{
			InputHintsCollection instance = Singleton<InputHintsCollection>.instance;
			instance.Hide("Phone.SaveChar");
			instance.Hide("Phone.SavePose");
			instance.Hide("Phone.SaveOutfit");
			instance.Hide("Phone.SaveGestos");
			instance.Hide("Phone.SaveMakeover");
		}

		private void DisableRopaOnTop()
		{
			foreach (GameObject item in m_clonesDeRopa)
			{
				if (item != null)
				{
					UnityEngine.Object.Destroy(item);
				}
			}
			m_clonesDeRopa.Clear();
		}

		private void DisableMakeoverOnTop()
		{
			foreach (GameObject item in m_clonesDePielMakeoer)
			{
				Material[] sharedMaterials = item.GetComponent<SkinnedMeshRenderer>().sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (material != null)
					{
						UnityEngine.Object.Destroy(material);
					}
				}
				if (item != null)
				{
					UnityEngine.Object.Destroy(item);
				}
			}
			m_clonesDePielMakeoer.Clear();
		}

		public void PrepareForFemalePortrait()
		{
			for (int i = 0; i < m_RopaRenderingCustomPassObjects.Length; i++)
			{
				m_RopaRenderingCustomPassObjects[i].SetActive(value: false);
			}
			for (int j = 0; j < m_PoseRenderingCustomPassObjects.Length; j++)
			{
				m_PoseRenderingCustomPassObjects[j].SetActive(value: false);
			}
			m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_femalePortraitLayerMask;
		}

		private void OnModeChanged(bool mute)
		{
			if (!mute && m_ChangeModeSound != null)
			{
				m_ChangeModeSound.Play();
			}
			InputHintsCollection instance = Singleton<InputHintsCollection>.instance;
			DisableGizmos();
			DisableRopaOnTop();
			DisableMakeoverOnTop();
			DisableInputHints();
			string msg;
			switch (m_mode)
			{
			case Mode.femalePortrait:
				PrepareForFemalePortrait();
				msg = "Save Model mode has been activated.";
				instance.Show("Phone.SaveChar");
				break;
			case Mode.posePortrait:
			{
				if (!Singleton<SkeletonEditorMode>.instance.activado)
				{
					Character character = TargetChar.instance?.character;
					if (character != null)
					{
						bool ejecutandose;
						GizmosDeSkeleton gizmosDeSkeleton = character.GetComponentEnRoot<CustomPosesDeFemaleCharacter>().ObtenerCurrentGizmosDeSkeleton(out ejecutandose);
						if (gizmosDeSkeleton != null)
						{
							gizmosDeSkeleton.modo = GizmosDeSkeleton.ModoV2.gizmosShowing;
						}
					}
				}
				for (int num3 = 0; num3 < m_RopaRenderingCustomPassObjects.Length; num3++)
				{
					m_RopaRenderingCustomPassObjects[num3].SetActive(value: false);
				}
				for (int num4 = 0; num4 < m_PoseRenderingCustomPassObjects.Length; num4++)
				{
					m_PoseRenderingCustomPassObjects[num4].SetActive(value: true);
				}
				m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_posePortraitLayerMask;
				msg = "Save Pose mode has been activated.";
				instance.Show("Phone.SavePose");
				break;
			}
			case Mode.ropaPortrait:
			{
				IFemaleChar obj = TargetChar.instance?.character as IFemaleChar;
				Animator animator = obj.self?.bodyAnimator;
				ArmatureSkinsClasificada armatureSkinsClasificada2 = obj.self?.GetComponentEnRoot<ArmatureSkinsClasificada>();
				if (obj != null && animator != null && armatureSkinsClasificada2?.skinPartes != null)
				{
					PiezaDeRopaBase[] componentsInChildren = animator.GetComponentsInChildren<PiezaDeRopaBase>();
					foreach (PiezaDeRopaBase piezaDeRopaBase in componentsInChildren)
					{
						if (piezaDeRopaBase.isActiveAndEnabled)
						{
							Transform transform = animator.transform.CreateChild("CloneParaPortrait_" + piezaDeRopaBase.name, heredarLayer: false);
							m_clonesDeRopa.Add(transform.gameObject);
							SkinnedMeshRenderer copyOf = transform.gameObject.AddComponent<SkinnedMeshRenderer>().GetCopyOf(piezaDeRopaBase.skinnedMeshRenderer);
							switch (piezaDeRopaBase.dataDeRopa.layer)
							{
							case RopaLayer.debajoDeRopaInterior:
							case RopaLayer.ropaInterior:
							case RopaLayer.debajoDeAccesorios:
							case RopaLayer.accesorios:
								copyOf.gameObject.layer = ConfiguracionGlobal.layersStatic.penesComplemento;
								break;
							case RopaLayer.debajoDeRopa:
							case RopaLayer.ropa:
							case RopaLayer.debajoDeAbrigo:
							case RopaLayer.abrigo:
								copyOf.gameObject.layer = ConfiguracionGlobal.layersStatic.transparentFX;
								break;
							default:
								throw new ArgumentOutOfRangeException(piezaDeRopaBase.dataDeRopa.layer.ToString());
							}
							copyOf.sharedMaterials.ForEach(delegate(Material m)
							{
								UnityEngine.Object.Destroy(m);
							});
							copyOf.sharedMaterials = piezaDeRopaBase.skinnedMeshRenderer.sharedMaterials;
							copyOf.shadowCastingMode = ShadowCastingMode.Off;
						}
					}
				}
				for (int num = 0; num < m_PoseRenderingCustomPassObjects.Length; num++)
				{
					m_PoseRenderingCustomPassObjects[num].SetActive(value: false);
				}
				for (int num2 = 0; num2 < m_RopaRenderingCustomPassObjects.Length; num2++)
				{
					m_RopaRenderingCustomPassObjects[num2].SetActive(value: true);
				}
				m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_ropaPortraitLayerMask;
				msg = "Save Outfit mode has been activated.";
				instance.Show("Phone.SaveOutfit");
				break;
			}
			case Mode.gestosPortrait:
			{
				for (int num5 = 0; num5 < m_PoseRenderingCustomPassObjects.Length; num5++)
				{
					m_PoseRenderingCustomPassObjects[num5].SetActive(value: false);
				}
				for (int num6 = 0; num6 < m_RopaRenderingCustomPassObjects.Length; num6++)
				{
					m_RopaRenderingCustomPassObjects[num6].SetActive(value: false);
				}
				m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_femalePortraitLayerMask;
				msg = "Save Facial Gestures mode has been activated.";
				instance.Show("Phone.SaveGestos");
				break;
			}
			case Mode.makeoverPortrait:
			{
				IFemaleChar femaleChar = TargetChar.instance?.character as IFemaleChar;
				Animator anim = femaleChar.self?.bodyAnimator;
				ArmatureSkinsClasificada armatureSkinsClasificada = femaleChar.self?.GetComponentEnRoot<ArmatureSkinsClasificada>();
				if (femaleChar != null && anim != null && armatureSkinsClasificada?.skinPartes != null)
				{
					SkinnedMeshRenderer skinnedMeshRenderer = clonePiel(armatureSkinsClasificada.skinPartes.body);
					SkinnedMeshRenderer skinnedMeshRenderer2 = clonePiel(armatureSkinsClasificada.skinPartes.cejas);
					SkinnedMeshRenderer clone = clonePiel(armatureSkinsClasificada.skinPartes.ojos);
					GenericShapeKeyCopier.Add(skinnedMeshRenderer, armatureSkinsClasificada.skinPartes.body.skinnedMeshRenderer);
					GenericShapeKeyCopier.Add(skinnedMeshRenderer2, armatureSkinsClasificada.skinPartes.body.skinnedMeshRenderer);
					CloneMats(skinnedMeshRenderer, armatureSkinsClasificada.skinPartes.body.skinnedMeshRenderer);
					CloneMats(skinnedMeshRenderer2, armatureSkinsClasificada.skinPartes.cejas.skinnedMeshRenderer);
					CloneMats(clone, armatureSkinsClasificada.skinPartes.ojos.skinnedMeshRenderer);
					Material material = null;
					Material material2 = null;
					Material material3 = null;
					Material material4 = null;
					Material material5 = null;
					Material material6 = null;
					ControlladorDeFemalePiel.LoadMaterial(MapaSingleton<MapaSingletonDeMainSkins>.singleton.body, MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.cabeza, anim, this, ref material, "CloneParaPortrait_");
					ControlladorDeFemalePiel.LoadMaterial(MapaSingleton<MapaSingletonDeMainSkins>.singleton.body, MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.cuerpo, anim, this, ref material2, "CloneParaPortrait_");
					ControlladorDeFemalePiel.LoadMaterial(MapaSingleton<MapaSingletonDeMainSkins>.singleton.body, MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.pezones, anim, this, ref material3, "CloneParaPortrait_");
					ControlladorDeFemalePiel.LoadMaterial(MapaSingleton<MapaSingletonDeMainSkins>.singleton.body, MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.labios, anim, this, ref material4, "CloneParaPortrait_");
					ControlladorDeFemalePiel.LoadMaterial(MapaSingleton<MapaSingletonDeMainSkins>.singleton.body, MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ano, anim, this, ref material5, "CloneParaPortrait_");
					ControlladorDeFemalePiel.LoadMaterial(MapaSingleton<MapaSingletonDeMainSkins>.singleton.body, MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.vag, anim, this, ref material6, "CloneParaPortrait_");
					MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
					MaterialFieldsDeLayerIDs layer1Fields = new MaterialFieldsDeLayerIDs();
					layer1Fields.Load(mapaDeMaterialFields.layer1);
					MaterialFieldsDeLayerIDs layer2Fields = new MaterialFieldsDeLayerIDs();
					layer2Fields.Load(mapaDeMaterialFields.layer2);
					clearMainTextures(material, clearLayer2MainText: false);
					clearMainTextures(material2);
					clearMainTextures(material3);
					clearMainTextures(material4, clearLayer2SecText: false, clearLayer2MainText: false);
					clearMainTextures(material5);
					clearMainTextures(material6);

					SkinnedMeshRenderer clonePiel(Skin skin)
					{
						Transform child = anim.transform.CreateChild("CloneParaPortrait_" + skin.name, heredarLayer: false);
						m_clonesDePielMakeoer.Add(child.gameObject);
						SkinnedMeshRenderer renderer = child.gameObject.AddComponent<SkinnedMeshRenderer>().GetCopyOf(skin.skinnedMeshRenderer);
						renderer.shadowCastingMode = ShadowCastingMode.Off;
						renderer.gameObject.layer = ConfiguracionGlobal.layersStatic.transparentFX;
						return renderer;
					}

					void clearMainTextures(Material mat, bool clearLayer2SecText = true, bool clearLayer2MainText = true)
					{
						mat.SetTexture(layer1Fields.texture, null);
						mat.SetTexture(layer1Fields.maskMapTexture, null);
						mat.SetTexture(layer1Fields.normalTexture, null);
						mat.SetTexture(layer1Fields.detailTexture, null);
						mat.SetColor(layer1Fields.textureColor, Color.white);
						if (clearLayer2SecText)
						{
							mat.SetTexture(layer2Fields.maskMapTexture, null);
							mat.SetTexture(layer2Fields.normalTexture, null);
							mat.SetTexture(layer2Fields.detailTexture, null);
						}
						if (clearLayer2MainText)
						{
							mat.SetTexture(layer2Fields.texture, null);
							mat.SetColor(layer2Fields.textureColor, Color.white);
						}
					}
				}
				for (int i = 0; i < m_PoseRenderingCustomPassObjects.Length; i++)
				{
					m_PoseRenderingCustomPassObjects[i].SetActive(value: false);
				}
				for (int j = 0; j < m_RopaRenderingCustomPassObjects.Length; j++)
				{
					m_RopaRenderingCustomPassObjects[j].SetActive(value: false);
				}
				m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_makeoverPortraitLayerMask;
				msg = "Save Makeover mode has been activated.";
				instance.Show("Phone.SaveMakeover");
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(m_mode.ToString());
			}
			if (!mute)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Phone Camera", msg, 1f, waitInFront: false);
			}
			static void CloneMats(SkinnedMeshRenderer skinnedMeshRenderer3, SkinnedMeshRenderer original)
			{
				skinnedMeshRenderer3.sharedMaterials.ForEach(delegate(Material m)
				{
					UnityEngine.Object.Destroy(m);
				});
				Material[] sharedMaterials = original.sharedMaterials;
				Material[] array = new Material[sharedMaterials.Length];
				for (int num7 = 0; num7 < array.Length; num7++)
				{
					Material material7 = sharedMaterials[num7];
					array[num7] = UnityEngine.Object.Instantiate(sharedMaterials[num7]);
					array[num7].name = "CloneParaPortrait_" + material7.name;
				}
				skinnedMeshRenderer3.sharedMaterials = array;
			}
		}

		public static bool IsRenderingFemale(IFemaleChar character, Camera phoneCam)
		{
			if (character == null)
			{
				return false;
			}
			Bounds? bounds = null;
			for (int i = 0; i < character.skins.mainSkinsRenderers.Count; i++)
			{
				Bounds bounds2 = character.skins.mainSkinsRenderers[i].bounds;
				if (bounds.HasValue)
				{
					bounds.Value.Encapsulate(bounds2);
				}
				else
				{
					bounds = bounds2;
				}
			}
			if (!bounds.HasValue)
			{
				return false;
			}
			GeometryUtility.CalculateFrustumPlanes(phoneCam, m_TempPlanes);
			return GeometryUtility.TestPlanesAABB(m_TempPlanes, bounds.Value);
		}

		public static bool SkinInVistaAny(Vector3 camPos, HitSkinBasica skin, out HitSkinBasica skinHitted, out RaycastHit hit)
		{
			for (int i = 0; i < skin.skinColliders.Count; i++)
			{
				if (BodyPartEnumHelpler.ViendoCollider(camPos, skin.skinColliders[i], out hit))
				{
					skinHitted = skin;
					return true;
				}
			}
			skinHitted = null;
			hit = default(RaycastHit);
			return false;
		}

		public static bool SkinInVistaAny(Vector3 camPos, HitSkinBasica skin, out HitSkinBasica skinHitted, out RaycastHit hit, out Side side)
		{
			side = Side.none;
			return SkinInVistaAny(camPos, skin, out skinHitted, out hit);
		}

		public static bool SkinInVistaAny<T>(Vector3 camPos, FemaleSkins.HitSkins.ParBase<T> par, out HitSkinBasica skinHitted, out RaycastHit hit, out Side side) where T : HitSkinBasica
		{
			if (SkinInVistaAny(camPos, par.r, out skinHitted, out hit))
			{
				side = Side.R;
				return true;
			}
			if (SkinInVistaAny(camPos, par.l, out skinHitted, out hit))
			{
				side = Side.L;
				return true;
			}
			side = Side.none;
			return false;
		}

		public static bool SkinInVistaAny<Ta, Tb>(Vector3 camPos, FemaleSkins.HitSkins.Duo<Ta, Tb> par, out HitSkinBasica skinHitted, out RaycastHit hit, out Side side) where Ta : HitSkinBasica where Tb : HitSkinBasica
		{
			side = Side.none;
			if (!SkinInVistaAny(camPos, par.a, out skinHitted, out hit))
			{
				return SkinInVistaAny(camPos, par.b, out skinHitted, out hit);
			}
			return true;
		}

		private static bool ColliderInCenterFrame(Camera cam, IReadOnlyList<Collider> cols, float centralPercentage = 0.33f)
		{
			if (cols.Count == 0)
			{
				return false;
			}
			Bounds bounds = cols[0].bounds;
			for (int i = 1; i < cols.Count; i++)
			{
				bounds.Encapsulate(cols[i].bounds);
			}
			Matrix4x4 projectionMatrix = cam.projectionMatrix;
			float num = 1f / centralPercentage;
			projectionMatrix.m00 *= num;
			projectionMatrix.m11 *= num;
			GeometryUtility.CalculateFrustumPlanes(projectionMatrix * cam.worldToCameraMatrix, m_TempCenterPlanes);
			return GeometryUtility.TestPlanesAABB(m_TempCenterPlanes, bounds);
		}

		private static bool ColliderInFrame(Camera cam, Collider col)
		{
			GeometryUtility.CalculateFrustumPlanes(cam, m_TempPlanes);
			return GeometryUtility.TestPlanesAABB(m_TempPlanes, col.bounds);
		}

		private static bool ColliderInFrame(Camera cam, IReadOnlyList<Collider> cols)
		{
			if (cols.Count == 0)
			{
				return false;
			}
			Bounds bounds = cols[0].bounds;
			for (int i = 1; i < cols.Count; i++)
			{
				bounds.Encapsulate(cols[i].bounds);
			}
			GeometryUtility.CalculateFrustumPlanes(cam, m_TempPlanes);
			return GeometryUtility.TestPlanesAABB(m_TempPlanes, bounds);
		}

		private static bool ColliderInFrame(Camera cam, IReadOnlyList<Collider> cols, float centralPercentage)
		{
			if (centralPercentage >= 0.999f)
			{
				return ColliderInFrame(cam, cols);
			}
			return ColliderInCenterFrame(cam, cols, centralPercentage);
		}

		public static bool SkinInFrame(Camera cam, HitSkinBasica skin, float centralPercentage)
		{
			return ColliderInFrame(cam, skin.skinColliders, centralPercentage);
		}

		public static bool SkinInFrameAny<T>(Camera cam, FemaleSkins.HitSkins.ParBase<T> par, float centralPercentage) where T : HitSkinBasica
		{
			if (!ColliderInFrame(cam, par.r.skinColliders, centralPercentage))
			{
				return ColliderInFrame(cam, par.l.skinColliders, centralPercentage);
			}
			return true;
		}

		public static bool SkinInFrameAny<Ta, Tb>(Camera cam, FemaleSkins.HitSkins.Duo<Ta, Tb> par, float centralPercentage) where Ta : HitSkinBasica where Tb : HitSkinBasica
		{
			if (!ColliderInFrame(cam, par.a.skinColliders, centralPercentage))
			{
				return ColliderInFrame(cam, par.b.skinColliders, centralPercentage);
			}
			return true;
		}
	}
}
