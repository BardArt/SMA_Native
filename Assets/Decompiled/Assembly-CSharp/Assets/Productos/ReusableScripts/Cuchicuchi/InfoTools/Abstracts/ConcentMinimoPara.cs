using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts
{
	public abstract class ConcentMinimoPara : AplicableCustomMonobehaviour
	{
		[Serializable]
		public struct Trio
		{
			public ParteDelCuerpoHumano estimulando;

			public ParteQuePuedeEstimular estimulante;

			public float consentMinimo;

			public float consentMinimo_Buff;

			public float consentMinimo_Acuerdo;

			public float consentMinimo_Contrato;

			public float consentMinimo_Rol;

			public float consentDefaultSinMods;

			public string GetLogString()
			{
				return ("Trio", estimulando, estimulante, consentMinimo, consentMinimo_Buff, consentMinimo_Acuerdo, consentMinimo_Contrato, consentMinimo_Rol, consentDefaultSinMods).ToString();
			}
		}

		[SerializeField]
		protected List<Trio> m_Minimos = new List<Trio>();

		protected abstract TipoDeEstimulo tipo { get; }

		protected abstract DireccionDeEstimulo direccion { get; }

		protected abstract string estimuloTag { get; }

		protected abstract IEnumerable<ParteQuePuedeEstimular> estimulamtes { get; }

		protected abstract bool Ignorando(ParteDelCuerpoHumano estimulada);

		public void Clear()
		{
			m_Minimos.Clear();
		}

		public void Actualizar()
		{
			m_Minimos.Clear();
			ConsentNecesario componentEnRoot = this.GetComponentEnRoot<ConsentNecesario>();
			foreach (int item2 in typeof(ParteDelCuerpoHumano).GetEnumValoresInt())
			{
				if (Ignorando((ParteDelCuerpoHumano)item2))
				{
					continue;
				}
				foreach (ParteQuePuedeEstimular estimulamte in estimulamtes)
				{
					try
					{
						Trio item = new Trio
						{
							consentMinimo = componentEnRoot.ParaConJerarquia(ConsentNecesario.Contextos.All, tipo, direccion, (ParteDelCuerpoHumano)item2, estimulamte, null, null, estimuloTag),
							consentMinimo_Buff = componentEnRoot.ParaSinJerarquia(ConsentNecesario.Contextos.buff, tipo, direccion, (ParteDelCuerpoHumano)item2, estimulamte, null, null, estimuloTag),
							consentMinimo_Acuerdo = componentEnRoot.ParaSinJerarquia(ConsentNecesario.Contextos.acuerdo, tipo, direccion, (ParteDelCuerpoHumano)item2, estimulamte, null, null, estimuloTag),
							consentMinimo_Contrato = componentEnRoot.ParaSinJerarquia(ConsentNecesario.Contextos.contrato, tipo, direccion, (ParteDelCuerpoHumano)item2, estimulamte, null, null, estimuloTag),
							consentMinimo_Rol = componentEnRoot.ParaSinJerarquia(ConsentNecesario.Contextos.rol, tipo, direccion, (ParteDelCuerpoHumano)item2, estimulamte, null, null, estimuloTag),
							consentDefaultSinMods = componentEnRoot.ParaSinJerarquiaSinMods(tipo, direccion, (ParteDelCuerpoHumano)item2, estimulamte, null, null, estimuloTag),
							estimulando = (ParteDelCuerpoHumano)item2,
							estimulante = estimulamte
						};
						m_Minimos.Add(item);
					}
					catch (Exception ex)
					{
						Debug.LogWarning("Error calculando ConsentNecesario: " + ex.Message, this);
						Debug.LogException(ex, this);
					}
				}
			}
			m_Minimos.Sort((Trio x, Trio y) => x.consentMinimo.CompareTo(y.consentMinimo));
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			Actualizar();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (m_Minimos.Count == 0)
			{
				return base.Boton2();
			}
			return new CustomMonobehaviourBotonConfig
			{
				text = "Limpiar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Clear();
		}
	}
}
