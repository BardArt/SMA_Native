using System;
using System.Collections;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General
{
	public class MaleMoneySetter : CustomMonobehaviour
	{
		private CoroutineCapsule m_Coroutine;

		private IMaleCharAtributos IMaleCharAtributos;

		[SerializeField]
		private ModificadorDeFloat m_outfitAdder;

		[SerializeField]
		private ModificadorDeFloat m_officedder;

		private Character m_self;

		private bool m_esGameMainCharacter;

		private IRopaManager m_ropa;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			IMaleCharAtributos = this.GetComponentEnCharacter<IMaleCharAtributos>();
			if (IMaleCharAtributos == null)
			{
				throw new ArgumentNullException("IMaleCharAtributos", "IMaleCharAtributos null reference.");
			}
			m_self = GetComponentInParent<Character>();
			if (m_self == null)
			{
				throw new ArgumentNullException("m_self", "m_self null reference.");
			}
			m_ropa = m_self.GetComponentInChildren<IRopaManager>();
			if (m_ropa == null)
			{
				throw new ArgumentNullException("m_ropa", "m_ropa null reference.");
			}
			m_Coroutine = new CoroutineCapsule(UpdateMoneyRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_self.isStared)
			{
				yield return null;
			}
			m_esGameMainCharacter = m_self.ID_Unico == Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid();
			m_outfitAdder = IMaleCharAtributos.sumadorDePorcentageOutfit.ObtenerModificadorNotNull(this);
			if (m_esGameMainCharacter)
			{
				m_officedder = IMaleCharAtributos.sumadorDePorcentageUbicacion.ObtenerModificadorNotNull(this);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				m_outfitAdder = IMaleCharAtributos.sumadorDePorcentageOutfit.ObtenerModificadorNotNull(this);
				if (m_esGameMainCharacter)
				{
					m_officedder = IMaleCharAtributos.sumadorDePorcentageUbicacion.ObtenerModificadorNotNull(this);
				}
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_outfitAdder?.TryRemoverDeOwner();
			m_officedder?.TryRemoverDeOwner();
		}

		private IEnumerator UpdateMoneyRutine()
		{
			WaitForSeconds w = new WaitForSeconds(5f);
			while (true)
			{
				yield return w;
				float num = 0f;
				for (int i = 0; i < m_ropa.piezasPuestas.Count; i++)
				{
					MapaDeRopa.RopaData dataDeRopa = m_ropa.piezasPuestas[i].dataDeRopa;
					num += (float)dataDeRopa.itemQuality;
				}
				ItemQuality itemQuality = (ItemQuality)Mathf.RoundToInt(num / (float)m_ropa.piezasPuestas.Count);
				m_outfitAdder.valor.valor = Mathf.Lerp(0f, 100f, Mathf.InverseLerp(6f, 10f, (float)itemQuality));
				if (m_esGameMainCharacter)
				{
					m_officedder.valor.valor = Mathf.Lerp(0f, 100f, Mathf.InverseLerp(0f, 4f, MemoriaDeSMAGamePlay.GetCurrentOfficeLvl()));
				}
			}
		}
	}
}
