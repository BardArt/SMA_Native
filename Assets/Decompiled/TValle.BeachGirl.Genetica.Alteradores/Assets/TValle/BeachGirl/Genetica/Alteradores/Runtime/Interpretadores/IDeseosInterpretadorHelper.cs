namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IDeseosInterpretadorHelper
	{
		float facialInitial { get; }

		float crotchInitial { get; }

		float assInitial { get; }

		float facialGain { get; }

		float crotchGain { get; }

		float assGain { get; }

		float deseoByVisual { get; }

		float deseoByVerbal { get; }

		float deseoByTouch { get; }

		float deseoByExposure { get; }

		float deseoByCoital { get; }
	}
}
