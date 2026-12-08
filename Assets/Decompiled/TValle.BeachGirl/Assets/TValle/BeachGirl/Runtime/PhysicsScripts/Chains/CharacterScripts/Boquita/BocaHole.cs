using System;
using Assets.Base.Joints;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.SoftBody;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public sealed class BocaHole : GenericFemaleHole2, IBocaHole, IFemaleHole, IHole, IPenetrable, IComponentStartable, IPhysicsHole
	{
		[Serializable]
		public class PuntosCreationConfig
		{
			public Vector3 upwardsOffset;

			public Vector3 downwardsOffset;
		}

		[SerializeField]
		private HoleVirtualHardPoint m_hardPointDeGarganta = new HoleVirtualHardPoint();

		[ReadOnlyUI]
		[SerializeField]
		private TipoDeOralSex m_currentOralSexTipo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastGargantaLinealWeight;

		private string m_entradaName;

		public PuntosCreationConfig puntosCreationConfig = new PuntosCreationConfig();

		private Rigidbody m_nonPenetratedSuckJointsRoot;

		public sealed override GlobalUpdater.UpdateType? updateEvent3 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		public TipoDeOralSex currentOralSexTipo => m_currentOralSexTipo;

		protected override ChainPointStretcherJoint.ConfigTipo wallJointsConfigTipo => ChainPointStretcherJoint.ConfigTipo.bocaHole;

		public override bool usarLimitadorDePolaridad => false;

		protected override PhysicsMaterial wallMaterial => Singleton<ColecionDePhysicsMaterials>.instance.innerBoca;

		protected override string boneRootName => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabiosRoot;

		protected override string boneEntradaName => m_entradaName;

		protected override bool useScaleBroadcaster => true;

		protected override string _12Name => "Boca.Entrada.Up";

		protected override string _6Name => "Boca.Entrada.Down";

		protected override bool chainRigidbodyIsKinematic => true;

		public Rigidbody rootParaNoPenetracionSuckJoints => m_nonPenetratedSuckJointsRoot;

		public override IHoleInternals internals => null;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			holeConfig = new HoleConfig();
			holeConfig.hasVirtualProfundidad = true;
			holeConfig.fixedVirtualProfundidad = 0.35f;
			holeConfig.fondoLocalPosition = -holeConfig.outLocalDirection.normalized * 0.06f;
			holeConfig.wallCollidersProfundidad = 0.03f;
			holeConfig.maxAnchuraVirtual = 0.03f;
			penetracionesConfig = new Penetraciones.Config();
			penetracionesConfig.activarHelpler = false;
			polaridadLimiterConfig = new LimitarPolaridadDeAxis.Configuracion();
			polaridadLimiterConfig.axisPolarizado = AxisPolarizado.None;
			creatorConfig = new CircularChainPointStretcherCreator.Configuracion();
			creatorConfig.distance = 0.02f;
			creatorConfig.overrideOutDirection = true;
			creatorConfig.overridingOutDirection = Vector3.up;
			colliderConfig = new HoleWallPointCollider.Configuracion();
			colliderConfig.penetratedRadius = 0.005f;
			colliderConfig.initialRadius = 0.005f;
			colliderConfig.direction = 2;
			puntosCreationConfig = new PuntosCreationConfig();
			puntosCreationConfig.upwardsOffset = new Vector3(0f, 0.001f, 0.006f);
			puntosCreationConfig.downwardsOffset = new Vector3(0f, -0.001f, 0.002f);
		}

		protected override void AwakeUnityEvent()
		{
			m_hardPointDeGarganta.id = "GARGANTA";
			m_hardPointDeGarganta.SetProfundidadLocal(0.095f);
			m_hardPointDeGarganta.SetRadiusLocal(0.03333334f);
			m_hardPointDeGarganta.resistenciaMod = 1f;
			m_hardPointDeGarganta.passResistenciaMod = 2f;
			m_hardPointDeGarganta.maxDesgastePorSegundo = 0.005f;
			m_hardPointDeGarganta.aiWeight = 1f;
			AddOrReplacePunto(m_hardPointDeGarganta);
			m_entradaName = MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabiosEntrada + "_Entrada";
			base.transform.CreateChild(m_entradaName);
			base.AwakeUnityEvent();
			m_nonPenetratedSuckJointsRoot = base.entrada.CreateChild("nonPenetratedSuckJointsRoot", heredarLayer: true).gameObject.AddComponent<Rigidbody>();
			m_nonPenetratedSuckJointsRoot.isKinematic = true;
			m_nonPenetratedSuckJointsRoot.transform.localPosition = -Vector3.forward * 0.01f;
			Transform obj = base.transform.CreateChild(_12Name);
			Transform transform = base.transform.CreateChild(_6Name);
			Quaternion rotation = (transform.rotation = base.entradaTransform.rotation);
			obj.rotation = rotation;
			transform.rotation *= Quaternion.AngleAxis(180f, Vector3.forward);
			obj.position = base.entradaTransform.TransformPoint(puntosCreationConfig.upwardsOffset);
			transform.position = base.entradaTransform.TransformPoint(puntosCreationConfig.downwardsOffset);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			HolePBDController.TrySetupBoca(this);
		}

		protected sealed override bool CercaDeHardPointsExtra()
		{
			if (m_currentOralSexTipo != TipoDeOralSex.conEsofago)
			{
				return m_currentOralSexTipo == TipoDeOralSex.conGarganta;
			}
			return true;
		}

		protected override void CrearPuntoCreandoStretchBase(CircularChainPointStretcherCreator creadorDePunto, Transform pointParent, float upOffset, int puntoID)
		{
			base.CrearPuntoCreandoStretchBase(creadorDePunto, pointParent, upOffset, puntoID);
		}

		public sealed override void OnUpdateEvent3()
		{
			if (!isPenetrated)
			{
				m_currentOralSexTipo = TipoDeOralSex.None;
				return;
			}
			base.hardPoints.TryGetValue("GARGANTA", out var value);
			if (value == null)
			{
				m_currentOralSexTipo = TipoDeOralSex.conBoca;
				return;
			}
			m_lastGargantaLinealWeight = value.LinealWeight(base.estadoDePuntos.actualLocal.penetratedDepthLocalInternals);
			if (value.resistenciaMod > 0f)
			{
				if (m_lastGargantaLinealWeight < 0.25f)
				{
					m_currentOralSexTipo = TipoDeOralSex.conBoca;
				}
				else if (m_lastGargantaLinealWeight < 1f)
				{
					m_currentOralSexTipo = TipoDeOralSex.conGarganta;
				}
				else
				{
					m_currentOralSexTipo = TipoDeOralSex.conEsofago;
				}
			}
			else if (m_lastGargantaLinealWeight < 0.5f)
			{
				m_currentOralSexTipo = TipoDeOralSex.conBoca;
			}
			else
			{
				m_currentOralSexTipo = TipoDeOralSex.conEsofago;
			}
		}

		protected override void UpdateWallColliders()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		GameObject IHole.gameObject => base.gameObject;
	}
}
