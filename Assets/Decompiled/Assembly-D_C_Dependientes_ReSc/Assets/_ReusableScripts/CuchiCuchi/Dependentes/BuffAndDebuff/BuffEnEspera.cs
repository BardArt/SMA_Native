using System;
using System.Collections;
using System.Linq;
using Assets.Base.Tiempo.Runtime.Eventos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[Serializable]
	public class BuffEnEspera : EventosLocales<BuffEvento>
	{
		public IEnumerator AddOrStackUpAfterStart(BuffEvento evento, bool sortAfter, bool UpdateStartTimeAndEndTime)
		{
			while (!base.owner.isStared)
			{
				yield return null;
			}
			AddOrStackUp(evento, sortAfter, UpdateStartTimeAndEndTime);
		}

		public void AddOrStackUp(BuffEvento evento, bool sortAfter, bool UpdateStartTimeAndEndTime)
		{
			if (evento == null || string.IsNullOrWhiteSpace(evento.id))
			{
				throw new ArgumentNullException("evento", "evento null reference.");
			}
			if (Add(evento, sortAfter))
			{
				return;
			}
			BuffEvento buffEvento = eventos.FirstOrDefault((BuffEvento ev) => ev.id == evento.id);
			if (buffEvento == null)
			{
				throw new ArgumentNullException("existente", "se suponia que existia un evento de id: " + evento.id);
			}
			if (aconteciendo.eventos.FirstOrDefault((BuffEvento ev) => ev.id == evento.id) != null)
			{
				buffEvento.ForceRemoverEfecto();
				if (UpdateStartTimeAndEndTime)
				{
					TimeSpan timeSpan = evento.EndDateTime - evento.StartDateTime;
					buffEvento.startDateTime = Singleton<TiempoDeJuego>.instance.tiempoActual;
					buffEvento.endDateTime = buffEvento.StartDateTime + timeSpan;
				}
				buffEvento.ResolveStackingUp(evento);
				buffEvento.ForceApplyEfecto();
			}
			else
			{
				buffEvento.ResolveStackingUp(evento);
				if (UpdateStartTimeAndEndTime)
				{
					buffEvento.startDateTime = evento.StartDateTime;
					buffEvento.endDateTime = evento.EndDateTime;
				}
			}
		}

		public void RemoveOrStackDown(BuffEvento evento)
		{
			if (evento == null)
			{
				throw new ArgumentNullException("evento", "evento null reference.");
			}
			BuffEvento buffEvento = eventos.FirstOrDefault((BuffEvento ev) => ev.id == evento.id);
			if (buffEvento == null)
			{
				return;
			}
			if (aconteciendo.eventos.FirstOrDefault((BuffEvento ev) => ev.id == evento.id) != null)
			{
				buffEvento.ForceRemoverEfecto();
				buffEvento.ResolveStackingDown(evento);
				if (buffEvento.stacks <= 0)
				{
					Remover(buffEvento);
				}
				else
				{
					buffEvento.ForceApplyEfecto();
				}
			}
			else
			{
				buffEvento.ResolveStackingDown(evento);
				if (buffEvento.stacks <= 0)
				{
					Remover(buffEvento);
				}
			}
		}
	}
}
