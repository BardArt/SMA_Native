using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scenas
{
	public class InteraccionesEnScenaTester : AplicableBehaviour
	{
		[Serializable]
		public class TestItem
		{
			public ParteQuePuedeEstimular estimulante;

			public ParteDelCuerpoHumano estimulada;

			public TipoDeEstimulo type;

			public ReaccionHumana emo;

			public DireccionDeEstimulo direccion;

			[ReadOnlyUI]
			public float generado;

			[ReadOnlyUI]
			public float generadoResultadoPasando;

			[ReadOnlyUI]
			public float generadoResultadoArchivado;
		}

		[SerializeField]
		[ReadOnlyUI]
		private bool m_testing;

		public List<TestItem> testes = new List<TestItem>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (!Application.isEditor)
			{
				Debug.LogError("tester se fue a build");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<InteraccionesEnScena>.instance.onInteraction += Instance_onInteraction;
		}

		private void Instance_onInteraction(ref Interaction newInteraction, ICharactersSceneInteractions Interactions, SceneCharacter from, SceneCharacter to, ISceneInteractions sender)
		{
			Debug.LogWarning(newInteraction.interationReceivedType.ToString() + " " + newInteraction.emotion.ToString() + " " + newInteraction.fromPart.ToString() + " " + newInteraction.toPart.ToString() + " " + newInteraction.damagePercentageDone);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Singleton<InteraccionesEnScena>.instance.onInteraction -= Instance_onInteraction;
		}

		private IEnumerator TestingRutine()
		{
			m_testing = true;
			Character mainChar = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character;
			Character femChar = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character;
			SceneCharacter mainCharScene = mainChar.GetComponent<SceneCharacter>();
			SceneCharacter femCharScene = femChar.GetComponent<SceneCharacter>();
			ICalculadorSimulable[] simulables = femChar.GetComponentsInChildren<ICalculadorSimulable>();
			EmocionesFemeninasValues emos = EmocionesFemeninasValues.emptyValid;
			Dictionary<Emotion, float> generadosDeEmocion = new Dictionary<Emotion, float>();
			_ = Time.time;
			_ = Time.time;
			int largoDeTest1 = 150;
			foreach (TestItem testis in testes)
			{
				testis.generado = 0f;
				testis.generadoResultadoArchivado = 0f;
				testis.generadoResultadoPasando = 0f;
			}
			for (int testIndex = 0; testIndex < largoDeTest1; testIndex++)
			{
				Test(mainChar, mainCharScene, femChar, femCharScene, testes, simulables, emos, generadosDeEmocion);
				yield return null;
			}
			yield return null;
			UpdatePasandoGenerado(mainChar, femChar, testes);
			CheckPasandoGenerado();
			yield return new WaitForSeconds(0.29997f);
			int largoDeTest2 = 90;
			TestItem[] some = testes.RandomTake(Mathf.CeilToInt(testes.Count / 2)).ToArray();
			for (int testIndex = 0; testIndex < largoDeTest2; testIndex++)
			{
				Test(mainChar, mainCharScene, femChar, femCharScene, some, simulables, emos, generadosDeEmocion);
				yield return null;
			}
			yield return null;
			UpdatePasandoGenerado(mainChar, femChar, some);
			CheckPasandoGenerado();
			yield return new WaitForSeconds(0.29997f);
			int largoDeTest3 = 210;
			TestItem[] some2 = some.RandomTake(Mathf.CeilToInt(some.Length / 2)).ToArray();
			for (int testIndex = 0; testIndex < largoDeTest3; testIndex++)
			{
				Test(mainChar, mainCharScene, femChar, femCharScene, some2, simulables, emos, generadosDeEmocion);
				yield return null;
			}
			yield return null;
			UpdatePasandoGenerado(mainChar, femChar, some2);
			CheckPasandoGenerado();
			yield return new WaitForSeconds(0.29997f);
			yield return new WaitForSeconds(1.6665f);
			ICharactersSceneInteractionsArchived mainArchivedInteractions = Singleton<InteraccionesEnScena>.instance.GetMainArchivedInteractions(mainChar, femChar);
			foreach (TestItem testis2 in testes)
			{
				TriggeringBodyPart partSimple = testis2.estimulante.GetPartSimple();
				SensitiveBodyPart part = testis2.estimulada.GetPart();
				int subtipo = testis2.estimulante.ObtenerTipoDeEstimulo(testis2.type, testis2.estimulada);
				InterationReceivedType interationReceivedType = testis2.type.GetInterationReceivedType(subtipo, testis2.direccion, testis2.estimulada, testis2.estimulante);
				Emotion emotion = testis2.emo.Parse();
				mainArchivedInteractions.Peek(partSimple, part, interationReceivedType, emotion, reachedMaxValue: false, out var interaction);
				mainArchivedInteractions.Peek(partSimple, part, interationReceivedType, emotion, reachedMaxValue: true, out var interaction2);
				testis2.generadoResultadoArchivado = interaction.damagePercentageDone + interaction2.damagePercentageDone;
			}
			foreach (TestItem testis3 in testes)
			{
				if (!ExtendedMonoBehaviour.AlmostEqual(testis3.generado, testis3.generadoResultadoArchivado))
				{
					Debug.LogError("archivado fallo, se esperaba " + testis3.generado + " se obtuvo " + testis3.generadoResultadoArchivado);
				}
			}
			foreach (KeyValuePair<Emotion, float> item in generadosDeEmocion)
			{
				mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, item.Key, reachedMaxValue: false, out var interaction3);
				mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, item.Key, reachedMaxValue: true, out var interaction4);
				float v = interaction3.damagePercentageDone + interaction4.damagePercentageDone;
				if (!ExtendedMonoBehaviour.AlmostEqual(item.Value, v))
				{
					Debug.LogError("archivado fallo, se esperaba " + item.Value + " se obtuvo " + v);
				}
			}
			m_testing = false;
		}

		private void UpdatePasandoGenerado(ICharacterUnico mainChar, ICharacterUnico femChar, IEnumerable<TestItem> items)
		{
			ICharactersSceneInteractions takingPlaceInteractions = Singleton<InteraccionesEnScena>.instance.GetTakingPlaceInteractions(mainChar, femChar);
			foreach (TestItem item in items)
			{
				TriggeringBodyPart partSimple = item.estimulante.GetPartSimple();
				SensitiveBodyPart part = item.estimulada.GetPart();
				int subtipo = item.estimulante.ObtenerTipoDeEstimulo(item.type, item.estimulada);
				InterationReceivedType interationReceivedType = item.type.GetInterationReceivedType(subtipo, item.direccion, item.estimulada, item.estimulante);
				Emotion emotion = item.emo.Parse();
				takingPlaceInteractions.Peek(partSimple, part, interationReceivedType, emotion, reachedMaxValue: false, out var interaction);
				takingPlaceInteractions.Peek(partSimple, part, interationReceivedType, emotion, reachedMaxValue: true, out var interaction2);
				item.generadoResultadoPasando = interaction.damagePercentageDone + interaction2.damagePercentageDone;
			}
		}

		private void CheckPasandoGenerado()
		{
			foreach (TestItem testis in testes)
			{
				if (!ExtendedMonoBehaviour.AlmostEqual(testis.generado, testis.generadoResultadoPasando))
				{
					Debug.LogError("pasando fallo, se esperaba " + testis.generado + " se obtuvo " + testis.generadoResultadoPasando);
				}
			}
		}

		private void Test(ICharacterUnico mainChar, SceneCharacter mainCharScene, ICharacterUnico femChar, SceneCharacter femCharScene, IEnumerable<TestItem> items, ICalculadorSimulable[] simulables, EmocionesFemeninasValues? emos, Dictionary<Emotion, float> generadoDeEmocion)
		{
			foreach (TestItem item in items)
			{
				ICalculadorSimulable[] array = simulables.Where((ICalculadorSimulable s) => s.direccionDeEstimulo == item.direccion && s.reaccion == item.emo && s.tipoDeEstimulo == item.type && !s.esGolpe).ToArray();
				if (array.Length == 0)
				{
					Debug.LogError("no existio simulador para item");
					continue;
				}
				if (array.Length > 1)
				{
					Debug.LogError("Multiple tipos de calculador iguales");
				}
				ICalculadorSimulable calculadorSimulable = array.FirstOrDefault();
				float num = 0f;
				if (calculadorSimulable != null)
				{
					calculadorSimulable.SimularGlobal(item.estimulante, item.estimulada, Time.deltaTime, out var _, out var _, out var _, emos, out var faseTres);
					for (int num2 = 0; num2 < faseTres.cantidadDeEstados; num2++)
					{
						faseTres.GetEstadoCopia(num2, out var estado);
						float num3 = UnityEngine.Random.Range(0.001f, 0.1f);
						estado.SobreEscribirEstimulacionGeneradaEnFrame(num3, num3, 1f);
						faseTres.SobreEscribirEstado(num2, ref estado);
						num += num3;
					}
					Singleton<InteraccionesEnScena>.instance.Registrar(mainChar, mainCharScene, femChar, femCharScene, faseTres);
				}
				generadoDeEmocion.AddOrSum(item.emo.Parse(), num);
				item.generado += num;
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (!m_testing)
			{
				StartCoroutine(TestingRutine());
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Start TEst"
			};
		}
	}
}
