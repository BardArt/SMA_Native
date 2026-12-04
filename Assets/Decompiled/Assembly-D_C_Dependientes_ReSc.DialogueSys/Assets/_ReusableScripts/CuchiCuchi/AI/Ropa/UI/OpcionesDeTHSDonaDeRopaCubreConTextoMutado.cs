using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Textos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI
{
	public abstract class OpcionesDeTHSDonaDeRopaCubreConTextoMutado : GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>
	{
		private Personalidad m_Personalidad;

		public bool puedeDesvestir = true;

		public Personalidad personalidad => m_Personalidad;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			base.OnDonaShowed(currentUserData, sender);
			puedeDesvestir = true;
		}

		protected override bool PuedeDibujarIndex(int index)
		{
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.None)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.pene)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.testiculos)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.hombros)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.canillas)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.pies)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.labiosVaginales)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.rostro)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.torzo)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.cuello)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.espalda)
			{
				return false;
			}
			if (GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index] == RopaCubre.cabeza)
			{
				return false;
			}
			return true;
		}

		protected override string TextDeIndex(int index)
		{
			return NombreLocalizadoNoMutadoDeRopaCubre(GenericOpcionesDeTHSDonaDeEnumerable<RopaCubre>.valores[index]).GetLocalizedText();
		}

		public static string NombreLocalizadoNoMutadoDeRopaCubre(RopaCubre ropaCubre)
		{
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = DialogoDeRopaCubre(ropaCubre);
			if (dialogoInfoParteDelCuerpo == null)
			{
				return ropaCubre.ToString().GetLocalizedText();
			}
			return dialogoInfoParteDelCuerpo.NoMutado(1, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
		}

		public static string NombreLocalizadoMutadoDeRopaCubre(RestriccionDeEdad restriccion, Sexo sexRestriction, RopaCubre ropaCubre)
		{
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = DialogoDeRopaCubre(ropaCubre);
			if (dialogoInfoParteDelCuerpo == null)
			{
				return ropaCubre.ToString().GetLocalizedText();
			}
			return dialogoInfoParteDelCuerpo.Mutado(Singleton<DiccionarioDeSinonimos>.instance.mutadorConRestriccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id, restriccion, 1, sexRestriction);
		}

		public static DialogoInfoParteDelCuerpo DialogoDeRopaCubre(RopaCubre ropaCubre)
		{
			ParteDelCuerpoHumano parte = ropaCubre.ParceToParteDelCuerpoHumano();
			return Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parte);
		}
	}
}
