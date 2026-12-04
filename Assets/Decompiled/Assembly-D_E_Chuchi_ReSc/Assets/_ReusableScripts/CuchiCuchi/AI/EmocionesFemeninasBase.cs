using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public abstract class EmocionesFemeninasBase : EmocionesHumanasBase
	{
		public abstract Arousal arousal { get; }

		public abstract ConsentToHero consentToHero { get; }

		public abstract DesHielo desHielo { get; }

		public EmocionesFemeninasValues ObtenerModsFemeninos()
		{
			return new EmocionesFemeninasValues(this);
		}

		public EmocionesFemeninasValues ObtenerModsFemeninos(bool NoLimitado)
		{
			return new EmocionesFemeninasValues(this, NoLimitado);
		}
	}
}
