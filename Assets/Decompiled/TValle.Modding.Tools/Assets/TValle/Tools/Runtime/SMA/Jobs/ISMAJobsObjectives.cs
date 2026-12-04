using System.Collections.Generic;

namespace Assets.TValle.Tools.Runtime.SMA.Jobs
{
	public interface ISMAJobsObjectives
	{
		ISMAJobObjective CreateObjective(string ID, string description, bool checkAfterCompleted, ObjectiveCheckerHandler checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null);

		ISMAJobObjective CreatePercentageObjective(string ID, string description, bool checkAfterCompleted, ObjectiveCheckerHandler_RecalculateWeight checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, PercentageObjectiveProgressWeightChandedHandler callback = null);

		ISMAJobObjective CreateFlagsObjective(string ID, string description, bool checkAfterCompleted, IReadOnlyList<string> Flags, ObjectiveCheckerHandler_IsFlagSet checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, ObjectiveFlagsChandedHandler callback = null);

		ISMAJobObjective CreateUniqueActionsCountObjective(string ID, string description, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_GetLastUniqueAction checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, ObjectiveCountChandedHandler callback = null);

		ISMAJobObjective CreateCountOfSingleActionObjective(string ID, string description, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_CurrentCount checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, ObjectiveCountChandedHandler callback = null);

		bool CheckCompleted();

		void Status(out int totalRequiredObjectives, out int completedRequiredObjectives, out int totalOptionalObjectives, out int completedOptionalObjectives);

		void StartSession();

		void SessionStatus(out int totalRequiredObjectives, out int completedRequiredObjectives, out int totalOptionalObjectives, out int completedOptionalObjectives);

		void EndSession();

		void AddObjective(ISMAJobObjective objective, bool required, bool msgOnComplete);

		void RemoveObjective(ISMAJobObjective objective);

		void AddObjectives(IReadOnlyList<ISMAJobObjective> objective, bool required);

		void RemoveObjectives(IReadOnlyList<ISMAJobObjective> objective);

		void RefreshUI();
	}
}
