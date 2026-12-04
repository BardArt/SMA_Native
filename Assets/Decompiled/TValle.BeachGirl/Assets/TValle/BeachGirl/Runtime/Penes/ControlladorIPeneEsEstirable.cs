using System;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Penes
{
	public class ControlladorIPeneEsEstirable : ControllerColaDePrioridadBase<ControlladorIPeneEsEstirable.Stado, ControlladorIPeneEsEstirable.Orden, ControlladorIPeneEsEstirable.Colas, ControlladorIPeneEsEstirable, int>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public Orden(int prioridad, ControllerPrioridadConfig priConfig, float duracion)
				: base(0, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
			}

			protected override void OnDetenidaPorUsuario(ControlladorIPeneEsEstirable dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorIPeneEsEstirable dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return true;
			}

			protected override void OnTerminada(ControlladorIPeneEsEstirable dataUpdate, bool abruptamente)
			{
				dataUpdate.m_esEstirable.valor.valor = false;
			}

			protected override void OnStart(ControlladorIPeneEsEstirable dataUpdate)
			{
			}

			protected override bool UpdateOrden(ControlladorIPeneEsEstirable dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				dataUpdate.m_esEstirable.valor.valor = true;
				return true;
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		[SerializeField]
		private ModificadorDeBool m_esEstirable;

		protected override int cantidadDeEstados => 1;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.update1;

		public override int cantidadMaximaEnCola => 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			IPeneEstirable componentEnRoot = this.GetComponentEnRoot<IPeneEstirable>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("m_IPeneEstirable", "m_IPeneEstirable null reference.");
			}
			m_esEstirable = componentEnRoot.estirandoOR.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_esEstirable?.TryRemoverDeOwner();
		}

		public bool HacerEstirable(int prioridad, ControllerPrioridadConfig priConfig, float duracion)
		{
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, 0, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (PuedeAcumularseORevivir(ordenOcupandoSlot, out var ordenAReusar, priConfig, 0, out var tipoDeReUsoDeOrden))
			{
				AcumularseORevivir(ordenAReusar, duracion, prioridad, tipoDeReUsoDeOrden);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(prioridad, priConfig, duracion);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return tipoId;
		}

		protected override ControlladorIPeneEsEstirable ObtenerUpdateData()
		{
			return this;
		}
	}
}
