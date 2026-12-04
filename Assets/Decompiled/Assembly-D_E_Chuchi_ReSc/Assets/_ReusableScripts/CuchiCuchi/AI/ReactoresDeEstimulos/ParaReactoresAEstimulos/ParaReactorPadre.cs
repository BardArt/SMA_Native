using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.ParaReactoresAEstimulos
{
	public class ParaReactorPadre : ReactorPadreDummy
	{
		[SerializeField]
		[StringSelector(typeof(ParaReactoresTags), "valoresEditor")]
		private string m_paraReactor;

		public string paraReactor => m_paraReactor;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
		}

		protected override bool ArgumentoEsValido(object arg)
		{
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
			return true;
		}
	}
}
