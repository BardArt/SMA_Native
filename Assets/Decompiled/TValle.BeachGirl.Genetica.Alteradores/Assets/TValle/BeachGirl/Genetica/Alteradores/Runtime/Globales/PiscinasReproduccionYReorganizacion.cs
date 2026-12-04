using System;
using System.Collections.Generic;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Genetica.NPCs;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Globales
{
	public class PiscinasReproduccionYReorganizacion : Singleton<PiscinasReproduccionYReorganizacion>
	{
		public bool AllowReproduction = true;

		public bool AllowCulmination = true;

		[NonSerialized]
		public readonly bool AllowEvolvedPools;

		private List<PiscinaDeNpcsManager> m_piscinasABorrar_TEMP = new List<PiscinaDeNpcsManager>();

		public event Action<PiscinasReproduccionYReorganizacion, PiscinaDeNpcsManager> reproducing;

		public event Action<PiscinasReproduccionYReorganizacion, PiscinaDeNpcsManager> reproduced;

		public event Action<PiscinasReproduccionYReorganizacion, PiscinaDeNpcsManager> culminando;

		public event Action<PiscinasReproduccionYReorganizacion, PiscinaDeNpcsManager, IReadOnlyList<ISujetoIdentificableNpc>> culminada;

		[Obsolete("ya no se usan super piscinas", true)]
		public event Action<PiscinasReproduccionYReorganizacion> evolving;

		[Obsolete("ya no se usan super piscinas", true)]
		public event Action<PiscinasReproduccionYReorganizacion, PiscinaDeNpcsManager, IReadOnlyList<ISujetoIdentificableNpc>> evolved;

		public void CheckReproduccionYReorganizacion(Func<string, string> piscinaID_A_piscinaKey)
		{
			Debug.Log("****CheckReproduccionYReorganizacion()", this);
			try
			{
				Debug.Log("-Checking Pools", this);
				foreach (PiscinaDeNpcsManager item in (IEnumerable<PiscinaDeNpcsManager>)Singleton<PiscinasDeNPCs>.instance)
				{
					Debug.Log("  ->" + item.name, this);
					if (item.SujetosHanSidoRated())
					{
						Debug.Log("        ALL HEAD GROUPDS INTERVIEWED.", this);
						this.reproducing?.Invoke(this, item);
						if (AllowReproduction)
						{
							Debug.Log("        REPRODUCING.", this);
							item.Reproducir();
							this.reproduced?.Invoke(this, item);
							Debug.Log("        REPRODUCED.", this);
						}
						else
						{
							Debug.Log("        Reproduction is not alowed.", this);
						}
					}
					int b = 1;
					b = Mathf.Max(1, b);
					if (item.gruposCount > b)
					{
						continue;
					}
					Debug.Log("        THIS POOL IS OVER.(max groupds count: " + b + ")", this);
					this.culminando?.Invoke(this, item);
					if (AllowCulmination)
					{
						List<ISujetoIdentificableNpc> list = new List<ISujetoIdentificableNpc>(item.gruposCount);
						item.LoadSujetosPrincipalesDeGruposPorApariencia(list);
						item.memoriaDePiscina.QuitarDeMemoriaDePiscina(list);
						Debug.Log("        sending evolved NPCs to Queue", this);
						this.culminada?.Invoke(this, item, list);
						list.ForEach(delegate(ISujetoIdentificableNpc s)
						{
							s.Destruir();
						});
						m_piscinasABorrar_TEMP.Add(item);
						Debug.Log("        THIS POOL IS BEING DESTROYING.", this);
					}
					else
					{
						Debug.Log("        Culmination is not alowed.", this);
					}
				}
				Debug.Log("-Destroying Pools", this);
				foreach (PiscinaDeNpcsManager item2 in m_piscinasABorrar_TEMP)
				{
					Debug.Log("    " + item2.name, this);
					Singleton<PiscinasDeNPCs>.instance.BorrarCompletamentePiscina(item2);
					Debug.Log("        THIS POOL IS DESTROYED.", this);
				}
				Debug.Log("-Checking evolved NPCs Queue", this);
				this.evolving?.Invoke(this);
				if (AllowEvolvedPools)
				{
					throw new NotSupportedException("ya no se crea una super piscina, ahora se reusan los grupos finalistas para hacer retro alimentacion");
				}
				Debug.Log("    EvolvedPools is not alowed.", this);
			}
			catch (Exception ex)
			{
				Debug.LogError("ERROR: CheckReproduccionYReorganizacion()", this);
				throw ex;
			}
			finally
			{
				m_piscinasABorrar_TEMP.Clear();
			}
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				confirmar = true,
				text = "Reproducir/Reorganizar",
				editorTimeVisible = false
			};
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
			CheckReproduccionYReorganizacion(null);
		}
	}
}
