using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores.Pieles;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Skins.Globales;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen
{
	public class ControlladorDeSkinDeAcumulacionDeSemenEnHoles : CustomUpdatedMonobehaviourBase
	{
		private const string semenKey = "Smen";

		private const string semenVagValueKey = "VagV";

		private const string semenAnusValueKey = "AnuV";

		private const string semenVagDateKey = "VagD";

		private const string semenAnusDateKey = "AnuD";

		private const string semenVagIndexKey = "VagI";

		private const string semenAnusIndexKey = "AnuI";

		private SemenParaAnus m_SemenParaAnus;

		private SemenParaVag m_SemenParaVag;

		private ControlladorDeSemenParaAnusInternal m_ControlladorDeSemenParaAnusInternal;

		private ControlladorDeSemenParaVagInternal m_ControlladorDeSemenParaVagInternal;

		private MemoriaDeCharacterGeneralPermanente m_MemoriaDeCharacterGeneralPermanente;

		private CoolDown m_currentSessionCooldDown = new CoolDown();

		[SerializeField]
		[ReadOnlyUI]
		private float m_sessionWeightAnusMax;

		[SerializeField]
		[ReadOnlyUI]
		private float m_sessionWeightVagMax;

		[SerializeField]
		[ReadOnlyUI]
		private int m_AnusSkinIndex = -1;

		[SerializeField]
		[ReadOnlyUI]
		private int m_VagSkinIndex = -1;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastSessionWeightAnus;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastSessionWeightVag;

		[SerializeField]
		[ReadOnlyUI]
		private UDateTime m_lastSessionWeightAnusDate;

		[SerializeField]
		[ReadOnlyUI]
		private UDateTime m_lastSessionWeightVagDate;

		[SerializeField]
		[ReadOnlyUI]
		private double m_lastSessionWeightAnusDays;

		[SerializeField]
		[ReadOnlyUI]
		private double m_lastSessionWeightVagDays;

		private GlobalUpdater.Corrutina m_updateWeightRutineAnus;

		private (float targetW, int semenSkinIndex) m_rutineDataAnus;

		private GlobalUpdater.Corrutina m_updateWeightRutineVag;

		private (float targetW, int semenSkinIndex) m_rutineDataVag;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_rutineDataAnus = (targetW: -1f, semenSkinIndex: -1);
			m_rutineDataVag = (targetW: -1f, semenSkinIndex: -1);
			SetYieldStart();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updateWeightRutineAnus?.Stop();
			m_updateWeightRutineVag?.Stop();
			m_rutineDataAnus = (targetW: -1f, semenSkinIndex: -1);
			m_rutineDataVag = (targetW: -1f, semenSkinIndex: -1);
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!Singleton<TiempoDeJuego>.IsInScene || !Singleton<TiempoDeJuego>.instance.firstLoaded)
			{
				yield return null;
			}
			m_SemenParaAnus = this.GetComponentEnRoot<SemenParaAnus>();
			m_SemenParaVag = this.GetComponentEnRoot<SemenParaVag>();
			m_MemoriaDeCharacterGeneralPermanente = this.GetComponentEnRoot<MemoriaDeCharacterGeneralPermanente>();
			m_ControlladorDeSemenParaAnusInternal = this.GetComponentEnRoot<ControlladorDeSemenParaAnusInternal>();
			m_ControlladorDeSemenParaVagInternal = this.GetComponentEnRoot<ControlladorDeSemenParaVagInternal>();
			while (m_SemenParaAnus == null)
			{
				yield return null;
				m_SemenParaAnus = this.GetComponentEnRoot<SemenParaAnus>();
			}
			while (m_SemenParaVag == null)
			{
				yield return null;
				m_SemenParaVag = this.GetComponentEnRoot<SemenParaVag>();
			}
			while (m_MemoriaDeCharacterGeneralPermanente == null)
			{
				yield return null;
				m_MemoriaDeCharacterGeneralPermanente = this.GetComponentEnRoot<MemoriaDeCharacterGeneralPermanente>();
			}
			while (m_ControlladorDeSemenParaAnusInternal == null)
			{
				yield return null;
				m_ControlladorDeSemenParaAnusInternal = this.GetComponentEnRoot<ControlladorDeSemenParaAnusInternal>();
			}
			while (m_ControlladorDeSemenParaVagInternal == null)
			{
				yield return null;
				m_ControlladorDeSemenParaVagInternal = this.GetComponentEnRoot<ControlladorDeSemenParaVagInternal>();
			}
			while (!m_SemenParaAnus.isStared)
			{
				yield return null;
			}
			while (!m_SemenParaVag.isStared)
			{
				yield return null;
			}
			while (!m_MemoriaDeCharacterGeneralPermanente.owner.isMemoryLoaded)
			{
				yield return null;
			}
			m_MemoriaDeCharacterGeneralPermanente.saving += M_MemoriaDeCharacterGeneralPermanente_saving;
			m_lastSessionWeightAnus = MemoriaDeCharacterBase.LeerFloat(m_MemoriaDeCharacterGeneralPermanente, "Smen", "AnuV", 0f);
			m_lastSessionWeightVag = MemoriaDeCharacterBase.LeerFloat(m_MemoriaDeCharacterGeneralPermanente, "Smen", "VagV", 0f);
			m_AnusSkinIndex = MemoriaDeCharacterBase.LeerInt(m_MemoriaDeCharacterGeneralPermanente, "Smen", "AnuI", UnityEngine.Random.Range(0, Singleton<SemenSkinsParaHoleInternals>.instance.anus.prefabs.Count));
			m_VagSkinIndex = MemoriaDeCharacterBase.LeerInt(m_MemoriaDeCharacterGeneralPermanente, "Smen", "VagI", UnityEngine.Random.Range(0, Singleton<SemenSkinsParaHoleInternals>.instance.vag.prefabs.Count));
			m_lastSessionWeightAnus = Mathf.Clamp01(m_lastSessionWeightAnus);
			m_lastSessionWeightVag = Mathf.Clamp01(m_lastSessionWeightVag);
			m_lastSessionWeightAnusDate = MemoriaDeCharacterBase.Leer(m_MemoriaDeCharacterGeneralPermanente, "Smen", "AnuD");
			m_lastSessionWeightVagDate = MemoriaDeCharacterBase.Leer(m_MemoriaDeCharacterGeneralPermanente, "Smen", "VagD");
			DateTime now = Singleton<TiempoDeJuego>.instance.now;
			m_lastSessionWeightVagDays = (now - m_lastSessionWeightVagDate).TotalDays;
			m_lastSessionWeightAnusDays = (now - m_lastSessionWeightAnusDate).TotalDays;
			m_lastSessionWeightAnus *= (float)MathfExtension.InverseLerp(3.0, 0.0, m_lastSessionWeightAnusDays);
			m_lastSessionWeightVag *= (float)MathfExtension.InverseLerp(7.0, 0.0, m_lastSessionWeightVagDays);
		}

		private void M_MemoriaDeCharacterGeneralPermanente_saving(MemoriaDeCharacterBase obj)
		{
			string data = UDateTime.Serialize(Singleton<TiempoDeJuego>.instance.now);
			MemoriaDeCharacterBase.Registrar(m_MemoriaDeCharacterGeneralPermanente, "Smen", "AnuD", data);
			MemoriaDeCharacterBase.Registrar(m_MemoriaDeCharacterGeneralPermanente, "Smen", "VagD", data);
			MemoriaDeCharacterBase.Registrar(m_MemoriaDeCharacterGeneralPermanente, "Smen", "AnuV", Mathf.Clamp01(m_lastSessionWeightAnus + m_sessionWeightAnusMax));
			MemoriaDeCharacterBase.Registrar(m_MemoriaDeCharacterGeneralPermanente, "Smen", "VagV", Mathf.Clamp01(m_lastSessionWeightVag + m_sessionWeightVagMax));
			MemoriaDeCharacterBase.Registrar(m_MemoriaDeCharacterGeneralPermanente, "Smen", "AnuI", m_AnusSkinIndex);
			MemoriaDeCharacterBase.Registrar(m_MemoriaDeCharacterGeneralPermanente, "Smen", "VagI", m_VagSkinIndex);
		}

		public override void OnUpdateEvent1()
		{
			if (!m_currentSessionCooldDown.isOn)
			{
				m_SemenParaAnus.MililitrosAcumulados(TipoDeSemen.semen, out var _, out var weight);
				m_SemenParaVag.MililitrosAcumulados(TipoDeSemen.semen, out var _, out var weight2);
				m_sessionWeightAnusMax = Mathf.Max(weight, m_sessionWeightAnusMax);
				m_sessionWeightVagMax = Mathf.Max(weight2, m_sessionWeightVagMax);
				(float, int) tuple = (Mathf.Clamp01(m_lastSessionWeightAnus + m_sessionWeightAnusMax), m_AnusSkinIndex);
				(float, int) tuple2 = (Mathf.Clamp01(m_lastSessionWeightVag + m_sessionWeightVagMax), m_VagSkinIndex);
				(float, int) tuple3 = tuple;
				(float, int) rutineDataAnus = m_rutineDataAnus;
				if (tuple3.Item1 != rutineDataAnus.Item1 || tuple3.Item2 != rutineDataAnus.Item2)
				{
					m_rutineDataAnus = tuple;
					m_updateWeightRutineAnus?.Stop();
					m_updateWeightRutineAnus = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, m_rutineDataAnus, this, UpdateWeightRutine(m_rutineDataAnus, m_ControlladorDeSemenParaAnusInternal));
				}
				(float, int) tuple4 = tuple2;
				rutineDataAnus = m_rutineDataVag;
				if (tuple4.Item1 != rutineDataAnus.Item1 || tuple4.Item2 != rutineDataAnus.Item2)
				{
					m_rutineDataVag = tuple2;
					m_updateWeightRutineVag?.Stop();
					m_updateWeightRutineVag = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, m_rutineDataVag, this, UpdateWeightRutine(m_rutineDataVag, m_ControlladorDeSemenParaVagInternal));
				}
				m_currentSessionCooldDown.ApplyNext(0.333f.Random(0.1f));
			}
		}

		private static IEnumerator UpdateWeightRutine((float targetW, int semenSkinIndex) data, ControlladorDeSemenParaInternalHole controller)
		{
			if (controller.skinIndex < 0 || data.semenSkinIndex != controller.skinIndex)
			{
				controller.SetSkinIndex(data.semenSkinIndex);
			}
			if (data.targetW > 0f)
			{
				controller.TryLoad();
			}
			float sW = controller.w;
			while (!data.targetW.AlmostEqualV2(controller.w))
			{
				sW = Mathf.MoveTowards(sW, data.targetW, Time.deltaTime * 0.2f);
				controller.UpdateWeight(sW);
				yield return null;
			}
			if (controller.w <= 0f)
			{
				controller.Clear();
			}
		}
	}
}
