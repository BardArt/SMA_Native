using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Memorias.AI
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDeRegistroDeCambiosDeEmocionUnicos : CustomMonobehaviour
	{
		private MemoriaDeCharacterGeneralTemporal m_memoria;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_memoria = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_memoria == null)
			{
				throw new ArgumentNullException("m_memoria", "m_memoria null reference.");
			}
		}

		public void RegistrarCambioDeEmocion(ReaccionHumana reaccion, string idDeCambioUnico)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, reaccion.ToString(), idDeCambioUnico);
		}

		public bool EstaRegistrardoCambioDeEmocion(ReaccionHumana reaccion, string idDeCambioUnico)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, reaccion.ToString(), idDeCambioUnico);
		}
	}
}
