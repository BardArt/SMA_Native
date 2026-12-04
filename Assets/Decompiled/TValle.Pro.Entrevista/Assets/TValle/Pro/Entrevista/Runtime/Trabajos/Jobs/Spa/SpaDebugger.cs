using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa
{
	public class SpaDebugger : CustomMonobehaviour
	{
		public enum ForceServicing
		{
			Default,
			ForceHate,
			ForceOK,
			ForceHandJob,
			ForceOral,
			ForceSexVaginal,
			ForceSexAnal
		}

		public enum StartWithEnding
		{
			Default,
			MassageEnding,
			HappyEnding,
			OralEnding,
			SexVaginalEnding,
			SexAnalEnding
		}

		public bool activado;

		[Header("Timer")]
		public bool flagToPhaseTimeUp;

		[Header("Dialogues")]
		public bool ignoreWelcomeDialogue;

		[Header("AI")]
		public ForceServicing forceServicing;

		[Header("Duration")]
		public float massageDuration = 30f;

		public float happyDuration = 60f;

		public float oralDuration = 240f;

		public float sexDuration = 240f;

		[Header("Debug")]
		public StartWithEnding startWithEnding;

		public int overrideToGoClients = -1;

		public bool enCelo;

		[Header("Male Scale")]
		public bool forceMaleHeight;

		public float maleHeight = 50f;

		[Header("Female Scale")]
		public bool forceFemaleHeight;

		public float femaleHeight = 50f;

		[Header("Male Penis")]
		public bool forceMalePenis;

		public float penisSize = 50f;

		public float penisThickness = 50f;
	}
}
