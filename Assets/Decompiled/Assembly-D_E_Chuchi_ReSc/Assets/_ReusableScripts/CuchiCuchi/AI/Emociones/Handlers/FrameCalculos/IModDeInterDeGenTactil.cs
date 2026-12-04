using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public interface IModDeInterDeGenTactil
	{
		[Obsolete("no se usan ya", true)]
		void Modificar(ReaccionHumana reacc, ParteDelCuerpoHumano estimuladaParte, ref RangeValueV2 intervalo);

		void Max(ReaccionHumana reacc, ParteDelCuerpoHumano estimuladaParte, ParteQuePuedeEstimular estimulante, ref RangeValueV2 intervalo);

		void StackIfGreater(ReaccionHumana reacc, ParteDelCuerpoHumano estimuladaParte, ParteQuePuedeEstimular estimulante, ref RangeValueV2 intervalo);
	}
}
