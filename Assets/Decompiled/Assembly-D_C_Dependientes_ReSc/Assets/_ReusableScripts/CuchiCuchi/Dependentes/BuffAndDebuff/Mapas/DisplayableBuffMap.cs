using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff.Mapas
{
	[CreateAssetMenu(fileName = "DisplayableBuffMap", menuName = "Objetos/Buff/DisplayableBuffMap")]
	public class DisplayableBuffMap : BuffMap
	{
		[Serializable]
		public class NombresPorID
		{
			public string id;

			public Nombrable.SimpleClass nombreLocalizado = new Nombrable.SimpleClass();

			public Nombrable.SimpleClass postNombreLocalizado = new Nombrable.SimpleClass();

			public Nombrable.SimpleClass tooltipLocalizada = new Nombrable.SimpleClass();
		}

		[Space]
		[Header("Displayable")]
		public bool displayAlwaysOnTop;

		public Nombrable.SimpleClass nombreLocalizado = new Nombrable.SimpleClass();

		public Nombrable.SimpleClass postNombreLocalizado = new Nombrable.SimpleClass();

		public Nombrable.SimpleClass tooltipLocalizada = new Nombrable.SimpleClass();

		[Space]
		public List<NombresPorID> nombresPorID = new List<NombresPorID>();

		protected override void SetConfigToNewEvent(BuffEvento r, DateTime start, string idSegundaria, ArgumentoDeEfecto argumento, Duracion duracionOverride = null)
		{
			base.SetConfigToNewEvent(r, start, idSegundaria, argumento, duracionOverride);
			r.displayFirst = displayAlwaysOnTop;
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				playTimeVisible = false,
				confirmar = true,
				text = "Agregar Las Localizaciones si existe ingles"
			};
		}

		protected override void OnAplicar1()
		{
			base.OnAplicar1();
		}
	}
}
