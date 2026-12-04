using System;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using RootMotion.FinalIK;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Memoria
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDeRegistroDePeticionesDeEjecutarPose : CustomUpdatedMonobehaviourBase
	{
		private const string poseNegadaTodas = "PeticionesPosesTodasNegada";

		private const string poseNegada = "PeticionesPoseNegada";

		private const string poseAceptada = "PeticionesPoseAceptada";

		private const string estoyAtado = "PeticionesAtado";

		private const string estoyAtadoTodas = "PeticionesAtadoTodas";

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

		public void RegistrarDijoEstarAtadaTodas()
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesAtadoTodas", "PeticionesAtadoTodas");
		}

		public bool EstaRegistrardaDijoEstarAtadaTodas()
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesAtadoTodas", "PeticionesAtadoTodas");
		}

		public void BorrarDijoTodasNegadas()
		{
			MemoriaDeCharacterBase.Borrar(m_memoria, "PeticionesPosesTodasNegada", "PeticionesPosesTodasNegada");
		}

		public void RegistrarDijoTodasNegadas()
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesPosesTodasNegada", "PeticionesPosesTodasNegada");
		}

		public bool EstaRegistrardaDijoTodasNegadas()
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesPosesTodasNegada", "PeticionesPosesTodasNegada");
		}

		public void RegistrarDijoEstarAtada(FullBodyBipedEffector effector)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesAtado", effector.ToString());
		}

		public bool EstaRegistrardaDijoEstarAtada(FullBodyBipedEffector effector)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesAtado", effector.ToString());
		}

		public void RegistrarPoseNegadaV2(int poseID)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesPoseNegada", poseID.ToString());
		}

		public void BorrarPoseNegadaV2(int poseID)
		{
			MemoriaDeCharacterBase.Borrar(m_memoria, "PeticionesPoseNegada", poseID.ToString());
		}

		public bool EstaRegistrardaPoseNegadaV2(int poseID)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesPoseNegada", poseID.ToString());
		}

		public void RegistrarPoseAceptadaV2(int poseID)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesPoseAceptada", poseID.ToString());
		}

		public bool EstaRegistrardaPoseAceptadaV2(int poseID)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesPoseAceptada", poseID.ToString());
		}

		public void RegistrarPoseNegadaV2(string poseNombre)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesPoseNegada", poseNombre);
		}

		public void BorrarPoseNegadaV2(string poseNombre)
		{
			MemoriaDeCharacterBase.Borrar(m_memoria, "PeticionesPoseNegada", poseNombre);
		}

		public bool EstaRegistrardaPoseNegadaV2(string poseNombre)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesPoseNegada", poseNombre);
		}

		public void RegistrarPoseAceptadaV2(string poseNombre)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesPoseAceptada", poseNombre);
		}

		public bool EstaRegistrardaPoseAceptadaV2(string poseNombre)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesPoseAceptada", poseNombre);
		}
	}
}
