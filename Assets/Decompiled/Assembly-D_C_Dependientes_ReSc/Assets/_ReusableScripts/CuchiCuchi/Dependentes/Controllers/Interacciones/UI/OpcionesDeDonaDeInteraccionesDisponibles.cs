using System;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI
{
	[Obsolete("usar la version para THS")]
	public class OpcionesDeDonaDeInteraccionesDisponibles : GenericOpcionesDeDonaDeKeys<int, OpcionesDeDonaDeInteraccionesDisponibles.CurrentClicked>
	{
		[Serializable]
		public class CurrentClicked : OpcionesDeDonaCurrentClickedKey<int>
		{
			public bool esDetener;

			public bool ejecutarForzando;

			public bool puedeEjecutarse;
		}

		private InteraccionesBasicasDeFemale m_interacciones;

		private Personalidad m_personalidad;

		public IInteraccionesDeCharacter interacciones => m_interacciones;

		public Personalidad personalidad => m_personalidad;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interacciones = this.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
			if (m_interacciones == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			for (int i = 0; i < m_interacciones.interaccionesPrimarias.Count; i++)
			{
				InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = m_interacciones.interaccionesPrimarias[i];
				Interaccion instancia = interaccionDeCharacterFemenino.instancia;
				if (instancia?.GetComponent<InteraccionStrings>() == null)
				{
					continue;
				}
				InteraccionPersonalidadData interaccionPersonalidadData = instancia?.GetComponent<InteraccionPersonalidadData>();
				if (!(interaccionPersonalidadData == null) && interaccionPersonalidadData.expone.Count != 0)
				{
					if (instancia.algunaEstaEjecutandose)
					{
						resultado.Clear();
						resultado.Add(interaccionDeCharacterFemenino.id);
						break;
					}
					if (instancia.PuedeEjecutarse() && m_interacciones.ContieneAndIsValido(interaccionDeCharacterFemenino.id))
					{
						resultado.Add(interaccionDeCharacterFemenino.id);
					}
				}
			}
		}

		public override string TextDeKey(int key)
		{
			try
			{
				return m_interacciones.interaccionPrimariaDeID[key].instancia.GetComponent<InteraccionStrings>().segunda.currentTextFormal;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key.ToString();
			}
		}

		protected override void OnOpccionCliked(int index, int Key, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			base.OnOpccionCliked(index, Key, button, dona);
			bool? obj = m_interacciones.Obtener(Key)?.instancia?.algunaEstaEjecutandose;
			base.lastClicked.esDetener = obj ?? false;
		}
	}
}
