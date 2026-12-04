using System;
using System.Collections.Generic;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public abstract class ReproductorDeSonidosV2 : CustomUpdatedMonobehaviourBase, IReproductorDeSonidos
	{
		[Serializable]
		public class Config
		{
			public bool startFormRandomTime;

			public bool reproducirSiInputMenorAMinimo = true;

			public bool reproducirSiInputMayorAMaximo = true;

			public float fadeInSpeed = 1E+32f;

			public float fadeOutSpeed = 1E+32f;

			[Header("Inputs")]
			public float maxInput = 1f;

			public float medInput = 0.5f;

			public float minInput;

			[Header("Volumen")]
			public float maxVol = 1.5f;

			public float medVol = 1f;

			public float minVol;

			[Tooltip("power q empuja un input por debajo de medio a volumen medio")]
			public float volInOutPower = 1f;

			[Tooltip("power q empuja un input por encima de medio a volumen medio")]
			public float volOutInPower = 1f;

			[Header("Pitch")]
			public float maxPitch = 1.5f;

			public float medPitch = 1f;

			public float minPitch = 0.666f;

			[Tooltip("power q empuja un input por debajo de medio a pitch medio")]
			public float pitchInOutPower = 1f;

			[Tooltip("power q empuja un input por encima de medio a pitch medio")]
			public float pitchOutInPower = 1f;
		}

		[Serializable]
		public class ConfigDeCooldown
		{
			public float coolDownTimePorObjeto = -1f;

			public float coolDownTimeGeneral = -1f;
		}

		[Serializable]
		public class ConfigDeRestricciones
		{
			public SoloParaTexturas soloParaTexturas = new SoloParaTexturas();

			public SoloParaFormas soloParaFormas = new SoloParaFormas();
		}

		[Serializable]
		public class SoloParaTexturas : SoloParaTipos<TexturaDeObjetoSonoro>
		{
			public override bool PuedeReporducir(SonidoProductor productor)
			{
				if (!reproducirSonidosDeNingunTipo && productor.textura == TexturaDeObjetoSonoro.None)
				{
					return false;
				}
				if (!paraTodosLosTipos && !m_soloPara.Contains((int)productor.textura))
				{
					return false;
				}
				return true;
			}
		}

		[Serializable]
		public class SoloParaFormas : SoloParaTipos<FormaDeObjetoSonoro>
		{
			public override bool PuedeReporducir(SonidoProductor productor)
			{
				if (!reproducirSonidosDeNingunTipo && productor.forma == FormaDeObjetoSonoro.None)
				{
					return false;
				}
				if (!paraTodosLosTipos && !m_soloPara.Contains((int)productor.forma))
				{
					return false;
				}
				return true;
			}
		}

		public abstract class SoloParaTipos<TTipo> where TTipo : IConvertible
		{
			[Tooltip("si  SonidoProductor es de tipo es None, aun asi reproducir.")]
			public bool reproducirSonidosDeNingunTipo;

			public bool paraTodosLosTipos = true;

			[Tooltip("se ignora si paraTodosLosTipos es true.")]
			[CoolArrayItem]
			public List<TTipo> soloPara = new List<TTipo>();

			protected HashSet<int> m_soloPara = new HashSet<int>();

			public void Actualizar()
			{
				m_soloPara.Clear();
				for (int i = 0; i < soloPara.Count; i++)
				{
					int num = soloPara[i].ToInt32(null);
					if (num != 0)
					{
						m_soloPara.Add(num);
					}
				}
			}

			public abstract bool PuedeReporducir(SonidoProductor productor);
		}

		private float m_lastTimeUsed = float.MinValue;

		private HashSet<int> m_soloPara = new HashSet<int>();

		[Range(0f, 1f)]
		public float volumenModificador = 1f;

		[Range(0f, 3f)]
		public float pitchModificador = 1f;

		public Config config = new Config();

		public ConfigDeCooldown configDeCooldown = new ConfigDeCooldown();

		public ConfigDeRestricciones configDeRestricciones = new ConfigDeRestricciones();

		[SerializeField]
		[ConstraintType(typeof(ISonido), required = true)]
		protected List<UnityEngine.Object> m_slots = new List<UnityEngine.Object>();

		protected Dictionary<SonidoProductor, ReproductorDeSonidos.PedidoDeReporduccion> m_pedidosEnFrameDicc = new Dictionary<SonidoProductor, ReproductorDeSonidos.PedidoDeReporduccion>();

		protected Dictionary<SonidoProductor, object> m_extradataDeProductorEnFrameDicc = new Dictionary<SonidoProductor, object>();

		protected Queue<SonidoProductor> m_pedidosEnFrame = new Queue<SonidoProductor>();

		public event RegistrandoDePedidoDeSonidoHandler registrandoPedido;

		public event PrepararSlotDeSonidoHandler preparandoSlotDeSonido;

		public event PrepararSlotDeSonidoExtraDataHandler preparandoSlotDeSonidoExtraData;

		public event Action<ReproductorDeSonidosV2> resolviendoPedidos;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			ActualizarRestricciones();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			AfterRegistro();
		}

		protected void LoadSlots<T>(ref List<T> resultado) where T : class, ISonido
		{
			if (m_slots.Count == 0)
			{
				throw new InvalidOperationException();
			}
			resultado = new List<T>(m_slots.Count);
			for (int i = 0; i < m_slots.Count; i++)
			{
				if (!(m_slots[i] is T item))
				{
					Debug.LogError("ISonido no es de tipo " + typeof(T).Name + ". O es nullo.", this);
				}
				else
				{
					resultado.Add(item);
				}
			}
		}

		public void ActualizarRestricciones()
		{
			configDeRestricciones?.soloParaTexturas?.Actualizar();
			configDeRestricciones?.soloParaFormas?.Actualizar();
		}

		protected bool EstaCoolDown()
		{
			if (Time.time - m_lastTimeUsed < configDeCooldown.coolDownTimeGeneral)
			{
				return true;
			}
			return false;
		}

		protected bool EstaObjetoCoolDown(SonidoProductor other)
		{
			if (Time.time - other.lastTimeUsed < configDeCooldown.coolDownTimePorObjeto)
			{
				return true;
			}
			return false;
		}

		protected bool EstaFueraDeRangos(float input)
		{
			if (!config.reproducirSiInputMenorAMinimo && input < config.minInput)
			{
				return true;
			}
			if (!config.reproducirSiInputMayorAMaximo && input > config.maxInput)
			{
				return true;
			}
			return false;
		}

		protected bool EstaFueraDeCompatibilidad(SonidoProductor other)
		{
			if (!configDeRestricciones.soloParaTexturas.PuedeReporducir(other))
			{
				return true;
			}
			if (!configDeRestricciones.soloParaFormas.PuedeReporducir(other))
			{
				return true;
			}
			return false;
		}

		public bool EnRango(float input)
		{
			return MathfExtension.EnRango(input, config.minInput, config.maxInput);
		}

		public bool EnRangoMinimo(float input)
		{
			return MathfExtension.EnRangoMinimo(input, config.minInput, config.maxInput);
		}

		void IReproductorDeSonidos.RegistrarPedido(SonidoProductor other, Vector3 point, float input, SonidoMods mods, object extraData, bool ignorarChecks)
		{
			RegistrarPedido(other, point, input, mods, extraData, ignorarChecks);
		}

		protected void RegistrarPedido(SonidoProductor other, Vector3 point, float input, SonidoMods mods, object extraData, bool ignorarChecks = false)
		{
			if (!base.isActiveAndEnabled || other == null || (!ignorarChecks && (EstaCoolDown() || EstaObjetoCoolDown(other) || EstaFueraDeCompatibilidad(other) || EstaFueraDeRangos(input))))
			{
				return;
			}
			ReproductorDeSonidos.AbortarArg abortarArg = default(ReproductorDeSonidos.AbortarArg);
			if (!m_pedidosEnFrameDicc.ContainsKey(other))
			{
				m_extradataDeProductorEnFrameDicc.Add(other, extraData);
				ReproductorDeSonidos.PedidoDeReporduccion pedido = ReproductorDeSonidos.PedidoDeReporduccion.@default;
				pedido.mods = mods;
				pedido.other = other;
				pedido.point = point;
				pedido.input = input;
				this.registrandoPedido?.Invoke(ref pedido, ref abortarArg, this);
				if (!abortarArg.abortado)
				{
					m_pedidosEnFrameDicc.Add(other, pedido);
					m_pedidosEnFrame.Enqueue(other);
				}
				return;
			}
			ReproductorDeSonidos.PedidoDeReporduccion pedido2 = m_pedidosEnFrameDicc[other];
			this.registrandoPedido?.Invoke(ref pedido2, ref abortarArg, this);
			if (!abortarArg.abortado)
			{
				m_extradataDeProductorEnFrameDicc[other] = ResolverConflictoDeExtraData(m_extradataDeProductorEnFrameDicc[other], extraData);
				SonidoMods mods2 = SonidoMods.@default;
				mods2.pitch = (pedido2.mods.pitch + mods.pitch) / 2f;
				mods2.volumen = pedido2.mods.volumen + mods.volumen;
				mods2.posicionOffset = (pedido2.mods.posicionOffset + mods.posicionOffset) / 2f;
				mods2.input = pedido2.mods.volumen + mods.volumen;
				pedido2.mods = mods2;
				pedido2.point = (pedido2.point + point) / 2f;
				m_pedidosEnFrameDicc[other] = pedido2;
			}
		}

		protected abstract object ResolverConflictoDeExtraData(object old, object @new);

		public abstract void ActualizarSlots(bool force);

		protected void PrepararSonido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ISonido slot)
		{
			this.preparandoSlotDeSonido?.Invoke(ref pedido, slot, this);
			slot.position = pedido.point + pedido.mods.posicionOffset;
			float value = pedido.input * pedido.mods.input;
			float x = MathfExtension.InverseLerpConMedio(config.minInput, config.medInput, config.maxInput, value);
			float t = x.OutInPow(config.volOutInPower, config.volInOutPower, 0.5f);
			float t2 = x.OutInPow(config.pitchOutInPower, config.pitchInOutPower, 0.5f);
			float num = MathfExtension.LerpConMedio(config.minVol, config.medVol, config.maxVol, t);
			float num2 = MathfExtension.LerpConMedio(config.minPitch, config.medPitch, config.maxPitch, t2);
			slot.volumen = num * volumenModificador * pedido.mods.volumen * pedido.other.volumenMod;
			slot.pitch = num2 * pitchModificador * pedido.mods.pitch * pedido.other.pitchMod;
			slot.startFormRandomTime = config.startFormRandomTime;
			slot.fadeInSpeed = config.fadeInSpeed;
			slot.fadeOutSpeed = config.fadeOutSpeed;
			if ((bool)pedido.other)
			{
				object extraData = m_extradataDeProductorEnFrameDicc[pedido.other];
				this.preparandoSlotDeSonidoExtraData?.Invoke(ref pedido, slot, ref extraData, this);
				LoadExtraDataASlot(ref pedido, slot, ref extraData);
				m_extradataDeProductorEnFrameDicc[pedido.other] = extraData;
			}
			pedido.other.OnUsado();
		}

		protected virtual void LoadExtraDataASlot(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ISonido slot, ref object extraData)
		{
		}

		protected void AfterRegistro()
		{
			bool flag = m_pedidosEnFrame.Count > 0;
			try
			{
				this.resolviendoPedidos?.Invoke(this);
				OnResolverPedidos();
			}
			finally
			{
				LimpiandoPedidos();
				m_pedidosEnFrameDicc.Clear();
				m_pedidosEnFrame.Clear();
				m_extradataDeProductorEnFrameDicc.Clear();
				if (flag)
				{
					m_lastTimeUsed = Time.time;
				}
			}
		}

		protected virtual void LimpiandoPedidos()
		{
		}

		protected abstract void OnResolverPedidos();
	}
}
