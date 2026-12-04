using System;
using System.Collections;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public sealed class EntrevistaScoreFemaleFromPool : EntrevistaParaCalificarFemaleCharacterFromPool
	{
		public const string actividadName = "Entrevista&Calificacion";

		[SerializeField]
		[ReadOnlyUI]
		private bool m_modelWasHired;

		[SerializeReference]
		private GameplayObjectives.Objective[] m_actividadObjectives;

		public override float maxSessionModelingExpGain => 0.1f;

		public override bool usesCustomLightingByUser => true;

		public override string ID => "TValle.Actividad.Entrevista&Calificacion";

		public override string practiceGotoID => "Original_GoTo";

		public override string Name => "Entrevista&Calificacion";

		protected override bool saveNpcOnEndAvtivity => m_modelWasHired;

		protected override bool deleteFromMemNpcOnEndAvtivity
		{
			get
			{
				if (!m_modelWasHired)
				{
					return base.deleteFromMemNpcOnEndAvtivity;
				}
				return false;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public void FlagModelWasHired()
		{
			m_modelWasHired = true;
		}

		protected override IEnumerator OnEnd()
		{
			yield return base.OnEnd();
			if (m_modelWasHired)
			{
				Singleton<SMAGameplayController>.instance.EndCampaing();
			}
		}

		protected override IEnumerator InstantiateMaleCharacter(Action<MaleChar> result)
		{
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener("MainOriginal_GoTo");
			Character loaded = null;
			yield return Singleton<ActividadesManager>.instance.LoadDefaultMaleCharacter(goTo.transform.position, goTo.transform.forward, delegate(Character r)
			{
				loaded = r;
			});
			result?.Invoke(loaded as MaleChar);
		}

		protected override IEnumerator InstantiateFemaleCharacter(Action<FemaleChar> result)
		{
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener(practiceGotoID);
			Character loaded = null;
			yield return Singleton<ActividadesManager>.instance.LoadDefaultFemaleCharacter(goTo.transform.position, goTo.transform.forward, delegate(Character r)
			{
				loaded = r;
			});
			result?.Invoke(loaded as FemaleChar);
		}

		public override void OnNonPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			return true;
		}

		public override void OnPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override bool OnPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			return true;
		}

		public override void BeforeAnimationsUpdate()
		{
		}

		public override void BeforePhysicsUpdate()
		{
		}

		public override void AfterPhysicsUpdate()
		{
		}

		public override void BeforeAIUpdate()
		{
		}

		public override void AfterAIUpdate()
		{
		}

		public override IEnumerator Introduce()
		{
			GetDefaultObjctivesInterviewing(delegate
			{
				if (!Singleton<PanelDeEntrevistaCalificacionGetter>.IsInScene)
				{
					return false;
				}
				PanelDeEntrevistaCalificacion panel = Singleton<PanelDeEntrevistaCalificacionGetter>.instance.panel;
				return panel.tryContactada || panel.tryDespachada || panel.tryHired;
			}, () => Singleton<PanelDeEntrevistaCalificacionGetter>.IsInScene && Singleton<PanelDeEntrevistaCalificacionGetter>.instance.panel.haSidoCalificadoPorPlayer, out var hireOrDispatchToOtherAgency, out var overrideScore, out var askedToModel);
			m_actividadObjectives = new GameplayObjectives.Objective[3] { askedToModel, hireOrDispatchToOtherAgency, overrideScore };
			Singleton<GameplayObjectives>.instance.AddObjetives(m_actividadObjectives, required: false);
			yield break;
		}

		public override IEnumerator Conclude()
		{
			bool sceneAborted = base.femalePresencia == FemalePresencia.retiradaPorSiMismaDolor || base.femalePresencia == FemalePresencia.retiradaPorSiMismaRabia || base.femalePresencia == FemalePresencia.retiradaPorSiMismaDecepcion || base.femalePresencia == FemalePresencia.retiradaPorSiMismaMiedo;
			Singleton<ActividadesManager>.instance.DropAllProps(Actividad.running.mainPlayerCharacter.ID_Unico);
			Singleton<InteraccionesEnScena>.instance.FinalizeTakingPlaceInteractions();
			float num = ActividadesManager.CalculeFatigueGain(Singleton<InteraccionesEnScena>.instance.GetMainArchivedInteractions(mainPlayerCharacter, mainNonPlayerCharacter));
			float modelFatigueTotal = MemoriaDeNpc.AddFatigue(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.ID_UnicoString, num);
			float num2 = Singleton<ActividadesManager>.instance.CalculeModelingExp(maxSessionModelingExpGain);
			float totalEnMemoria;
			float modelingExpTotal = Singleton<ActividadesManager>.instance.AddModelingExpToMainNonPlayer(num2, out totalEnMemoria);
			float managerExpTotal = Singleton<ActividadesManager>.instance.AddModelingExpToHeroPlayer(num2);
			Singleton<InteraccionesEnScena>.instance.DefaultBuffAndDebuffGenerateOnlyMale(Singleton<ActividadesManager>.instance.current.GetCachedMainNonPlayerComponent<SceneCharacter>().ID, Singleton<ActividadesManager>.instance.current.GetCachedMainPlayerComponent<SceneCharacter>(), sceneAborted, Singleton<TiempoDeJuego>.instance.now, out var BuffAndDebuffOnFrom);
			Singleton<GameplayObjectives>.instance.RemoveObjetives(m_actividadObjectives);
			Singleton<GameplayObjectives>.instance.RemoveObjetive("tvalle.officeobj.massajeShoulders");
			Singleton<GameplayObjectives>.instance.RemoveObjetive("tvalle.officeobj.massajeFeet");
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: true);
			yield return Singleton<ActividadesManager>.instance.ShowDefaultEndSessionPanel(sceneAborted, isActivity: false, 0f, 0f, 0f, num2, modelingExpTotal, num2, managerExpTotal, num, modelFatigueTotal, BuffAndDebuffOnFrom, null);
			BuffAndDebuffOnFrom.Apply();
		}
	}
}
