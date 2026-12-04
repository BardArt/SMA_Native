using System;
using System.Collections;
using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Camaras;
using Assets.TValle.BeachGirl.Runtime.XRays.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.XRays
{
	public class XRaysParaFemaleCharacter : AplicableCustomMonobehaviour
	{
		public enum Estado
		{
			off,
			noPudoOff,
			[Obsolete("", true)]
			blokeadoOn,
			on
		}

		public enum EstadoPelvis
		{
			off,
			noPudoOff,
			vagina,
			anus,
			vaginaAndAnus
		}

		public bool forceHidePelvis;

		public bool forceHideBoca;

		public bool canShowPelvis = true;

		public bool canShowBoca = true;

		public bool pelvisIsBlocked;

		public bool bocaIsBlocked;

		[SerializeField]
		private ModificableDeBool m_canShowPelvisAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificableDeBool m_canShowBocaAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[Obsolete("", true)]
		[SerializeField]
		private ModificableDeBool m_pelvisIsBlockedOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[Obsolete("", true)]
		[SerializeField]
		private ModificableDeBool m_bocaIsBlockedOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		private ICharacter m_ICharacter;

		private XRayPelvisCamera m_XRayPelvisCamera;

		private XRayBocaCamera m_XRayBocaCamera;

		private Transform m_pelvis;

		private Transform m_facialBone;

		private Transform m_bocaEntrada;

		[ReadOnlyUI]
		[SerializeField]
		private EstadoPelvis m_pelvisEstado;

		[ReadOnlyUI]
		[SerializeField]
		private Estado m_bocaEstado;

		private CoroutineCapsule m_checkBlockeo;

		public ModificableDeBool canShowPelvisAND => m_canShowPelvisAND;

		public ModificableDeBool canShowBocaAND => m_canShowBocaAND;

		[Obsolete("", true)]
		public ModificableDeBool pelvisIsBlockedOR => m_pelvisIsBlockedOR;

		[Obsolete("", true)]
		public ModificableDeBool bocaIsBlockedOR => m_bocaIsBlockedOR;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_checkBlockeo = new CoroutineCapsule(CheckBlokeoRutine(), this, new CoroutineCapsuleConfig
			{
				autoStart = true,
				autoRestart = true
			});
			m_ICharacter = this.GetComponentEnRoot<ICharacter>();
			if (m_ICharacter == null)
			{
				throw new ArgumentNullException("m_AnimatorCharacter", "m_AnimatorCharacter null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_pelvis = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.Pelvis, m_ICharacter.bodyAnimator);
			m_facialBone = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.FacialBone, m_ICharacter.bodyAnimator);
			m_bocaEntrada = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabiosEntrada, m_ICharacter.bodyAnimator);
			if (m_pelvis == null)
			{
				throw new ArgumentNullException("m_pelvis", "m_pelvis null reference.");
			}
			if (m_facialBone == null)
			{
				throw new ArgumentNullException("m_facialBone", "m_facialBone null reference.");
			}
			if (m_bocaEntrada == null)
			{
				throw new ArgumentNullException("m_bocaEntrada", "m_bocaEntrada null reference.");
			}
			UpdatePelvis();
			UpdateBoca();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_XRayPelvisCamera != null)
			{
				UnityEngine.Object.Destroy(m_XRayPelvisCamera.gameObject);
			}
			if (m_XRayBocaCamera != null)
			{
				UnityEngine.Object.Destroy(m_XRayBocaCamera.gameObject);
			}
		}

		private IEnumerator CheckBlokeoRutine()
		{
			yield return new WaitForSeconds(UnityEngine.Random.value);
			WaitForSeconds w = new WaitForSeconds(1f);
			while (true)
			{
				if (m_pelvisEstado != EstadoPelvis.noPudoOff && m_pelvisEstado != EstadoPelvis.off && (!m_canShowPelvisAND.And(canShowPelvis) || forceHidePelvis))
				{
					m_pelvisEstado = EstadoPelvis.noPudoOff;
					UpdatePelvis();
				}
				if (m_bocaEstado != Estado.noPudoOff && m_bocaEstado != Estado.off && (!m_canShowBocaAND.And(canShowBoca) || forceHideBoca))
				{
					m_bocaEstado = Estado.noPudoOff;
					UpdateBoca();
				}
				yield return w;
			}
		}

		public void UpdatePelvis()
		{
			if (!InstantiatedSingleton<MainInternalsXRayCamera>.IsInScene)
			{
				return;
			}
			XRayPelvisUI xRayPelvisUI = Singleton<XRaysReferences>.instance.xRayPelvisUI;
			MainInternalsXRayCamera instance = InstantiatedSingleton<MainInternalsXRayCamera>.instance;
			switch (m_pelvisEstado)
			{
			case EstadoPelvis.off:
			case EstadoPelvis.noPudoOff:
				instance.gameObject.SetActive(value: false);
				if (m_XRayPelvisCamera != null)
				{
					m_XRayPelvisCamera.enabled = false;
				}
				if (xRayPelvisUI.blockedImage.enabled)
				{
					xRayPelvisUI.blockedImage.enabled = false;
				}
				if (xRayPelvisUI.xRayImage.enabled)
				{
					xRayPelvisUI.xRayImage.enabled = false;
				}
				break;
			case EstadoPelvis.vagina:
				instance.gameObject.SetActive(value: true);
				instance.OnlyVag();
				if (m_XRayPelvisCamera == null)
				{
					GameObject some2 = UnityEngine.Object.Instantiate(Singleton<XRaysReferences>.instance.pelvisCameraPrefab, base.transform);
					m_XRayPelvisCamera = some2.GetComponentNotNull<XRayPelvisCamera>();
					m_XRayPelvisCamera.gameObject.SetActive(value: true);
					m_XRayPelvisCamera.target = m_pelvis;
				}
				if (!m_XRayPelvisCamera.enabled)
				{
					m_XRayPelvisCamera.enabled = true;
				}
				if (xRayPelvisUI.blockedImage.enabled)
				{
					xRayPelvisUI.blockedImage.enabled = false;
				}
				if (!xRayPelvisUI.xRayImage.enabled)
				{
					xRayPelvisUI.xRayImage.enabled = true;
				}
				break;
			case EstadoPelvis.anus:
				instance.gameObject.SetActive(value: true);
				instance.OnlyAnus();
				if (m_XRayPelvisCamera == null)
				{
					GameObject some3 = UnityEngine.Object.Instantiate(Singleton<XRaysReferences>.instance.pelvisCameraPrefab, base.transform);
					m_XRayPelvisCamera = some3.GetComponentNotNull<XRayPelvisCamera>();
					m_XRayPelvisCamera.gameObject.SetActive(value: true);
					m_XRayPelvisCamera.target = m_pelvis;
				}
				if (!m_XRayPelvisCamera.enabled)
				{
					m_XRayPelvisCamera.enabled = true;
				}
				if (xRayPelvisUI.blockedImage.enabled)
				{
					xRayPelvisUI.blockedImage.enabled = false;
				}
				if (!xRayPelvisUI.xRayImage.enabled)
				{
					xRayPelvisUI.xRayImage.enabled = true;
				}
				break;
			case EstadoPelvis.vaginaAndAnus:
				instance.gameObject.SetActive(value: true);
				instance.All();
				if (m_XRayPelvisCamera == null)
				{
					GameObject some = UnityEngine.Object.Instantiate(Singleton<XRaysReferences>.instance.pelvisCameraPrefab, base.transform);
					m_XRayPelvisCamera = some.GetComponentNotNull<XRayPelvisCamera>();
					m_XRayPelvisCamera.gameObject.SetActive(value: true);
					m_XRayPelvisCamera.target = m_pelvis;
				}
				if (!m_XRayPelvisCamera.enabled)
				{
					m_XRayPelvisCamera.enabled = true;
				}
				if (xRayPelvisUI.blockedImage.enabled)
				{
					xRayPelvisUI.blockedImage.enabled = false;
				}
				if (!xRayPelvisUI.xRayImage.enabled)
				{
					xRayPelvisUI.xRayImage.enabled = true;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_pelvisEstado.ToString());
			}
		}

		public void UpdateBoca()
		{
			XRayBocaUI xRayBocaUI = Singleton<XRaysReferences>.instance.xRayBocaUI;
			switch (m_bocaEstado)
			{
			case Estado.off:
			case Estado.noPudoOff:
				if (m_XRayBocaCamera != null)
				{
					m_XRayBocaCamera.enabled = false;
				}
				if (xRayBocaUI.blockedImage.enabled)
				{
					xRayBocaUI.blockedImage.enabled = false;
				}
				if (xRayBocaUI.xRayImage.enabled)
				{
					xRayBocaUI.xRayImage.enabled = false;
				}
				break;
			case Estado.on:
				if (m_XRayBocaCamera == null)
				{
					GameObject some = UnityEngine.Object.Instantiate(Singleton<XRaysReferences>.instance.bocaCameraPrefab, base.transform);
					m_XRayBocaCamera = some.GetComponentNotNull<XRayBocaCamera>();
					m_XRayBocaCamera.gameObject.SetActive(value: true);
					m_XRayBocaCamera.target = m_facialBone;
					m_XRayBocaCamera.bocaEntrada = m_bocaEntrada;
				}
				if (!m_XRayBocaCamera.enabled)
				{
					m_XRayBocaCamera.enabled = true;
				}
				if (xRayBocaUI.blockedImage.enabled)
				{
					xRayBocaUI.blockedImage.enabled = false;
				}
				if (!xRayBocaUI.xRayImage.enabled)
				{
					xRayBocaUI.xRayImage.enabled = true;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_bocaEstado.ToString());
			}
		}

		public void ChangePelvis(bool show, int hole)
		{
			if (!base.isStared)
			{
				throw new InvalidOperationException();
			}
			try
			{
				if (!show)
				{
					m_pelvisEstado = EstadoPelvis.off;
					return;
				}
				if (!show || !m_canShowPelvisAND.And(canShowPelvis) || forceHidePelvis)
				{
					m_pelvisEstado = EstadoPelvis.noPudoOff;
					return;
				}
				switch (hole)
				{
				case 0:
					m_pelvisEstado = EstadoPelvis.vagina;
					break;
				case 1:
					m_pelvisEstado = EstadoPelvis.anus;
					break;
				case 2:
					m_pelvisEstado = EstadoPelvis.vaginaAndAnus;
					break;
				default:
					throw new ArgumentOutOfRangeException(hole.ToString());
				}
			}
			finally
			{
				UpdatePelvis();
			}
		}

		public void ChangeBoca(bool show)
		{
			if (!base.isStared)
			{
				throw new InvalidOperationException();
			}
			if (!base.isStared)
			{
				throw new InvalidOperationException();
			}
			try
			{
				if (!show)
				{
					m_bocaEstado = Estado.off;
				}
				else if (!show || !m_canShowBocaAND.And(canShowBoca) || forceHideBoca)
				{
					m_bocaEstado = Estado.noPudoOff;
				}
				else
				{
					m_bocaEstado = Estado.on;
				}
			}
			finally
			{
				UpdateBoca();
			}
		}

		public void TogglePelvis()
		{
			bool show;
			int hole;
			switch (m_pelvisEstado)
			{
			case EstadoPelvis.off:
			case EstadoPelvis.noPudoOff:
				show = true;
				hole = 0;
				break;
			case EstadoPelvis.vagina:
				show = true;
				hole = 1;
				break;
			case EstadoPelvis.anus:
				show = true;
				hole = 2;
				break;
			case EstadoPelvis.vaginaAndAnus:
				show = false;
				hole = -1;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_pelvisEstado.ToString());
			}
			ChangePelvis(show, hole);
		}

		public void ToggleBoca()
		{
			bool flag;
			switch (m_bocaEstado)
			{
			case Estado.off:
			case Estado.noPudoOff:
				flag = false;
				break;
			case Estado.on:
				flag = true;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_bocaEstado.ToString());
			}
			ChangeBoca(!flag);
		}

		protected override void OnAplicar2()
		{
			TogglePelvis();
		}

		protected override void OnAplicar3()
		{
			ToggleBoca();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Toggle Pelvis"
			};
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Toggle Boca"
			};
		}
	}
}
