using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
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
	public sealed class MeetingHiredFemaleModel : MeetingFromMemoryNPCFemale
	{
		public const string actividadName = "MeetingInOffice";

		[SerializeField]
		[ReadOnlyUI]
		private bool m_modelWasFired;

		[SerializeReference]
		private GameplayObjectives.Objective[] m_actividadObjectives;

		public override string ID => "TValle.Actividad.MeetingInOffice";

		public override string Name => "MeetingInOffice";

		public override float maxSessionModelingExpGain => 0.25f;

		public override string practiceGotoID => "Original_GoTo";

		protected override bool deleteFromMemNpcOnEndAvtivity
		{
			get
			{
				if (!m_modelWasFired)
				{
					return base.deleteFromMemNpcOnEndAvtivity;
				}
				return true;
			}
		}

		protected override bool saveNpcOnEndAvtivity
		{
			get
			{
				if (!m_modelWasFired)
				{
					return base.saveNpcOnEndAvtivity;
				}
				return false;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void LoadingNPC(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
		}

		public void FlagModelWasFired()
		{
			m_modelWasFired = true;
		}

		public override IEnumerator Introduce()
		{
			GetDefaultObjctivesMeeting(out var bodyPicsObj, out var exposingPicsObj, out var exposingByPosePicsObj, out var askedToModel);
			m_actividadObjectives = new GameplayObjectives.Objective[4] { askedToModel, bodyPicsObj, exposingPicsObj, exposingByPosePicsObj };
			Singleton<GameplayObjectives>.instance.AddObjetives(m_actividadObjectives, required: false);
			yield break;
		}

		public override IEnumerator Conclude()
		{
			Singleton<ActividadesManager>.instance.DropAllProps(Actividad.running.mainPlayerCharacter.ID_Unico);
			Singleton<InteraccionesEnScena>.instance.FinalizeTakingPlaceInteractions();
			float num = ActividadesManager.CalculeFatigueGain(Singleton<InteraccionesEnScena>.instance.GetMainArchivedInteractions(mainPlayerCharacter, mainNonPlayerCharacter));
			num *= 0.05f;
			bool sceneAborted = base.femalePresencia == FemalePresencia.retiradaPorSiMismaDolor || base.femalePresencia == FemalePresencia.retiradaPorSiMismaRabia || base.femalePresencia == FemalePresencia.retiradaPorSiMismaDecepcion || base.femalePresencia == FemalePresencia.retiradaPorSiMismaMiedo;
			Singleton<InteraccionesEnScena>.instance.DefaultBuffAndDebuffGenerate(Singleton<ActividadesManager>.instance.current.GetCachedMainPlayerComponent<SceneCharacter>(), Singleton<ActividadesManager>.instance.current.GetCachedMainNonPlayerComponent<SceneCharacter>(), sceneAborted, Singleton<TiempoDeJuego>.instance.now, out var BuffAndDebuffOnFrom, out var BuffAndDebuffOnTo);
			Singleton<GameplayObjectives>.instance.Status(out var _, out var _, out var _, out var _);
			float num2 = Singleton<ActividadesManager>.instance.CalculeModelingExp(maxSessionModelingExpGain);
			float totalEnMemoria;
			float modelingExpTotal = Singleton<ActividadesManager>.instance.AddModelingExpToMainNonPlayer(num2, out totalEnMemoria);
			float managerExpTotal = Singleton<ActividadesManager>.instance.AddModelingExpToHeroPlayer(num2);
			float modelFatigueTotal = MemoriaDeNpc.AddFatigue(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.ID_UnicoString, num + 0f);
			Singleton<GameplayObjectives>.instance.RemoveObjetives(m_actividadObjectives);
			Singleton<GameplayObjectives>.instance.RemoveObjetive("tvalle.officeobj.massajeShoulders");
			Singleton<GameplayObjectives>.instance.RemoveObjetive("tvalle.officeobj.massajeFeet");
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: true);
			yield return Singleton<ActividadesManager>.instance.ShowDefaultEndSessionPanel(sceneAborted, isActivity: false, 0f, 0f, 0f, num2, modelingExpTotal, num2, managerExpTotal, num + 0f, modelFatigueTotal, BuffAndDebuffOnFrom, BuffAndDebuffOnTo);
			BuffAndDebuffOnFrom.Apply();
			BuffAndDebuffOnTo.Apply();
		}

		protected override IEnumerator OnEnd()
		{
			yield return base.OnEnd();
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
	}
}
