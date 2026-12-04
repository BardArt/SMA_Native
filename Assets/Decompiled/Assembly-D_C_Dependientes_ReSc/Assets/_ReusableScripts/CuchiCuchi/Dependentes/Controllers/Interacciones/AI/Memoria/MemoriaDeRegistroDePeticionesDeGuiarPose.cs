using System;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Memoria
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDeRegistroDePeticionesDeGuiarPose : CustomUpdatedMonobehaviourBase
	{
		private const string guiarPoseNegadaPorParte = "PeticionesGuiarPoseNegadaPorParte";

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

		public void RegistrarGuiarPoseNegadaPorParte(ParteDelCuerpoHumano parte)
		{
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)parte;
			MemoriaDeCharacterBase.RegistrarCantidadPlus(memoria, "PeticionesGuiarPoseNegadaPorParte", num.ToString());
		}

		public void BorrarGuiarPoseNegadaPorParte(ParteDelCuerpoHumano parte)
		{
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)parte;
			MemoriaDeCharacterBase.Borrar(memoria, "PeticionesGuiarPoseNegadaPorParte", num.ToString());
		}

		public bool EstaRegistrardaGuiarPoseNegadaPorParte(ParteDelCuerpoHumano parte)
		{
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)parte;
			return MemoriaDeCharacterBase.CantidadFueRegistrada(memoria, "PeticionesGuiarPoseNegadaPorParte", num.ToString());
		}
	}
}
