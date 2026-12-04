using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.Respiracion.Modificadores;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Respiracion.Modificadores
{
	public class RespEngModDejarDeRespirarSegunOralSex : RespEngModPuedeRespirar
	{
		private IBocaHole m_hole;

		public override int updateEvent1Index => 6;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = this.GetComponentEnRoot<IBocaHole>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_puede.valor.valor = true;
		}

		public override void OnUpdateEvent1()
		{
			if (m_hole == null || m_hole.currentOralSexTipo == TipoDeOralSex.conBoca || m_hole.currentOralSexTipo == TipoDeOralSex.None)
			{
				m_puede.valor.valor = true;
			}
			else
			{
				m_puede.valor.valor = false;
			}
		}
	}
}
