using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public interface IModDeInterDeGenCoitalAnchura
	{
		[Obsolete("no se usan ya", true)]
		void Modificar(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo);

		void Max(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo);

		void StackIfGreater(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo);
	}
}
