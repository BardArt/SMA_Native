using TMPro;

namespace Assets
{
	public interface ICharacterBarkUI
	{
		TextMeshProUGUI barkText { get; }

		TextMeshProUGUI nameText { get; }

		bool ShouldShowText();

		void Hide();

		bool BarkPermanente(string subtitlePrimario, string subtitleSegundario, string speakerName = "NONE");
	}
}
