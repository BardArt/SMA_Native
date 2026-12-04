using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags;
using Assets._ReusableScripts.CuchiCuchi.Skins;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControlladorDeFriccionDePiel : CustomUpdatedMonobehaviourBase
	{
		public ModificableDeFloat pielModificable = new ModificableDeFloat(1f);

		public ModificableDeFloat senosModificable = new ModificableDeFloat(1f);

		public ModificableDeFloat pezonesModificable = new ModificableDeFloat(1f);

		public ModificableDeFloat nalgasModificable = new ModificableDeFloat(1f);

		public ModificableDeFloat vagModificable = new ModificableDeFloat(1f);

		public ModificableDeFloat labiaModificable = new ModificableDeFloat(1f);

		public ModificableDeFloat anusModificable = new ModificableDeFloat(1f);

		private FemaleChar m_char;

		private List<Tuple<HitSkin, ModificadorDeFloat>> m_pielesData = new List<Tuple<HitSkin, ModificadorDeFloat>>();

		private List<Tuple<HitSkin, ModificadorDeFloat>> m_senosData = new List<Tuple<HitSkin, ModificadorDeFloat>>();

		private List<Tuple<HitSkin, ModificadorDeFloat>> m_pezonesData = new List<Tuple<HitSkin, ModificadorDeFloat>>();

		private List<Tuple<HitSkin, ModificadorDeFloat>> m_nalgasData = new List<Tuple<HitSkin, ModificadorDeFloat>>();

		private Tuple<VagHole, ModificadorDeFloat> m_vagData;

		private Tuple<AnusHole, ModificadorDeFloat> m_anusData;

		private Tuple<VagLabia, ModificadorDeFloat> m_labiaData;

		public override int updateEvent1Index => 1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_char = this.GetComponentEnRoot<FemaleChar>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			if (m_char.isStared)
			{
				throw new InvalidOperationException();
			}
			m_char.stared += M_char_stared;
			SetManualStart();
		}

		private void M_char_stared(object obj)
		{
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			VagHole componentEnRoot = this.GetComponentEnRoot<VagHole>();
			AnusHole componentEnRoot2 = this.GetComponentEnRoot<AnusHole>();
			VagLabia componentEnRoot3 = this.GetComponentEnRoot<VagLabia>();
			List<HitSkin> list = new List<HitSkin>();
			List<HitSkin> m_senos = new List<HitSkin>();
			List<HitSkin> m_pezones = new List<HitSkin>();
			List<HitSkin> m_nalgas = new List<HitSkin>();
			foreach (HitSkinBasica hitSkin2 in m_char.femaleSkins.hitSkins.hitSkins)
			{
				HitSkin hitSkin = hitSkin2 as HitSkin;
				if (!(hitSkin == null))
				{
					list.Add(hitSkin);
				}
			}
			if (m_char.femaleSkins.hitSkins.partes.senos000.l != null)
			{
				m_senos.Add(m_char.femaleSkins.hitSkins.partes.senos000.l);
			}
			if (m_char.femaleSkins.hitSkins.partes.senos000.r != null)
			{
				m_senos.Add(m_char.femaleSkins.hitSkins.partes.senos000.r);
			}
			if (m_char.femaleSkins.hitSkins.partes.senos001.l != null)
			{
				m_senos.Add(m_char.femaleSkins.hitSkins.partes.senos001.l);
			}
			if (m_char.femaleSkins.hitSkins.partes.senos001.r != null)
			{
				m_senos.Add(m_char.femaleSkins.hitSkins.partes.senos001.r);
			}
			if (m_char.femaleSkins.hitSkins.partes.senos002.l != null)
			{
				m_pezones.Add(m_char.femaleSkins.hitSkins.partes.senos002.l);
			}
			if (m_char.femaleSkins.hitSkins.partes.senos002.r != null)
			{
				m_pezones.Add(m_char.femaleSkins.hitSkins.partes.senos002.r);
			}
			if (m_char.femaleSkins.hitSkins.partes.nalgas.l != null)
			{
				m_nalgas.Add(m_char.femaleSkins.hitSkins.partes.nalgas.l);
			}
			if (m_char.femaleSkins.hitSkins.partes.nalgas.r != null)
			{
				m_nalgas.Add(m_char.femaleSkins.hitSkins.partes.nalgas.r);
			}
			list.RemoveAll((HitSkin h) => m_senos.Contains(h));
			list.RemoveAll((HitSkin h) => m_pezones.Contains(h));
			list.RemoveAll((HitSkin h) => m_nalgas.Contains(h));
			LoadList(m_pielesData, list, this);
			LoadList(m_senosData, m_senos, this);
			LoadList(m_pezonesData, m_pezones, this);
			LoadList(m_nalgasData, m_nalgas, this);
			if ((bool)componentEnRoot)
			{
				m_vagData = new Tuple<VagHole, ModificadorDeFloat>(componentEnRoot, componentEnRoot.modificableDeFriccionGeneral.ObtenerModificadorNotNull(this));
			}
			if ((bool)componentEnRoot2)
			{
				m_anusData = new Tuple<AnusHole, ModificadorDeFloat>(componentEnRoot2, componentEnRoot2.modificableDeFriccionGeneral.ObtenerModificadorNotNull(this));
			}
			if ((bool)componentEnRoot3)
			{
				m_labiaData = new Tuple<VagLabia, ModificadorDeFloat>(componentEnRoot3, componentEnRoot3.modificableDeFriccionGeneral.ObtenerModificadorNotNull(this));
			}
		}

		private static void LoadList(List<Tuple<HitSkin, ModificadorDeFloat>> target, List<HitSkin> skins, ControlladorDeFriccionDePiel context)
		{
			foreach (HitSkin skin in skins)
			{
				ModificadorDeFloat item = skin.modificableDeFriccionGeneral.ObtenerModificadorNotNull(context);
				Tuple<HitSkin, ModificadorDeFloat> item2 = new Tuple<HitSkin, ModificadorDeFloat>(skin, item);
				target.Add(item2);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			foreach (Tuple<HitSkin, ModificadorDeFloat> pielesDatum in m_pielesData)
			{
				pielesDatum?.Item2?.TryRemoverDeOwner();
			}
			foreach (Tuple<HitSkin, ModificadorDeFloat> senosDatum in m_senosData)
			{
				senosDatum?.Item2?.TryRemoverDeOwner();
			}
			foreach (Tuple<HitSkin, ModificadorDeFloat> pezonesDatum in m_pezonesData)
			{
				pezonesDatum?.Item2?.TryRemoverDeOwner();
			}
			foreach (Tuple<HitSkin, ModificadorDeFloat> nalgasDatum in m_nalgasData)
			{
				nalgasDatum?.Item2?.TryRemoverDeOwner();
			}
			m_vagData?.Item2?.TryRemoverDeOwner();
			m_anusData?.Item2?.TryRemoverDeOwner();
			m_labiaData?.Item2?.TryRemoverDeOwner();
			m_pielesData.Clear();
			m_senosData.Clear();
			m_pezonesData.Clear();
			m_nalgasData.Clear();
			m_vagData = null;
			m_anusData = null;
			m_labiaData = null;
		}

		public override void OnUpdateEvent1()
		{
			UpdateData(m_pielesData, pielModificable);
			UpdateData(m_senosData, senosModificable);
			UpdateData(m_pezonesData, pezonesModificable);
			UpdateData(m_nalgasData, nalgasModificable);
			if (m_vagData != null)
			{
				UpdateData(m_vagData.Item2, vagModificable);
			}
			if (m_labiaData != null)
			{
				UpdateData(m_labiaData.Item2, labiaModificable);
			}
			if (m_anusData != null)
			{
				UpdateData(m_anusData.Item2, anusModificable);
			}
		}

		private static void UpdateData(List<Tuple<HitSkin, ModificadorDeFloat>> data, ModificableDeFloat modificable)
		{
			float valor = modificable.ModificarValor(1f);
			for (int i = 0; i < data.Count; i++)
			{
				data[i].Item2.valor.valor = valor;
			}
		}

		private static void UpdateData(ModificadorDeFloat mod, ModificableDeFloat modificable)
		{
			float valor = modificable.ModificarValor(1f);
			mod.valor.valor = valor;
		}
	}
}
