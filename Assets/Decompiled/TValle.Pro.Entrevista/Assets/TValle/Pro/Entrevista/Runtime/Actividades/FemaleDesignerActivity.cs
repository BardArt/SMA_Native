using System;
using System.Collections;
using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets.Productos.Juegos.Reception;
using Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores;
using Assets.TValle.BeachGirl.Runtime.Camaras;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class FemaleDesignerActivity : ActrividadConSoloFemaleNpc
	{
		public const string actividadName = "Designer";

		public override Character mainPlayerCharacter => MainChar.current;

		public override string ID => "TValle.Actividad.FemaleDesigner";

		public override string Name => "Designer";

		public override bool usesCustomLightingByUser => false;

		protected override bool generateFemaleRopa => false;

		protected override bool destruirNpcOnEndAvtivity => true;

		protected override bool deleteFromMemNpcOnEndAvtivity => false;

		protected override bool saveNpcOnEndAvtivity => false;

		protected override bool DoLoadNpc => true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void LoadingNPC(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
		}

		protected override void OnCharacterLoaded()
		{
			if (InstantiatedSingleton<MainInternalsXRayCamera>.IsInScene)
			{
				MainInternalsXRayCamera instance = InstantiatedSingleton<MainInternalsXRayCamera>.instance;
				if (!instance.isAwaken)
				{
					instance.ManualAwake();
				}
				if (!instance.isStared)
				{
					instance.ManualStart();
				}
				instance.gameObject.SetActive(value: true);
			}
		}

		protected override ISujetoIdentificableNpc LoadNpc(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			try
			{
				string text = PlayerPrefs.GetString("SingleModelSelected");
				ISujetoIdentificableNpc result;
				if (string.IsNullOrWhiteSpace(text))
				{
					if (!characterEnScena.isAwaken)
					{
						characterEnScena.ManualAwake();
					}
					if (!characterEnScena.isStared)
					{
						characterEnScena.ManualStart();
					}
					result = LoaderDeNpcFemeninos.GetNewNPCAssetFromCharacter(characterEnScena, generateNewNpcID: true);
					Texture2D portrait = characterEnScena.GetComponentEnRoot<SelfPortraitCamera>().TakeFemalePortrait();
					LoaderDeNpcFemeninos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, result, characterEnScena, portrait);
				}
				else
				{
					result = LoaderDeNpcFemeninos.ReadFromDisk(text, characterEnScena);
				}
				return result;
			}
			finally
			{
				PlayerPrefs.SetString("SelectedModelToMeet", string.Empty);
			}
		}

		public override void AfterAIUpdate()
		{
		}

		public override void AfterAnimationsUpdate()
		{
		}

		public override void AfterPhysicsUpdate()
		{
		}

		public override void BeforeAIUpdate()
		{
		}

		public override void BeforeAnimationsUpdate()
		{
		}

		public override void BeforePhysicsUpdate()
		{
		}

		public override IEnumerator Conclude()
		{
			yield break;
		}

		public override IEnumerator Introduce()
		{
			yield break;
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

		protected override void EscribirFemaleRopaToMemory(IConjuntoDeRopa loadedConjunto)
		{
		}

		protected override IEnumerator InstantiateFemaleCharacter(Action<FemaleChar> result)
		{
			yield break;
		}

		protected override IEnumerator InstantiateMaleCharacter(Action<MaleChar> result)
		{
			yield break;
		}

		protected override IEnumerator OnEnd()
		{
			yield break;
		}
	}
}
