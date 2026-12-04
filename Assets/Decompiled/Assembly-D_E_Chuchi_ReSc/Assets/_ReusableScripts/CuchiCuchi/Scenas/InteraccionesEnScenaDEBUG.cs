using System.Text;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scenas
{
	public class InteraccionesEnScenaDEBUG : AplicableCustomMonobehaviour
	{
		[Header("Direction")]
		public bool inverted;

		[Header("Target")]
		public TriggeringBodyPart TriggeringBodyPart;

		public SensitiveBodyPart SensitiveBodyPart;

		public InterationReceivedType InterationReceivedType;

		public Emotion Emotion;

		public bool maxValue;

		[Header("On")]
		public bool logDuration;

		public bool logRegister;

		[SerializeField]
		private InteraccionesEnScena m_InteraccionesEnScena;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		private void M_InteraccionesEnScena_onRegister(ref Interaction register, ICharactersSceneInteractions Interactions, SceneCharacter from, SceneCharacter to, ISceneInteractions sender)
		{
			if (logRegister)
			{
				(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = register.GetKey();
				(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) valueTuple = (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, maxValue);
				(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) tuple = key;
				(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) tuple2 = valueTuple;
				if (tuple.Item1 == tuple2.Item1 && tuple.Item2 == tuple2.Item2 && tuple.Item3 == tuple2.Item3 && tuple.Item4 == tuple2.Item4 && tuple.Item5 == tuple2.Item5)
				{
					Log(ref register);
				}
			}
		}

		private void Log(ref Interaction interaction)
		{
			StringBuilder stringBuilder = new StringBuilder(JsonUtility.ToJson(interaction, prettyPrint: true));
			if (logDuration)
			{
				stringBuilder.Insert(0, "Duration : " + interaction.duration + " ");
			}
			Debug.Log(stringBuilder.ToString());
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Log Archived Of Target Interaction"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			ICharactersSceneInteractionsArchived charactersSceneInteractionsArchived = (inverted ? m_InteraccionesEnScena.GetMainArchivedInteractions(CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, CurrentMainCharacter<CurrentMainChar, MainChar>.current.character) : m_InteraccionesEnScena.GetMainArchivedInteractions(CurrentMainCharacter<CurrentMainChar, MainChar>.current.character, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character));
			charactersSceneInteractionsArchived.Peek(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, maxValue, out var interaction);
			Log(ref interaction);
		}
	}
}
