using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.VertExmotions
{
	public class SensoresDeSelfInternals : SensoresDeCharacter
	{
		[Serializable]
		public class InternalConfig : SensoresUtils.ConfigSimple
		{
			public float baseToTipW = 1f;
		}

		public enum Estado
		{
			None,
			uterusIntestinal,
			uterusIntestinalAndVagPenetrated,
			uterusIntestinalAndAnusPenetrated,
			uterusIntestinalAndAnusAndVagPenetrated
		}

		public class PresupuestoNone : Presupuesto
		{
			public override int count => 0;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
			}
		}

		public class PresupuestoUterusIntestinal : Presupuesto
		{
			private SensorConLayers[] uterus;

			private float m_currentIntestinalLLenadoW;

			public override int count => uterus.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				uterus = new SensorConLayers[2];
				uterus[0] = todosLosSensores[0];
				uterus[1] = todosLosSensores[1];
				owner.CambiarEstadoDeSensores(uterus, linked: false, added: true);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				if (owner.updateSensores)
				{
					SensoresDeSelfInternals sensoresDeSelfInternals = owner as SensoresDeSelfInternals;
					Transform uterusTip = sensoresDeSelfInternals.m_VagInternals.uterusTip;
					float internalsWorldScale = sensoresDeSelfInternals.m_VagInternals.internalsWorldScale;
					float num = Mathf.Lerp(1f, uterusTip.localScale.x, 0.333f);
					float num2 = Mathf.Clamp(sensoresDeSelfInternals.uterusInitialRadius * num, sensoresDeSelfInternals.uterusInitialRadius, sensoresDeSelfInternals.uterusMaxRadius);
					Vector3 worldPosition = Vector3.Lerp(sensoresDeSelfInternals.m_VagInternals.GetUterusTipDefaulPosition(), sensoresDeSelfInternals.m_VagInternals.uterus.position, 0.333f);
					SensoresUtils.UpdateSensor(owner.updateSensoresProperties, uterus[0], worldPosition, num2 * internalsWorldScale, -uterusTip.forward, sensoresDeSelfInternals.configUterus, sensoresDeSelfInternals.m_modsDeLayers);
					Transform exposeTorzo_001_F = sensoresDeSelfInternals.m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_001_F;
					Transform exposeTorzo_001_B = sensoresDeSelfInternals.m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_001_B;
					Transform exposeTorzo_F = sensoresDeSelfInternals.m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_F;
					Transform exposeTorzo_B = sensoresDeSelfInternals.m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_B;
					Vector3 a = Vector3.Lerp(exposeTorzo_001_F.position, exposeTorzo_001_B.position, sensoresDeSelfInternals.m_intestinalForwardVsBackwardsW);
					Vector3 b = Vector3.Lerp(exposeTorzo_F.position, exposeTorzo_B.position, sensoresDeSelfInternals.m_intestinalForwardVsBackwardsW);
					Vector3 worldPosition2 = Vector3.Lerp(a, b, sensoresDeSelfInternals.m_intestinalUpwardsVsDownwardsW);
					Vector3 worldForward = exposeTorzo_F.position - exposeTorzo_B.position;
					float escala = sensoresDeSelfInternals.m_anus.owner.escala;
					sensoresDeSelfInternals.m_anusAcumulable.MililitrosAcumuladosTotal(out var _, out var weight);
					m_currentIntestinalLLenadoW = Mathf.MoveTowards(m_currentIntestinalLLenadoW, weight, Time.deltaTime * 0.333f);
					SensoresUtils.UpdateSensor(sensorRadius: ((!(m_currentIntestinalLLenadoW <= 1f)) ? Mathf.Lerp(sensoresDeSelfInternals.intestinalMaxRadius, sensoresDeSelfInternals.intestinalMaxRadius * 1.25f, m_currentIntestinalLLenadoW - 1f) : Mathf.Lerp(sensoresDeSelfInternals.intestinalInitialRadius, sensoresDeSelfInternals.intestinalMaxRadius, m_currentIntestinalLLenadoW)) * escala, updateProperties: owner.updateSensoresProperties, sensor: uterus[1], worldPosition: worldPosition2, worldForward: worldForward, config: sensoresDeSelfInternals.configIntestine, layerMods: sensoresDeSelfInternals.m_modsDeLayers);
				}
				if (owner.debugDraw)
				{
					Presupuesto.DebugDrawSensores(uterus, Color.white, owner.debugDrawInflate);
				}
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				uterus = null;
			}
		}

		public static class PresupuestoInternalPenetratedHelper
		{
			public static void OnComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, Circular8BoneChain hole, ref SensorConLayers[] penisInHoleSensors, int startIndex)
			{
				int countDePartes = hole.PenetradoPor().countDePartes;
				penisInHoleSensors = new SensorConLayers[countDePartes];
				for (int i = 0; i < countDePartes; i++)
				{
					penisInHoleSensors[i] = todosLosSensores[i + startIndex];
				}
				owner.CambiarEstadoDeSensores(penisInHoleSensors, linked: true, added: true);
			}

			public static void Update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, Circular8BoneChain hole, ref SensorConLayers[] penisInHoleSensors, InternalConfig config, SensoresUtils.LayerMods[] modsDeLayers)
			{
				if (owner.updateSensores)
				{
					IPeneConPartes pene = hole.PenetradoPor() as IPeneConPartes;
					SensoresUtils.InternalsLinkedSensorsFullUpdate(config, owner.updateSensoresProperties, hole, pene, penisInHoleSensors, modsDeLayers, config.baseToTipW);
				}
				if (owner.debugDraw)
				{
					Presupuesto.DebugDrawSensores(penisInHoleSensors, Color.white, owner.debugDrawInflate);
				}
			}

			public static void OnTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, ref SensorConLayers[] penisInHoleSensors)
			{
				penisInHoleSensors = null;
			}
		}

		public class PresupuestoUterusIntestinoAndVagPenetrated : Presupuesto
		{
			private Presupuesto m_uterusIntestinoPre;

			private SensorConLayers[] m_penisSensonrs;

			public override int count => m_uterusIntestinoPre.count + m_penisSensonrs.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				SensoresDeSelfInternals sensoresDeSelfInternals = owner as SensoresDeSelfInternals;
				m_uterusIntestinoPre = sensoresDeSelfInternals.GetPresupuesto(Estado.uterusIntestinal);
				m_uterusIntestinoPre.OnComienza(owner, todosLosSensores);
				PresupuestoInternalPenetratedHelper.OnComienza(owner, todosLosSensores, sensoresDeSelfInternals.m_vag, ref m_penisSensonrs, m_uterusIntestinoPre.count);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				m_uterusIntestinoPre.Update(owner, todosLosSensores);
				SensoresDeSelfInternals sensoresDeSelfInternals = owner as SensoresDeSelfInternals;
				PresupuestoInternalPenetratedHelper.Update(owner, todosLosSensores, sensoresDeSelfInternals.m_vag, ref m_penisSensonrs, sensoresDeSelfInternals.configVag, sensoresDeSelfInternals.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				m_uterusIntestinoPre.OnTermina(owner, todosLosSensores);
				PresupuestoInternalPenetratedHelper.OnTermina(owner, todosLosSensores, ref m_penisSensonrs);
			}
		}

		public class PresupuestoUterusIntestinoAndAnusPenetrated : Presupuesto
		{
			private Presupuesto m_uterusIntestinoPre;

			private SensorConLayers[] m_penisSensonrs;

			public override int count => m_uterusIntestinoPre.count + m_penisSensonrs.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				SensoresDeSelfInternals sensoresDeSelfInternals = owner as SensoresDeSelfInternals;
				m_uterusIntestinoPre = sensoresDeSelfInternals.GetPresupuesto(Estado.uterusIntestinal);
				m_uterusIntestinoPre.OnComienza(owner, todosLosSensores);
				PresupuestoInternalPenetratedHelper.OnComienza(owner, todosLosSensores, sensoresDeSelfInternals.m_anus, ref m_penisSensonrs, m_uterusIntestinoPre.count);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				m_uterusIntestinoPre.Update(owner, todosLosSensores);
				SensoresDeSelfInternals sensoresDeSelfInternals = owner as SensoresDeSelfInternals;
				PresupuestoInternalPenetratedHelper.Update(owner, todosLosSensores, sensoresDeSelfInternals.m_anus, ref m_penisSensonrs, sensoresDeSelfInternals.configAnus, sensoresDeSelfInternals.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				m_uterusIntestinoPre.OnTermina(owner, todosLosSensores);
				PresupuestoInternalPenetratedHelper.OnTermina(owner, todosLosSensores, ref m_penisSensonrs);
			}
		}

		public class PresupuestoUterusAndVagAndAnusPenetrated : Presupuesto
		{
			private Presupuesto m_uterusPre;

			private SensorConLayers[] m_penisVagSensonrs;

			private SensorConLayers[] m_penisAnalSensonrs;

			public override int count => m_uterusPre.count + m_penisVagSensonrs.Length + m_penisAnalSensonrs.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				SensoresDeSelfInternals sensoresDeSelfInternals = owner as SensoresDeSelfInternals;
				m_uterusPre = sensoresDeSelfInternals.GetPresupuesto(Estado.uterusIntestinal);
				m_uterusPre.OnComienza(owner, todosLosSensores);
				PresupuestoInternalPenetratedHelper.OnComienza(owner, todosLosSensores, sensoresDeSelfInternals.m_vag, ref m_penisVagSensonrs, m_uterusPre.count);
				PresupuestoInternalPenetratedHelper.OnComienza(owner, todosLosSensores, sensoresDeSelfInternals.m_anus, ref m_penisAnalSensonrs, m_uterusPre.count + sensoresDeSelfInternals.m_vag.PenetradoPor().countDePartes);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				m_uterusPre.Update(owner, todosLosSensores);
				SensoresDeSelfInternals sensoresDeSelfInternals = owner as SensoresDeSelfInternals;
				PresupuestoInternalPenetratedHelper.Update(owner, todosLosSensores, sensoresDeSelfInternals.m_vag, ref m_penisVagSensonrs, sensoresDeSelfInternals.configVag, sensoresDeSelfInternals.m_modsDeLayers);
				PresupuestoInternalPenetratedHelper.Update(owner, todosLosSensores, sensoresDeSelfInternals.m_anus, ref m_penisAnalSensonrs, sensoresDeSelfInternals.configAnus, sensoresDeSelfInternals.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				m_uterusPre.OnTermina(owner, todosLosSensores);
				PresupuestoInternalPenetratedHelper.OnTermina(owner, todosLosSensores, ref m_penisVagSensonrs);
				PresupuestoInternalPenetratedHelper.OnTermina(owner, todosLosSensores, ref m_penisAnalSensonrs);
			}
		}

		private const int presupuestoParaPeneOrProp = 8;

		[Header("Internals Configs")]
		public float uterusInitialRadius = 0.02f;

		public float uterusMaxRadius = 0.1f;

		public float intestinalInitialRadius = 0.001f;

		public float intestinalMaxRadius = 0.3f;

		[SerializeField]
		private float m_intestinalForwardVsBackwardsW = 0.5f;

		[SerializeField]
		private float m_intestinalUpwardsVsDownwardsW = 0.5f;

		[Header("SensorConfigs")]
		public SensoresUtils.ConfigSimple configUterus = new SensoresUtils.ConfigSimple();

		public SensoresUtils.ConfigSimple configIntestine = new SensoresUtils.ConfigSimple();

		public InternalConfig configVag = new InternalConfig();

		public InternalConfig configAnus = new InternalConfig();

		[Header("Layer Modifications")]
		public SensoresUtils.LayerMods subSkinMods = new SensoresUtils.LayerMods
		{
			inflate = 0.5f
		};

		public SensoresUtils.LayerMods skinMods = new SensoresUtils.LayerMods();

		public SensoresUtils.LayerMods ropaInteriorMods = new SensoresUtils.LayerMods
		{
			inflate = 1.2f
		};

		public SensoresUtils.LayerMods ropaMods = new SensoresUtils.LayerMods
		{
			inflate = 1.5000015f
		};

		public SensoresUtils.LayerMods ropaExteriorMods = new SensoresUtils.LayerMods
		{
			inflate = 2f
		};

		[ReadOnlyUI]
		[SerializeField]
		private Estado m_forcedEstado;

		[ReadOnlyUI]
		[SerializeField]
		private Estado m_currentEstado;

		[ReadOnlyUI]
		[SerializeField]
		private Estado m_lastEstado;

		private SensoresUtils.LayerMods[] m_modsDeLayers;

		private SensoresUtils.CambiarEstadoDeSensoresHandler m_stateChanger;

		private Dictionary<int, Presupuesto> m_presupuestoDeEstado = new Dictionary<int, Presupuesto>();

		private VagHole m_vag;

		private VagInternals m_VagInternals;

		private AnusHole m_anus;

		private AnusInternals m_anusInternals;

		private GuiasParaInteracionesDeRopaHelper m_GuiasParaInteracionesDeRopaHelper;

		private ISemenAcumulable m_anusAcumulable;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate1;

		protected override int maxSensorCount => 22;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
			m_modsDeLayers = new SensoresUtils.LayerMods[5] { skinMods, ropaMods, ropaInteriorMods, ropaExteriorMods, subSkinMods };
			m_stateChanger = base.CambiarEstadoDeSensores;
			m_presupuestoDeEstado.Add(0, new PresupuestoNone());
			m_presupuestoDeEstado.Add(1, new PresupuestoUterusIntestinal());
			m_presupuestoDeEstado.Add(2, new PresupuestoUterusIntestinoAndVagPenetrated());
			m_presupuestoDeEstado.Add(3, new PresupuestoUterusIntestinoAndAnusPenetrated());
			m_presupuestoDeEstado.Add(4, new PresupuestoUterusAndVagAndAnusPenetrated());
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_currentEstado = Estado.None;
			UpdateCurrentPresupuesto();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_vag = this.GetComponentEnRoot<VagHole>();
			m_VagInternals = this.GetComponentEnRoot<VagInternals>();
			m_anus = this.GetComponentEnRoot<AnusHole>();
			m_anusInternals = this.GetComponentEnRoot<AnusInternals>();
			m_GuiasParaInteracionesDeRopaHelper = this.GetComponentEnRoot<GuiasParaInteracionesDeRopaHelper>();
			if (m_GuiasParaInteracionesDeRopaHelper == null)
			{
				throw new ArgumentNullException("m_GuiasParaInteracionesDeRopaHelper", "m_GuiasParaInteracionesDeRopaHelper null reference.");
			}
			for (m_anusAcumulable = m_anus.GetComponent<ISemenAcumulable>(); m_anusAcumulable == null; m_anusAcumulable = m_anus.GetComponent<ISemenAcumulable>())
			{
				yield return null;
			}
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				bool tieneUtero = m_VagInternals != null;
				bool isPenetrated = m_vag.isPenetrated;
				bool isPenetrated2 = m_anus.isPenetrated;
				bool bocaPenetrated = false;
				m_currentEstado = GetEstado(tieneUtero, isPenetrated, isPenetrated2, bocaPenetrated);
				UpdateCurrentPresupuesto();
			}
			finally
			{
				m_lastEstado = m_currentEstado;
			}
		}

		private void UpdateCurrentPresupuesto()
		{
			Presupuesto presupuesto = GetPresupuesto(m_currentEstado);
			if (m_currentEstado != m_lastEstado)
			{
				GetPresupuesto(m_lastEstado).OnTermina(this, m_sensoresDisponibles);
				presupuesto.OnComienza(this, m_sensoresDisponibles);
			}
			presupuesto.Update(this, m_sensoresDisponibles);
		}

		private Estado GetEstado(bool tieneUtero, bool vagPenetrated, bool AnusPenetrated, bool BocaPenetrated)
		{
			if (m_forcedEstado != Estado.None)
			{
				return m_forcedEstado;
			}
			if (!tieneUtero && !vagPenetrated && !AnusPenetrated && !BocaPenetrated)
			{
				return Estado.None;
			}
			if (tieneUtero)
			{
				if (vagPenetrated && AnusPenetrated)
				{
					return Estado.uterusIntestinalAndAnusAndVagPenetrated;
				}
				if (vagPenetrated)
				{
					return Estado.uterusIntestinalAndVagPenetrated;
				}
				if (AnusPenetrated)
				{
					return Estado.uterusIntestinalAndAnusPenetrated;
				}
				return Estado.uterusIntestinal;
			}
			return Estado.None;
		}

		private Presupuesto GetPresupuesto(Estado estado)
		{
			m_presupuestoDeEstado.TryGetValue((int)estado, out var value);
			return value;
		}
	}
}
