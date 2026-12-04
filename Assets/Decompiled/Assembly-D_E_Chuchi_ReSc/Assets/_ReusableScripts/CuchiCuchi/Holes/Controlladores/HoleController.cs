using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores
{
	public abstract class HoleController : AplicableBehaviour
	{
		[Serializable]
		public class Config
		{
			public float defaultApertureMod = 1f;

			public float maxApertureMod = 0.01f;

			public float minDamperOnWeigth = 0.4f;

			public float medDamperOnWeigth = 0.7f;

			public float maxDamperOnWeigth = 1f;

			[Range(0f, 100f)]
			[Obsolete("", true)]
			public float desgasteProcentajeToBreakHole = 50f;

			[Range(0f, 100f)]
			[Obsolete("", true)]
			public float desgasteProcentajeToBreakHardPoints = 66.666f;

			public float timeTryingToOpenHole = 1f;

			public float timeToResetPenetrationTry = 0.333f;

			public bool changeDamperMod = true;

			public float maxDamperModPorDesgaste = 4f;

			public float defaultDamperMod = 1f;

			public float minDamperModPorDesgaste = 0.25f;
		}

		[Serializable]
		public class Desgaste
		{
			public PorcentageModificable desgasteVisual;

			public PorcentageModificable desgasteAI;

			internal float lastDesgaste;
		}

		[Serializable]
		public class TimeToOpenCalcule
		{
			private float m_lastTryTime;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_trying;

			private float? startTime;

			private HoleController m_controller;

			public bool trying => m_trying;

			public void Init(HoleController controller)
			{
				if (controller == null)
				{
					throw new ArgumentNullException("controller", "controller null reference.");
				}
				m_controller = controller;
				m_controller.hole.penetraciones.peneTryingPenetration += Penetraciones_penisTryingPenetration;
				m_controller.hole.penetraciones.checkedPenetraciones += Penetraciones_checkedPenetraciones;
			}

			public void Destroy()
			{
				Penetraciones penetraciones = m_controller?.hole?.penetraciones;
				if (penetraciones != null)
				{
					penetraciones.peneTryingPenetration -= Penetraciones_penisTryingPenetration;
					penetraciones.checkedPenetraciones -= Penetraciones_checkedPenetraciones;
				}
			}

			private void Penetraciones_penisTryingPenetration(Penetraciones.TryPenetrationArgs args, IPeneConPartes pene, Penetraciones penetracionesChecker)
			{
				float num = (((float)args.cantidadDePartesIntentando > 0f) ? (1f / (float)args.cantidadDePartesIntentando) : 1f);
				m_lastTryTime = Time.time;
				float worldTipPartWidth = pene.worldTipPartWidth;
				float worldScaleReal = m_controller.hole.worldScaleReal;
				float value = worldTipPartWidth / worldScaleReal;
				float value2 = Mathf.Clamp(MathfExtension.InverseLerpUnclamped(0f, m_controller.hole.maxAnchuraVirtualLocal, value), 0f, float.MaxValue);
				m_controller.GetDamperOnOnWeigthValues(out var minDamperOnWeigth, out var medDamperOnWeigth, out var maxDamperOnWeigth);
				float x = MathfExtension.InverseLerpConMedio(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, value2);
				x = x.InPow(8f);
				if (!startTime.HasValue)
				{
					startTime = Time.time;
				}
				float? num2 = Time.time - startTime;
				float num3 = m_controller.timeTryingToOpenHole * m_controller.timeTryingToOpenHoleMod * pene.timeTryingToOpenHoleMod;
				if (pene is Finger)
				{
					num3 *= 0.2f;
				}
				num3 = m_controller.m_timeTryingToOpenHoleModificable.ModificarValor(num3);
				if (num2 < Mathf.Lerp(0f, num3, x) * num)
				{
					args.DenyPenetration();
					m_trying = true;
				}
				else
				{
					startTime = null;
					m_trying = false;
				}
			}

			private void Penetraciones_checkedPenetraciones(Penetraciones penetracionesChecker, bool penesDetectados)
			{
				if (m_trying && Time.time - m_lastTryTime > m_controller.config.timeToResetPenetrationTry)
				{
					startTime = null;
					m_trying = false;
				}
			}
		}

		public Config config = new Config();

		public Desgaste motionDesgaste = new Desgaste();

		public Desgaste profundidadDesgaste = new Desgaste();

		public Desgaste anchuraDesgaste = new Desgaste();

		private ModificableDeFloat m_modificableDeDamperOnWeigth = new ModificableDeFloat(1f);

		private ModificableDeFloat m_modificableDePenetracionDamper = new ModificableDeFloat(1f);

		[SerializeField]
		protected ModificableDeFloat m_modificableDeHardPointsDesgastePorSegundo = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificadorDeFloat m_ownModificadorPorDesgasteDePenetracionDamper;

		public bool overrideZDamperPenetrationJoint = true;

		[Range(0f, 100f)]
		public float modZDamperPenetrationJoint = 1f;

		private float? m_LastZDamperPenetrationJointMod;

		[SerializeField]
		private ModificableDeFloat m_timeTryingToOpenHoleModificable = new ModificableDeFloat(1f);

		[Obsolete("", true)]
		private ModificableDeFloat m_desgasteToBreakHoleModificable = new ModificableDeFloat(1f);

		[Range(0f, 10f)]
		public float timeTryingToOpenHoleMod = 1f;

		private TimeToOpenCalcule m_TimeToOpen = new TimeToOpenCalcule();

		[SerializeField]
		private bool m_cerrado;

		private float? m_cerradoHastaV2;

		private Character m_character;

		private PenetrationJointCreator m_PenetrationJointCreator;

		[SerializeField]
		[Obsolete("", true)]
		private PorcentageModificable m_desgasteVisual;

		[SerializeField]
		[Obsolete("", true)]
		private PorcentageModificable m_desgasteAI;

		[Obsolete("", true)]
		private PorcentageModificable m_lastDesgaste;

		public ModificableDeFloat modificableDeDamperOnWeigth => m_modificableDeDamperOnWeigth;

		public ModificableDeFloat modificableDePenetracionDamper => m_modificableDePenetracionDamper;

		public ModificableDeFloat modificableDeHardPointsDesgastePorSegundo => m_modificableDeHardPointsDesgastePorSegundo;

		public ModificableDeFloat timeTryingToOpenHoleModificable => m_timeTryingToOpenHoleModificable;

		[Obsolete("", true)]
		public ModificableDeFloat desgasteToBreakHoleModificable => m_desgasteToBreakHoleModificable;

		public abstract HolePointsDataCollector collector { get; }

		public abstract BoneStretchedChain hole { get; }

		protected virtual GlobalUpdater.UpdateType updateEvent => GlobalUpdater.UpdateType.update2;

		public sealed override int updateEvent1Index => (int)updateEvent;

		protected float defaultApertureMod => config.defaultApertureMod;

		protected virtual float intervaloDeAplicacionDeApertureMod => 1f;

		protected float maxApertureMod => config.maxApertureMod;

		protected float timeTryingToOpenHole => config.timeTryingToOpenHole;

		public bool penisIsTryingPenetrate => m_TimeToOpen.trying;

		protected abstract MapaDeDesgasteDeHole mapaDeDesgasteSmall { get; }

		protected abstract MapaDeDesgasteDeHole mapaDeDesgasteBig { get; }

		protected abstract float anchuraNormalMinima { get; }

		protected abstract float anchuraNormalMaxima { get; }

		public bool cerradoOBlockeado => m_cerrado;

		public abstract bool blockeado { get; }

		public Character character => m_character;

		[Obsolete("", true)]
		public PorcentageModificable desgasteVisual => m_desgasteVisual;

		[Obsolete("", true)]
		public PorcentageModificable desgasteAI => m_desgasteAI;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			hole.beforeStartPoints += Hole_beforeStartPoints;
			hole.stared += Hole_stared;
		}

		private void Hole_stared(object obj)
		{
			m_ownModificadorPorDesgasteDePenetracionDamper = m_modificableDePenetracionDamper.ObtenerModificadorNotNull(this);
			m_TimeToOpen.Init(this);
			m_PenetrationJointCreator = hole.GetComponent<PenetrationJointCreator>();
			m_LastZDamperPenetrationJointMod = m_PenetrationJointCreator.zDamperMod;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_TimeToOpen?.Destroy();
			m_ownModificadorPorDesgasteDePenetracionDamper?.TryRemoverDeOwner();
		}

		public void ChangeMotionDesgasteWeigth(float visual, float AI)
		{
			motionDesgaste.desgasteVisual = new PorcentageModificable(visual * 100f);
			motionDesgaste.desgasteAI = new PorcentageModificable(AI * 100f);
		}

		public void ChangeProfundidadDesgasteWeigth(float visual, float AI)
		{
			profundidadDesgaste.desgasteVisual = new PorcentageModificable(visual * 100f);
			profundidadDesgaste.desgasteAI = new PorcentageModificable(AI * 100f);
		}

		public void ChangeAnchuraDesgasteWeigth(float visual, float AI)
		{
			anchuraDesgaste.desgasteVisual = new PorcentageModificable(visual * 100f);
			anchuraDesgaste.desgasteAI = new PorcentageModificable(AI * 100f);
		}

		public virtual void ResetDesgaste()
		{
			motionDesgaste.lastDesgaste = 0f;
			profundidadDesgaste.lastDesgaste = 0f;
			anchuraDesgaste.lastDesgaste = 0f;
			motionDesgaste.desgasteAI = (motionDesgaste.desgasteVisual = default(PorcentageModificable));
			profundidadDesgaste.desgasteAI = (profundidadDesgaste.desgasteVisual = default(PorcentageModificable));
			anchuraDesgaste.desgasteAI = (anchuraDesgaste.desgasteVisual = default(PorcentageModificable));
		}

		public virtual void UpdateMotionDesgaste(bool force = false)
		{
			if (force || !ExtendedMonoBehaviour.AlmostEqual(motionDesgaste.desgasteVisual.total, motionDesgaste.lastDesgaste, 0.01f))
			{
				updateMotionDesgaste();
			}
		}

		public virtual void UpdateProfundidadDesgaste(bool force = false)
		{
			if (force || !ExtendedMonoBehaviour.AlmostEqual(profundidadDesgaste.desgasteVisual.total, profundidadDesgaste.lastDesgaste, 0.01f))
			{
				updateProfundidadDesgaste();
			}
		}

		public virtual void UpdateAnchuraDesgaste(bool force = false)
		{
			if (force || !ExtendedMonoBehaviour.AlmostEqual(anchuraDesgaste.desgasteVisual.total, anchuraDesgaste.lastDesgaste, 0.01f))
			{
				updateAnchuraDesgaste();
			}
		}

		protected virtual void updateMotionDesgaste()
		{
			motionDesgaste.lastDesgaste = motionDesgaste.desgasteVisual.total;
		}

		protected virtual void updateProfundidadDesgaste()
		{
			profundidadDesgaste.lastDesgaste = profundidadDesgaste.desgasteVisual.total;
		}

		protected virtual void updateAnchuraDesgaste()
		{
			try
			{
				float num = Mathf.Lerp(defaultApertureMod, maxApertureMod, anchuraDesgaste.desgasteVisual.mod);
				bool flag = num < intervaloDeAplicacionDeApertureMod && mapaDeDesgasteSmall != null && mapaDeDesgasteBig != null;
				float t = 0f;
				if (flag)
				{
					t = Mathf.InverseLerp(anchuraNormalMinima, anchuraNormalMaxima, collector.anchuraPromedioAumentante);
				}
				foreach (CircularChainPointStretcherJoint point in hole.points)
				{
					JointDistancesAdmin jointDistancesAdmin = point.jointDistancesAdmin;
					JointDistancesAdmin.Configuracion configuracion = jointDistancesAdmin.configuracion;
					configuracion.finalTagetPoistionMod = num;
					if (flag)
					{
						MapaDeDesgasteDeHole.PointMod pointMod = ObtenerMod(point.puntoID, mapaDeDesgasteSmall);
						configuracion.finalTagetPoistionMod = Mathf.Lerp(t: Mathf.Lerp(b: ObtenerMod(point.puntoID, mapaDeDesgasteBig).value, a: pointMod.value, t: t), a: intervaloDeAplicacionDeApertureMod, b: configuracion.finalTagetPoistionMod);
					}
					jointDistancesAdmin.UpdateDistaceAndTargetMods();
				}
				hole.estadoDePuntos.iniciales.ActualizarApeturaInicial();
			}
			finally
			{
				anchuraDesgaste.lastDesgaste = anchuraDesgaste.desgasteVisual.total;
			}
		}

		private void Hole_beforeStartPoints(BoneStretchedChain obj)
		{
			foreach (CircularChainPointStretcherJoint point in obj.points)
			{
				point.afterGenerateConfig += Item_afterGenerateConfig;
			}
		}

		private void Item_afterGenerateConfig(ChainPointStretcherJoint obj)
		{
			JointDistancesAdmin.Configuracion configuracion = obj.jointDistancesAdmin.configuracion;
			configuracion.finalDistanceLimitMod = (configuracion.finalTagetPoistionMod = defaultApertureMod);
		}

		public override void OnUpdateEvent1()
		{
			bool isPenetrated = hole.isPenetrated;
			UpdateMotionDesgaste();
			UpdateProfundidadDesgaste();
			UpdateAnchuraDesgaste();
			m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor = 0f;
			GetDamperOnOnWeigthValues(out var minDamperOnWeigth, out var medDamperOnWeigth, out var maxDamperOnWeigth);
			UpdateModDeDamperPorMotion(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, isPenetrated ? 0.6666f : 1f);
			UpdateModDeDamperPorProfundidad(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, isPenetrated ? 0f : 1f);
			UpdateModDeDamperPorAnchura(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, isPenetrated ? 0f : 1f);
			UpdateHarPoints();
			UpdateCerradoState();
			UpdatePenetrationZDamper();
		}

		[Obsolete("", true)]
		private void UpdateModDeDamperPorDesgaste()
		{
			if (config.changeDamperMod)
			{
				float num = m_desgasteToBreakHoleModificable.ModificarValor(config.desgasteProcentajeToBreakHole);
				float t = MathfExtension.InverseLerpConMedio(0f, num * 0.666f, num, m_desgasteAI.total);
				float valor = MathfExtension.LerpConMedio(config.maxDamperModPorDesgaste, config.defaultDamperMod, config.minDamperModPorDesgaste, t);
				m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor = valor;
			}
			else
			{
				m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor = 1f;
			}
		}

		private void UpdateModDeDamperPorMotion(float minDamperOnWeigth, float medDamperOnWeigth, float maxDamperOnWeigth, float wOverrideToDefault)
		{
			if (config.changeDamperMod)
			{
				float motionVirtualUnClampWeigth = hole.motionVirtualUnClampWeigth;
				float x = MathfExtension.InverseLerpConMedio(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, motionVirtualUnClampWeigth);
				x = x.InInOutOutPowInverted(2f, 2f, 0.5f);
				x = Mathf.Lerp(x, 0.5f, wOverrideToDefault);
				float b = MathfExtension.LerpConMedio(config.minDamperModPorDesgaste, config.defaultDamperMod, config.maxDamperModPorDesgaste, x);
				m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor = Mathf.Max(m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor, b);
			}
		}

		private void UpdateModDeDamperPorProfundidad(float minDamperOnWeigth, float medDamperOnWeigth, float maxDamperOnWeigth, float wOverrideToDefault)
		{
			if (config.changeDamperMod)
			{
				float profundidadPhysicsUnClampWeigth = hole.profundidadPhysicsUnClampWeigth;
				float x = MathfExtension.InverseLerpConMedio(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, profundidadPhysicsUnClampWeigth);
				x = x.InInOutOutPowInverted(2f, 2f, 0.5f);
				x = Mathf.Lerp(x, 0.5f, wOverrideToDefault);
				float b = MathfExtension.LerpConMedio(config.minDamperModPorDesgaste, config.defaultDamperMod, config.maxDamperModPorDesgaste, x);
				m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor = Mathf.Max(m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor, b);
			}
		}

		private void UpdateModDeDamperPorAnchura(float minDamperOnWeigth, float medDamperOnWeigth, float maxDamperOnWeigth, float wOverrideToDefault)
		{
			if (config.changeDamperMod)
			{
				float anchuraVirtualUnClampWeigth = hole.anchuraVirtualUnClampWeigth;
				float x = MathfExtension.InverseLerpConMedio(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, anchuraVirtualUnClampWeigth);
				x = x.InInOutOutPowInverted(2f, 2f, 0.5f);
				x = Mathf.Lerp(x, 0.5f, wOverrideToDefault);
				float b = MathfExtension.LerpConMedio(config.minDamperModPorDesgaste, config.defaultDamperMod, config.maxDamperModPorDesgaste, x);
				m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor = Mathf.Max(m_ownModificadorPorDesgasteDePenetracionDamper.valor.valor, b);
			}
		}

		public void UpdatePenetrationZDamper(bool force = false)
		{
			if (!m_LastZDamperPenetrationJointMod.HasValue || m_PenetrationJointCreator == null)
			{
				return;
			}
			if (overrideZDamperPenetrationJoint)
			{
				float num = m_modificableDePenetracionDamper.ModificarValor(modZDamperPenetrationJoint);
				if (force || m_LastZDamperPenetrationJointMod.Value != num)
				{
					m_PenetrationJointCreator.zDamperMod = num;
					m_LastZDamperPenetrationJointMod = num;
				}
			}
			else
			{
				m_PenetrationJointCreator.zDamperMod = config.defaultDamperMod;
				m_LastZDamperPenetrationJointMod = config.defaultDamperMod;
			}
		}

		protected virtual void UpdateCerradoState()
		{
			if (m_cerrado && m_cerradoHastaV2.HasValue && Time.time >= m_cerradoHastaV2)
			{
				m_cerradoHastaV2 = null;
				m_cerrado = false;
			}
			hole.canBePenetrated = !m_cerrado && !blockeado;
			if (!hole.canBePenetrated && hole.isPenetrated)
			{
				hole.ExpulsarPenes();
			}
		}

		public void Cerrar()
		{
			m_cerrado = true;
		}

		public void CerrarPor(float duration)
		{
			m_cerradoHastaV2 = Time.time + duration;
			m_cerrado = true;
		}

		public void Abrir()
		{
			m_cerradoHastaV2 = null;
			m_cerrado = false;
		}

		public void GetDamperOnOnWeigthValues(out float minDamperOnWeigth, out float medDamperOnWeigth, out float maxDamperOnWeigth)
		{
			float num = m_modificableDeDamperOnWeigth.ModificarValor(1f);
			minDamperOnWeigth = config.minDamperOnWeigth * num;
			medDamperOnWeigth = config.medDamperOnWeigth * num;
			maxDamperOnWeigth = config.maxDamperOnWeigth * num;
		}

		private static MapaDeDesgasteDeHole.PointMod ObtenerMod(int puntoID, MapaDeDesgasteDeHole mapaDeDesgaste)
		{
			return puntoID switch
			{
				0 => mapaDeDesgaste.modificadores._12, 
				1 => mapaDeDesgaste.modificadores._6, 
				2 => mapaDeDesgaste.modificadores._3, 
				3 => mapaDeDesgaste.modificadores._9, 
				4 => mapaDeDesgaste.modificadores._130, 
				5 => mapaDeDesgaste.modificadores._430, 
				6 => mapaDeDesgaste.modificadores._1030, 
				7 => mapaDeDesgaste.modificadores._730, 
				_ => throw new ArgumentOutOfRangeException(puntoID.ToString()), 
			};
		}

		protected abstract void UpdateHarPoints();

		protected static void UpdateHardPoint(string HardPointID, BoneStretchedChain m_hole, HoleFondoHitSkin m_fondo, float passResistanceMod, float desgaste, float desgastePorSegundoMod, float minDamperOnWeigth, float medDamperOnWeigth, float maxDamperOnWeigth)
		{
			if (m_hole.hardPoints.TryGetValue(HardPointID, out var value))
			{
				float num = 0f;
				float anchuraVirtualUnClampWeigth = m_hole.anchuraVirtualUnClampWeigth;
				float num2 = MathfExtension.InverseLerpConMedio(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, anchuraVirtualUnClampWeigth);
				num += num2 * 0.75f;
				float motionVirtualUnClampWeigth = m_hole.motionVirtualUnClampWeigth;
				float num3 = MathfExtension.InverseLerpConMedio(minDamperOnWeigth, medDamperOnWeigth, maxDamperOnWeigth, motionVirtualUnClampWeigth);
				num += num3 * 0.25f;
				num = num.OutPow(3f);
				value.resistenciaMod = num;
				if (m_fondo.checksDeCollisionesDicc.TryGetValue(HardPointID, out var value2))
				{
					value.desgaste += value2.lastPenetrationWeightSpacial * value.maxDesgastePorSegundo * desgastePorSegundoMod * Time.deltaTime * (1f + desgaste * 0.1f);
					value.desgaste = Mathf.Clamp01(value.desgaste);
					value.resistenciaMod = Mathf.Clamp01(value.resistenciaMod - value.desgaste);
				}
				value.passResistenciaMod = value.resistenciaMod * passResistanceMod;
			}
		}
	}
}
