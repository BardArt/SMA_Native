using System;
using System.Collections.Generic;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public abstract class MapaBaseDeNombresDeAlteradores : AplicableScriptable
	{
		[NonSerialized]
		private bool m_isInit;

		public IReadOnlyList<string> listaDeNombres
		{
			get
			{
				Init();
				return ListaDeNombres;
			}
		}

		public IReadOnlyCollection<string> setDeNombres
		{
			get
			{
				Init();
				return SetDeNombres;
			}
		}

		protected abstract IReadOnlyList<string> ListaDeNombres { get; }

		protected abstract IReadOnlyCollection<string> SetDeNombres { get; }

		public void Init()
		{
			if (!m_isInit)
			{
				OnInit();
				m_isInit = true;
			}
		}

		protected abstract void OnInit();

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Init",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar1()
		{
			Init();
		}
	}
}
