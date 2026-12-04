namespace PixelCrushers.DialogueSystem
{
	public interface IBarkUI
	{
		bool IsPlaying { get; }

		void Bark(Subtitle subtitle);

		void Hide();
	}
}
