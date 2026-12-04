using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.Succion
{
	public abstract class SuccionEngine : CustomUpdatedMonobehaviourBase
	{
		public delegate void PresionModificacionHandler(ref float currentPresion, SuccionEngine sender);

		public delegate void PresionLiberaandoseHandler(ref float presionLiberada, bool haySello, bool hayPiston, SuccionEngine sender);

		public delegate void PresionLiberadaHandler(float presionLiberada, bool haySello, bool hayPiston, SuccionEngine sender);

		[Serializable]
		public class Config
		{
			[Tooltip("si la direrencia de presion es mayor, se forzara un intercabio de presion hacia adentro")]
			public float presionParaRomperSello = 30f;

			[Tooltip("la diferencia de presion al romperse el sello se multipleca por este valor y se resta a la presion actual")]
			[Range(0f, 1f)]
			public float presionIntercambiadaAlRomperSelloWeight = 0.9f;

			public float cooldownDeLiberacionV2 = 0.11f;

			[Tooltip("es el volumen de aire q cabe en los pulmones maximo, en centimetros cubicos")]
			public float maxVolumenToracico = 3000f;

			[Tooltip("es el volumen de aire q cabe en los pulmones maximo, en centimetros cubicos")]
			public float minVolumenToracico = 1000f;
		}

		public bool debugLog;

		public Config config = new Config();

		[SerializeField]
		private ModificableDeFloat m_modificableDeVolumenToracico = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDePresionParaRomperSello = new ModificableDeFloat(1f);

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentVolumenToracico;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentPresion;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentPresionParaRomper;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_lastSelladoState;

		[ReadOnlyUI]
		[SerializeField]
		private float m_volumenToracicoAlSellar = -1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_volumenIntercambioAlRomperSello;

		private RespiracionEngine m_RespiracionEngine;

		private CoolDown m_liberacionCooldown = new CoolDown();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates2;

		public ModificableDeFloat modificableDeVolumenToracico => m_modificableDeVolumenToracico;

		public ModificableDeFloat modificableDePresionParaRomperSello => m_modificableDePresionParaRomperSello;

		public event Action<SuccionEngine> updating;

		public event PresionModificacionHandler currentPresionCalculed;

		public event PresionLiberaandoseHandler presionLiberandose;

		public event PresionLiberadaHandler presionLiberada;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastSelladoState = false;
		}

		protected abstract bool HaySelloDePresion();

		protected abstract bool HayPistonCambiandoPresion();

		protected abstract bool HayPiston();

		protected abstract float VolumenActualEnCentimetrosCubicos();

		protected abstract bool PuedeLiberarPresion();

		public override void OnUpdateEvent1()
		{
			this.updating?.Invoke(this);
			bool flag = HaySelloDePresion();
			bool flag2 = HayPistonCambiandoPresion();
			bool flag3 = false;
			bool flag4 = false;
			try
			{
				if (flag != m_lastSelladoState)
				{
					if (flag)
					{
						flag4 = true;
					}
					else
					{
						flag3 = true;
					}
					m_lastSelladoState = flag;
				}
				m_currentVolumenToracico = m_modificableDeVolumenToracico.ModificarValor(Mathf.Lerp(config.minVolumenToracico, config.maxVolumenToracico, m_RespiracionEngine.capacidad));
				m_currentVolumenToracico += m_volumenIntercambioAlRomperSello;
				if (flag && flag2)
				{
					float num = VolumenActualEnCentimetrosCubicos();
					m_currentVolumenToracico -= num;
				}
				if (m_volumenToracicoAlSellar >= 0f)
				{
					m_currentPresion = m_volumenToracicoAlSellar - m_currentVolumenToracico;
				}
				else
				{
					m_currentPresion = 0f;
				}
				float currentPresion = m_currentPresion;
				this.currentPresionCalculed?.Invoke(ref currentPresion, this);
				float num2 = m_currentPresion - currentPresion;
				m_volumenIntercambioAlRomperSello += num2;
				m_currentPresion = currentPresion;
				float num3 = Mathf.Abs(m_currentPresion);
				if (!(num3 > 0f))
				{
					return;
				}
				m_currentPresionParaRomper = m_modificableDePresionParaRomperSello.ModificarValor(config.presionParaRomperSello);
				float num4 = (flag3 ? 1f : config.presionIntercambiadaAlRomperSelloWeight);
				if ((!m_liberacionCooldown.isOn && num3 >= m_currentPresionParaRomper && PuedeLiberarPresion()) || flag3)
				{
					m_liberacionCooldown.ApplyNext(config.cooldownDeLiberacionV2);
					float num5 = m_currentPresion * (flag3 ? 1f : num4);
					m_volumenIntercambioAlRomperSello += num5;
					float num6 = num5;
					bool hayPiston = HayPiston();
					this.presionLiberandose?.Invoke(ref num6, flag, hayPiston, this);
					this.presionLiberada?.Invoke(num6, flag, hayPiston, this);
					if (debugLog)
					{
						Debug.Log("Se ha liberado presion por un valor de: " + num5 + ", modificada a: " + num6, this);
					}
				}
			}
			finally
			{
				if (flag3)
				{
					m_volumenToracicoAlSellar = -1f;
					m_volumenIntercambioAlRomperSello = 0f;
					if (debugLog)
					{
						Debug.Log("Se ha Forzado rompimiento del sello", this);
					}
				}
				if (flag4)
				{
					m_volumenToracicoAlSellar = m_currentVolumenToracico;
					if (debugLog)
					{
						Debug.Log("Se ha establecido volumen al sellar", this);
					}
				}
			}
		}
	}
}
