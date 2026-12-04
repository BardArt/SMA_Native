using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers
{
	[Obsolete("", true)]
	public class SegundaScenaManager : ScenaCharacteresManager
	{
		[Tooltip("Opcional")]
		public string recepcionistaNombre;

		[Tooltip("Opcional")]
		public string jugadorNombre;

		[Header("Scena References")]
		public FemaleChar recepcionista;

		public MaleChar jugador;

		public InteracionPrimariaExterna chairInteraction;

		public List<InteraccionSegundariaPrioridadPar> interaccionesIniciales = new List<InteraccionSegundariaPrioridadPar>();

		[CoolArrayItem]
		public List<ConversationTrigger> conversaciones = new List<ConversationTrigger>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void Onload(LoadSceneMode loadSceneMode)
		{
			if (chairInteraction == null)
			{
				throw new ArgumentNullException("chairInteraction", "chairInteraction null reference.");
			}
			if (jugador == null)
			{
				throw new ArgumentNullException("jugador", "jugador null reference.");
			}
			if (recepcionista == null)
			{
				throw new ArgumentNullException("recepcionista", "recepcionista null reference.");
			}
			LoadFemale();
			LoadMale();
			foreach (InteraccionSegundariaPrioridadPar interaccionesIniciale in interaccionesIniciales)
			{
				SetInitialInteraction(recepcionista, interaccionesIniciale.interEnum, -1f, interaccionesIniciale.prioridad, 1.25f);
			}
			SetInitialInteraction(recepcionista, chairInteraction, -1f, int.MaxValue, 1.75f);
		}

		private void LoadMale()
		{
		}

		private void LoadFemale()
		{
			Animator bodyAnimator = recepcionista.bodyAnimator;
			Transform boneTransform = recepcionista.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			foreach (ConversationTrigger conversacione in conversaciones)
			{
				InstantiateConversationTrigger(conversacione, boneTransform.position, recepcionista.bodyAnimator.transform.rotation, recepcionista.transform.FindChildNotNull("Conversaciones"), boneTransform.lossyScale, bodyAnimator.transform);
			}
		}

		protected override void OnUnload()
		{
		}

		protected override void OnGameOverPorMax(Emocion emo)
		{
			Singleton<GameOverPanel>.instance?.ChangeState(show: true);
		}
	}
}
