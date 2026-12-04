using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public class JobActivity : Actividad, IModelingPracticeActivity, IModelingActivity
	{
		[ReadOnlyUI]
		[SerializeField]
		private SMAJobMap m_jobMap;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_mainPlayerCharacter;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_mainNonPlayerCharacter;

		private ISMAJob m_job;

		private Guid m_male;

		private Guid m_female;

		private Action<ISMAJob> m_onJobInit;

		public ISMAJob job => m_job;

		public SMAJobMap jobMap => m_jobMap;

		public Guid male => m_male;

		public Guid female => m_female;

		public override string ID => m_job.ID;

		public override bool usesCustomLightingByUser => false;

		public override string Name => m_job.Name;

		public override bool isInit
		{
			get
			{
				if (m_job.isInit)
				{
					return base.isInit;
				}
				return false;
			}
		}

		public override bool aborted
		{
			get
			{
				if (!m_job.isAborted)
				{
					return base.aborted;
				}
				return true;
			}
		}

		public override Character mainPlayerCharacter => m_mainPlayerCharacter;

		public override Character mainNonPlayerCharacter => m_mainNonPlayerCharacter;

		bool IModelingPracticeActivity.showProgress => m_job.showModelingExpGainProgress;

		bool IModelingPracticeActivity.showProgressOnlyIfGameObjectivesIsShowing => m_job.showModelingExpGainProgressOnlyIfGameObjectivesIsShowing;

		bool IModelingPracticeActivity.showProgressOnlyIfDefaultGoto => false;

		float IModelingPracticeActivity.maxSessionModelingExpGain => m_job.maxModelingExpGainPerSession;

		bool IModelingPracticeActivity.conversationOnProgressCompleted => false;

		bool IModelingPracticeActivity.showProgressOnlyIfModelIsInPractice => false;

		string IModelingPracticeActivity.practiceGotoID => m_job.modelingPracticeGotoID;

		bool IModelingPracticeActivity.alwaysPractice => m_job.alwaysDoModelingPractice;

		bool IModelingActivity.requireModelingContract => m_job.requiresModelingContract;

		public void SetData(SMAJobMap JobMap, ISMAJob Job, Guid Male, Guid Female, Action<ISMAJob> onJobInit)
		{
			if (base.isInit)
			{
				throw new InvalidOperationException();
			}
			m_jobMap = JobMap;
			m_job = Job;
			m_male = Male;
			m_female = Female;
			m_onJobInit = onJobInit;
			Job.mainNonPlayerChanged += Job_mainNonPlayerChanged;
			Job.mainPlayerChanged += Job_mainPlayerChanged;
		}

		private void Job_mainPlayerChanged(SceneCharacter nuevo, SceneCharacter viejo, ISMAJob sender)
		{
			m_mainPlayerCharacter = nuevo?.GetComponent<Character>();
		}

		private void Job_mainNonPlayerChanged(SceneCharacter nuevo, SceneCharacter viejo, ISMAJob sender)
		{
			m_mainNonPlayerCharacter = nuevo?.GetComponent<Character>();
		}

		protected override void OnInit()
		{
			m_onJobInit?.Invoke(m_job);
		}

		protected override IEnumerator OnStart()
		{
			return m_job.DoStart();
		}

		public override IEnumerator Introduce()
		{
			return m_job.Introduce();
		}

		public override void OnNonPlayerMaxEmotionValue(Emotion emotion)
		{
			m_job.OnNonPlayerMaxEmotionValue(emotion);
		}

		public override bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			return m_job.OnNonPlayerMaxEmotionValueBuffer(emotion);
		}

		public override void OnPlayerMaxEmotionValue(Emotion emotion)
		{
			m_job.OnPlayerMaxEmotionValue(emotion);
		}

		public override bool OnPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			return m_job.OnPlayerMaxEmotionValueBuffer(emotion);
		}

		public override void BeforeAnimationsUpdate()
		{
			m_job.BeforeAnimationsUpdate();
		}

		public override void AfterAnimationsUpdate()
		{
			m_job.AfterAnimationsUpdate();
		}

		public override void BeforePhysicsUpdate()
		{
			m_job.BeforePhysicsUpdate();
		}

		public override void AfterPhysicsUpdate()
		{
			m_job.AfterPhysicsUpdate();
		}

		public override void BeforeAIUpdate()
		{
			m_job.BeforeAIUpdate();
		}

		public override void AfterAIUpdate()
		{
			m_job.AfterAIUpdate();
		}

		public override IEnumerator Conclude()
		{
			AsyncSingleton<JobsManager>.instance.DropAllProps(AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.ID);
			return m_job.Conclude();
		}

		protected override IEnumerator OnEnd()
		{
			yield return m_job.End();
			if (AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter != null)
			{
				AsyncSingleton<JobsManager>.instance.DestroyCharacter(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID);
			}
			if (AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter != null)
			{
				AsyncSingleton<JobsManager>.instance.DestroyCharacter(AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.ID);
			}
		}
	}
}
