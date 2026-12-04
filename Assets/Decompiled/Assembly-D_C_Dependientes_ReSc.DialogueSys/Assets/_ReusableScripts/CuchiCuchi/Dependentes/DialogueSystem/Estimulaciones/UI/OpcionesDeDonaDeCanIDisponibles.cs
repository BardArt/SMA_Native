using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI
{
	[Obsolete("usar la version para THS")]
	public abstract class OpcionesDeDonaDeCanIDisponibles : GenericOpcionesDeDonaDeKeys<int, OpcionesDeDonaDeCanIDisponibles.CurrentClicked>
	{
		[Serializable]
		public class CurrentClicked : OpcionesDeDonaCurrentClickedKey<int>
		{
			public bool puede;
		}

		public static readonly Dictionary<int, string> opciones = new Dictionary<int, string>
		{
			{ 0, "Arms" },
			{ 1, "Legs" },
			{ 2, "Face" },
			{ 3, "Body" },
			{ 4, "Privates" }
		};

		private Personalidad m_personalidad;

		public abstract int TipoID { get; }

		public Personalidad personalidad => m_personalidad;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			foreach (KeyValuePair<int, string> opcione in opciones)
			{
				resultado.Add(opcione.Key);
			}
		}

		public override string TextDeKey(int key)
		{
			try
			{
				return opciones[key];
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key.ToString();
			}
		}
	}
}
