using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Controladores
{
	public class ControlladorDePielesPorPlacerYDesgaste : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Par
		{
			public ModificadorDeFloat mod;

			public float target = 1f;
		}

		[Serializable]
		public class Config
		{
			[Serializable]
			public class AgujeroConfig : ItemConfig
			{
				[Range(1f, 100f)]
				public float desgasteAlcualSeReduceLaFriccionASuMinimo;

				[Range(0f, 1f)]
				public float placerVsDesgaste = 0.666f;
			}

			[Serializable]
			public class ItemConfig
			{
				[Range(0f, 1f)]
				public float friccionMinimaMod;

				[Range(1f, 100f)]
				public float placerAlcualSeReduceLaFriccionASuMinimo;
			}

			[NonSerialized]
			public float aumentoPorSegundoSudor = 0.05f;

			[NonSerialized]
			public float disminucionPorSegundoSudor = 0.00666f;

			[NonSerialized]
			public float aumentoPorSegundoMoco = 0.04f;

			[NonSerialized]
			public float disminucionPorSegundoMoco = 0.00333f;

			public ItemConfig piel = new ItemConfig
			{
				friccionMinimaMod = 0f,
				placerAlcualSeReduceLaFriccionASuMinimo = 75f
			};

			public ItemConfig senos = new ItemConfig
			{
				friccionMinimaMod = 0f,
				placerAlcualSeReduceLaFriccionASuMinimo = 75f
			};

			public ItemConfig pezones = new ItemConfig
			{
				friccionMinimaMod = 0.5f,
				placerAlcualSeReduceLaFriccionASuMinimo = 75f
			};

			public ItemConfig nalgas = new ItemConfig
			{
				friccionMinimaMod = 0.25f,
				placerAlcualSeReduceLaFriccionASuMinimo = 85f
			};

			public AgujeroConfig vag = new AgujeroConfig
			{
				friccionMinimaMod = 0.666f,
				placerAlcualSeReduceLaFriccionASuMinimo = 90f,
				desgasteAlcualSeReduceLaFriccionASuMinimo = 33f,
				placerVsDesgaste = 0.66f
			};

			public AgujeroConfig anus = new AgujeroConfig
			{
				friccionMinimaMod = 0.666f,
				placerAlcualSeReduceLaFriccionASuMinimo = 95f,
				desgasteAlcualSeReduceLaFriccionASuMinimo = 66f,
				placerVsDesgaste = 0.33f
			};

			public AgujeroConfig labia = new AgujeroConfig
			{
				friccionMinimaMod = 0.666f,
				placerAlcualSeReduceLaFriccionASuMinimo = 90f,
				desgasteAlcualSeReduceLaFriccionASuMinimo = 33f,
				placerVsDesgaste = 0.66f
			};
		}

		public Config config = new Config();

		private Placer m_placer;

		private HolesControllersCollection m_holeControllers;

		private ControlladorDeFriccionDePiel m_controller;

		private Personalidad m_Personalidad;

		[ReadOnlyUI]
		[SerializeField]
		private Par m_pielesData = new Par();

		[ReadOnlyUI]
		[SerializeField]
		private Par m_senosData = new Par();

		[ReadOnlyUI]
		[SerializeField]
		private Par m_pezonesData = new Par();

		[ReadOnlyUI]
		[SerializeField]
		private Par m_nalgasData = new Par();

		[ReadOnlyUI]
		[SerializeField]
		private Par m_vagData = new Par();

		[ReadOnlyUI]
		[SerializeField]
		private Par m_anusData = new Par();

		[ReadOnlyUI]
		[SerializeField]
		private Par m_labiaData = new Par();

		public override int updateEvent1Index => 0;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_placer = this.GetComponentEnRoot<Placer>();
			m_holeControllers = this.GetComponentEnRoot<HolesControllersCollection>();
			m_controller = this.GetComponentEnRoot<ControlladorDeFriccionDePiel>();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_placer == null)
			{
				throw new ArgumentNullException("m_placer", "m_placer null reference.");
			}
			if (m_holeControllers == null)
			{
				throw new ArgumentNullException("m_holeControllers", "m_holeControllers null reference.");
			}
			if (m_controller == null)
			{
				throw new ArgumentNullException("m_controller", "m_controller null reference.");
			}
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_pielesData.mod = m_controller.pielModificable.ObtenerModificadorNotNull(this);
			m_senosData.mod = m_controller.senosModificable.ObtenerModificadorNotNull(this);
			m_pezonesData.mod = m_controller.pezonesModificable.ObtenerModificadorNotNull(this);
			m_nalgasData.mod = m_controller.nalgasModificable.ObtenerModificadorNotNull(this);
			m_vagData.mod = m_controller.vagModificable.ObtenerModificadorNotNull(this);
			m_anusData.mod = m_controller.anusModificable.ObtenerModificadorNotNull(this);
			m_labiaData.mod = m_controller.labiaModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_pielesData?.mod?.TryRemoverDeOwner();
			m_senosData?.mod?.TryRemoverDeOwner();
			m_pezonesData?.mod?.TryRemoverDeOwner();
			m_nalgasData?.mod?.TryRemoverDeOwner();
			m_vagData?.mod?.TryRemoverDeOwner();
			m_anusData?.mod?.TryRemoverDeOwner();
			m_labiaData?.mod?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			float total = m_placer.value.total;
			float desgasteProcentaje = m_holeControllers.vagController.motion.currentAI * 100f;
			float desgasteProcentaje2 = m_holeControllers.anusController.motion.currentAI * 100f;
			float sudorPegajosoMod = TraitMod(TraitHumano.sudorGrasoso);
			float mocosaMod = TraitMod(TraitHumano.mocosidad);
			UpdateData(m_pielesData.mod, ref m_pielesData.target, config.piel, total, sudorPegajosoMod);
			UpdateData(m_senosData.mod, ref m_senosData.target, config.senos, total, sudorPegajosoMod);
			UpdateData(m_pezonesData.mod, ref m_pezonesData.target, config.pezones, total, sudorPegajosoMod);
			UpdateData(m_nalgasData.mod, ref m_nalgasData.target, config.nalgas, total, sudorPegajosoMod);
			UpdateData(m_vagData.mod, ref m_vagData.target, config.vag, total, desgasteProcentaje, mocosaMod);
			UpdateData(m_labiaData.mod, ref m_labiaData.target, config.labia, total, desgasteProcentaje, mocosaMod);
			UpdateData(m_anusData.mod, ref m_anusData.target, config.anus, total, desgasteProcentaje2, mocosaMod);
			UpdateToTargets();
		}

		private void UpdateToTargets()
		{
			LerpTargetEnTime(m_pielesData, config.disminucionPorSegundoSudor, config.aumentoPorSegundoSudor);
			LerpTargetEnTime(m_senosData, config.disminucionPorSegundoSudor, config.aumentoPorSegundoSudor);
			LerpTargetEnTime(m_pezonesData, config.disminucionPorSegundoSudor, config.aumentoPorSegundoSudor);
			LerpTargetEnTime(m_nalgasData, config.disminucionPorSegundoSudor, config.aumentoPorSegundoSudor);
			LerpTargetEnTime(m_vagData, config.disminucionPorSegundoMoco, config.aumentoPorSegundoMoco);
			LerpTargetEnTime(m_labiaData, config.disminucionPorSegundoMoco, config.aumentoPorSegundoMoco);
			LerpTargetEnTime(m_anusData, config.disminucionPorSegundoMoco, config.aumentoPorSegundoMoco);
		}

		private static void LerpTargetEnTime(Par par, float cambioPorSegundoAumentando, float cambioPorSegundoDisminuyendo)
		{
			par.mod.valor.valor = LerpTargetEnTime(par.target, par.mod.valor.valor, cambioPorSegundoAumentando, cambioPorSegundoDisminuyendo);
		}

		private static float LerpTargetEnTime(float target, float current, float cambioPorSegundoAumentando, float cambioPorSegundoDisminuyendo)
		{
			if (target > current)
			{
				return LerpTargetEnTime(target, current, cambioPorSegundoAumentando);
			}
			if (target < current)
			{
				return LerpTargetEnTime(target, current, cambioPorSegundoDisminuyendo);
			}
			return target;
		}

		private static float LerpTargetEnTime(float target, float current, float cambioPorSegundo)
		{
			return Mathf.MoveTowards(current, target, Time.deltaTime * cambioPorSegundo);
		}

		private static void UpdateData(ModificadorDeFloat mod, ref float targetVal, Config.ItemConfig config, float placerProcentaje, float sudorPegajosoMod)
		{
			float t = Mathf.InverseLerp(0f, config.placerAlcualSeReduceLaFriccionASuMinimo * sudorPegajosoMod, placerProcentaje);
			float num = Mathf.Lerp(1f, config.friccionMinimaMod, t);
			targetVal = num;
		}

		private static void UpdateData(ModificadorDeFloat mod, ref float targetVal, Config.AgujeroConfig config, float placerProcentaje, float desgasteProcentaje, float mocosaMod)
		{
			float t = Mathf.InverseLerp(0f, config.placerAlcualSeReduceLaFriccionASuMinimo * mocosaMod, placerProcentaje);
			float t2 = Mathf.InverseLerp(0f, config.desgasteAlcualSeReduceLaFriccionASuMinimo, desgasteProcentaje);
			float num = Mathf.Lerp(1f, config.friccionMinimaMod, t);
			float num2 = Mathf.Lerp(1f, config.friccionMinimaMod, t2);
			float num3 = 1f - config.placerVsDesgaste;
			num *= config.placerVsDesgaste;
			num2 *= num3;
			targetVal = num + num2;
		}

		private float TraitMod(TraitHumano trait)
		{
			HumanTraitScore traitScore = m_Personalidad.GetTraitScore(trait);
			return traitScore switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 0.8f, 
				HumanTraitScore.muyAlto => 0.6666f, 
				HumanTraitScore.bajo => 1.25f, 
				HumanTraitScore.muyBajo => 1.5f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}
	}
}
