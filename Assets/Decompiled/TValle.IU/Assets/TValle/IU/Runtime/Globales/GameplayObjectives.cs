using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Paneles;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Globales
{
	public class GameplayObjectives : Singleton<GameplayObjectives>
	{
		public delegate void StatusChandedHandler(ObjectiveStatus newStatus, ObjectiveStatus oldStatus, Objective objective, GameplayObjectives sender);

		public delegate void ProgressChandedHandler(float newProgressWeight, float oldProgressWeight, Objective objective, GameplayObjectives sender);

		[Serializable]
		public class SingleActionObjective : Objective
		{
			private ObjectiveCheckerHandler m_isCompleted;

			public SingleActionObjective(string ID, string description, bool checkAfterCompleted, ObjectiveCheckerHandler IsCompleted = null, bool RealTime = false, IReadOnlyList<Objective> subObjectives = null, string tips = null)
				: base(ID, description, subObjectives, tips, RealTime, checkAfterCompleted, ObjectiveProgressType.singleAction)
			{
				m_isCompleted = IsCompleted;
			}

			public void SetCompleted()
			{
				if (base.status != ObjectiveStatus.completed && CanProgress())
				{
					OnProgressChanded(completed: true);
					ChangeStatus(ObjectiveStatus.completed);
				}
			}

			protected override void OnUpdate()
			{
				if (m_isCompleted != null && m_isCompleted())
				{
					SetCompleted();
				}
			}

			public override void UpdateModelProgress(GamePlayObjectiveModel model)
			{
				model.progress = string.Empty;
			}
		}

		[Serializable]
		public class CountOfSingleActionObjective : Objective
		{
			public delegate void CountChandedHandler(int newValue, int oldValue, CountOfSingleActionObjective sender);

			private ObjectiveCheckerHandler_CurrentCount m_getCurrentCount;

			[SerializeField]
			[ReadOnlyUI]
			private int m_capacity;

			[SerializeField]
			[ReadOnlyUI]
			private int m_count;

			public int capacity => m_capacity;

			public int count => m_count;

			public event CountChandedHandler countChanded;

			public event ObjectiveCountChandedHandler countChanded2;

			public CountOfSingleActionObjective(string ID, string description, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_CurrentCount CurrentCountGetter = null, bool RealTime = false, IReadOnlyList<Objective> subObjectives = null, string tips = null)
				: base(ID, description, subObjectives, tips, RealTime, checkAfterCompleted, ObjectiveProgressType.countOfSingleAction)
			{
				m_getCurrentCount = CurrentCountGetter;
				m_capacity = Capacity;
				m_count = 0;
			}

			public void SetCount(int newValue)
			{
				if (CanProgress() && newValue != count)
				{
					int oldValue = m_count;
					m_count = newValue;
					bool flag = m_count >= m_capacity;
					OnProgressChanded(flag);
					this.countChanded?.Invoke(m_count, oldValue, this);
					this.countChanded2?.Invoke(m_count, oldValue, this);
					if (flag)
					{
						ChangeStatus(ObjectiveStatus.completed);
					}
				}
			}

			protected override void OnUpdate()
			{
				if (m_getCurrentCount != null)
				{
					int num = m_getCurrentCount(m_capacity, m_count);
					SetCount(num);
				}
			}

			public override void UpdateModelProgress(GamePlayObjectiveModel model)
			{
				model.progress = $"{m_count}/{m_capacity}";
			}
		}

		[Serializable]
		public class CountOfUniqueActionObjective : Objective
		{
			public delegate void CountChandedHandler(int newValue, int oldValue, CountOfUniqueActionObjective sender);

			[SerializeField]
			[ReadOnlyUI]
			private List<string> m_uniqueActions = new List<string>();

			private ObjectiveCheckerHandler_GetLastUniqueAction m_getLastAction;

			[SerializeField]
			[ReadOnlyUI]
			private int m_capacity;

			public int capacity => m_capacity;

			public int count => m_uniqueActions.Count;

			public event CountChandedHandler countChanded;

			public event ObjectiveCountChandedHandler countChanded2;

			public CountOfUniqueActionObjective(string ID, string description, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_GetLastUniqueAction LastUniqueActionGetter = null, bool RealTime = false, IReadOnlyList<Objective> subObjectives = null, string tips = null)
				: base(ID, description, subObjectives, tips, RealTime, checkAfterCompleted, ObjectiveProgressType.countOfUniqueAction)
			{
				m_getLastAction = LastUniqueActionGetter;
				m_capacity = Capacity;
			}

			public void OnAction(string action)
			{
				if (CanProgress() && !string.IsNullOrWhiteSpace(action) && !m_uniqueActions.Contains(action))
				{
					int oldValue = m_uniqueActions.Count;
					m_uniqueActions.Add(action);
					bool flag = m_uniqueActions.Count >= m_capacity;
					OnProgressChanded(flag);
					this.countChanded?.Invoke(m_uniqueActions.Count, oldValue, this);
					this.countChanded2?.Invoke(m_uniqueActions.Count, oldValue, this);
					if (flag)
					{
						ChangeStatus(ObjectiveStatus.completed);
					}
				}
			}

			protected override void OnUpdate()
			{
				if (m_getLastAction != null)
				{
					string action = m_getLastAction();
					OnAction(action);
				}
			}

			public override void UpdateModelProgress(GamePlayObjectiveModel model)
			{
				model.progress = $"{m_uniqueActions.Count}/{m_capacity}";
			}
		}

		[Serializable]
		public class FlagsObjective : Objective
		{
			public delegate void FlagsChandedHandler(string flag, bool newValue, bool allFlagsSet, FlagsObjective sender);

			[SerializeField]
			private StringKeyBoolValueDictionary m_flags;

			private ObjectiveCheckerHandler_IsFlagSet m_isFlagSet;

			public IReadOnlyDictionary<string, bool> flags => m_flags;

			public event FlagsChandedHandler flagsChanged;

			public event ObjectiveFlagsChandedHandler flagsChanged2;

			public FlagsObjective(string ID, string description, bool checkAfterCompleted, IReadOnlyList<string> Flags, ObjectiveCheckerHandler_IsFlagSet IsFlagSet = null, bool RealTime = false, IReadOnlyList<Objective> subObjectives = null, string tips = null)
				: base(ID, description, subObjectives, tips, RealTime, checkAfterCompleted, ObjectiveProgressType.flags)
			{
				m_flags = new StringKeyBoolValueDictionary();
				foreach (string Flag in Flags)
				{
					m_flags.Add(Flag, value: false);
				}
				m_isFlagSet = IsFlagSet;
			}

			public void SetFlag(string flag, bool newValue)
			{
				if (!CanProgress() || !m_flags.TryGetValue(flag, out var value) || newValue == value)
				{
					return;
				}
				m_flags[flag] = newValue;
				bool flag2 = true;
				foreach (KeyValuePair<string, bool> flag3 in m_flags)
				{
					flag2 |= flag3.Value;
				}
				OnProgressChanded(flag2);
				this.flagsChanged?.Invoke(flag, newValue, flag2, this);
				this.flagsChanged2?.Invoke(flag, newValue, flag2, this);
				if (flag2)
				{
					ChangeStatus(ObjectiveStatus.completed);
				}
				else
				{
					ChangeStatus(ObjectiveStatus.active);
				}
			}

			protected override void OnUpdate()
			{
				if (m_isFlagSet == null)
				{
					return;
				}
				foreach (KeyValuePair<string, bool> flag in m_flags)
				{
					SetFlag(flag.Key, m_isFlagSet(flag.Key));
				}
			}

			public override void UpdateModelProgress(GamePlayObjectiveModel model)
			{
				int num = 0;
				foreach (KeyValuePair<string, bool> flag in m_flags)
				{
					num += (flag.Value ? 1 : 0);
				}
				model.progress = $"{num}/{m_flags.Count}";
			}
		}

		[Serializable]
		public sealed class PercentageObjective : Objective
		{
			public delegate void ProgressWeightChandedHandler(float newProgressWeight, float oldProgressWeight, PercentageObjective sender);

			[SerializeField]
			[ReadOnlyUI]
			private float m_progressWeight;

			private ObjectiveCheckerHandler_RecalculateWeight m_recalculateWeight;

			public float progressWeight => m_progressWeight;

			public event ProgressWeightChandedHandler progressWeightChanged;

			public event PercentageObjectiveProgressWeightChandedHandler progressWeightChanged2;

			public PercentageObjective(string ID, string description, bool checkAfterCompleted, ObjectiveCheckerHandler_RecalculateWeight recalculateWeight = null, bool RealTime = false, IReadOnlyList<Objective> subObjectives = null, string tips = null)
				: base(ID, description, subObjectives, tips, RealTime, checkAfterCompleted, ObjectiveProgressType.percentage)
			{
				m_recalculateWeight = recalculateWeight;
			}

			public void ChangeProgress(float newProgress)
			{
				if (CanProgress() && !ExtendedMonoBehaviour.AlmostEqual(newProgress, m_progressWeight))
				{
					float oldProgressWeight = m_progressWeight;
					m_progressWeight = newProgress;
					bool flag = m_progressWeight >= 1f;
					OnProgressChanded(flag);
					this.progressWeightChanged?.Invoke(m_progressWeight, oldProgressWeight, this);
					this.progressWeightChanged2?.Invoke(m_progressWeight, oldProgressWeight, this);
					if (flag)
					{
						ChangeStatus(ObjectiveStatus.completed);
					}
				}
			}

			protected override void OnUpdate()
			{
				if (m_recalculateWeight != null)
				{
					float newProgress = m_recalculateWeight();
					ChangeProgress(newProgress);
				}
			}

			public override void UpdateModelProgress(GamePlayObjectiveModel model)
			{
				model.progress = (m_progressWeight * 100f).ToString("P1");
			}
		}

		[Serializable]
		public abstract class Objective : ISMAJobObjective
		{
			public delegate void StatusChandedHandler(ObjectiveStatus newStatus, ObjectiveStatus oldStatus, Objective sender);

			public delegate void ProgressChandedHandler(bool completed, Objective sender);

			public delegate void OnCompletedHandler(Objective sender);

			[ReadOnlyUI]
			[SerializeField]
			private string m_id;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_realTime;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_checkAfterCompleted;

			[ReadOnlyUI]
			[SerializeField]
			private ObjectiveStatus m_Status;

			[ReadOnlyUI]
			[SerializeField]
			private ObjectiveProgressType m_progressType;

			[ReadOnlyUI]
			[SerializeField]
			private string m_description;

			[ReadOnlyUI]
			[SerializeField]
			private string m_tips;

			[ReadOnlyUI]
			[SerializeField]
			private Objective[] m_subObjectives;

			public string id => m_id;

			public bool realTime => m_realTime;

			public ObjectiveStatus status => m_Status;

			public ObjectiveProgressType progressType => m_progressType;

			public ObjectiveCheckFrequency checkFrequency
			{
				get
				{
					if (!m_realTime)
					{
						return ObjectiveCheckFrequency.delayed;
					}
					return ObjectiveCheckFrequency.eachFrame;
				}
			}

			event ObjectiveStatusChandedHandler ISMAJobObjective.statusChanged
			{
				add
				{
					m_statusChanged += value;
				}
				remove
				{
					m_statusChanged -= value;
				}
			}

			event ObjectiveProgressChandedHandler ISMAJobObjective.progressChanged
			{
				add
				{
					m_progressChanged += value;
				}
				remove
				{
					m_progressChanged -= value;
				}
			}

			event OnObjectiveCompletedHandler ISMAJobObjective.onCompleted
			{
				add
				{
					m_onCompleted += value;
				}
				remove
				{
					m_onCompleted -= value;
				}
			}

			public event StatusChandedHandler statusChanged;

			public event ProgressChandedHandler progressChanged;

			public event OnCompletedHandler onCompleted;

			private event ObjectiveStatusChandedHandler m_statusChanged;

			private event ObjectiveProgressChandedHandler m_progressChanged;

			private event OnObjectiveCompletedHandler m_onCompleted;

			protected Objective(string ID, string Description, IReadOnlyList<Objective> SubObjectives, string Tips, bool RealTime, bool checkAfterCompleted, ObjectiveProgressType ProgressType)
			{
				m_progressType = ProgressType;
				m_Status = ObjectiveStatus.inactive;
				m_id = ID;
				m_subObjectives = SubObjectives?.ToArray();
				m_description = Description;
				m_tips = Tips ?? string.Empty;
				m_realTime = RealTime;
				m_checkAfterCompleted = checkAfterCompleted;
			}

			internal void Update()
			{
				OnUpdate();
			}

			public bool CanProgress()
			{
				if (m_Status == ObjectiveStatus.completed && !m_checkAfterCompleted)
				{
					return false;
				}
				if (m_Status != ObjectiveStatus.active)
				{
					return m_Status == ObjectiveStatus.completed;
				}
				return true;
			}

			protected abstract void OnUpdate();

			public void ChangeStatus(ObjectiveStatus newStatus)
			{
				if (newStatus != m_Status)
				{
					ObjectiveStatus oldStatus = m_Status;
					m_Status = newStatus;
					this.statusChanged?.Invoke(m_Status, oldStatus, this);
					this.m_statusChanged?.Invoke(m_Status, oldStatus, this);
					if (newStatus == ObjectiveStatus.completed)
					{
						this.onCompleted?.Invoke(this);
						this.m_onCompleted?.Invoke(this);
					}
				}
			}

			public void UpdateModel(GamePlayObjectiveModel model)
			{
				model.id = m_id;
				model.completed = m_Status == ObjectiveStatus.completed;
				model.description = m_description;
				model.subObjetives = new List<(string, bool)>();
				if (m_subObjectives != null)
				{
					for (int i = 0; i < m_subObjectives.Length; i++)
					{
						Objective objective = m_subObjectives[i];
						model.subObjetives.Add((objective.m_description, m_Status == ObjectiveStatus.completed));
					}
				}
				model.tooltip = m_tips;
				UpdateModelProgress(model);
			}

			public abstract void UpdateModelProgress(GamePlayObjectiveModel model);

			protected void OnProgressChanded(bool completed)
			{
				this.progressChanged?.Invoke(completed, this);
				this.m_progressChanged?.Invoke(completed, this);
			}
		}

		[SerializeReference]
		private List<Objective> m_objetives = new List<Objective>();

		private Dictionary<string, Objective> m_objetivesDic = new Dictionary<string, Objective>();

		[SerializeField]
		private SerializableHashSetList<string> m_required = new SerializableHashSetList<string>();

		[SerializeField]
		private SerializableHashSetList<string> m_nonRequired = new SerializableHashSetList<string>();

		private PanelDeObjectives m_PanelDeObjectives;

		private Coroutine m_UpdateCorutine;

		[SerializeField]
		private ModificableDeBool m_showPanel = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[ReadOnlyUI]
		[SerializeField]
		private bool m_seflShowing;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_inSession;

		[NonSerialized]
		private HashSet<string> m_sessionRequired = new HashSet<string>();

		[NonSerialized]
		private HashSet<string> m_sessionNonRequired = new HashSet<string>();

		[NonSerialized]
		private HashSet<string> m_sessionRequiredEnded = new HashSet<string>();

		[NonSerialized]
		private HashSet<string> m_sessionNonRequiredEnded = new HashSet<string>();

		[ReadOnlyUI]
		[SerializeField]
		private int m_totalRequiredObjectives;

		[ReadOnlyUI]
		[SerializeField]
		private int m_completedRequiredObjectives;

		[ReadOnlyUI]
		[SerializeField]
		private int m_totalOptionalObjectives;

		[ReadOnlyUI]
		[SerializeField]
		private int m_completedOptionalObjectives;

		private Coroutine m_updatingUIRutine;

		public PanelDeObjectives UIPanel => m_PanelDeObjectives;

		public bool isShowing => m_PanelDeObjectives?.isShowing == true;

		public ModificableDeBool showPanel => m_showPanel;

		public event StatusChandedHandler objectiveStatusChanged;

		public event ProgressChandedHandler objectiveProgressChanged;

		protected override void DoAwake()
		{
			base.DoAwake();
			m_PanelDeObjectives = GetComponent<PanelDeObjectives>();
			if (m_PanelDeObjectives == null)
			{
				throw new ArgumentNullException("m_PanelDeObjectives", "m_PanelDeObjectives null reference.");
			}
			m_PanelDeObjectives.onBiding += M_PanelDeObjectives_onBiding;
			m_PanelDeObjectives.onHiddenBase += M_PanelDeObjectives_onHiddenBase;
		}

		public void ForceHide()
		{
			m_seflShowing = false;
			UpdateVisibilidad(showing: false);
		}

		private void OnEnable()
		{
			m_UpdateCorutine = StartCoroutine(UpdateNonRealTimeRutine());
		}

		private void OnDisable()
		{
			if (m_UpdateCorutine != null)
			{
				StopCoroutine(m_UpdateCorutine);
			}
		}

		private IEnumerator UpdateNonRealTimeRutine()
		{
			WaitForSeconds w = new WaitForSeconds(1f.Random(0.25f));
			while (true)
			{
				yield return w;
				UpdateNonRealTimeObjetives();
			}
		}

		private void Update()
		{
			UpdateRealTimeObjetives();
			if (Singleton<PlayerInputProxy>.instance.virtualesUI.showObjectives)
			{
				m_seflShowing = !m_seflShowing;
			}
			bool showing = m_showPanel.Or(m_seflShowing);
			UpdateVisibilidad(showing);
		}

		public void Refresh()
		{
			m_PanelDeObjectives.Clear();
			bool flag = m_showPanel.Or(m_seflShowing);
			if (flag)
			{
				UpdateVisibilidad(flag);
			}
		}

		private void UpdateVisibilidad(bool showing)
		{
			if (showing)
			{
				if (!m_PanelDeObjectives.isBinded)
				{
					m_PanelDeObjectives.CrearYDibujar();
				}
				if (!m_PanelDeObjectives.isShowing)
				{
					m_PanelDeObjectives.Show();
				}
			}
			else if (m_PanelDeObjectives.isBinded || m_PanelDeObjectives.isShowing)
			{
				m_PanelDeObjectives.Clear();
			}
		}

		private void UpdateNonRealTimeObjetives()
		{
			for (int i = 0; i < m_objetives.Count; i++)
			{
				Objective objective = m_objetives[i];
				if (objective != null && !objective.realTime)
				{
					objective.Update();
				}
			}
		}

		private void UpdateRealTimeObjetives()
		{
			for (int i = 0; i < m_objetives.Count; i++)
			{
				Objective objective = m_objetives[i];
				if (objective != null && objective.realTime)
				{
					objective.Update();
				}
			}
		}

		public void UpdateAllObjetives()
		{
			for (int i = 0; i < m_objetives.Count; i++)
			{
				m_objetives[i]?.Update();
			}
		}

		public bool AllRequiredObjectivesCompleted()
		{
			for (int i = 0; i < m_required.Count; i++)
			{
				string key = m_required[i];
				if (m_objetivesDic[key].status != ObjectiveStatus.completed)
				{
					return false;
				}
			}
			return true;
		}

		public void StartSession()
		{
			EndSession();
			m_inSession = true;
		}

		public void SessionStatus(out int totalRequiredObjectives, out int completedRequiredObjectives, out int totalOptionalObjectives, out int completedOptionalObjectives)
		{
			totalRequiredObjectives = m_totalRequiredObjectives;
			completedRequiredObjectives = m_completedRequiredObjectives;
			totalOptionalObjectives = m_totalOptionalObjectives;
			completedOptionalObjectives = m_completedOptionalObjectives;
		}

		public void EndSession()
		{
			m_inSession = false;
			m_sessionRequired.Clear();
			m_sessionNonRequired.Clear();
			m_sessionRequiredEnded.Clear();
			m_sessionNonRequiredEnded.Clear();
			m_totalRequiredObjectives = 0;
			m_completedRequiredObjectives = 0;
			m_totalOptionalObjectives = 0;
			m_completedOptionalObjectives = 0;
		}

		public void Status(out int totalRequiredObjectives, out int completedRequiredObjectives, out int totalOptionalObjectives, out int completedOptionalObjectives)
		{
			completedOptionalObjectives = (completedRequiredObjectives = 0);
			totalRequiredObjectives = m_required.Count;
			totalOptionalObjectives = m_nonRequired.Count;
			for (int i = 0; i < m_required.Count; i++)
			{
				string key = m_required[i];
				if (m_objetivesDic[key].status == ObjectiveStatus.completed)
				{
					completedRequiredObjectives++;
				}
			}
			for (int j = 0; j < m_nonRequired.Count; j++)
			{
				string key2 = m_nonRequired[j];
				if (m_objetivesDic[key2].status == ObjectiveStatus.completed)
				{
					completedOptionalObjectives++;
				}
			}
		}

		public void AddObjetives(IReadOnlyList<Objective> objetives, bool required)
		{
			if (objetives != null)
			{
				for (int i = 0; i < objetives.Count; i++)
				{
					AddObjetive(objetives[i], required, msgOnComplete: false);
				}
			}
		}

		public void AddObjetive(Objective objetive, bool required, bool msgOnComplete)
		{
			if (objetive == null || m_objetivesDic.ContainsKey(objetive.id))
			{
				return;
			}
			objetive.statusChanged += Objetive_statusChanged;
			if (required || msgOnComplete)
			{
				objetive.statusChanged += Objetive_statusChangedMsg;
			}
			m_objetives.Add(objetive);
			m_objetivesDic.Add(objetive.id, objetive);
			if (required)
			{
				if (m_required.Add(objetive.id) && m_sessionRequired.Add(objetive.id))
				{
					m_totalRequiredObjectives++;
				}
			}
			else if (m_nonRequired.Add(objetive.id) && m_sessionNonRequired.Add(objetive.id))
			{
				m_totalOptionalObjectives++;
			}
			objetive.ChangeStatus(ObjectiveStatus.active);
		}

		public void RemoveObjetive(string id)
		{
			if (m_objetivesDic.TryGetValue(id, out var value))
			{
				RemoveObjetive(value);
			}
		}

		public void RemoveObjetive(Objective objetive)
		{
			if (objetive != null)
			{
				objetive.ChangeStatus(ObjectiveStatus.cleared);
				objetive.statusChanged -= Objetive_statusChanged;
				objetive.statusChanged -= Objetive_statusChangedMsg;
				m_objetives.Remove(objetive);
				m_objetivesDic.Remove(objetive.id);
				m_required.Remove(objetive.id);
				m_nonRequired.Remove(objetive.id);
			}
		}

		public void RemoveObjetives(IReadOnlyList<Objective> objetives)
		{
			if (objetives != null)
			{
				for (int i = 0; i < objetives.Count; i++)
				{
					RemoveObjetive(objetives[i]);
				}
			}
		}

		public void ResetObjetives()
		{
			for (int num = m_objetives.Count - 1; num >= 0; num--)
			{
				RemoveObjetive(m_objetives[num]);
			}
		}

		public void ChangeObjetiveStatus(string id, ObjectiveStatus newStatus)
		{
			if (m_objetivesDic.TryGetValue(id, out var value))
			{
				value.ChangeStatus(newStatus);
			}
		}

		public Objective GetObjetive(string id)
		{
			if (!m_objetivesDic.TryGetValue(id, out var value))
			{
				return null;
			}
			return value;
		}

		public void UpdateObjetivesUIModel()
		{
			bool changed;
			GamePlayObjectivesModel gamePlayObjectivesModel = (GamePlayObjectivesModel)m_PanelDeObjectives.CurrentModelObjectAndState(out changed);
			gamePlayObjectivesModel.objectives.Clear();
			for (int i = 0; i < m_objetives.Count; i++)
			{
				GamePlayObjectiveModel gamePlayObjectiveModel = new GamePlayObjectiveModel();
				m_objetives[i].UpdateModel(gamePlayObjectiveModel);
				gamePlayObjectivesModel.objectives.Add(gamePlayObjectiveModel);
			}
		}

		private void M_PanelDeObjectives_onBiding(PanelDeObjectives obj)
		{
			UpdateObjetivesUIModel();
			if (m_updatingUIRutine != null)
			{
				StopCoroutine(m_updatingUIRutine);
				m_updatingUIRutine = null;
			}
			m_updatingUIRutine = StartCoroutine(UpdateUIRutine());
		}

		private void M_PanelDeObjectives_onHiddenBase(PanelBase obj)
		{
			if (m_updatingUIRutine != null)
			{
				StopCoroutine(m_updatingUIRutine);
				m_updatingUIRutine = null;
			}
		}

		private IEnumerator UpdateUIRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.25f);
			while (true)
			{
				yield return w;
				UpdateObjetivesUIModel();
				m_PanelDeObjectives.ActualizarValoresDePanel();
			}
		}

		private void Objetive_statusChanged(ObjectiveStatus newStatus, ObjectiveStatus oldStatus, Objective sender)
		{
			this.objectiveStatusChanged?.Invoke(newStatus, oldStatus, sender, this);
			if (m_sessionRequired.Contains(sender.id) && m_sessionRequiredEnded.Add(sender.id))
			{
				m_completedRequiredObjectives++;
			}
			if (m_sessionNonRequired.Contains(sender.id) && m_sessionNonRequiredEnded.Add(sender.id))
			{
				m_completedOptionalObjectives++;
			}
		}

		private void Objetive_statusChangedMsg(ObjectiveStatus newStatus, ObjectiveStatus oldStatus, Objective sender)
		{
			if (newStatus == ObjectiveStatus.completed)
			{
				Singleton<MainCanvas>.instance.MostrartMsg(string.Empty, "Objective Completed", 0.001f, waitInFront: false);
			}
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				playTimeVisible = false,
				confirmar = true,
				text = "Agregar Las Localizaciones si existe ingles en objetivos"
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
		}
	}
}
