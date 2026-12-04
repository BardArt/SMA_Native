using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.CuchiCuchi.Holes.Sonidos;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public class CalculadorBlendingWSoundSegunBocaAisladoW : CalculadorDePenetrationSoundBlendingW
	{
		public bool overrideValores;

		public float overridingAisladoWeight;

		private Boca m_Boca;

		private bool m_BocaExiste;

		[SerializeField]
		private float m_lastMod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Boca = this.GetComponentEnRoot<Boca>();
			m_BocaExiste = m_Boca != null;
		}

		protected override void OnCalculandoBlendingWeight(SonidoBlendingExtraData data, SonidoProductor productor, ReporductorDeSonidosConstantesDeHolePenetracion sender)
		{
			if (data != null)
			{
				float x = ((!overrideValores && m_BocaExiste) ? m_Boca.aisladoWeight : overridingAisladoWeight);
				m_lastMod = x.OutPow(2f);
				data.SetValue(m_lastMod);
			}
		}
	}
}
