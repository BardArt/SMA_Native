using System;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public interface IPrintableBuff
	{
		DisplayableBuffCategory category { get; }

		string DebugPrint();

		string RichPrint(Func<string, string> characterNameGetter, float UIValue, Language language);

		string RichPrintStandAlone(Func<string, string> characterNameGetter, Language language);
	}
}
