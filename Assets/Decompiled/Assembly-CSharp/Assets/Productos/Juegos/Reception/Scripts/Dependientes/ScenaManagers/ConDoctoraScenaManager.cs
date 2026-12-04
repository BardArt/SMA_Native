using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.UI;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers
{
	public abstract class ConDoctoraScenaManager : ScenaCharacteresManager
	{
		[Tooltip("Opcional")]
		public string doctoraNombre;

		[Tooltip("Opcional")]
		public string jugadorNombre;

		[Space]
		public EmocionesConfig emocionesValoresConfig = new EmocionesConfig();

		public MapaDeAlteracionesAparienciaFemeninaBase aparienciaFisica;

		[Header("Scena References")]
		public FemaleChar Doctora;

		public bool addEstetoscopio;

		[Tooltip("Zero o menor a zero para no usar estetoscopio")]
		public string estetoscopioID;

		[CoolArrayItem]
		public List<ConversationTrigger> conversaciones = new List<ConversationTrigger>();

		[CoolArrayItem]
		public List<GameObject> interaccionesDynamicasDeFemalePrefabs = new List<GameObject>();

		public bool gameOverOnMaxActive;

		public List<ReaccionHumana> gameOverOnMax = new List<ReaccionHumana>();

		protected override void Onload(LoadSceneMode loadSceneMode)
		{
			if (Doctora == null)
			{
				throw new ArgumentNullException("Doctora", "Doctora null reference.");
			}
			LoadFemale();
			if (!gameOverOnMaxActive)
			{
				return;
			}
			foreach (ReaccionHumana item in gameOverOnMax)
			{
				GameOverOnMax(Doctora, item);
			}
		}

		protected override void OnUnload()
		{
		}

		protected override void OnGameOverPorMax(Emocion emo)
		{
			Singleton<GameOverPanel>.instance?.ChangeState(show: true);
		}

		private void Doc_stared(object obj)
		{
			emocionesValoresConfig.Load((FemaleChar)obj);
			if (addEstetoscopio && !string.IsNullOrWhiteSpace(estetoscopioID))
			{
				LoadFemaleRopa<EstetoscopioPiel>(Doctora, estetoscopioID);
			}
			OnDocStared((FemaleChar)obj);
		}

		protected abstract void OnDocStared(FemaleChar doc);

		private void LoadFemale()
		{
			BindMainCharacter("Doctora", "Doctora TODO name", Doctora);
			LoadAparienciaFisica(Doctora, aparienciaFisica);
			AddConversaciones();
			foreach (GameObject interaccionesDynamicasDeFemalePrefab in interaccionesDynamicasDeFemalePrefabs)
			{
				InstantiateInteraccionDynamica(interaccionesDynamicasDeFemalePrefab, Doctora, 1.5f);
			}
			AddStaredListiner(Doctora, Doc_stared);
		}

		private void AddConversaciones()
		{
			Animator bodyAnimator = Doctora.bodyAnimator;
			Transform boneTransform = Doctora.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			foreach (ConversationTrigger conversacione in conversaciones)
			{
				InstantiateConversationTrigger(conversacione, boneTransform.position, Doctora.bodyAnimator.transform.rotation, Doctora.transform.FindChildNotNull("Conversaciones"), boneTransform.lossyScale, bodyAnimator.transform);
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Re Add Conversaciones",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			AddConversaciones();
		}
	}
}
