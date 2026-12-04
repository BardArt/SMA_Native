using System;
using Assets._ReusableScripts.Succion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Succion
{
	[RequireComponent(typeof(SuccionEngine))]
	public abstract class ModSuccPresionLiberadaSegunHumanTrait : CustomMonobehaviour
	{
		private SuccionEngine m_SuccionEngine;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentMod = 1f;

		private Personalidad m_Personalidad;

		protected abstract TraitHumano trait { get; }

		public float mod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(trait);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.25f, 
					HumanTraitScore.muyAlto => 1.5f, 
					HumanTraitScore.bajo => 2f / 3f, 
					HumanTraitScore.muyBajo => 0.8f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SuccionEngine = GetComponent<SuccionEngine>();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SuccionEngine.presionLiberandose += M_SuccionEngine_presionLiberandose;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_SuccionEngine != null)
			{
				m_SuccionEngine.presionLiberandose -= M_SuccionEngine_presionLiberandose;
			}
		}

		private void M_SuccionEngine_presionLiberandose(ref float presionLiberada, bool haySello, bool hayPiston, SuccionEngine sender)
		{
			m_currentMod = mod;
			presionLiberada *= m_currentMod;
		}
	}
}
