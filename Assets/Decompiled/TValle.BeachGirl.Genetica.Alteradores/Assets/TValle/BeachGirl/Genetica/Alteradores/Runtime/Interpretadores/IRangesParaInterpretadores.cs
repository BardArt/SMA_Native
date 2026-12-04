namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IRangesParaInterpretadores
	{
		float painSensibilidad_MinWorldRango_Tactil { get; }

		float pleasureSensibilidad_MinWorldRango_Tactil { get; }

		float pleasureSensibilidad_MinMaxWorldDistanceRango_Tactil { get; }

		float painGain_MaxGeneracion { get; }

		float pleasureGain_MaxGeneracion { get; }

		float rageGain_MaxGeneracion { get; }

		float pleasure_MaxValue { get; }

		float visualFavoravility { get; }

		float tactilFavoravility { get; }

		float exposureFavoravility { get; }
	}
}
