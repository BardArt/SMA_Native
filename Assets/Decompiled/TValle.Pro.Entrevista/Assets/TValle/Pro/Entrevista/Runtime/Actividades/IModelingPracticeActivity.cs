namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public interface IModelingPracticeActivity : IModelingActivity
	{
		bool showProgress { get; }

		bool showProgressOnlyIfGameObjectivesIsShowing { get; }

		bool showProgressOnlyIfDefaultGoto { get; }

		bool showProgressOnlyIfModelIsInPractice { get; }

		float maxSessionModelingExpGain { get; }

		bool conversationOnProgressCompleted { get; }

		string practiceGotoID { get; }

		bool alwaysPractice { get; }
	}
}
