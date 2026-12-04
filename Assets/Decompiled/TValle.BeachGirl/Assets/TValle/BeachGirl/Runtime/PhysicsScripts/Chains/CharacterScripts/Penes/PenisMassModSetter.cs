using System;
using System.Collections.Generic;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Penes
{
	[RequireComponent(typeof(IPene))]
	[RequireComponent(typeof(PenisLinearChain))]
	public class PenisMassModSetter : CustomMonobehaviour
	{
		public Func<float> pelvisMassGetter;

		private IPene m_penis;

		private PenisLinearChain m_chain;

		[SerializeField]
		private List<ModificadorDeFloat> m_mods = new List<ModificadorDeFloat>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_chain = GetComponent<PenisLinearChain>();
			m_penis = GetComponent<IPene>();
			if (m_penis == null)
			{
				throw new ArgumentNullException("m_penis", "m_penis null reference.");
			}
			if (m_chain == null)
			{
				throw new ArgumentNullException("m_chain", "m_chain null reference.");
			}
			if (!m_chain.isStared)
			{
				throw new InvalidOperationException();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (pelvisMassGetter == null)
			{
				throw new ArgumentNullException("pelvisMassGetter", "pelvisMassGetter null reference.");
			}
			Initiate();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_chain)
			{
				m_chain.updatedTotalMass -= M_chain_updatedTotalMass;
			}
			m_mods.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
		}

		private void Initiate()
		{
			MassModifier componentNotNull = m_chain.rootPunto.principal.GetComponentNotNull<MassModifier>();
			m_mods.Add(componentNotNull.modificable.ObtenerModificadorNotNull(this));
			for (int i = 0; i < m_chain.puntosExcluyendoRootList.Count; i++)
			{
				MassModifier componentNotNull2 = m_chain.puntosExcluyendoRootList[i].principal.GetComponentNotNull<MassModifier>();
				m_mods.Add(componentNotNull2.modificable.ObtenerModificadorNotNull(this));
			}
			M_chain_updatedTotalMass(m_chain);
			m_chain.updatedTotalMass += M_chain_updatedTotalMass;
		}

		private void M_chain_updatedTotalMass(PenisLinearChain obj)
		{
			int cantidad = m_chain.cantidadDePuntos + 1;
			UpdateMassMod(0, cantidad, obj, m_chain.rootPunto, m_mods[0]);
			for (int i = 0; i < m_chain.puntosExcluyendoRootList.Count; i++)
			{
				int index = i + 1;
				UpdateMassMod(index, cantidad, obj, m_chain.puntosExcluyendoRootList[i], m_mods[index]);
			}
		}

		private void UpdateMassMod(int index, int cantidad, PenisLinearChain obj, PenisPoint item, ModificadorDeFloat mod)
		{
			float num = Mathf.Lerp(0.75f, 1f, Mathf.InverseLerp(cantidad, 1f, index + 1));
			float num2 = pelvisMassGetter() * num * (m_penis.currentRealErectionValue / 100f) + obj.totalMass;
			mod.valor.valor = num2 / item.principal.mass;
		}
	}
}
