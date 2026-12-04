using System;
using System.Collections;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;
using com.ootii.Actors;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public abstract class MovementLimitSegunHoleFondoBase : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float forceMod = 0.001f;

			public float maxforceMag = 0.02f;

			[Range(0f, 1f)]
			public float applyForcesAfterPenW = 0.2f;

			public float sensibilidadMin = 0.1f;

			public float sensibilidadMinGrabingDick = 0.1f;

			public float penWInPowerToForce = 3f;

			public float penWOutPowerToInputs = 1f;

			public float onStillMod = 0.2f;

			public float forceToDeuda = -0.1f;

			public float deudaRestoreSpeed = 0.2f;
		}

		[Serializable]
		public class ConfigInverted
		{
			public float minForceModWhenNoAceptacionV2 = 0.666f;

			public float forceModV2 = 0.00025f;

			public float maxforceMagV2 = 0.0025f;

			[Range(0f, 1f)]
			public float applyForcesAfterPenW = 0.75f;

			[Range(0f, 1f)]
			public float applyForcesBeforePenW = 1f;

			public float sensibilidadMin = 0.1f;

			public float sensibilidadMinGrabingDick = 0.9f;

			public float penWInPowerToForce = 6f;

			public float penWOutPowerToInputs = 3f;

			public float onStillMod = 0.2f;

			public float forceToDeuda = 3f;

			public float deudaRestoreSpeed = 0.333f;
		}

		[Serializable]
		public class ConfigPenisStress
		{
			public float maxforceMagV2 = 0.0025f;

			public float stressToStart = 0.975f;

			public float stressToMax = 0.8f;
		}

		public bool debugDraw;

		[Range(0f, 1f)]
		public float weight = 1f;

		public bool usarFuerzasInvertidas;

		public Config config = new Config();

		public ConfigInverted configInverted = new ConfigInverted();

		public ConfigPenisStress configPenisStress = new ConfigPenisStress();

		protected Penetrador m_Penetrador;

		private IFemaleCharacterIdleable m_holeOwner;

		protected IHole m_hole;

		protected HolePointsDataCollector holePointsDataCollector;

		[ReadOnlyUI]
		[SerializeField]
		protected HoleFondoHitSkin m_fondo;

		[ReadOnlyUI]
		[SerializeField]
		protected HoleAnchuraHitSkin m_ancho;

		[ReadOnlyUI]
		[SerializeField]
		protected HoleEntradaHitSkin m_entrada;

		[ReadOnlyUI]
		[SerializeField]
		protected bool m_peneAdentro;

		[SerializeField]
		protected Vector3 m_forceAcumulada;

		[SerializeField]
		protected Vector3 m_forceAcumuladaInvertida;

		[SerializeField]
		protected Vector3 m_deudaAcumulada;

		[SerializeField]
		protected Vector3 m_deudaAcumuladaInvertida;

		private ICharacterController m_mainController;

		public bool peneAdentro => m_peneAdentro;

		public HoleFondoHitSkin fondo => m_fondo;

		public HoleAnchuraHitSkin ancho => m_ancho;

		public HoleEntradaHitSkin entrada => m_entrada;

		public IHole hole => m_hole;

		public IFemaleCharacterIdleable holeOwner => m_holeOwner;

		protected abstract bool isMoving { get; }

		protected abstract float acumulandoForceMod { get; }

		protected abstract float acumulandoForceModPorAceptacion { get; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_mainController = this.GetComponentEnRoot<ICharacterController>();
			if (m_mainController == null)
			{
				throw new ArgumentNullException("m_mainController", "m_mainController null reference.");
			}
			SetYieldStart();
		}

		protected abstract Penetrador TryGetPenetrator();

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_Penetrador == null)
			{
				m_Penetrador = TryGetPenetrator();
				yield return null;
			}
			m_Penetrador.peneEnteredInHole += M_pene_peneEnteredInHole;
			m_Penetrador.peneExitedInHole += M_pene_peneExitedInHole;
			m_Penetrador.onUpdated += M_Penetrador_onUpdated;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_Penetrador)
			{
				m_Penetrador.peneEnteredInHole -= M_pene_peneEnteredInHole;
				m_Penetrador.peneExitedInHole -= M_pene_peneExitedInHole;
				m_Penetrador.onUpdated -= M_Penetrador_onUpdated;
			}
		}

		private void M_pene_peneEnteredInHole(IHole target, IPene sender)
		{
			if (m_peneAdentro)
			{
				Debug.LogError("Pene entro a dos holes o no se registro salida de hole, " + typeof(PelvisMovementLimitSegunHoleFondo).Name + " no es compatible.", this);
				M_pene_peneExitedInHole(m_hole, m_Penetrador);
			}
			FemaleSkins femaleSkins = (target.owner as FemaleChar)?.femaleSkins;
			if (femaleSkins != null)
			{
				if (femaleSkins.hitSkins.fondoSkinDeHole.TryGetValue(target, out m_fondo))
				{
					m_hole = target;
					((IColisionableContraColliders)m_fondo).collisionEnterBase += PelvisMovementLimitSegunHoleFondo_collision;
					((IColisionableContraColliders)m_fondo).collisionStayBase += PelvisMovementLimitSegunHoleFondo_collision;
				}
				if (femaleSkins.hitSkins.anchoSkinDeHole.TryGetValue(target, out m_ancho))
				{
					m_hole = target;
					((IColisionableContraColliders)m_ancho).collisionEnterBase += PelvisMovementLimitSegunHoleAncho_collision;
					((IColisionableContraColliders)m_ancho).collisionStayBase += PelvisMovementLimitSegunHoleAncho_collision;
				}
				if (femaleSkins.hitSkins.entradaSkinDeHole.TryGetValue(target, out m_entrada) && usarFuerzasInvertidas)
				{
					m_hole = target;
					((IColisionableContraColliders)m_entrada).collisionEnterBase += PelvisMovementLimitSegunHoleEntrada_collision;
					((IColisionableContraColliders)m_entrada).collisionStayBase += PelvisMovementLimitSegunHoleEntrada_collision;
				}
				if (m_hole != null)
				{
					m_peneAdentro = true;
					holePointsDataCollector = ((Behaviour)m_hole).GetComponentNotNull<HolePointsDataCollector>();
					m_holeOwner = m_hole.gameObject.GetComponentInParent<IFemaleCharacterIdleable>();
				}
			}
			OnPeneEnteredInHole(target, sender);
		}

		protected abstract void OnPeneEnteredInHole(IHole target, IPene sender);

		protected abstract void OnPeneExitedInHole(IHole target, IPene sender);

		private void M_pene_peneExitedInHole(IHole target, IPene sender)
		{
			if (m_fondo != null)
			{
				((IColisionableContraColliders)m_fondo).collisionEnterBase -= PelvisMovementLimitSegunHoleFondo_collision;
				((IColisionableContraColliders)m_fondo).collisionStayBase -= PelvisMovementLimitSegunHoleFondo_collision;
			}
			if (m_ancho != null)
			{
				((IColisionableContraColliders)m_ancho).collisionEnterBase -= PelvisMovementLimitSegunHoleAncho_collision;
				((IColisionableContraColliders)m_ancho).collisionStayBase -= PelvisMovementLimitSegunHoleAncho_collision;
			}
			if (m_entrada != null)
			{
				((IColisionableContraColliders)m_entrada).collisionEnterBase -= PelvisMovementLimitSegunHoleEntrada_collision;
				((IColisionableContraColliders)m_entrada).collisionStayBase -= PelvisMovementLimitSegunHoleEntrada_collision;
			}
			m_ancho = null;
			m_fondo = null;
			m_entrada = null;
			m_peneAdentro = false;
			m_hole = null;
			m_holeOwner = null;
			holePointsDataCollector = null;
			m_forceAcumulada = Vector3.zero;
			m_forceAcumuladaInvertida = Vector3.zero;
			m_deudaAcumulada = Vector3.zero;
			m_deudaAcumuladaInvertida = Vector3.zero;
			OnPeneExitedInHole(target, sender);
		}

		private void PelvisMovementLimitSegunHoleFondo_collision(ColisionBasicaV2 obj)
		{
			if (base.enabled)
			{
				AcumularForce(ref m_forceAcumulada, obj, config.forceMod, config.onStillMod, isMoving || m_mainController.State.Velocity.sqrMagnitude > 0f, 1f * acumulandoForceMod, ref m_deudaAcumulada, config.forceToDeuda);
			}
		}

		private void PelvisMovementLimitSegunHoleAncho_collision(ColisionBasicaV2 obj)
		{
			if (base.enabled)
			{
				AcumularForce(ref m_forceAcumulada, obj, config.forceMod, config.onStillMod, isMoving || m_mainController.State.Velocity.sqrMagnitude > 0f, 0.1f * acumulandoForceMod, ref m_deudaAcumulada, config.forceToDeuda);
			}
		}

		private void PelvisMovementLimitSegunHoleEntrada_collision(ColisionBasicaV2 obj)
		{
			if (base.enabled && usarFuerzasInvertidas)
			{
				AcumularForce(ref m_forceAcumuladaInvertida, obj, configInverted.forceModV2, configInverted.onStillMod, isMoving || m_mainController.State.Velocity.sqrMagnitude > 0f, acumulandoForceMod * acumulandoForceModPorAceptacion, ref m_deudaAcumuladaInvertida, configInverted.forceToDeuda);
			}
		}

		private void M_Penetrador_onUpdated()
		{
			if (base.enabled && !m_Penetrador.isPenetrating)
			{
				AcumularForcePorStress(ref m_forceAcumulada, ref m_forceAcumuladaInvertida, m_Penetrador, configPenisStress, acumulandoForceMod);
			}
		}

		protected static float CalculeStressModPolarizado(Penetrador penetrator, ConfigPenisStress config)
		{
			float num = (penetrator.currentRealErectionValue / 100f).InPow(3f);
			float worldLengthFromUnderSkin = penetrator.worldLengthFromUnderSkin;
			float realCurrentWorldLengthFromUnderSkin = penetrator.realCurrentWorldLengthFromUnderSkin;
			int num2 = ((realCurrentWorldLengthFromUnderSkin < worldLengthFromUnderSkin) ? 1 : (-1));
			float num3 = realCurrentWorldLengthFromUnderSkin / worldLengthFromUnderSkin;
			num3 = (float.IsFinite(num3) ? num3 : 1f);
			float num4 = ((!(realCurrentWorldLengthFromUnderSkin > worldLengthFromUnderSkin)) ? Mathf.InverseLerp(config.stressToStart, config.stressToMax, num3) : Mathf.InverseLerp(1f / config.stressToStart, 1f / config.stressToMax, num3));
			return num4 * num * (float)num2;
		}

		public static void AcumularForcePorStress(ref Vector3 forceAcumulada, ref Vector3 forceAcumuladaInvertida, Penetrador penetrator, ConfigPenisStress config, float customMod)
		{
			float num = CalculeStressModPolarizado(penetrator, config);
			Vector3 vector = penetrator.penisLinearChain.currentDefaultWorldForwardDirection.SetMagnitud(config.maxforceMagV2);
			if (num > 0f)
			{
				forceAcumulada += vector * num;
			}
			else
			{
				forceAcumuladaInvertida += vector * num;
			}
		}

		public static void AcumularForce(ref Vector3 forceAcumulada, ColisionBasicaV2 collision, float forceMod, float onStillMod, bool isMoving, float customMod, ref Vector3 deudaAcumulada, float forceToDeuda)
		{
			float num = forceMod * customMod;
			if (!isMoving)
			{
				num *= onStillMod;
			}
			Vector3 vector = ((!collision.usaPhyscisVelocidadRelativa) ? (collision.velocidadEmuladaRelativa * num) : (collision.physcisVelocidadRelativa * num));
			forceAcumulada += vector;
			deudaAcumulada += vector * forceToDeuda;
		}
	}
}
