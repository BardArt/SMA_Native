using System.Collections;
using Assets.TValle.BeachGirl.Runtime.Penes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Masculinos
{
	public class ControlladorDeMalePenisSize : CustomMonobehaviour
	{
		private PeneSizeModificable m_PeneSizeModificable;

		private PeneRigidesModificable m_PeneRigidesModificable;

		[SerializeField]
		private ModificadorDeFloat m_largo;

		[SerializeField]
		private ModificadorDeFloat m_anchoMod;

		[SerializeField]
		private ModificadorDeFloat m_rigidez;

		private float? m_largoTemp;

		private float? m_anchoModTemp;

		private float? m_rigidezTemp;

		public float largoValue
		{
			get
			{
				return m_largo.valor.valor;
			}
			set
			{
				if (!base.isStared)
				{
					m_largoTemp = value;
				}
				else
				{
					m_largo.valor.valor = value;
				}
			}
		}

		public float anchoModValue
		{
			get
			{
				return m_anchoMod.valor.valor;
			}
			set
			{
				if (!base.isStared)
				{
					m_anchoModTemp = value;
				}
				else
				{
					m_anchoMod.valor.valor = value;
				}
			}
		}

		public float rigidezValue
		{
			get
			{
				return m_rigidez.valor.valor;
			}
			set
			{
				if (!base.isStared)
				{
					m_rigidezTemp = value;
				}
				else
				{
					m_rigidez.valor.valor = value;
				}
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			WaitForSeconds w = new WaitForSeconds(3f);
			while (m_PeneSizeModificable == null || m_PeneRigidesModificable == null)
			{
				Penis pene = this.GetComponentEnRoot<Penis>(includeInactive: true);
				m_PeneSizeModificable = pene?.GetComponent<PeneSizeModificable>();
				if (m_PeneSizeModificable == null)
				{
					yield return w;
				}
				m_PeneRigidesModificable = pene?.GetComponent<PeneRigidesModificable>();
				if (m_PeneRigidesModificable == null)
				{
					yield return w;
				}
			}
			m_largo = m_PeneSizeModificable.sizeModificable.ObtenerModificadorNotNull(this);
			m_anchoMod = m_PeneSizeModificable.anchoModModificable.ObtenerModificadorNotNull(this);
			m_rigidez = m_PeneRigidesModificable.modificable.ObtenerModificadorNotNull(this);
		}

		protected override void AfterStartUnityEvent()
		{
			base.AfterStartUnityEvent();
			if (m_largoTemp.HasValue)
			{
				largoValue = m_largoTemp.Value;
			}
			if (m_anchoModTemp.HasValue)
			{
				anchoModValue = m_anchoModTemp.Value;
			}
			if (m_rigidezTemp.HasValue)
			{
				rigidezValue = m_rigidezTemp.Value;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_largo?.TryRemoverDeOwner();
			m_anchoMod?.TryRemoverDeOwner();
			m_rigidez?.TryRemoverDeOwner();
		}
	}
}
