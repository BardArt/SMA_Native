using System;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Ropa;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Memorias.AI.Ropa
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDeRegistroDePeticionesDeQuitarRopa : AplicableBehaviour
	{
		private const string cubreID_FueraDeRango = "PeticionesRopaCubre_FueraDeRango";

		private const string nombreDePrendaNombre_FueraDeRango = "PeticionesNombreDePrenda_FueraDeRango";

		private const string nombreDePrendaID_FueraDeRango = "PeticionesIDDePrenda_FueraDeRango";

		private const string cubreID_Negada = "PeticionesRopaCubre_Negada";

		private const string nombreDePrendaNombre_Negada = "PeticionesNombreDePrenda_Negada";

		private const string nombreDePrendaID_Negada = "PeticionesIDDePrenda_Negada";

		private const string cubreID_Cumplida = "PeticionesRopaCubre_Cumplida";

		private const string nombreDePrendaNombre_Cumplida = "PeticionesNombreDePrenda_Cumplida";

		private const string nombreDePrendaID_Cumplida = "PeticionesIDDePrenda_Cumplida";

		private const string estoyDesnuda = "PeticionesEstoyDesnuda";

		private const string ningunaPrendaConsent = "PeticionesNingunaPrendaConsent";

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

		public void RegistrarDijoEstarDesnuda()
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesEstoyDesnuda", "PeticionesEstoyDesnuda");
		}

		public void RegistrarDijoNingunaPrendaConsent()
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesNingunaPrendaConsent", "PeticionesNingunaPrendaConsent");
		}

		public void RegistrarPeticion_FueraDeRango(RopaCubre cubre)
		{
			if (cubre == RopaCubre.None)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)cubre;
			MemoriaDeCharacterBase.RegistrarCantidadPlus(memoria, "PeticionesRopaCubre_FueraDeRango", num.ToString());
		}

		public void RegistrarPeticion_FueraDeRango(string nombreDePrenda)
		{
			if (nombreDePrenda == null)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesNombreDePrenda_FueraDeRango", nombreDePrenda);
		}

		public void RegistrarPeticion_FueraDeRango(int idDePrenda)
		{
			if (idDePrenda == 0)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesIDDePrenda_FueraDeRango", idDePrenda.ToString());
		}

		public void RegistrarPeticion_Negada(RopaCubre cubre)
		{
			if (cubre == RopaCubre.None)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)cubre;
			MemoriaDeCharacterBase.RegistrarCantidadPlus(memoria, "PeticionesRopaCubre_Negada", num.ToString());
		}

		public void RegistrarPeticion_Negada(string nombreDePrenda)
		{
			if (nombreDePrenda == null)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesNombreDePrenda_Negada", nombreDePrenda);
		}

		public void RegistrarPeticion_Negada(int idDePrenda)
		{
			if (idDePrenda == 0)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesIDDePrenda_Negada", idDePrenda.ToString());
		}

		public void RegistrarPeticion_Cumplida(RopaCubre cubre)
		{
			if (cubre == RopaCubre.None)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)cubre;
			MemoriaDeCharacterBase.RegistrarCantidadPlus(memoria, "PeticionesRopaCubre_Cumplida", num.ToString());
		}

		public void RegistrarPeticion_Cumplida(string nombreDePrenda)
		{
			if (nombreDePrenda == null)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesNombreDePrenda_Cumplida", nombreDePrenda);
		}

		public void RegistrarPeticion_Cumplida(int idDePrenda)
		{
			if (idDePrenda == 0)
			{
				throw new InvalidOperationException();
			}
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "PeticionesIDDePrenda_Cumplida", idDePrenda.ToString());
		}

		public bool RegistrardaDijoEstarDesnuda()
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesEstoyDesnuda", "PeticionesEstoyDesnuda");
		}

		public bool RegistrardaDijoNingunaPrendaConsent()
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesNingunaPrendaConsent", "PeticionesNingunaPrendaConsent");
		}

		public bool RegistradaPeticion_FueraDeRango(RopaCubre cubre)
		{
			if (cubre == RopaCubre.None)
			{
				return false;
			}
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)cubre;
			return MemoriaDeCharacterBase.CantidadFueRegistrada(memoria, "PeticionesRopaCubre_FueraDeRango", num.ToString());
		}

		public bool RegistradaPeticion_FueraDeRango(string nombreDePrenda)
		{
			if (nombreDePrenda == null)
			{
				return false;
			}
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesNombreDePrenda_FueraDeRango", nombreDePrenda);
		}

		public bool RegistradaPeticion_FueraDeRango(int idDePrenda)
		{
			if (idDePrenda == 0)
			{
				return false;
			}
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesIDDePrenda_FueraDeRango", idDePrenda.ToString());
		}

		public bool RegistradaPeticion_Negada(RopaCubre cubre)
		{
			if (cubre == RopaCubre.None)
			{
				return false;
			}
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)cubre;
			return MemoriaDeCharacterBase.CantidadFueRegistrada(memoria, "PeticionesRopaCubre_Negada", num.ToString());
		}

		public bool RegistradaPeticion_Negada(string nombreDePrenda)
		{
			if (nombreDePrenda == null)
			{
				return false;
			}
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesNombreDePrenda_Negada", nombreDePrenda);
		}

		public bool RegistradaPeticion_Negada(int idDePrenda)
		{
			if (idDePrenda == 0)
			{
				return false;
			}
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesIDDePrenda_Negada", idDePrenda.ToString());
		}

		public bool RegistradaPeticion_Cumplida(RopaCubre cubre)
		{
			if (cubre == RopaCubre.None)
			{
				return false;
			}
			MemoriaDeCharacterGeneralTemporal memoria = m_memoria;
			int num = (int)cubre;
			return MemoriaDeCharacterBase.CantidadFueRegistrada(memoria, "PeticionesRopaCubre_Cumplida", num.ToString());
		}

		public bool RegistradaPeticion_Cumplida(string nombreDePrenda)
		{
			if (nombreDePrenda == null)
			{
				return false;
			}
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesNombreDePrenda_Cumplida", nombreDePrenda);
		}

		public bool RegistradaPeticion_Cumplida(int idDePrenda)
		{
			if (idDePrenda == 0)
			{
				return false;
			}
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "PeticionesIDDePrenda_Cumplida", idDePrenda.ToString());
		}
	}
}
