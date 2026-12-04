using System;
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
	public sealed class BienvenidaScenaManager : ScenaCharacteresManager
	{
		[Tooltip("Opcional")]
		public string recepcionistaNombre;

		[Tooltip("Opcional")]
		public string jugadorNombre;

		[Header("Prefabs References")]
		public ConversationTrigger entradaTrigger;

		public ConversationTrigger rogarTrigger;

		public ConversationTrigger esconderEsaCosa;

		[Header("Scena References")]
		public FemaleChar recepcionista;

		public MaleChar jugador;

		public InteraccionSegundariaName interaccionInicial;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void Onload(LoadSceneMode loadSceneMode)
		{
			if (rogarTrigger == null)
			{
				throw new ArgumentNullException("rogarTrigger", "rogarTrigger null reference.");
			}
			if (entradaTrigger == null)
			{
				throw new ArgumentNullException("entradaTrigger", "entradaTrigger null reference.");
			}
			if (esconderEsaCosa == null)
			{
				throw new ArgumentNullException("esconderEsaCosa", "esconderEsaCosa null reference.");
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
			SetInitialInteraction(recepcionista, interaccionInicial, -1f, int.MaxValue, 1.5f);
		}

		protected override void OnUnload()
		{
		}

		private void LoadMale()
		{
		}

		private void LoadFemale()
		{
			Animator bodyAnimator = recepcionista.bodyAnimator;
			Transform boneTransform = recepcionista.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			InstantiateConversationTrigger(entradaTrigger, boneTransform.position, bodyAnimator.transform.rotation, recepcionista.transform.FindChildNotNull("Conversaciones"), boneTransform.lossyScale, bodyAnimator.transform);
			InstantiateConversationTrigger(rogarTrigger, boneTransform.position, bodyAnimator.transform.rotation, recepcionista.transform.FindChildNotNull("Conversaciones"), boneTransform.lossyScale, bodyAnimator.transform);
			InstantiateConversationTrigger(esconderEsaCosa, boneTransform.position, bodyAnimator.transform.rotation, recepcionista.transform.FindChildNotNull("Conversaciones"), boneTransform.lossyScale, bodyAnimator.transform);
		}

		protected override void OnGameOverPorMax(Emocion emo)
		{
			Singleton<GameOverPanel>.instance?.ChangeState(show: true);
		}
	}
}
