using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	[Obsolete("reemplazado por internals y hard  points")]
	public interface IModDeInterDeGenCoitalProfundidad
	{
		[Obsolete("no se usan ya", true)]
		void Modificar(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo);

		[Obsolete("reemplazado por internals y hard  points", true)]
		void Max(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo);

		[Obsolete("reemplazado por internals y hard  points", true)]
		void StackIfGreater(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo);
	}
}
