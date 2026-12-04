using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Actors.AnimationControllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii
{
	public class MotionAndActorControllerActivable : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private ModificableDeBool m_estanForzadamenteActivosModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificableDeBool m_estanDesactivadosModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private MotionController m_motionController;

		private ActorController m_actorController;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public ModificableDeBool estanForzadamenteActivosModificable => m_estanForzadamenteActivosModificable;

		public ModificableDeBool estanDesactivadosModificable => m_estanDesactivadosModificable;

		public MotionController motionController => m_motionController;

		public ActorController actorController => m_actorController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_motionController = GetComponentInChildren<MotionController>();
			m_actorController = GetComponentInChildren<ActorController>();
			if (m_motionController == null)
			{
				Debug.LogWarning("No MotionController found on OotiiPuppet.cs GameObject. Please add OotiiPuppet.cs to the same Gameobject as the MotionController.", base.transform);
			}
			else if (m_actorController == null)
			{
				Debug.LogWarning("No ActorController found on OotiiPuppet.cs GameObject. Please add OotiiPuppet.cs to the same Gameobject as the ActorController.", base.transform);
			}
		}

		public override void OnUpdateEvent1()
		{
			Actualizar();
		}

		public void Actualizar()
		{
			bool flag = m_estanForzadamenteActivosModificable.Or(valor: false) || !m_estanDesactivadosModificable.Or(valor: false);
			MotionController obj = m_motionController;
			bool flag2 = (m_actorController.enabled = flag);
			obj.enabled = flag2;
			if (!flag)
			{
				motionController.Animator.SetFloat("InputY", 0f);
				motionController.Animator.SetFloat("InputMagnitude", 0f);
				motionController.Animator.SetFloat("InputMagnitudeAvg", 0f);
			}
		}
	}
}
