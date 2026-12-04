using System;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets.TValle.BeachGirl.Sexual;

namespace Assets.TValle.BeachGirl.Runtime
{
	public class PuedoConversarHablarSegunTipoDeBocaSex : CustomMonobehaviour, ICharacterPuedeHablar
	{
		private BocaHole m_BocaHole;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_BocaHole = this.GetComponentEnRoot<BocaHole>();
			if (m_BocaHole == null)
			{
				throw new ArgumentNullException("m_BocaHole", "m_BocaHole null reference.");
			}
		}

		public bool PuedeIntentarHablar(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			if (m_BocaHole.currentOralSexTipo != TipoDeOralSex.None)
			{
				return m_BocaHole.currentOralSexTipo == TipoDeOralSex.conBoca;
			}
			return true;
		}

		public bool PuedeHablarConClaridad(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			return m_BocaHole.currentOralSexTipo == TipoDeOralSex.None;
		}
	}
}
