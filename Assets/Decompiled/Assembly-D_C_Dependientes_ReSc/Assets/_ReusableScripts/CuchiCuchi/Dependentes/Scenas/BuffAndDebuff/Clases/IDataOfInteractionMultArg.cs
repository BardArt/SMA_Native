using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public interface IDataOfInteractionMultArg
	{
		InterationReceivedType[] interationReceivedTypes { get; set; }

		TriggeringBodyPart[] fromParts { get; set; }

		SensitiveBodyPart[] toParts { get; set; }
	}
}
