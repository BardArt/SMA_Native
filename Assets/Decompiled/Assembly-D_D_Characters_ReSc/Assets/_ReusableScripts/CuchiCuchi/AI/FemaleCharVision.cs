using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.PhysicsScripts;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[RequireComponent(typeof(FemaleCapturablePorCamara))]
	public class FemaleCharVision : CustomUpdatedMonobehaviourBase, IViendoOSiendoVistoUser
	{
		[Serializable]
		public sealed class SiendoVistoPorMaleChar : SiendoVistoPorCharacter<MaleChar, FemaleCharVision>
		{
			[SerializeField]
			private float m_distanceIgnorandoAngleMod = 1.75f;

			[SerializeField]
			private float m_maxAngleMod = 0.9f;

			[SerializeField]
			private float m_maxDistanceMod = 0.4f;

			protected override float distanceIgnorandoAngleMod => m_distanceIgnorandoAngleMod;

			protected override float maxAngleMod => m_maxAngleMod;

			protected override float maxDistanceMod => m_maxDistanceMod;

			protected override bool descartarSiEstaFueraDeRango => false;

			protected override bool buscandoColliders => true;

			protected override bool buscandoTriggers => false;

			public SiendoVistoPorMaleChar(HistorialDeCollidersEnRadius historial, FemaleCharVision estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask, float precision)
				: base(historial, estimulado, PrioridadesDeObjetoEstimulado, checkMask, precision)
			{
			}

			protected override object ParceEstimulante(object estimulante)
			{
				return estimulante;
			}
		}

		[Serializable]
		public sealed class ViendoCamaraDeMaleChar : ViendoA<CamaraAtable, FemaleCharVision>
		{
			[SerializeField]
			private float m_distanceIgnorandoAngleMod = 0.6f;

			[SerializeField]
			private float m_maxAngleMod = 0.5f;

			[SerializeField]
			private float m_maxDistanceMod = 0.6f;

			protected override float distanceIgnorandoAngleMod => m_distanceIgnorandoAngleMod;

			protected override float maxAngleMod => m_maxAngleMod;

			protected override float maxDistanceMod => m_maxDistanceMod;

			protected override bool descartarSiEstaFueraDeRango => true;

			protected override bool buscandoColliders => false;

			protected override bool buscandoTriggers => true;

			public ViendoCamaraDeMaleChar(HistorialDeCollidersEnRadius historial, FemaleCharVision estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask)
				: base(historial, estimulado, PrioridadesDeObjetoEstimulado, checkMask)
			{
			}

			protected override void CargarPartesAEstimulo(CamaraAtable estimulante, EstimuloVisual estimulo)
			{
				estimulo.AddParteEstimulada(ParteDelCuerpoHumano.ojos);
			}

			protected override bool EstimulanteEsValido(CamaraAtable estimulante)
			{
				if (!Singleton<CurrentMainChar>.IsInScene || Singleton<CurrentMainChar>.instance.camara?.cameraTransform == null)
				{
					return false;
				}
				return estimulante.transform.IsChildOf(Singleton<CurrentMainChar>.instance.camara.cameraTransform);
			}

			protected override ParteDelCuerpoHumano ObtenerPartesPrincipalAEstimulo(CamaraAtable estimulante, EstimuloVisual estimulo)
			{
				return ParteDelCuerpoHumano.ojos;
			}

			protected override ParteQuePuedeEstimular GetParteEstimulante(ICharacter estimulante, EstimuloVisual estimulo)
			{
				return ParteQuePuedeEstimular.ojos;
			}

			protected override object ParceEstimulante(object estimulante)
			{
				MaleChar maleChar = estimulante as MaleChar;
				if (maleChar != null)
				{
					return maleChar.cameraAtada;
				}
				return estimulante;
			}
		}

		[Serializable]
		public sealed class ViendoSemen : ViendoA<Penis, FemaleCharVision>
		{
			[SerializeField]
			private float m_distanceIgnorandoAngleMod = 0.25f;

			[SerializeField]
			private float m_maxAngleMod = 2.2f;

			[SerializeField]
			private float m_maxDistanceMod = 0.75f;

			protected override float distanceIgnorandoAngleMod => m_distanceIgnorandoAngleMod;

			protected override float maxAngleMod => m_maxAngleMod;

			protected override float maxDistanceMod => m_maxDistanceMod;

			protected override bool descartarSiEstaFueraDeRango => true;

			protected override bool buscandoColliders => true;

			protected override bool buscandoTriggers => false;

			public ViendoSemen(HistorialDeCollidersEnRadius historial, FemaleCharVision estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask)
				: base(historial, estimulado, PrioridadesDeObjetoEstimulado, checkMask)
			{
			}

			protected override void CargarPartesAEstimulo(Penis estimulante, EstimuloVisual estimulo)
			{
				estimulo.AddParteEstimulada(ParteDelCuerpoHumano.ojos);
			}

			protected override bool EstimulanteEsValido(Penis estimulante)
			{
				return true;
			}

			protected override ParteDelCuerpoHumano ObtenerPartesPrincipalAEstimulo(Penis estimulante, EstimuloVisual estimulo)
			{
				return ParteDelCuerpoHumano.ojos;
			}

			protected override ParteQuePuedeEstimular GetParteEstimulante(ICharacter estimulante, EstimuloVisual estimulo)
			{
				return ParteQuePuedeEstimular.semen;
			}

			protected override object ParceEstimulante(object estimulante)
			{
				MaleChar maleChar = estimulante as MaleChar;
				if (maleChar != null)
				{
					return maleChar.pene;
				}
				return estimulante;
			}

			protected override Penis GetEstimulanteFromColliderInVision(Collider collider)
			{
				return collider.GetComponentInParent<SemenPunto>()?.ownerPene as Penis;
			}

			protected override Transform ObtenerTransformEstimulanteDeCollider(Penis estimulante, Collider collider)
			{
				return collider.attachedRigidbody.transform;
			}
		}

		[Serializable]
		public sealed class ViendoDedo : ViendoA<Finger, FemaleCharVision>
		{
			[SerializeField]
			private float m_distanceIgnorandoAngleMod = 1.333f;

			[SerializeField]
			private float m_maxAngleMod = 1.333f;

			[SerializeField]
			private float m_maxDistanceMod = 1f;

			protected override float distanceIgnorandoAngleMod => m_distanceIgnorandoAngleMod;

			protected override float maxAngleMod => m_maxAngleMod;

			protected override float maxDistanceMod => m_maxDistanceMod;

			protected override bool descartarSiEstaFueraDeRango => true;

			protected override bool buscandoColliders => true;

			protected override bool buscandoTriggers => false;

			public ViendoDedo(HistorialDeCollidersEnRadius historial, FemaleCharVision estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask)
				: base(historial, estimulado, PrioridadesDeObjetoEstimulado, checkMask)
			{
			}

			protected override void CargarPartesAEstimulo(Finger estimulante, EstimuloVisual estimulo)
			{
				estimulo.AddParteEstimulada(ParteDelCuerpoHumano.ojos);
			}

			protected override bool EstimulanteEsValido(Finger estimulante)
			{
				return true;
			}

			protected override ParteDelCuerpoHumano ObtenerPartesPrincipalAEstimulo(Finger estimulante, EstimuloVisual estimulo)
			{
				return ParteDelCuerpoHumano.ojos;
			}

			protected override ParteQuePuedeEstimular GetParteEstimulante(ICharacter estimulante, EstimuloVisual estimulo)
			{
				return ParteQuePuedeEstimular.dedo;
			}

			protected override object ParceEstimulante(object estimulante)
			{
				if (estimulante is IMaleCharacter maleCharacter)
				{
					return maleCharacter.dedoPeneDeCharacter;
				}
				return estimulante;
			}

			protected override Transform ObtenerTransformEstimulanteDeCollider(Finger estimulante, Collider collider)
			{
				return estimulante.punta.physicBone.transform;
			}
		}

		[Serializable]
		public sealed class ViendoPene : ViendoA<Penis, FemaleCharVision>
		{
			[SerializeField]
			private float m_distanceIgnorandoAngleMod = 1.333f;

			[SerializeField]
			private float m_maxAngleMod = 1.333f;

			[SerializeField]
			private float m_maxDistanceMod = 1f;

			protected override float distanceIgnorandoAngleMod => m_distanceIgnorandoAngleMod;

			protected override float maxAngleMod => m_maxAngleMod;

			protected override float maxDistanceMod => m_maxDistanceMod;

			protected override bool descartarSiEstaFueraDeRango => true;

			protected override bool buscandoColliders => true;

			protected override bool buscandoTriggers => false;

			public ViendoPene(HistorialDeCollidersEnRadius historial, FemaleCharVision estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask)
				: base(historial, estimulado, PrioridadesDeObjetoEstimulado, checkMask)
			{
			}

			protected override void CargarPartesAEstimulo(Penis estimulante, EstimuloVisual estimulo)
			{
				estimulo.AddParteEstimulada(ParteDelCuerpoHumano.ojos);
			}

			protected override bool EstimulanteEsValido(Penis estimulante)
			{
				return true;
			}

			protected override ParteDelCuerpoHumano ObtenerPartesPrincipalAEstimulo(Penis estimulante, EstimuloVisual estimulo)
			{
				return ParteDelCuerpoHumano.ojos;
			}

			protected override ParteQuePuedeEstimular GetParteEstimulante(ICharacter estimulante, EstimuloVisual estimulo)
			{
				return ParteQuePuedeEstimular.pene;
			}

			protected override object ParceEstimulante(object estimulante)
			{
				if (estimulante is IMaleCharacter maleCharacter)
				{
					return maleCharacter.peneDeCharacter;
				}
				return estimulante;
			}

			protected override Transform ObtenerTransformEstimulanteDeCollider(Penis estimulante, Collider collider)
			{
				int index = Mathf.RoundToInt(Mathf.Lerp(0f, estimulante.countDePartes - 1, (estimulante.currentRealErectionValue / 100f).OutPow(2f)));
				return estimulante.partesEnOrden[index].physicBone.transform;
			}
		}

		[Serializable]
		public class Configuracion
		{
			public float siendoVistaPorMainCoolDown = 0.1f;

			public float mirandoSemenCoolDown = 0.1f;

			public float mirandoPeneCoolDown = 0.2f;

			public float mirandoPeneCameraPlayer = 0.3f;

			public float maxDistance = 5f;

			public float maxDistanceIgnorandoAngulo = 0.5f;

			public float maxAngleDeVision = 55f;
		}

		public Configuracion configuracion = new Configuracion();

		[SerializeField]
		private ViendoPene m_ViendoPene;

		[SerializeField]
		private ViendoDedo m_ViendoDedo;

		[SerializeField]
		private ViendoSemen m_ViendoSemen;

		[SerializeField]
		private ViendoCamaraDeMaleChar m_ViendoCamaraDeMaleChar;

		[SerializeField]
		private SiendoVistoPorMaleChar m_SiendoVistoPorMaleChar;

		[SerializeField]
		private SiendoVistoPorMaleChar m_SiendoVistoPorMaleCharPreciso;

		private FemaleChar m_character;

		private CoroutineCapsule m_UpdateC;

		private CoolDown m_cooldownViendoSemen;

		private CoolDown m_cooldownViendoPene;

		private CoolDown m_cooldownViendoCamaraDeMaleChar;

		private CoolDown m_cooldownsiendoVista;

		private EstimuledBy[] m_recopiladoresDeDados;

		private EstimuledBy[] m_recopiladoresDeRecibidos;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		private FemaleCapturablePorCamara m_FemaleCapturablePorCamara;

		[NonSerialized]
		private int m_NoDifujarAlTiempo;

		public sealed override int updateEvent1Index => 69;

		public FemaleChar character => m_character;

		public Transform camara => m_character.cameraAtadaTransform;

		public Transform cabeza => m_character.bones.head.transform;

		public Transform ojoIzqierdo => m_character.bones.eyeL.transform;

		public Transform ojoDerecho => m_character.bones.eyeR.transform;

		public Vector3 ojoIzqierdoDireccion => m_character.bones.eyeL.currentForward;

		public Vector3 ojoIzqierdoPosicion => m_character.bones.eyeL.transform.position;

		public Vector3 ojoDerechoDireccion => m_character.bones.eyeR.currentForward;

		public Vector3 ojoDerechoPosicion => m_character.bones.eyeR.transform.position;

		public float maxDistance => configuracion.maxDistance * m_character.escala;

		public float maxDistanceIgnorandoAngulo => configuracion.maxDistanceIgnorandoAngulo * m_character.escala;

		public float maxAngleDeVision => configuracion.maxAngleDeVision;

		public ViendoPene viendoPene => m_ViendoPene;

		public ViendoDedo viendoDedo => m_ViendoDedo;

		public ViendoSemen viendoSemen => m_ViendoSemen;

		public ViendoCamaraDeMaleChar viendoCamaraDeMaleChar => m_ViendoCamaraDeMaleChar;

		public EstimuledBy[] recopiladoresDeDados => m_recopiladoresDeDados;

		public EstimuledBy[] recopiladoresDeRecibidos => m_recopiladoresDeRecibidos;

		public float scala => m_character.escala;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_cooldownViendoSemen = new CoolDown(configuracion.mirandoSemenCoolDown);
			m_cooldownViendoPene = new CoolDown(configuracion.mirandoPeneCoolDown);
			m_cooldownViendoCamaraDeMaleChar = new CoolDown(configuracion.mirandoPeneCameraPlayer);
			m_cooldownsiendoVista = new CoolDown(configuracion.siendoVistaPorMainCoolDown);
			HistorialDeCollidersEnRadius componentEnCharacter = this.GetComponentEnCharacter<HistorialDeCollidersEnRadius, FemaleChar>(out m_character);
			if (componentEnCharacter == null)
			{
				throw new ArgumentNullException("historial", "historial null reference.");
			}
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			m_FemaleCapturablePorCamara = GetComponent<FemaleCapturablePorCamara>();
			if (!m_FemaleCapturablePorCamara.isAwaken)
			{
				m_FemaleCapturablePorCamara.ManualAwake();
			}
			m_ViendoPene = new ViendoPene(componentEnCharacter, this, m_PrioridadesDeObjetoEstimulado, Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask());
			m_ViendoDedo = new ViendoDedo(componentEnCharacter, this, m_PrioridadesDeObjetoEstimulado, Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask());
			m_ViendoSemen = new ViendoSemen(componentEnCharacter, this, m_PrioridadesDeObjetoEstimulado, Singleton<ConfiguracionGeneral>.instance.layers.touchingHand.ToLayerMask());
			m_ViendoCamaraDeMaleChar = new ViendoCamaraDeMaleChar(componentEnCharacter, this, m_PrioridadesDeObjetoEstimulado, Singleton<ConfiguracionGeneral>.instance.layers.touchingHand.ToLayerMask());
			m_SiendoVistoPorMaleChar = new SiendoVistoPorMaleChar(componentEnCharacter, this, m_PrioridadesDeObjetoEstimulado, Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask() | Singleton<ConfiguracionGeneral>.instance.layers.characterController.ToLayerMask() | Singleton<ConfiguracionGeneral>.instance.layers.ragdoll.ToLayerMask(), 0.03f);
			m_SiendoVistoPorMaleCharPreciso = new SiendoVistoPorMaleChar(componentEnCharacter, this, m_PrioridadesDeObjetoEstimulado, Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask() | Singleton<ConfiguracionGeneral>.instance.layers.characterController.ToLayerMask() | Singleton<ConfiguracionGeneral>.instance.layers.ragdoll.ToLayerMask(), 0.005f);
			m_recopiladoresDeDados = new EstimuledBy[4] { m_ViendoSemen, m_ViendoPene, m_ViendoDedo, m_ViendoCamaraDeMaleChar };
			m_recopiladoresDeRecibidos = new EstimuledBy[3] { m_SiendoVistoPorMaleChar, m_SiendoVistoPorMaleCharPreciso, m_FemaleCapturablePorCamara.siendoCapturadoPorCamara };
		}

		public sealed override void OnUpdateEvent1()
		{
			if (!m_cooldownViendoSemen.isOn)
			{
				m_cooldownViendoSemen.ApplyNextRandomMod(configuracion.mirandoSemenCoolDown, 0.05f);
				m_ViendoSemen.Update_();
			}
			if (!m_cooldownViendoPene.isOn)
			{
				m_cooldownViendoPene.ApplyNextRandomMod(configuracion.mirandoPeneCoolDown, 0.05f);
				m_ViendoPene.Update_();
				m_ViendoDedo.Update_();
			}
			if (!m_cooldownViendoCamaraDeMaleChar.isOn)
			{
				m_cooldownViendoCamaraDeMaleChar.ApplyNextRandomMod(configuracion.mirandoPeneCameraPlayer, 0.05f);
				m_ViendoCamaraDeMaleChar.Update_();
			}
			if (!m_cooldownsiendoVista.isOn)
			{
				m_cooldownsiendoVista.ApplyNextRandomMod(configuracion.siendoVistaPorMainCoolDown, 0.05f);
				m_SiendoVistoPorMaleChar.Update_();
				m_SiendoVistoPorMaleCharPreciso.Update_();
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (m_NoDifujarAlTiempo == 0)
			{
				m_NoDifujarAlTiempo = 1;
				if (m_ViendoSemen != null && m_ViendoSemen.currentPedido != null)
				{
					DebugExtension.DrawCone(m_ViendoSemen.currentPedido.puntoVisual, m_ViendoSemen.currentPedido.direccionVisual * m_ViendoSemen.currentPedido.radius, Color.green, m_ViendoSemen.currentPedido.maxAngleDeVision);
					DebugExtension.DrawCircle(m_ViendoSemen.currentPedido.puntoVisual, Vector3.up, Color.green, m_ViendoSemen.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(m_ViendoSemen.currentPedido.puntoVisual, Vector3.right, Color.green, m_ViendoSemen.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(m_ViendoSemen.currentPedido.puntoVisual, Vector3.forward, Color.green, m_ViendoSemen.currentPedido.radiusIgnorandoCono);
					return;
				}
			}
			if (m_NoDifujarAlTiempo == 0)
			{
				m_NoDifujarAlTiempo = 1;
				if (m_ViendoPene != null && m_ViendoPene.currentPedido != null)
				{
					DebugExtension.DrawCone(m_ViendoPene.currentPedido.puntoVisual, m_ViendoPene.currentPedido.direccionVisual * m_ViendoPene.currentPedido.radius, Color.grey, m_ViendoPene.currentPedido.maxAngleDeVision);
					DebugExtension.DrawCircle(m_ViendoPene.currentPedido.puntoVisual, Vector3.up, Color.grey, m_ViendoPene.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(m_ViendoPene.currentPedido.puntoVisual, Vector3.right, Color.grey, m_ViendoPene.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(m_ViendoPene.currentPedido.puntoVisual, Vector3.forward, Color.grey, m_ViendoPene.currentPedido.radiusIgnorandoCono);
					return;
				}
			}
			if (m_NoDifujarAlTiempo == 1)
			{
				m_NoDifujarAlTiempo = 2;
				if (m_ViendoCamaraDeMaleChar != null && m_ViendoCamaraDeMaleChar.currentPedido != null)
				{
					DebugExtension.DrawCone(m_ViendoCamaraDeMaleChar.currentPedido.puntoVisual, m_ViendoCamaraDeMaleChar.currentPedido.direccionVisual * m_ViendoCamaraDeMaleChar.currentPedido.radius, Color.cyan, m_ViendoCamaraDeMaleChar.currentPedido.maxAngleDeVision);
					DebugExtension.DrawCircle(m_ViendoCamaraDeMaleChar.currentPedido.puntoVisual, Vector3.up, Color.cyan, m_ViendoCamaraDeMaleChar.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(m_ViendoCamaraDeMaleChar.currentPedido.puntoVisual, Vector3.right, Color.cyan, m_ViendoCamaraDeMaleChar.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(m_ViendoCamaraDeMaleChar.currentPedido.puntoVisual, Vector3.forward, Color.cyan, m_ViendoCamaraDeMaleChar.currentPedido.radiusIgnorandoCono);
					return;
				}
			}
			if (m_NoDifujarAlTiempo == 2)
			{
				m_NoDifujarAlTiempo = 3;
				SiendoVistoPorMaleChar siendoVistoPorMaleChar = m_SiendoVistoPorMaleChar;
				if (siendoVistoPorMaleChar != null && siendoVistoPorMaleChar.currentPedido != null)
				{
					DebugExtension.DrawCone(siendoVistoPorMaleChar.currentPedido.puntoVisual, siendoVistoPorMaleChar.currentPedido.direccionVisual * siendoVistoPorMaleChar.currentPedido.radius, Color.magenta, siendoVistoPorMaleChar.currentPedido.maxAngleDeVision);
					DebugExtension.DrawCircle(siendoVistoPorMaleChar.currentPedido.puntoVisual, Vector3.up, Color.magenta, siendoVistoPorMaleChar.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(siendoVistoPorMaleChar.currentPedido.puntoVisual, Vector3.right, Color.magenta, siendoVistoPorMaleChar.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(siendoVistoPorMaleChar.currentPedido.puntoVisual, Vector3.forward, Color.magenta, siendoVistoPorMaleChar.currentPedido.radiusIgnorandoCono);
					return;
				}
			}
			if (m_NoDifujarAlTiempo == 3)
			{
				m_NoDifujarAlTiempo = 0;
				SiendoVistoPorMaleChar siendoVistoPorMaleCharPreciso = m_SiendoVistoPorMaleCharPreciso;
				if (siendoVistoPorMaleCharPreciso != null && siendoVistoPorMaleCharPreciso.currentPedido != null)
				{
					DebugExtension.DrawCone(siendoVistoPorMaleCharPreciso.currentPedido.puntoVisual, siendoVistoPorMaleCharPreciso.currentPedido.direccionVisual * siendoVistoPorMaleCharPreciso.currentPedido.radius, Color.yellow, siendoVistoPorMaleCharPreciso.currentPedido.maxAngleDeVision);
					DebugExtension.DrawCircle(siendoVistoPorMaleCharPreciso.currentPedido.puntoVisual, Vector3.up, Color.yellow, siendoVistoPorMaleCharPreciso.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(siendoVistoPorMaleCharPreciso.currentPedido.puntoVisual, Vector3.right, Color.yellow, siendoVistoPorMaleCharPreciso.currentPedido.radiusIgnorandoCono);
					DebugExtension.DrawCircle(siendoVistoPorMaleCharPreciso.currentPedido.puntoVisual, Vector3.forward, Color.yellow, siendoVistoPorMaleCharPreciso.currentPedido.radiusIgnorandoCono);
				}
			}
		}
	}
}
