namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public interface ICalculadorDeEstimuloConCalculosDeHielo : ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		float GetLastValue(ICalculoDeInteracionEstimulanteConEstado calculo, out (int estimulado, int tipoDeEstimulo, int direccion, int subTipoDeEstimulo) key);
	}
}
