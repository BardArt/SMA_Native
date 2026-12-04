using System;
using Assets.Base.Plugins.Runtime.UI.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.Tiempo.UI;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.Mensajes
{
	public class MensajesDeEventosController : ControllerColaDePrioridadBase<MensajesDeEventosController.Stado, MensajesDeEventosController.Orden, MensajesDeEventosController.Colas, MensajesDeEventosController, MensajesDeEventos.Tipo>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public Func<string> msg;

			public Func<string> subMsg;

			public float fadeInVelMod;

			public float fadeOutVelMod;

			[SerializeField]
			private ModificadorDeFloat m_transparencia;

			public ModificadorDeFloat transparencia => m_transparencia;

			public Orden(MensajesDeEventos.Tipo tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, Func<string> msg, ModificableDeFloat modificable, Func<string> subMsg, float fadeInVelMod = 1f, float fadeOutVelMod = 1f)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (fadeInVelMod <= 0f || fadeOutVelMod <= 0f)
				{
					throw new InvalidOperationException();
				}
				if (modificable == null)
				{
					throw new ArgumentNullException("modificable", "modificable null reference.");
				}
				if (msg == null)
				{
					throw new ArgumentNullException("msg", "msg null reference.");
				}
				if (subMsg == null)
				{
					throw new ArgumentNullException("subMsg", "subMsg null reference.");
				}
				this.msg = msg;
				this.subMsg = subMsg;
				m_transparencia = modificable.ObtenerModificadorNotNull(GetHashCode());
				this.fadeInVelMod = fadeInVelMod;
				this.fadeOutVelMod = fadeOutVelMod;
			}

			protected override void OnDetenidaPorUsuario(MensajesDeEventosController dataUpdate)
			{
			}

			protected override bool OnTerminando(MensajesDeEventosController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				m_transparencia.valor.valor = Mathf.MoveTowards(m_transparencia.valor.valor, 1f, dataUpdate.config.fadeOutVelocity * fadeOutVelMod * base.estadoDeltaTime);
				return m_transparencia.valor.valor == 1f;
			}

			protected override void OnTerminada(MensajesDeEventosController dataUpdate, bool abruptamente)
			{
				m_transparencia.valor.valor = 1f;
				m_transparencia.TryRemoverDeOwner();
				if (dataUpdate.mainMessajeText != null)
				{
					dataUpdate.mainMessajeText.text = string.Empty;
				}
				if (dataUpdate.subMessajeText != null)
				{
					dataUpdate.subMessajeText.text = string.Empty;
				}
			}

			protected override void OnStart(MensajesDeEventosController dataUpdate)
			{
				m_transparencia.valor.valor = 1f;
				dataUpdate.mainMessajeText.text = LocalizadorDeUI.instance.GetLocalizedText(msg());
				if (subMsg != null)
				{
					dataUpdate.subMessajeText.text = LocalizadorDeUI.instance.GetLocalizedText(subMsg());
				}
				else
				{
					dataUpdate.subMessajeText.text = string.Empty;
				}
			}

			protected override bool UpdateOrden(MensajesDeEventosController dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				dataUpdate.mainMessajeText.text = LocalizadorDeUI.instance.GetLocalizedText(msg());
				dataUpdate.subMessajeText.text = LocalizadorDeUI.instance.GetLocalizedText(subMsg());
				m_transparencia.valor.valor = Mathf.MoveTowards(m_transparencia.valor.valor, 0f, dataUpdate.config.fadeInVelocity * fadeInVelMod * base.estadoDeltaTime);
				return true;
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		[Serializable]
		public class Config
		{
			public float fadeInVelocity = 1f;

			public float fadeOutVelocity = 1f;
		}

		private static readonly int CantidadDeEstados = typeof(MensajesDeEventos.Tipo).GetEnumCount();

		public Config config = new Config();

		private ModificableDeFloat m_mainMessajeTransparencyModificable = new ModificableDeFloat(1f);

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.update1;

		protected override int cantidadDeEstados => CantidadDeEstados;

		public Image mainMessaje
		{
			get
			{
				if (!Singleton<EventMessagesUI>.IsInScene)
				{
					return null;
				}
				return Singleton<EventMessagesUI>.instance.mainMessaje;
			}
		}

		public Text mainMessajeText
		{
			get
			{
				if (!Singleton<EventMessagesUI>.IsInScene)
				{
					return null;
				}
				return Singleton<EventMessagesUI>.instance.mainMessajeText;
			}
		}

		public Text subMessajeText
		{
			get
			{
				if (!Singleton<EventMessagesUI>.IsInScene)
				{
					return null;
				}
				return Singleton<EventMessagesUI>.instance.subMessajeText;
			}
		}

		protected override void ControllerUpdated()
		{
			ActualizarMainMensage();
		}

		private void ActualizarMainMensage()
		{
			Color color = mainMessajeText.color;
			Color color2 = mainMessaje.color;
			float num = m_mainMessajeTransparencyModificable.ModificarValor(1f);
			color.a = 1f - num;
			color2.a = 1f - num;
			Text text = subMessajeText;
			Color color3 = (mainMessajeText.color = color);
			text.color = color3;
			mainMessaje.color = color2;
		}

		public bool Mostrar(MensajesDeEventos.Tipo tipoId, Func<string> msg, float duracion, ControllerPrioridadConfig priConfig, int prioridad, Func<string> subMsg, float fadeInVelMod = 1f, float fadeOutVelMod = 1f)
		{
			if (msg == null)
			{
				throw new ArgumentNullException("msg", "msg null reference.");
			}
			bool puedePonerEnCola = true;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, tipoId, prioridad, priConfig, out var _, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (PuedeAcumularse(ordenOcupandoSlot, priConfig, tipoId) && ordenOcupandoSlot.msg() == msg())
			{
				ordenOcupandoSlot.msg = msg;
				ordenOcupandoSlot.subMsg = subMsg;
				ResusarOrden(ordenOcupandoSlot, duracion, prioridad);
				return true;
			}
			Orden o = new Orden(tipoId, prioridad, duracion, priConfig, msg, m_mainMessajeTransparencyModificable, subMsg, fadeInVelMod, fadeOutVelMod);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: true);
			return true;
		}

		public override MensajesDeEventos.Tipo ParseIndexToTipoId(int index)
		{
			return (MensajesDeEventos.Tipo)index;
		}

		public override int ParseTipoIdToindex(MensajesDeEventos.Tipo tipoId)
		{
			return (int)tipoId;
		}

		protected override MensajesDeEventosController ObtenerUpdateData()
		{
			return this;
		}
	}
}
