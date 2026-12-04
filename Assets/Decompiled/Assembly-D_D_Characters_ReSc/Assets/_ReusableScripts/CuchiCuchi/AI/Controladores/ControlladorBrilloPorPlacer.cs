using System;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Controladores
{
	public sealed class ControlladorBrilloPorPlacer : CustomUpdatedMonobehaviourBase
	{
		public enum Estado
		{
			mantenido,
			aumentando,
			disminuyendo
		}

		[Serializable]
		public struct Valores
		{
			public float rostroDetail;

			public float cuerpoDetail;

			public float vagDetail;

			public float anusDetail;

			public float labiosDetail;

			public float pezonesDetail;

			public float main;

			public float pezones;

			public float labios;

			public float vag;

			public float anus;

			public static Valores one => new Valores
			{
				rostroDetail = 1f,
				cuerpoDetail = 1f,
				vagDetail = 1f,
				anusDetail = 1f,
				labiosDetail = 1f,
				pezonesDetail = 1f,
				main = 1f,
				pezones = 1f,
				labios = 1f,
				vag = 1f,
				anus = 1f
			};
		}

		[Serializable]
		public class Config
		{
			[Serializable]
			public struct Range
			{
				[Range(0f, 100f)]
				public float start;

				[Range(0f, 150f)]
				public float end;
			}

			public Range rostroDetail = new Range
			{
				start = 5f,
				end = 50f
			};

			public Range cuerpoDetail = new Range
			{
				start = 10f,
				end = 60f
			};

			public Range labiosDetail = new Range
			{
				start = 15f,
				end = 65f
			};

			public Range pezonesDetail = new Range
			{
				start = 15f,
				end = 65f
			};

			public Range vagDetail = new Range
			{
				start = 20f,
				end = 70f
			};

			public Range anusDetail = new Range
			{
				start = 25f,
				end = 75f
			};

			public Range main = new Range
			{
				start = 40f,
				end = 90f
			};

			public Range labios = new Range
			{
				start = 45f,
				end = 91f
			};

			public Range pezones = new Range
			{
				start = 50f,
				end = 92f
			};

			public Range vag = new Range
			{
				start = 55f,
				end = 80f
			};

			public Range anus = new Range
			{
				start = 99f,
				end = 150f
			};

			[Range(0f, 10f)]
			public float maxBrilloCuerpo = 1.666f;

			[Range(0f, 10f)]
			public float maxBrilloVag = 3f;

			[Range(0f, 10f)]
			public float maxBrilloAnus = 2.5f;

			[Range(0f, 10f)]
			public float maxBrilloPezones = 1.5f;

			[Range(0f, 10f)]
			public float maxBrilloLabios = 1.25f;

			[Range(0f, 10f)]
			public float maxBrilloVagDetail = 2f;

			[Range(0f, 10f)]
			public float maxBrilloAnusDetail = 1.5f;

			public float aumentoPorSegundo = 0.05f;

			public float disminucionPorSegundoOxigeno = 0.00666f;

			public float disminucionPorSegundoPlacer = 0.01998f;
		}

		private ModificableDeFloat m_minAnusWeight = new ModificableDeFloat(0f);

		private ModificableDeFloat m_minVagWeight = new ModificableDeFloat(0f);

		public Config config = new Config();

		[SerializeField]
		[ReadOnlyUI]
		private Character m_Character;

		[SerializeField]
		[ReadOnlyUI]
		private Valores m_currentBrillos;

		[SerializeField]
		[ReadOnlyUI]
		private Valores m_targetBrillos;

		private Placer m_placer;

		private ICharacterRespirador m_respirador;

		private float m_lastValuePorPlacer;

		private Estado m_lastEstadoPorPlacer;

		private float m_lastValuePorOxigeno;

		private Estado m_lastEstadoPorOxigeno;

		private float m_lastTime;

		private Personalidad m_Personalidad;

		private ControlladorDeFemalePielBrillo m_ControlladorDeFemalePielIndividuales;

		private ModificadorDeFloat m_anusDetailMod;

		private ModificadorDeFloat m_vagDetailMod;

		private ModificadorDeFloat m_faceDetailMod;

		private ModificadorDeFloat m_bodyDetailMod;

		private ModificadorDeFloat m_labiosDetailMod;

		private ModificadorDeFloat m_pezonesDetailMod;

		private ModificadorDeFloat m_MainMod;

		private ModificadorDeFloat m_PezonesMod;

		private ModificadorDeFloat m_LabiosMod;

		private ModificadorDeFloat m_VagMod;

		private ModificadorDeFloat m_AnusMod;

		public override int updateEvent1Index => 0;

		public ModificableDeFloat minAnusWeight => m_minAnusWeight;

		public ModificableDeFloat minVagWeight => m_minVagWeight;

		private float humedadPowerMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.humedadPower);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 2f, 
					HumanTraitScore.muyAlto => 3f, 
					HumanTraitScore.bajo => 0.5f, 
					HumanTraitScore.muyBajo => 0.333f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		private float humedadVelocidadMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.humedadVelocidad);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 2.5f, 
					HumanTraitScore.muyAlto => 5f, 
					HumanTraitScore.bajo => 0.4f, 
					HumanTraitScore.muyBajo => 0.2f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		private float humedadFacialMod => HumedadMod(TraitHumano.humedadFacial);

		private float humedadCorporalMod => HumedadMod(TraitHumano.humedadCorporal);

		private float humedadVaginalMod => HumedadMod(TraitHumano.humedadVaginal);

		private float humedadAnalMod => HumedadMod(TraitHumano.humedadAnal);

		[Obsolete("", true)]
		public float currentAnusMod => Mathf.InverseLerp(0f, config.maxBrilloAnus, m_currentBrillos.anusDetail);

		private float HumedadMod(TraitHumano trait)
		{
			HumanTraitScore traitScore = m_Personalidad.GetTraitScore(trait);
			return traitScore switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 0.75f, 
				HumanTraitScore.muyAlto => 0.666f, 
				HumanTraitScore.bajo => 1.3333334f, 
				HumanTraitScore.muyBajo => 1.5015014f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_currentBrillos = Valores.one;
			m_Character = GetComponentInParent<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_ControlladorDeFemalePielIndividuales = m_Character.GetComponentInChildren<ControlladorDeFemalePielBrillo>();
			if (m_ControlladorDeFemalePielIndividuales == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePielIndividuales", "m_ControlladorDeFemalePielIndividuales null reference.");
			}
			m_placer = m_Character.GetComponentInChildren<Placer>();
			if (m_placer == null)
			{
				throw new ArgumentNullException("m_placer", "m_placer null reference.");
			}
			m_respirador = m_Character.GetComponentInChildren<ICharacterRespirador>();
			if (m_respirador == null)
			{
				throw new ArgumentNullException("m_respirador", "m_respirador null reference.");
			}
			m_Personalidad = m_Character.GetComponentInChildren<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_anusDetailMod = m_ControlladorDeFemalePielIndividuales.anusDetail.ObtenerModificadorNotNull(this);
			m_vagDetailMod = m_ControlladorDeFemalePielIndividuales.vagDetail.ObtenerModificadorNotNull(this);
			m_faceDetailMod = m_ControlladorDeFemalePielIndividuales.headDetail.ObtenerModificadorNotNull(this);
			m_bodyDetailMod = m_ControlladorDeFemalePielIndividuales.bodyDetail.ObtenerModificadorNotNull(this);
			m_labiosDetailMod = m_ControlladorDeFemalePielIndividuales.labiosDetail.ObtenerModificadorNotNull(this);
			m_pezonesDetailMod = m_ControlladorDeFemalePielIndividuales.pezonesDetail.ObtenerModificadorNotNull(this);
			m_MainMod = m_ControlladorDeFemalePielIndividuales.main.ObtenerModificadorNotNull(this);
			m_PezonesMod = m_ControlladorDeFemalePielIndividuales.pezones.ObtenerModificadorNotNull(this);
			m_LabiosMod = m_ControlladorDeFemalePielIndividuales.labios.ObtenerModificadorNotNull(this);
			m_VagMod = m_ControlladorDeFemalePielIndividuales.vag.ObtenerModificadorNotNull(this);
			m_AnusMod = m_ControlladorDeFemalePielIndividuales.anus.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_anusDetailMod?.TryRemoverDeOwner();
			m_vagDetailMod?.TryRemoverDeOwner();
			m_faceDetailMod?.TryRemoverDeOwner();
			m_bodyDetailMod?.TryRemoverDeOwner();
			m_labiosDetailMod?.TryRemoverDeOwner();
			m_pezonesDetailMod?.TryRemoverDeOwner();
			m_MainMod?.TryRemoverDeOwner();
			m_PezonesMod?.TryRemoverDeOwner();
			m_LabiosMod?.TryRemoverDeOwner();
			m_VagMod?.TryRemoverDeOwner();
			m_AnusMod?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			float a = 0f;
			if (m_respirador.currentCanBreath && m_respirador.currentBreathFreq > 1f)
			{
				a = m_respirador.cansamientoWeight.InPow(2f) * 100f;
			}
			float total = m_placer.value.total;
			float num = Mathf.Max(a, total * 0.5f);
			float num2 = total;
			Estado lastEstadoPorPlacer = ((num2 > m_lastValuePorPlacer) ? Estado.aumentando : ((num2 < m_lastValuePorPlacer) ? Estado.disminuyendo : Estado.mantenido));
			Estado lastEstadoPorOxigeno = ((num > m_lastValuePorOxigeno) ? Estado.aumentando : ((num < m_lastValuePorOxigeno) ? Estado.disminuyendo : Estado.mantenido));
			Valores targets = default(Valores);
			Valores brillos = default(Valores);
			try
			{
				ActualizarTargetsPorPlacer(num2, ref targets);
				ActualizarTargetsPorOxigeno(num, ref targets);
				LerpTargets(ref targets, ref brillos);
				EnviarBrillos(ref brillos);
			}
			finally
			{
				m_lastTime = Time.time;
				m_lastValuePorPlacer = num2;
				m_lastValuePorOxigeno = num;
				m_lastEstadoPorPlacer = lastEstadoPorPlacer;
				m_lastEstadoPorOxigeno = lastEstadoPorOxigeno;
				m_targetBrillos = targets;
				m_currentBrillos = brillos;
			}
		}

		private void ActualizarTargetsPorPlacer(float currentPlacer, ref Valores targets)
		{
			float outPower = humedadPowerMod;
			targets.anusDetail = CalcularTarget(config.maxBrilloAnusDetail, currentPlacer, config.anusDetail.start, config.anusDetail.end, humedadAnalMod, outPower);
			targets.vagDetail = CalcularTarget(config.maxBrilloVagDetail, currentPlacer, config.vagDetail.start, config.vagDetail.end, humedadVaginalMod, outPower);
			targets.rostroDetail = CalcularTarget(config.maxBrilloCuerpo, currentPlacer, config.rostroDetail.start, config.rostroDetail.end, humedadFacialMod, outPower);
			targets.cuerpoDetail = CalcularTarget(config.maxBrilloCuerpo, currentPlacer, config.cuerpoDetail.start, config.cuerpoDetail.end, humedadCorporalMod, outPower);
			targets.labiosDetail = CalcularTarget(config.maxBrilloLabios, currentPlacer, config.labiosDetail.start, config.labiosDetail.end, humedadFacialMod, outPower);
			targets.pezonesDetail = CalcularTarget(config.maxBrilloPezones, currentPlacer, config.pezonesDetail.start, config.pezonesDetail.end, humedadCorporalMod, outPower);
			targets.anus = CalcularTarget(config.maxBrilloAnus, currentPlacer, config.anus.start, config.anus.end, humedadAnalMod, outPower, m_minAnusWeight.MaximoValorIncluyendo(0f));
			targets.vag = CalcularTarget(config.maxBrilloVag, currentPlacer, config.vag.start, config.vag.end, humedadVaginalMod, outPower, m_minVagWeight.MaximoValorIncluyendo(0f));
		}

		private void ActualizarTargetsPorOxigeno(float currentOxigeno, ref Valores targets)
		{
			float outPower = humedadPowerMod;
			targets.main = CalcularTarget(config.maxBrilloCuerpo, currentOxigeno, config.main.start, config.main.end, humedadCorporalMod, outPower);
			targets.labios = CalcularTarget(config.maxBrilloLabios, currentOxigeno, config.labios.start, config.labios.end, humedadFacialMod, outPower);
			targets.pezones = CalcularTarget(config.maxBrilloPezones, currentOxigeno, config.pezones.start, config.pezones.end, humedadCorporalMod, outPower);
		}

		private void LerpTargets(ref Valores targets, ref Valores brillos)
		{
			float num = humedadVelocidadMod;
			brillos.anusDetail = LerpTargetEnTime(targets.anusDetail, m_currentBrillos.anusDetail, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.vagDetail = LerpTargetEnTime(targets.vagDetail, m_currentBrillos.vagDetail, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.cuerpoDetail = LerpTargetEnTime(targets.cuerpoDetail, m_currentBrillos.cuerpoDetail, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.rostroDetail = LerpTargetEnTime(targets.rostroDetail, m_currentBrillos.rostroDetail, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.pezonesDetail = LerpTargetEnTime(targets.pezonesDetail, m_currentBrillos.pezonesDetail, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.labiosDetail = LerpTargetEnTime(targets.labiosDetail, m_currentBrillos.labiosDetail, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.anus = LerpTargetEnTime(targets.anus, m_currentBrillos.anus, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.vag = LerpTargetEnTime(targets.vag, m_currentBrillos.vag, config.aumentoPorSegundo * num, config.disminucionPorSegundoPlacer * num, m_lastTime);
			brillos.main = LerpTargetEnTime(targets.main, m_currentBrillos.main, config.aumentoPorSegundo * num, config.disminucionPorSegundoOxigeno * num, m_lastTime);
			brillos.pezones = LerpTargetEnTime(targets.pezones, m_currentBrillos.pezones, config.aumentoPorSegundo * num, config.disminucionPorSegundoOxigeno * num, m_lastTime);
			brillos.labios = LerpTargetEnTime(targets.labios, m_currentBrillos.labios, config.aumentoPorSegundo * num, config.disminucionPorSegundoOxigeno * num, m_lastTime);
		}

		private void EnviarBrillos(ref Valores brillos)
		{
			if (brillos.anusDetail != m_currentBrillos.anusDetail)
			{
				m_anusDetailMod.valor.valor = brillos.anusDetail;
				m_ControlladorDeFemalePielIndividuales.ActualizarAnusDetail();
			}
			if (brillos.vagDetail != m_currentBrillos.vagDetail)
			{
				m_vagDetailMod.valor.valor = brillos.vagDetail;
				m_ControlladorDeFemalePielIndividuales.ActualizarVagDetail();
			}
			if (brillos.rostroDetail != m_currentBrillos.rostroDetail)
			{
				m_faceDetailMod.valor.valor = brillos.rostroDetail;
				m_ControlladorDeFemalePielIndividuales.ActualizarHeadDetail();
			}
			if (brillos.cuerpoDetail != m_currentBrillos.cuerpoDetail)
			{
				m_bodyDetailMod.valor.valor = brillos.cuerpoDetail;
				m_ControlladorDeFemalePielIndividuales.ActualizarBodyDetail();
			}
			if (brillos.labiosDetail != m_currentBrillos.labiosDetail)
			{
				m_labiosDetailMod.valor.valor = brillos.labiosDetail;
				m_ControlladorDeFemalePielIndividuales.ActualizarLabiosDetail();
			}
			if (brillos.pezonesDetail != m_currentBrillos.pezonesDetail)
			{
				m_pezonesDetailMod.valor.valor = brillos.pezonesDetail;
				m_ControlladorDeFemalePielIndividuales.ActualizarPezonesDetail();
			}
			if (brillos.anus != m_currentBrillos.anus)
			{
				m_AnusMod.valor.valor = brillos.anus;
				m_ControlladorDeFemalePielIndividuales.ActualizarAnus();
			}
			if (brillos.vag != m_currentBrillos.vag)
			{
				m_VagMod.valor.valor = brillos.vag;
				m_ControlladorDeFemalePielIndividuales.ActualizarVag();
			}
			if (brillos.main != m_currentBrillos.main)
			{
				m_MainMod.valor.valor = brillos.main;
				m_ControlladorDeFemalePielIndividuales.ActualizarMainBrillo();
			}
			if (brillos.labios != m_currentBrillos.labios)
			{
				m_LabiosMod.valor.valor = brillos.labios;
				m_ControlladorDeFemalePielIndividuales.ActualizarLabios();
			}
			if (brillos.pezones != m_currentBrillos.pezones)
			{
				m_PezonesMod.valor.valor = brillos.pezones;
				m_ControlladorDeFemalePielIndividuales.ActualizarPezones();
			}
		}

		private static float LerpTargetEnTime(float brilloTarget, float currentBrillo, float cambioPorSegundoAumentando, float cambioPorSegundoDisminuyendo, float lastUpdateTime)
		{
			if (brilloTarget > currentBrillo)
			{
				return LerpTargetEnTime(brilloTarget, currentBrillo, cambioPorSegundoAumentando, lastUpdateTime);
			}
			if (brilloTarget < currentBrillo)
			{
				return LerpTargetEnTime(brilloTarget, currentBrillo, cambioPorSegundoDisminuyendo, lastUpdateTime);
			}
			return brilloTarget;
		}

		private static float LerpTargetEnTime(float brilloTarget, float currentBrillo, float cambioPorSegundo, float lastUpdateTime)
		{
			float num = Mathf.Max(Time.time - lastUpdateTime, 0f);
			return Mathf.MoveTowards(currentBrillo, brilloTarget, num * cambioPorSegundo);
		}

		private static float CalcularTarget(float maxBrillo, float currentPlacer, float placerParaAumentar, float placerParaMax, float modRango, float outPower, float overrideT = 0f)
		{
			float a = Mathf.InverseLerp(Mathf.Clamp(placerParaAumentar * modRango, 1f, 95f), Mathf.Min(placerParaMax * modRango, 150f), currentPlacer).OutPow(outPower);
			a = Mathf.Max(a, overrideT);
			return Mathf.Lerp(1f, maxBrillo, a);
		}
	}
}
