using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.UI;
using Assets._ReusableScripts.Textos;
using Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI
{
	[Obsolete("usar la version para THS")]
	public class OpcionesDeDonaDeRopaCubreConTextoMutado : OpcionesDeDonaDeRopaCubre
	{
		private Personalidad m_Personalidad;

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

		public override string TextDeIndex(int index)
		{
			return NombreLocalizadoNoMutadoDeRopaCubre(GenericOpcionesDeDonaDeEnumerable<RopaCubre, CurrentClicked>.valores[index]);
		}

		public static string NombreLocalizadoNoMutadoDeRopaCubre(RopaCubre ropaCubre)
		{
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = DialogoDeRopaCubre(ropaCubre);
			if (dialogoInfoParteDelCuerpo == null)
			{
				return ropaCubre.ToString();
			}
			return dialogoInfoParteDelCuerpo.NoMutado(1, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
		}

		public static string NombreLocalizadoMutadoDeRopaCubre(RestriccionDeEdad restriccion, RopaCubre ropaCubre)
		{
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = DialogoDeRopaCubre(ropaCubre);
			if (dialogoInfoParteDelCuerpo == null)
			{
				return ropaCubre.ToString();
			}
			return dialogoInfoParteDelCuerpo.Mutado(Singleton<DiccionarioDeSinonimos>.instance.mutadorConRestriccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id, restriccion, 1, Sexo.noDefinido);
		}

		public static DialogoInfoParteDelCuerpo DialogoDeRopaCubre(RopaCubre ropaCubre)
		{
			ParteDelCuerpoHumano parte = ropaCubre.ParceToParteDelCuerpoHumano();
			return Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parte);
		}
	}
}
