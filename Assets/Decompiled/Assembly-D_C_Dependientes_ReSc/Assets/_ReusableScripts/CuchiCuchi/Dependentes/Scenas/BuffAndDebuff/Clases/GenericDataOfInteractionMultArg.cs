using System;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class GenericDataOfInteractionMultArg : IDataOfInteractionMultArg
	{
		public InterationReceivedType[] interationReceivedTypes;

		public TriggeringBodyPart[] fromParts;

		public SensitiveBodyPart[] toParts;

		InterationReceivedType[] IDataOfInteractionMultArg.interationReceivedTypes
		{
			get
			{
				return interationReceivedTypes;
			}
			set
			{
				interationReceivedTypes = value;
			}
		}

		TriggeringBodyPart[] IDataOfInteractionMultArg.fromParts
		{
			get
			{
				return fromParts;
			}
			set
			{
				fromParts = value;
			}
		}

		SensitiveBodyPart[] IDataOfInteractionMultArg.toParts
		{
			get
			{
				return toParts;
			}
			set
			{
				toParts = value;
			}
		}
	}
}
