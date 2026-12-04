namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public interface IPhyscisIntervalosDeProfundidadAbove
	{
		RangeValueV2 vagUnLimited { get; }

		RangeValueV2 anusUnLimited { get; }

		RangeValueV2 facialUnLimited { get; }

		RangeValueV2 vag { get; }

		RangeValueV2 anus { get; }

		RangeValueV2 facial { get; }

		float vagWeight { get; }

		float anusWeight { get; }

		float facialWeight { get; }
	}
}
