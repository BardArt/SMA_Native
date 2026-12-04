using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos
{
	[Serializable]
	[Panel(width = 530, height = 550, unlockParentFlexibleIfWidthWasSet = true, unlockFlexibleIfWidthWasSet = true)]
	[Modelo]
	[UnTittle]
	public class CurriculumVitaeModeloInfo
	{
		[Label("Name", "US")]
		[InfoLabel]
		public string name = "test 1";

		[Label("Last Name", "US")]
		[InfoLabel]
		public string lastName = "test 2";

		[Label("Modeling Experience", "US")]
		[DescripcionLocalizado("This greatly determines the type of modeling she can do. To advance her modeling role, help her gain more modeling experience, then try to convince her to take on a more advanced role.", "US")]
		[InfoLevel]
		public LevelParData modelLvl = new LevelParData();

		[Label("Modeling Role", "US")]
		[DescripcionLocalizado("The modeling role she has agreed to take on.", "US")]
		[InfoLabel]
		public string modelingType;

		[Label("Reputation", "US")]
		[DescripcionLocalizado("Her reputation, together with her modeling experience, can affect how attractive she is to other agencies looking to recruit new talent.", "US")]
		[RepInfo]
		public float rep;

		[Label("Sexual Experience", "US")]
		[InfoLabel]
		public string sexualExperience;

		[Label("Interests", "US")]
		[InfoLabel]
		public string interests;

		[Label("Fatigue", "US")]
		[InfoLabel]
		public string fatigue;

		[Label("Age", "US")]
		[InfoLabel]
		public string age;

		[Label("Sex", "US")]
		[InfoLabel]
		public string sex;

		[Label("Height", "US")]
		[InfoLabel]
		public string height;

		[Label("Chest", "US")]
		[InfoLabel]
		public string chest;

		[Label("Waist", "US")]
		[InfoLabel]
		public string waist;

		[Label("Hips", "US")]
		[InfoLabel]
		public string hips;

		[Label("Personality A", "US")]
		[DescripcionLocalizado("Most Notable Personality Trait", "US")]
		[InfoLabel]
		public string mostNotablePersonalityTrait;

		[Label("Personality B", "US")]
		[DescripcionLocalizado("Second Most Notable Personality Trait", "US")]
		[InfoLabel]
		public string secondMostNotablePersonalityTrait;

		[Label("Sexual Derivation", "US")]
		[InfoLabel]
		public string sexualDerivation;
	}
}
