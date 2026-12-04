using System;
using System.Collections.Generic;
using System.Text;
using Assets.Base.Behaviours.Runtime.Cameras;
using Assets.Base.RootMotion.BeachGirl.Interacciones;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI.Modales.Globales;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores
{
	[RequireComponent(typeof(CamaraFotograficaDeCharacter))]
	[RequireComponent(typeof(CameraRendingTextureTakeAPhoto))]
	public sealed class MaleCameraUserController : CustomUpdatedMonobehaviourBase
	{
		[Obsolete("", true)]
		public enum Mode
		{
			modelingShoot,
			ropaPortrait
		}

		[Obsolete("", true)]
		public bool ropaPortraitEnabled = true;

		[Obsolete("", true)]
		[SerializeField]
		private LayerMask m_ropaPortraitLayerMask;

		[Obsolete("", true)]
		public Mode mode;

		[Obsolete("", true)]
		[SerializeField]
		private List<GameObject> m_clonesDeRopa = new List<GameObject>();

		[Obsolete("", true)]
		[SerializeField]
		private GameObject[] m_RopaRenderingCustomPassObjects;

		public bool modelingShootEnabled = true;

		private CameraRendingTextureTakeAPhoto m_CameraRendingTextureTakeAPhoto;

		private CamaraFotograficaDeCharacter m_CamaraFotograficaDeCharacter;

		[SerializeField]
		private LayerMask m_femalePortraitLayerMask;

		[SerializeField]
		private Texture2D m_lastTaken;

		private CoolDown m_coolDown = new CoolDown(0.666f);

		public float maxAngleToCapture = 20f;

		private static HashSet<int> m_ignorarTEMP = new HashSet<int>();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CameraRendingTextureTakeAPhoto = GetComponent<CameraRendingTextureTakeAPhoto>();
			if (!m_CameraRendingTextureTakeAPhoto.isAwaken)
			{
				m_CameraRendingTextureTakeAPhoto.ManualAwake();
			}
			m_CamaraFotograficaDeCharacter = GetComponent<CamaraFotograficaDeCharacter>();
			if (!m_CamaraFotograficaDeCharacter.isAwaken)
			{
				m_CamaraFotograficaDeCharacter.ManualAwake();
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
			m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_femalePortraitLayerMask;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
		}

		public override void OnUpdateEvent1()
		{
			if (!modelingShootEnabled || m_coolDown.isOn || !Singleton<PlayerInputProxy>.instance.fire1.clickedUp)
			{
				return;
			}
			try
			{
				m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_femalePortraitLayerMask;
				TakeModelingPhootoShoot();
			}
			finally
			{
				m_coolDown.Apply();
			}
		}

		private void TakeModelingPhootoShoot()
		{
			try
			{
				Character character = TargetChar.instance?.character;
				IFemaleChar femaleChar = character as IFemaleChar;
				FemaleCapturablePorCamara femaleCapturablePorCamara = femaleChar?.self?.GetComponentEnRoot<FemaleCapturablePorCamara>();
				if (femaleCapturablePorCamara == null)
				{
					return;
				}
				if ((bool)m_lastTaken)
				{
					UnityEngine.Object.Destroy(m_lastTaken);
				}
				m_lastTaken = null;
				if (!MalePhoneUserController.IsRenderingFemale(femaleChar, m_CameraRendingTextureTakeAPhoto.Camara) || !m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken, dummy: true))
				{
					return;
				}
				Camera camara = m_CameraRendingTextureTakeAPhoto.Camara;
				Transform transform = camara.transform;
				Vector3 position = transform.position;
				FemaleSkins femaleSkins = femaleChar.skins as FemaleSkins;
				if (femaleSkins != null && m_CamaraFotograficaDeCharacter?.inmediateOwner != null)
				{
					femaleSkins.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>()?.ObtenerFirstEjecutandosePrimaria()?.instancia?.GetComponentInChildren<PoseQueExponePartes>();
					IRopaManager componentEnRoot = femaleSkins.GetComponentEnRoot<IRopaManager>();
					bool flag = true;
					bool flag2 = true;
					bool flag3 = true;
					bool flag4 = !componentEnRoot.Cubriendo(RopaCubre.labios);
					bool flag5 = !componentEnRoot.Cubriendo(RopaCubre.pezones);
					bool flag6 = !componentEnRoot.Cubriendo(RopaCubre.ano);
					bool flag7 = !componentEnRoot.Cubriendo(RopaCubre.labiosVaginales);
					bool flag8 = !componentEnRoot.Cubriendo(RopaCubre.vaginaHole);
					if (!flag)
					{
						m_ignorarTEMP.Add(22);
					}
					if (!flag2)
					{
						m_ignorarTEMP.Add(26);
					}
					if (!flag3)
					{
						m_ignorarTEMP.Add(29);
					}
					if (!flag4)
					{
						m_ignorarTEMP.Add(8);
					}
					if (!flag5)
					{
						m_ignorarTEMP.Add(23);
					}
					if (!flag6)
					{
						m_ignorarTEMP.Add(31);
					}
					if (!flag7)
					{
						m_ignorarTEMP.Add(28);
					}
					if (!flag8)
					{
						m_ignorarTEMP.Add(32);
					}
					bool flag9 = flag4 && MalePhoneUserController.SkinInFrame(camara, femaleSkins.hitSkins.partes.labios, 0.25f);
					bool flag10 = flag && (MalePhoneUserController.SkinInFrameAny(camara, femaleSkins.hitSkins.partes.senos000, 0.25f) || MalePhoneUserController.SkinInFrameAny(camara, femaleSkins.hitSkins.partes.senos001, 0.25f));
					bool flag11 = flag5 && MalePhoneUserController.SkinInFrameAny(camara, femaleSkins.hitSkins.partes.senos002, 0.25f);
					bool num = flag2 && (MalePhoneUserController.SkinInFrameAny(camara, femaleSkins.hitSkins.partes.nalgas, 0.25f) || MalePhoneUserController.SkinInFrameAny(camara, femaleSkins.hitSkins.partes.nalgaAperturas, 0.25f));
					bool flag12 = flag6 && MalePhoneUserController.SkinInFrame(camara, femaleSkins.hitSkins.partes.anusParedes, 0.25f);
					bool flag13 = flag3 && MalePhoneUserController.SkinInFrameAny(camara, femaleSkins.hitSkins.partes.clitoris, 0.25f);
					bool flag14 = flag7 && (MalePhoneUserController.SkinInFrameAny(camara, femaleSkins.hitSkins.partes.labiosVaginales, 0.25f) || MalePhoneUserController.SkinInFrame(camara, femaleSkins.hitSkins.partes.labioVaginaleBack, 0.25f));
					bool flag15 = flag8 && MalePhoneUserController.SkinInFrame(camara, femaleSkins.hitSkins.partes.vagParedes, 0.25f);
					HitSkinBasica skinHitted = null;
					RaycastHit hit = default(RaycastHit);
					HitSkinBasica skinHitted2 = null;
					RaycastHit hit2 = default(RaycastHit);
					HitSkinBasica skinHitted3 = null;
					RaycastHit hit3 = default(RaycastHit);
					HitSkinBasica skinHitted4 = null;
					RaycastHit hit4 = default(RaycastHit);
					HitSkinBasica skinHitted5 = null;
					RaycastHit hit5 = default(RaycastHit);
					HitSkinBasica skinHitted6 = null;
					RaycastHit hit6 = default(RaycastHit);
					HitSkinBasica skinHitted7 = null;
					RaycastHit hit7 = default(RaycastHit);
					HitSkinBasica skinHitted8 = null;
					RaycastHit hit8 = default(RaycastHit);
					Side side = Side.none;
					Side side2 = Side.none;
					Side side3 = Side.none;
					Side side4 = Side.none;
					Side side5 = Side.none;
					Side side6 = Side.none;
					Side side7 = Side.none;
					Side side8 = Side.none;
					flag9 = flag9 && MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.labios, out skinHitted, out hit, out side);
					flag10 = flag10 && (MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.senos000, out skinHitted2, out hit2, out side2) || MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.senos001, out skinHitted2, out hit2, out side2));
					flag11 = flag11 && MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.senos002, out skinHitted3, out hit3, out side3);
					bool num2 = num && (MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.nalgas, out skinHitted4, out hit4, out side4) || MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.nalgaAperturas, out skinHitted4, out hit4, out side4));
					flag12 = flag12 && MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.anusParedes, out skinHitted5, out hit5, out side5);
					flag13 = flag13 && MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.clitoris, out skinHitted6, out hit6, out side6);
					flag14 = flag14 && (MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.labiosVaginales, out skinHitted7, out hit7, out side7) || MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.labioVaginaleBack, out skinHitted7, out hit7, out side7));
					flag15 = flag15 && MalePhoneUserController.SkinInVistaAny(position, femaleSkins.hitSkins.partes.vagParedes, out skinHitted8, out hit8, out side8);
					Vector3 forward = transform.forward;
					flag9 = flag9 && Vector3.Angle(forward, hit.point - position) <= maxAngleToCapture;
					flag10 = flag10 && Vector3.Angle(forward, hit2.point - position) <= maxAngleToCapture;
					flag11 = flag11 && Vector3.Angle(forward, hit3.point - position) <= maxAngleToCapture;
					bool num3 = num2 && Vector3.Angle(forward, hit4.point - position) <= maxAngleToCapture;
					flag12 = flag12 && Vector3.Angle(forward, hit5.point - position) <= maxAngleToCapture;
					flag13 = flag13 && Vector3.Angle(forward, hit6.point - position) <= maxAngleToCapture;
					flag14 = flag14 && Vector3.Angle(forward, hit7.point - position) <= maxAngleToCapture;
					flag15 = flag15 && Vector3.Angle(forward, hit8.point - position) <= maxAngleToCapture;
					HashSet<int> hashSet = new HashSet<int>();
					if (flag12)
					{
						hashSet.Add(31);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.ano, side5, skinHitted5, hit5, m_CamaraFotograficaDeCharacter);
					}
					if (flag15)
					{
						hashSet.Add(32);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.vag, side8, skinHitted8, hit8, m_CamaraFotograficaDeCharacter);
					}
					if (flag14)
					{
						hashSet.Add(28);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.labiosVaginales, side7, skinHitted7, hit7, m_CamaraFotograficaDeCharacter);
					}
					if (flag13)
					{
						hashSet.Add(29);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.clitoris, side6, skinHitted6, hit6, m_CamaraFotograficaDeCharacter);
					}
					if (flag11)
					{
						hashSet.Add(23);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.pezones, side3, skinHitted3, hit3, m_CamaraFotograficaDeCharacter);
					}
					if (num3)
					{
						hashSet.Add(26);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.nalgas, side4, skinHitted4, hit4, m_CamaraFotograficaDeCharacter);
					}
					if (flag10)
					{
						hashSet.Add(22);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.senos, side2, skinHitted2, hit2, m_CamaraFotograficaDeCharacter);
					}
					if (flag9)
					{
						hashSet.Add(8);
						femaleCapturablePorCamara.CamaraCapturoParte(ParteDelCuerpoHumano.labios, side, skinHitted, hit, m_CamaraFotograficaDeCharacter);
					}
					if (BodyPartEnumHelpler.ViendoParteDelCuerpo(position, transform.forward, 10f, out var siendoObservado, out var hit9, out var parte, out var side9, character.escala, 0.01f) && !m_ignorarTEMP.Contains((int)parte) && hashSet.Add((int)parte))
					{
						femaleCapturablePorCamara.CamaraCapturoParte(parte, side9, siendoObservado, hit9, m_CamaraFotograficaDeCharacter);
					}
				}
			}
			finally
			{
				m_ignorarTEMP.Clear();
			}
		}

		[Obsolete("", true)]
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
			if (MalePhoneUserController.IsRenderingFemale(femaleChar, m_CameraRendingTextureTakeAPhoto.Camara) && m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken) && componentInChildren != null)
			{
				ConjuntoDeRopa conjuntoDeRopaActual = componentInChildren.GenerarConjuntoDePiezasConEstadoActual<ConjuntoDeRopa>();
				conjuntoDeRopaActual.serialVersionPiezas = (conjuntoDeRopaActual.serialVersionMateriales = 2);
				SavingPortraitDialog panel = Singleton<ModalWindow>.instance.MostrarSavingPortraitDialogWide();
				panel.nameDeCosaGuardando = "outfit";
				panel.inputField.text = "Outfit " + DateTime.Now.ToString("yyyy M dd HH mm ss");
				panel.portrait.texture = m_lastTaken;
				panel.aceptar.onClick.AddListener(delegate
				{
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
					Singleton<ModalWindow>.instance.Clear(panel);
				});
			}
		}

		[Obsolete("", true)]
		private void ChangeMode(Mode targetMode)
		{
			if (modelingShootEnabled || ropaPortraitEnabled)
			{
				if (!modelingShootEnabled)
				{
					targetMode = Mode.ropaPortrait;
				}
				if (!ropaPortraitEnabled)
				{
					targetMode = Mode.modelingShoot;
				}
				switch (targetMode)
				{
				case Mode.modelingShoot:
					mode = Mode.modelingShoot;
					OnModeChanged();
					break;
				case Mode.ropaPortrait:
					mode = Mode.ropaPortrait;
					OnModeChanged();
					break;
				default:
					throw new ArgumentOutOfRangeException(targetMode.ToString());
				}
			}
		}

		[Obsolete("", true)]
		private void OnModeChanged()
		{
			DisableRopaOnTop();
			switch (mode)
			{
			case Mode.modelingShoot:
			{
				for (int k = 0; k < m_RopaRenderingCustomPassObjects.Length; k++)
				{
					m_RopaRenderingCustomPassObjects[k].SetActive(value: false);
				}
				m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_femalePortraitLayerMask;
				break;
			}
			case Mode.ropaPortrait:
			{
				IFemaleChar obj = TargetChar.instance?.character as IFemaleChar;
				Animator animator = obj.self?.bodyAnimator;
				ArmatureSkinsClasificada armatureSkinsClasificada = obj.self?.GetComponentEnRoot<ArmatureSkinsClasificada>();
				if (obj != null && animator != null && armatureSkinsClasificada?.skinPartes != null)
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
							copyOf.materials = piezaDeRopaBase.skinnedMeshRenderer.sharedMaterials;
							copyOf.shadowCastingMode = ShadowCastingMode.Off;
						}
					}
				}
				for (int j = 0; j < m_RopaRenderingCustomPassObjects.Length; j++)
				{
					m_RopaRenderingCustomPassObjects[j].SetActive(value: true);
				}
				m_CameraRendingTextureTakeAPhoto.Camara.cullingMask = m_ropaPortraitLayerMask;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(mode.ToString());
			}
		}

		[Obsolete("", true)]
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
	}
}
