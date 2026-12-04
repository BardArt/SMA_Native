namespace Assets.TValle.Tools.Runtime.SMA.Jobs
{
	public interface ISMAJobObjective
	{
		string id { get; }

		ObjectiveStatus status { get; }

		ObjectiveProgressType progressType { get; }

		ObjectiveCheckFrequency checkFrequency { get; }

		event ObjectiveStatusChandedHandler statusChanged;

		event ObjectiveProgressChandedHandler progressChanged;

		event OnObjectiveCompletedHandler onCompleted;
	}
}
