using System;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public abstract class EventoUnicoNoVolatil : EventoUnico
	{
		public SerializableType type;

		public bool forceVolatil;

		[SerializeField]
		protected bool m_wasStarted;

		[SerializeField]
		protected bool m_wasEnded;

		public bool wasStarted => m_wasStarted;

		public bool wasEnded => m_wasEnded;

		protected sealed override void Stared()
		{
			base.Stared();
			NoVolatilStared();
			m_wasStarted = true;
		}

		protected sealed override void Stayed()
		{
			base.Stayed();
			NoVolatilStayed();
		}

		protected sealed override void Ended()
		{
			base.Ended();
			NoVolatilEnded();
			m_wasEnded = true;
		}

		protected virtual void NoVolatilStared()
		{
		}

		protected virtual void NoVolatilStayed()
		{
		}

		protected virtual void NoVolatilEnded()
		{
		}

		public void GuardarAMemoria(IJsonMemoryNode eventoMem)
		{
			if (m_wasEnded)
			{
				if (Application.isEditor)
				{
					Debug.LogError("No se puede guardar un evento en memoria que ya a finalizado");
				}
				else
				{
					Debug.LogWarning("No se puede guardar un evento en memoria que ya a finalizado");
				}
				return;
			}
			if (eventoMem.nodeID != id)
			{
				throw new InvalidOperationException();
			}
			if (forceVolatil)
			{
				Debug.LogError("OJO no debio haber llegado aca si era volatil");
			}
			else
			{
				GuardarEventoAMemoria(eventoMem);
			}
		}

		public void CargarDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			if (m_isRunning)
			{
				throw new InvalidOperationException("no se puede cargar un evento que ya esta ejecutado");
			}
			if (eventoMem == null)
			{
				throw new ArgumentNullException("eventoMem", "eventoMem null reference.");
			}
			if (eventoMem.nodeID != eventoID)
			{
				throw new InvalidOperationException();
			}
			CargarEventoDesdeMemoria(eventoMem, eventoID);
		}

		public static bool IsCorrupted(IJsonMemoryNode eventoMem)
		{
			if (eventoMem.FindDataBool("m_wasEnded", defaultValue: false))
			{
				return true;
			}
			if (eventoMem.FindData("nombre") != null && eventoMem.FindData("startDateTime") != null && eventoMem.FindData("endDateTime") != null)
			{
				return eventoMem.FindData("type") == null;
			}
			return true;
		}

		public static bool IsCorrupted(EventoUnicoNoVolatil evento)
		{
			if (evento == null)
			{
				return true;
			}
			if (evento.m_wasEnded || evento.forceVolatil)
			{
				return true;
			}
			if (string.IsNullOrWhiteSpace(evento.id) || string.IsNullOrWhiteSpace(evento.nombre))
			{
				return true;
			}
			if (UDateTime.IsCorrupted(evento.startDateTime) || UDateTime.IsCorrupted(evento.endDateTime))
			{
				return true;
			}
			return false;
		}

		protected virtual void GuardarEventoAMemoria(IJsonMemoryNode eventoMem)
		{
			type = GetType();
			eventoMem.AddData("type", type.assemblyQualifiedName);
			eventoMem.AddData("nombre", nombre);
			eventoMem.AddData("showMessageOnStart", showMessageOnStart);
			eventoMem.AddData("m_wasStarted", m_wasStarted);
			eventoMem.AddData("startDateTime", startDateTime.Serialized());
			eventoMem.AddData("endDateTime", endDateTime.Serialized());
		}

		protected virtual void CargarEventoDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			id = eventoID;
			type = new SerializableType(eventoMem.FindData("type"));
			nombre = eventoMem.FindData("nombre");
			showMessageOnStart = eventoMem.FindDataBool("showMessageOnStart", defaultValue: false);
			m_wasStarted = eventoMem.FindDataBool("m_wasStarted", defaultValue: false);
			startDateTime = eventoMem.FindData("startDateTime");
			endDateTime = eventoMem.FindData("endDateTime");
			forceVolatil = eventoMem.FindDataBool("forceVolatil", defaultValue: false);
			if (type != GetType())
			{
				Debug.LogError("wrong buff instance type, it should be " + type.type.Name + " but it is " + GetType().Name);
			}
		}
	}
}
