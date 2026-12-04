using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Desgastables.Handlers
{
	[RequireComponent(typeof(IHoleDesgastable))]
	public class DesgasteCiclicoTemporal : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float duracion = 7f;

			public int cantidadDeCiclos = 19;

			[Tooltip("Valor de 1 equivale a 100 porciento de desgaste negativo")]
			[Range(0f, 1f)]
			public float maxAmplitudContrayendoWeight = 0.9f;

			[Tooltip("Valor de 1 equivale a 100 porciento de desgaste positivo")]
			[Range(0f, 1f)]
			public float maxAmplitudExpandiendoWeight = 0.666f;

			[Header("Smooth Amplitud end Config")]
			public bool smoothEndAmplitud = true;

			[Range(0f, 1f)]
			public float startSmoothEndAmplitudOnTiempoWeight = 0.5f;

			public float smoothEndAmplitudInPower = 1.5f;

			[Header("Smooth En Time end Config")]
			public bool smoothEndTime = true;

			[Range(0f, 1f)]
			public float startSmoothEndTimeOnTiempoWeight = 0.1f;

			[Range(1f, 10f)]
			public float smoothEndTimeOutPower = 2f;
		}

		[Tooltip("UN solo ciclo, osea una sola vuelta")]
		public AnimationCurve cicloDefault = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, -0.5f, -5f, -5f), new Keyframe(0.5f, -1f), new Keyframe(0.75f, -0.5f, 5f, 5f), new Keyframe(1f, 0f));

		public Config config = new Config();

		[Header("current State")]
		[SerializeField]
		private AnimationCurve m_cicloUsando;

		[SerializeField]
		[ReadOnlyUI]
		[Range(0f, 1f)]
		private float m_startDesgasteInvertido;

		[SerializeField]
		[ReadOnlyUI]
		[Range(0f, 1f)]
		private float m_fixingTime;

		[SerializeField]
		[ReadOnlyUI]
		private int m_currentCiclo;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentTiempo;

		[SerializeField]
		[ReadOnlyUI]
		[Range(0f, 1f)]
		private float m_currentTiempoWeight;

		private ModificadorDeFloat m_modificador;

		private IHoleDesgastable m_desgsatable;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_desgsatable = GetComponent<IHoleDesgastable>();
			m_modificador = m_desgsatable.anchura.sumable.ObtenerModificadorNotNull(this);
			m_currentTiempo = 0f;
			m_currentTiempoWeight = 0f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modificador?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			bool flag = false;
			try
			{
				if (m_desgsatable == null)
				{
					flag = true;
					return;
				}
				if (m_currentTiempo > config.duracion)
				{
					m_currentTiempo = config.duracion;
				}
				if (m_currentTiempoWeight > 1f)
				{
					m_currentTiempoWeight = 1f;
				}
				if (m_currentTiempoWeight == 1f)
				{
					flag = true;
				}
				if (m_currentTiempoWeight <= 0f)
				{
					m_startDesgasteInvertido = m_desgsatable.anchura.current;
					m_fixingTime = cicloDefault.GetCurveTimeForValue(0f - (1f - m_startDesgasteInvertido), 10);
					m_cicloUsando = cicloDefault.MoverHaciaAdelanteConInicialEnZero(m_fixingTime, fixTimeRange: false, fixValueRange: false);
				}
				float num = config.duracion / (float)config.cantidadDeCiclos;
				m_currentCiclo = 0;
				float num2;
				for (num2 = m_currentTiempo; num2 > num; num2 -= num)
				{
					m_currentCiclo++;
				}
				float time = Mathf.Clamp01(num2 / num);
				float num3 = m_cicloUsando.Evaluate(time);
				float num4 = ((!(num3 < 0f)) ? (num3 * config.maxAmplitudExpandiendoWeight) : (num3 * config.maxAmplitudContrayendoWeight));
				if (config.smoothEndAmplitud && m_currentTiempoWeight >= config.startSmoothEndAmplitudOnTiempoWeight)
				{
					float x = Mathf.InverseLerp(1f, config.startSmoothEndAmplitudOnTiempoWeight, m_currentTiempoWeight);
					x = x.InPow(config.smoothEndAmplitudInPower);
					num4 *= x;
				}
				m_modificador.valor.valor = num4;
			}
			finally
			{
				if (config.duracion <= 0f)
				{
					config.duracion = 1E-05f;
				}
				float num5 = Time.deltaTime;
				if (config.smoothEndTime && m_currentTiempoWeight >= config.startSmoothEndTimeOnTiempoWeight)
				{
					float x2 = Mathf.InverseLerp(1f, config.startSmoothEndTimeOnTiempoWeight, m_currentTiempoWeight);
					x2 = x2.OutPow(config.smoothEndTimeOutPower);
					num5 *= x2;
					num5 = Mathf.Clamp(num5, Time.deltaTime * 0.075f, Time.deltaTime);
				}
				m_currentTiempo += num5;
				m_currentTiempoWeight = m_currentTiempo / config.duracion;
				if (flag)
				{
					base.enabled = false;
					UnityEngine.Object.Destroy(this);
				}
			}
		}
	}
}
