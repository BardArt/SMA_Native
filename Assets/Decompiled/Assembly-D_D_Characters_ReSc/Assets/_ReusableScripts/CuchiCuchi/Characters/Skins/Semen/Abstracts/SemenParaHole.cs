using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen.Abstracts
{
	[RequireComponent(typeof(IHole))]
	public abstract class SemenParaHole : AplicableCustomMonobehaviour, ISemenAcumulable
	{
		public delegate void OnExplusadoHandler(TipoDeSemen tipo, float llenadoW);

		[Serializable]
		private struct MaxMililitros
		{
			public TipoDeSemen para;

			public float mililitros;

			public static implicit operator MaxMililitros((TipoDeSemen, float) par)
			{
				MaxMililitros result = default(MaxMililitros);
				(result.para, result.mililitros) = par;
				return result;
			}
		}

		[Serializable]
		public class Config
		{
			public float frequenciaDeExpulsionSemen = 10f;

			public float frequenciaDeExpulsionWater = 10f;

			public float timepoParaAbrir = 1f;

			public float timepoParaCerrar = 1f;

			public float minVelMod = 0.1f;

			public float minfreqMod = 0.3333f;

			public float maxStringCountMod = 5f;

			public float minProbabilidadDeExpulsarPorSegundo = 0.0011111111f;

			public float maxProbabilidadDeExpulsarPorSegundo = 1f / 90f;

			public float probabilidadDeExpulsarPorSegundoInPow = 3f;

			public float maxOverflowMult = 2f;

			public int reproducirSonidoCadaCantidadDeParticulasEmitidas = 10;

			[Range(0f, 1f)]
			public float sonidoInfluenciaDeModsParaInput = 0.9f;
		}

		[SerializeField]
		protected EmisorDeSemenChain.NextEmisionConfig m_defaultSemenEmisionConfig;

		[SerializeField]
		protected EmisorDeSemenChain.NextEmisionConfig m_defaultWaterEmisionConfig;

		public Config config = new Config();

		protected EmisorDeSemenChain m_emisorSemen;

		protected EmisorDeSemenChain m_emisorWater;

		private AnimatorCharacter m_owner;

		[SerializeField]
		private float m_acumuladoSemenMililitros;

		[SerializeField]
		private float m_acumuladoWaterMililitros;

		[SerializeField]
		private float m_acumuladoLubeMililitros;

		[ReadOnlyUI]
		[SerializeField]
		private MaxMililitros[] m_maxMililitros;

		[SerializeReference]
		private GlobalUpdater.Corrutina m_expulsandoSemenCorrutina;

		[SerializeReference]
		private GlobalUpdater.Corrutina m_expulsandoWaterCorrutina;

		[SerializeReference]
		private ModificadorDeFloat m_desgasteMinimo;

		[SerializeReference]
		private ModificadorDeFloat m_desgasteMod;

		private CoroutineCapsule m_checkAcumulado;

		private ISemenRegistrable m_semenRegistrable;

		private IOrgasmoBuffer m_orgasmoBuffer;

		private ICharacterConversador m_conversador;

		private CharAi m_CharAi;

		private List<(GameObject go, Transform bone1, Transform bone2)> m_particulasDeSemenAcumuladas = new List<(GameObject, Transform, Transform)>();

		public bool expulsando
		{
			get
			{
				if (m_expulsandoSemenCorrutina == null || !m_expulsandoSemenCorrutina.alive)
				{
					if (m_expulsandoWaterCorrutina != null)
					{
						return m_expulsandoWaterCorrutina.alive;
					}
					return false;
				}
				return true;
			}
		}

		protected abstract ISonidosSegunInput sonidos { get; }

		protected abstract int holeLayer { get; }

		protected abstract int holeExtraLayer { get; }

		protected abstract OrganHoleController holeController { get; }

		protected abstract IHole hole { get; }

		protected abstract ParteDelCuerpoHumano parte { get; }

		protected abstract float velocityModPerStringEmition { get; }

		protected abstract float maxParticlesMod { get; }

		public event OnExplusadoHandler onExpulsion;

		protected abstract EmisorDeSemenChain.NextEmisionConfig GetSemenEmisionConfig();

		protected abstract EmisorDeSemenChain.NextEmisionConfig GetWaterEmisionConfig();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_maxMililitros = new MaxMililitros[typeof(TipoDeSemen).GetEnumCount()];
			m_orgasmoBuffer = this.GetComponentEnRoot<IOrgasmoBuffer>();
			if (m_orgasmoBuffer == null)
			{
				throw new ArgumentNullException("m_orgasmoBuffer", "m_orgasmoBuffer null reference.");
			}
			m_CharAi = this.GetComponentEnRoot<CharAi>();
			if (m_CharAi == null)
			{
				throw new ArgumentNullException("m_CharAi", "m_CharAi null reference.");
			}
			m_conversador = this.GetComponentEnRoot<ICharacterConversador>();
			if (m_conversador == null)
			{
				throw new ArgumentNullException("m_conversador", "m_conversador null reference.");
			}
			SetYieldStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_orgasmoBuffer.onOrgasmoTick += M_orgasmoBuffer_onOrgasmoTick;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_expulsandoSemenCorrutina?.Stop();
			m_expulsandoSemenCorrutina = null;
			m_expulsandoWaterCorrutina?.Stop();
			m_expulsandoWaterCorrutina = null;
			if (m_desgasteMinimo != null)
			{
				m_desgasteMinimo.valor.valor = 0f;
			}
			if (m_desgasteMod != null)
			{
				m_desgasteMod.valor.valor = 1f;
			}
			m_orgasmoBuffer.onOrgasmoTick -= M_orgasmoBuffer_onOrgasmoTick;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_desgasteMinimo?.TryRemoverDeOwner();
			m_desgasteMinimo = null;
			m_desgasteMod?.TryRemoverDeOwner();
			m_desgasteMod = null;
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!hole.isStared)
			{
				yield return null;
			}
			if (holeController == null)
			{
				throw new ArgumentNullException("holeController", "holeController null reference.");
			}
			while (!holeController.isStared)
			{
				yield return null;
			}
			m_desgasteMinimo = holeController.anchura.minimo.ObtenerModificadorNotNull(this);
			m_desgasteMod = holeController.anchura.modificable.ObtenerModificadorNotNull(this);
			m_checkAcumulado = new CoroutineCapsule(CheckAcumuladoRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		public void SetReferences(AnimatorCharacter Owner, EmisorDeSemenChain EmisorSemen, EmisorDeSemenChain EmisorWater, ISemenRegistrable semenRegistrable)
		{
			if (EmisorSemen == null)
			{
				throw new ArgumentNullException("EmisorSemen", "EmisorSemen null reference.");
			}
			if (EmisorWater == null)
			{
				throw new ArgumentNullException("EmisorWater", "EmisorWater null reference.");
			}
			if (Owner == null)
			{
				throw new ArgumentNullException("Owner", "Owner null reference.");
			}
			if (semenRegistrable == null)
			{
				throw new ArgumentNullException("semenRegistrable", "semenRegistrable null reference.");
			}
			m_owner = Owner;
			m_emisorSemen = EmisorSemen;
			m_emisorWater = EmisorWater;
			m_semenRegistrable = semenRegistrable;
			m_defaultSemenEmisionConfig = GetSemenEmisionConfig();
			m_defaultWaterEmisionConfig = GetWaterEmisionConfig();
		}

		protected abstract void LoadExtraCollidersToIgnore(List<Collider> extraColliders);

		protected virtual void GetEmisionModifiers(float llenadoInfluencia, float desgasteInfluencia, float weigthDeLlenado, out float velMod, out float frequenciaMod, out float waitToBindMod, out float stringCountMod, out float angleRandomMod)
		{
			float b = weigthDeLlenado.OutPow(3f);
			float b2 = 1f - holeController.anchura.current.InPow(3f);
			b = Mathf.Lerp(1f, b, llenadoInfluencia);
			b2 = Mathf.Lerp(1f, b2, desgasteInfluencia);
			float num = b * b2;
			velMod = Mathf.Lerp(config.minVelMod, 1f, num);
			frequenciaMod = Mathf.Lerp(config.minfreqMod, 1f, num);
			waitToBindMod = 1f / velMod;
			stringCountMod = Mathf.Lerp(config.maxStringCountMod, 1f, num);
			angleRandomMod = num;
		}

		[Obsolete("", true)]
		protected static float GetMililitrosAcumulados(IHole hole, EmisorDeSemenChain emisor, ref EmisorDeSemenChain.NextEmisionConfig config, int cantidad)
		{
			return EmisorDeSemenChain.GetParticleVolumenAproxV2(hole, ref config, emisor) * (float)cantidad;
		}

		protected static float GetMaxMililitrosAcumulables(IHole hole)
		{
			float worldScaleReal = hole.worldScaleReal;
			float num = hole.maxProfundidadPhysicsLocal * worldScaleReal;
			float num2 = Mathf.Lerp(Mathf.Clamp(hole.defaultAnchuraPhysicsLocal, 0.015f, 0.03f), hole.maxAnchuraVirtualLocal, 0.15f) * worldScaleReal;
			return Mathf.Clamp(num2 * 100f * (num2 * 100f) * (num * 100f), 0.01f, 1000f);
		}

		protected static float GetMaxFixedMililitrosAcumulables(IHole hole, ParteDelCuerpoHumano parte)
		{
			float worldScaleReal = hole.worldScaleReal;
			return Mathf.Clamp(parte switch
			{
				ParteDelCuerpoHumano.bocaInterno => 3f * worldScaleReal * (3f * worldScaleReal) * (30.000002f * worldScaleReal), 
				ParteDelCuerpoHumano.ano => 1.5f * worldScaleReal * (1.5f * worldScaleReal) * (22f * worldScaleReal), 
				ParteDelCuerpoHumano.vag => 1f * worldScaleReal * (1f * worldScaleReal) * (15.000001f * worldScaleReal), 
				_ => throw new ArgumentOutOfRangeException(parte.ToString()), 
			}, 0.01f, 1000f);
		}

		public static float GetMaxMililitrosAcumulables(IHole hole, TipoDeSemen tipo, ParteDelCuerpoHumano parte)
		{
			float num;
			switch (tipo)
			{
			case TipoDeSemen.semen:
			case TipoDeSemen.water:
			case TipoDeSemen.orine:
				num = GetMaxMililitrosAcumulables(hole);
				break;
			case TipoDeSemen.lubricante:
				num = GetMaxFixedMililitrosAcumulables(hole, parte);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			return num * tipo.CapacidadDeHoleModSegunTipoDeSemen(parte);
		}

		private static float GetMaxMililitrosAcumulablesAndUpdate(MaxMililitros[] maxMililitros, IHole hole, TipoDeSemen tipo, ParteDelCuerpoHumano parte)
		{
			float maxMililitrosAcumulables = GetMaxMililitrosAcumulables(hole, tipo, parte);
			maxMililitros[(int)tipo] = (tipo, maxMililitrosAcumulables);
			return maxMililitrosAcumulables;
		}

		protected static int GetParticlesEnVolumenMililitros(float mililitrosAcumulados, IHole hole, EmisorDeSemenChain emisor, ref EmisorDeSemenChain.NextEmisionConfig config)
		{
			float particleVolumenAproxV = EmisorDeSemenChain.GetParticleVolumenAproxV2(hole, ref config, emisor);
			return Mathf.CeilToInt(mililitrosAcumulados / particleVolumenAproxV);
		}

		[Obsolete]
		protected static void GetMaxParticulasAcumulables(IHole hole, EmisorDeSemenChain emisor, float maxParticlesMod, ref EmisorDeSemenChain.NextEmisionConfig config, int acumulado, out int maxParticleCount, out float weigthDeLlenado, out float particleVol)
		{
			float worldScaleReal = hole.worldScaleReal;
			float num = Mathf.Lerp(hole.maxProfundidadPhysicsLocal, hole.maxProfundidadPhysicsLocal, 0.15f) * worldScaleReal;
			float num2 = Mathf.Lerp(Mathf.Clamp(hole.defaultAnchuraPhysicsLocal, 0.015f, 0.03f), hole.maxAnchuraVirtualLocal, 0.15f) * worldScaleReal;
			float num3 = num2 * num2 * num;
			particleVol = EmisorDeSemenChain.GetParticleVolumenAproxV2(hole, ref config, emisor);
			maxParticleCount = Mathf.Clamp(Mathf.CeilToInt(num3 / particleVol * maxParticlesMod), 1, 500);
			weigthDeLlenado = Mathf.InverseLerp(0f, maxParticleCount, acumulado);
		}

		public float? GetParticleVolumenAproxMililiters(TipoDeSemen tipo)
		{
			return tipo switch
			{
				TipoDeSemen.semen => EmisorDeSemenChain.GetParticleVolumenAproxV2(hole, ref m_defaultSemenEmisionConfig, m_emisorSemen), 
				TipoDeSemen.water => EmisorDeSemenChain.GetParticleVolumenAproxV2(hole, ref m_defaultWaterEmisionConfig, m_emisorWater), 
				TipoDeSemen.lubricante => null, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public float MililitrosAcumulados(TipoDeSemen tipo, out float maxMililitros, out float weight)
		{
			float num;
			switch (tipo)
			{
			case TipoDeSemen.semen:
				maxMililitros = GetMaxMililitrosAcumulablesAndUpdate(m_maxMililitros, hole, tipo, parte);
				num = m_acumuladoSemenMililitros;
				break;
			case TipoDeSemen.water:
				maxMililitros = GetMaxMililitrosAcumulablesAndUpdate(m_maxMililitros, hole, tipo, parte);
				num = m_acumuladoWaterMililitros;
				break;
			case TipoDeSemen.lubricante:
				maxMililitros = GetMaxMililitrosAcumulablesAndUpdate(m_maxMililitros, hole, tipo, parte);
				num = m_acumuladoLubeMililitros;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			weight = num / maxMililitros;
			if (!float.IsFinite(weight))
			{
				Debug.LogError("error calculando w de llenado de hole");
				weight = 0f;
			}
			return num;
		}

		public float MililitrosAcumuladosTotal(out float maxMililitros, out float weight)
		{
			float num = 0f;
			maxMililitros = 0f;
			foreach (TipoDeSemen item in typeof(TipoDeSemen).GetEnumValoresObject())
			{
				if (item != TipoDeSemen.orine)
				{
					num += MililitrosAcumulados(item, out var maxMililitros2, out var _);
					maxMililitros += maxMililitros2;
				}
			}
			weight = num / maxMililitros;
			if (!float.IsFinite(weight))
			{
				Debug.LogError("error calculando w de llenado de hole");
				weight = 0f;
			}
			return num;
		}

		public void Acumular(IPene pene, TipoDeSemen tipo, int cantidad, float particleVolumeInMililiters, Vector3 velocity)
		{
			if (pene != null)
			{
				m_semenRegistrable.RegistrarContacto(pene, tipo, hole.entrada.position, hole.worldOutHoleDirection, velocity, null);
			}
			switch (tipo)
			{
			case TipoDeSemen.semen:
				m_acumuladoSemenMililitros += (float)cantidad * particleVolumeInMililiters;
				break;
			case TipoDeSemen.water:
				m_acumuladoWaterMililitros += (float)cantidad * particleVolumeInMililiters;
				break;
			case TipoDeSemen.lubricante:
				m_acumuladoLubeMililitros += (float)cantidad * particleVolumeInMililiters;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public void AcumularParticleToDestroy(GameObject go, Transform bone1, Transform bone2)
		{
			m_particulasDeSemenAcumuladas.Add((go, bone1, bone2));
		}

		private void Expulsar()
		{
			if (expulsando)
			{
				return;
			}
			if (m_acumuladoWaterMililitros > 0f)
			{
				m_expulsandoWaterCorrutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.afterPhyscisConstraints, this, ExpulsarRutinaTipo(TipoDeSemen.water, m_acumuladoWaterMililitros, m_emisorWater, m_defaultWaterEmisionConfig, null));
				m_acumuladoWaterMililitros = 0f;
				m_acumuladoLubeMililitros *= 0.1f;
			}
			if (m_acumuladoSemenMililitros > 0f)
			{
				m_expulsandoSemenCorrutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.afterPhyscisConstraints, this, ExpulsarRutinaTipo(TipoDeSemen.semen, m_acumuladoSemenMililitros, m_emisorSemen, m_defaultSemenEmisionConfig, (m_expulsandoWaterCorrutina != null && m_expulsandoWaterCorrutina.alive) ? m_expulsandoWaterCorrutina : null));
				m_acumuladoSemenMililitros = 0f;
				m_acumuladoLubeMililitros *= 0.9f;
				if (m_particulasDeSemenAcumuladas.Count > 0)
				{
					(GameObject, Transform, Transform)[] particles = m_particulasDeSemenAcumuladas.ToArray();
					m_particulasDeSemenAcumuladas.Clear();
					GlobalUpdater.instancia.StartCoroutine(DestruirParticlesAcumuladasRutina(particles, 1f));
				}
			}
		}

		private IEnumerator CheckAcumuladoRutine()
		{
			WaitForSeconds w = new WaitForSeconds(1f);
			while (true)
			{
				yield return w;
				if (!hole.isPenetrated && !m_conversador.estaConversando)
				{
					float modPorDesgaste = Mathf.Lerp(0.2f, 1f, holeController.anchura.current.OutPow(2f));
					if (!CheckExpulsarParaTipo(TipoDeSemen.water, m_acumuladoWaterMililitros, modPorDesgaste) && !CheckExpulsarParaTipo(TipoDeSemen.semen, m_acumuladoSemenMililitros, modPorDesgaste))
					{
					}
				}
			}
		}

		private bool CheckExpulsarParaTipo(TipoDeSemen tipo, float acumuladoML, float modPorDesgaste)
		{
			if (acumuladoML > 0f)
			{
				float num = ((tipo == TipoDeSemen.water) ? 100f : 1f);
				float maxMililitrosAcumulablesAndUpdate = GetMaxMililitrosAcumulablesAndUpdate(m_maxMililitros, hole, tipo, parte);
				m_maxMililitros[(int)tipo] = (tipo, maxMililitrosAcumulablesAndUpdate);
				float x = acumuladoML / maxMililitrosAcumulablesAndUpdate;
				if (Mathf.Lerp(config.minProbabilidadDeExpulsarPorSegundo * modPorDesgaste * num, config.maxProbabilidadDeExpulsarPorSegundo * modPorDesgaste * num, x.InPow(config.probabilidadDeExpulsarPorSegundoInPow)).ProcMod())
				{
					Expulsar();
					return true;
				}
				if (Mathf.InverseLerp(maxMililitrosAcumulablesAndUpdate, maxMililitrosAcumulablesAndUpdate * config.maxOverflowMult, acumuladoML).InPow(config.probabilidadDeExpulsarPorSegundoInPow).ProcMod())
				{
					Expulsar();
					return true;
				}
			}
			return false;
		}

		public static IEnumerator DestruirParticlesAcumuladasRutina((GameObject go, Transform bone1, Transform bone2)[] particles, float vel)
		{
			float scaleToDestroy = 0.0005f;
			int iterationsPerFrame = Mathf.CeilToInt(60f * vel);
			bool particulasListasParaDestruir = false;
			particles.Shuffle();
			while (!particulasListasParaDestruir)
			{
				for (int i = 0; i < particles.Length; i++)
				{
					(GameObject, Transform, Transform) tuple = particles[i];
					if (tuple.Item2 != null)
					{
						tuple.Item2.localScale = Vector3.Lerp(tuple.Item2.localScale, Vector3.zero, Time.deltaTime * vel * 5f);
					}
					if (tuple.Item3 != null)
					{
						tuple.Item3.localScale = Vector3.Lerp(tuple.Item3.localScale, Vector3.zero, Time.deltaTime * vel * 5f);
					}
					if ((i + 1) % iterationsPerFrame == 0)
					{
						yield return null;
					}
				}
				particulasListasParaDestruir = true;
				for (int j = 0; j < particles.Length; j++)
				{
					(GameObject, Transform, Transform) tuple2 = particles[j];
					if (tuple2.Item2 != null && tuple2.Item2.localScale.Escala() > scaleToDestroy)
					{
						particulasListasParaDestruir = false;
						break;
					}
					if (tuple2.Item3 != null && tuple2.Item3.localScale.Escala() > scaleToDestroy)
					{
						particulasListasParaDestruir = false;
						break;
					}
				}
				yield return null;
			}
			for (int i = 0; i < particles.Length; i++)
			{
				UnityEngine.Object.Destroy(particles[i].go);
				if ((i + 1) % iterationsPerFrame == 0)
				{
					yield return null;
				}
			}
		}

		protected abstract void GetInfluenciasDeEmicionParaTipo(TipoDeSemen tipo, out float llenadoInfluencia, out float desgasteInfluencia);

		protected abstract float AlterarSonidoInputParaTipo(TipoDeSemen tipo, float sonidoInput);

		private IEnumerator ExpulsarRutinaTipo(TipoDeSemen tipo, float acumuladoMililitrosDeTipo, EmisorDeSemenChain emisor, EmisorDeSemenChain.NextEmisionConfig configuracionDeTipo, GlobalUpdater.Corrutina waitFor)
		{
			if (waitFor != null)
			{
				yield return new ManualCorrutina.TValleWaitForCorrutina(waitFor);
			}
			while (hole.isPenetrated)
			{
				yield return null;
			}
			m_desgasteMinimo.valor.valor = 0f;
			m_desgasteMod.valor.valor = 1f;
			float desgasteTarget = Mathf.Clamp01(0.5f + holeController.anchura.current);
			float maxMililitrosAcumulablesAndUpdate = GetMaxMililitrosAcumulablesAndUpdate(m_maxMililitros, hole, tipo, parte);
			int max;
			switch (tipo)
			{
			case TipoDeSemen.semen:
				max = 500;
				break;
			case TipoDeSemen.water:
			case TipoDeSemen.orine:
				max = 5000;
				break;
			case TipoDeSemen.lubricante:
				throw new NotSupportedException("lubricante no deberia ser acumulable");
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			float weigthDeLlenado = acumuladoMililitrosDeTipo / maxMililitrosAcumulablesAndUpdate;
			acumuladoMililitrosDeTipo = Mathf.Clamp(acumuladoMililitrosDeTipo, 0.01f, maxMililitrosAcumulablesAndUpdate);
			int particulasAcumuladas = GetParticlesEnVolumenMililitros(acumuladoMililitrosDeTipo, hole, emisor, ref configuracionDeTipo);
			particulasAcumuladas = Mathf.Clamp(particulasAcumuladas, emisor.next.count, max);
			GetInfluenciasDeEmicionParaTipo(tipo, out var llenadoInfluencia, out var desgasteInfluencia);
			GetEmisionModifiers(llenadoInfluencia, desgasteInfluencia, weigthDeLlenado, out var velMod, out var frequenciaMod, out var waitToBindMod, out var stringCountMod, out var angleRandomMod);
			while (m_desgasteMinimo.valor.valor < desgasteTarget)
			{
				float maxDelta = desgasteTarget * Time.deltaTime / config.timepoParaAbrir;
				m_desgasteMinimo.valor.valor = Mathf.MoveTowards(m_desgasteMinimo.valor.valor, desgasteTarget, maxDelta);
				yield return null;
			}
			int cantidadDeStrings = Mathf.CeilToInt((float)particulasAcumuladas / ((float)configuracionDeTipo.count * stringCountMod));
			float maxDeltaParaDesgasteMod = 1f / (float)cantidadDeStrings;
			List<Collider> wallColliders = new List<Collider>();
			List<Collider> todosCollidersEmitidos = new List<Collider>();
			hole.GetWallColliders(wallColliders);
			LoadExtraCollidersToIgnore(wallColliders);
			float num = tipo switch
			{
				TipoDeSemen.semen => config.frequenciaDeExpulsionSemen, 
				TipoDeSemen.water => config.frequenciaDeExpulsionWater, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			float timer = 0f;
			float expulsionIntervalo = 1f / (num * frequenciaMod);
			bool primerSonidoReproducido = false;
			bool eventoDeExpulsionLamado = false;
			while (cantidadDeStrings > 0)
			{
				while (hole.isPenetrated)
				{
					yield return null;
				}
				timer += Time.deltaTime;
				bool flag = false;
				int num2 = 0;
				int num3 = 0;
				while (timer >= expulsionIntervalo && cantidadDeStrings > 0)
				{
					timer -= expulsionIntervalo;
					int num4 = emitir(m_owner, hole, emisor, ref configuracionDeTipo, velMod, waitToBindMod, stringCountMod, angleRandomMod, wallColliders, todosCollidersEmitidos, this);
					num2 += num4;
					if (!eventoDeExpulsionLamado)
					{
						this.onExpulsion?.Invoke(tipo, weigthDeLlenado);
						eventoDeExpulsionLamado = true;
					}
					int num5 = m_CharAi.SemenSobreCantidad(parte, tipo, Side.none);
					m_CharAi.UnRegistrarSemenSobre(parte, tipo, Side.none, Mathf.FloorToInt((float)num5 * 0.75f));
					flag = true;
					num3++;
					cantidadDeStrings--;
					velMod *= velocityModPerStringEmition;
				}
				bool flag2 = false;
				if (!primerSonidoReproducido)
				{
					if (flag && sonidos != null)
					{
						flag2 = true;
						primerSonidoReproducido = true;
					}
				}
				else if (num2 >= config.reproducirSonidoCadaCantidadDeParticulasEmitidas && sonidos != null)
				{
					flag2 = true;
				}
				if (flag2)
				{
					float valor = m_desgasteMinimo.valor.valor;
					float valor2 = m_desgasteMod.valor.valor;
					try
					{
						holeController.anchura.CalcularDesgastes(out var _, out var desgasteActual, out var _);
						m_desgasteMinimo.valor.valor = float.MinValue;
						m_desgasteMod.valor.valor = 1f;
						holeController.anchura.CalcularDesgastes(out var _, out var desgasteActual2, out var _);
						float sonidoInput = Mathf.Lerp(desgasteActual2, desgasteActual, config.sonidoInfluenciaDeModsParaInput).InPow(2f);
						sonidoInput = AlterarSonidoInputParaTipo(tipo, sonidoInput);
						sonidos.ReproducirParaInput(sonidoInput);
					}
					finally
					{
						m_desgasteMinimo.valor.valor = valor;
						m_desgasteMod.valor.valor = valor2;
					}
				}
				for (int i = 0; i < num3; i++)
				{
					m_desgasteMod.valor.valor = Mathf.MoveTowards(m_desgasteMod.valor.valor, 0f, maxDeltaParaDesgasteMod);
				}
				yield return null;
			}
			m_desgasteMod.valor.valor = 0f;
			while (m_desgasteMinimo.valor.valor > 0f || m_desgasteMod.valor.valor < 1f)
			{
				float maxDelta2 = desgasteTarget * Time.deltaTime / config.timepoParaCerrar;
				maxDeltaParaDesgasteMod = Time.deltaTime / config.timepoParaCerrar;
				m_desgasteMinimo.valor.valor = Mathf.MoveTowards(m_desgasteMinimo.valor.valor, 0f, maxDelta2);
				m_desgasteMod.valor.valor = Mathf.MoveTowards(m_desgasteMod.valor.valor, 1f, maxDeltaParaDesgasteMod);
				yield return null;
			}
		}

		private static int emitir(AnimatorCharacter owner, IHole hole, EmisorDeSemenChain emisor, ref EmisorDeSemenChain.NextEmisionConfig configuracionDeTipo, float velMod, float waitToBindMod, float stringCountMod, float angleRandomMod, List<Collider> wallColliders, List<Collider> todosCollidersEmitidos, UnityEngine.Object sender)
		{
			List<SemenPunto> list = new List<SemenPunto>();
			int result = emitirString(owner, hole, emisor, ref configuracionDeTipo, list, velMod, waitToBindMod, stringCountMod, angleRandomMod, sender);
			SphereCollider[] array = list.Select((SemenPunto p) => p.semenCollider).ToArray();
			ExtendedMonoBehaviour.IgnorarCollisionesV2(array);
			ExtendedMonoBehaviour.IgnorarCollisionesV2(todosCollidersEmitidos, array);
			if (hole.isPenetrated)
			{
				List<Collider> list2 = new List<Collider>();
				hole.PenetradoPor()?.GetColliders(list2);
				if (list2.Count > 0)
				{
					ExtendedMonoBehaviour.IgnorarCollisionesV2(list2, array);
				}
			}
			ExtendedMonoBehaviour.IgnorarCollisionesV2(array, wallColliders);
			todosCollidersEmitidos.AddRange(array);
			return result;
		}

		private static int emitirString(AnimatorCharacter owner, IHole hole, EmisorDeSemenChain emisor, ref EmisorDeSemenChain.NextEmisionConfig configuracionDeTipo, List<SemenPunto> puntosEmitidos, float velMod, float waitToBindMod, float stringCountMod, float angleRandomMod, UnityEngine.Object sender)
		{
			emisor.next = configuracionDeTipo;
			emisor.next.maxVelocity = emisor.next.maxVelocity * velMod;
			emisor.next.minVelocity = emisor.next.minVelocity * velMod;
			emisor.next.maxWaitToBind = emisor.next.maxWaitToBind * waitToBindMod;
			emisor.next.minWaitToBind = emisor.next.minWaitToBind * waitToBindMod;
			emisor.next.count = Mathf.CeilToInt((float)emisor.next.count * stringCountMod);
			emisor.next.velocityDirectionRandomization = emisor.next.velocityDirectionRandomization * angleRandomMod;
			SemenChain semenChain = emisor.EmitirDesdeHole(owner, sender, hole);
			for (int i = 0; i < semenChain.semenPuntos.Count; i++)
			{
				SemenPunto item = semenChain.semenPuntos[i];
				puntosEmitidos.Add(item);
			}
			return emisor.next.count;
		}

		private void M_orgasmoBuffer_onOrgasmoTick(object obj)
		{
			if (!(m_acumuladoSemenMililitros + m_acumuladoWaterMililitros <= 0f) && !expulsando && !hole.isPenetrated)
			{
				Expulsar();
			}
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			Acumular(null, TipoDeSemen.semen, 10, EmisorDeSemenChain.GetParticleVolumenAproxV2(hole, ref m_defaultSemenEmisionConfig, m_emisorSemen), Vector3.zero);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Acumular Semen"
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar3();
			Acumular(null, TipoDeSemen.water, 100, EmisorDeSemenChain.GetParticleVolumenAproxV2(hole, ref m_defaultWaterEmisionConfig, m_emisorWater), Vector3.zero);
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Acumular Agua"
			};
		}
	}
}
