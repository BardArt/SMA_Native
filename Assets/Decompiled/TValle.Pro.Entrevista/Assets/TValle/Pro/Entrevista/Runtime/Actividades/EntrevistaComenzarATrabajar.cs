using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public sealed class EntrevistaComenzarATrabajar : ActividadConMaleCharacter
	{
		public const string actividadName = "ComenzarATrabajar";

		public override string ID => "TValle.Actividad.ComenzarATrabajar";

		public override bool usesCustomLightingByUser => true;

		public override string Name => "ComenzarATrabajar";

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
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

		public override IEnumerator Introduce()
		{
			yield break;
		}

		public override IEnumerator Conclude()
		{
			yield break;
		}

		public override void BeforeAnimationsUpdate()
		{
		}

		public override void AfterAnimationsUpdate()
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

		public override void OnNonPlayerMaxEmotionValue(Emotion emotion)
		{
			throw new NotImplementedException();
		}

		public override bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			throw new NotImplementedException();
		}

		public override void OnPlayerMaxEmotionValue(Emotion emotion)
		{
			throw new NotImplementedException();
		}

		public override bool OnPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			throw new NotImplementedException();
		}
	}
}
