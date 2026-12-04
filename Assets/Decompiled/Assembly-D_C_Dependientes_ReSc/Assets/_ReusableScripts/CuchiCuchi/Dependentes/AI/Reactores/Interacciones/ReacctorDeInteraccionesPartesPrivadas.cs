using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public abstract class ReacctorDeInteraccionesPartesPrivadas<TCalculo> : ReacctorDeInteracciones<TCalculo> where TCalculo : class, ICalculoDeInteracionEstimulante
	{
		public enum Tipo
		{
			None,
			nalgas,
			ano,
			vientre,
			vagina,
			tetas,
			pezones
		}

		[Header("Partes Privadas Config")]
		[ReadOnlyUI]
		[SerializeField]
		protected Tipo m_Tipo;

		private HashSetList<int> m_partesDeNalgas = new HashSetList<int>();

		private HashSetList<int> m_partesDeAno = new HashSetList<int>();

		private HashSetList<int> m_partesDeVientre = new HashSetList<int>();

		private HashSetList<int> m_partesDeVagina = new HashSetList<int>();

		private HashSetList<int> m_partesDeTetas = new HashSetList<int>();

		private HashSetList<int> m_partesDePezones = new HashSetList<int>();

		private CoolDown m_NalgasCoolDown = new CoolDown();

		private CoolDown m_AnoCoolDown = new CoolDown();

		private CoolDown m_VientreCoolDown = new CoolDown();

		private CoolDown m_VaginaCoolDown = new CoolDown();

		private CoolDown m_TetasCoolDown = new CoolDown();

		private CoolDown m_PezonesCoolDown = new CoolDown();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_partesDeNalgas.Add(24);
			m_partesDeNalgas.Add(26);
			m_partesDeAno.Add(31);
			m_partesDeAno.Add(30);
			m_partesDeVientre.Add(25);
			m_partesDeVagina.Add(27);
			m_partesDeVagina.Add(32);
			m_partesDeVagina.Add(28);
			m_partesDeVagina.Add(29);
			m_partesDeTetas.Add(22);
			m_partesDePezones.Add(23);
		}

		protected abstract void OnCalculoEnEnPartePrivada(TCalculo calculo);

		protected abstract bool IncluirTetas(TCalculo calculo);

		protected abstract bool IncluirNalgas(TCalculo calculo);

		protected abstract bool IncluirVientre(TCalculo calculo);

		protected abstract bool IncluirPezones(TCalculo calculo);

		protected abstract bool IncluirAno(TCalculo calculo);

		protected abstract bool IncluirVagina(TCalculo calculo);

		protected abstract float ObtenerModificadorDeCoolDown(Tipo tipo, TCalculo calculo);

		protected abstract float ObtenerModificadorDeProbabilidad(Tipo tipo, TCalculo calculo);

		protected abstract bool EstimuloEnPartesPrivadasEsValido(TCalculo calculo);

		protected sealed override bool CalculoEsValido(TCalculo calculo)
		{
			if (!base.CalculoEsValido(calculo))
			{
				return false;
			}
			if (!EstimulandoPartePrivada(calculo) || !EstimuloEnPartesPrivadasEsValido(calculo))
			{
				m_Tipo = Tipo.None;
				return false;
			}
			m_Tipo = ObtenerTipo(calculo);
			if (m_Tipo != Tipo.None)
			{
				return true;
			}
			return false;
		}

		protected sealed override float ProbabilidadPorSegundoModificadorParaCalculo(TCalculo calculo)
		{
			return ObtenerModificadorDeProbabilidad(m_Tipo, calculo);
		}

		protected sealed override float CoolDownModificadorParaCalculo(TCalculo calculo)
		{
			return 1f;
		}

		protected override bool IsOnCoolDown(object arg)
		{
			TCalculo val = arg as TCalculo;
			bool flag = base.IsOnCoolDown(arg);
			if (flag || val == null)
			{
				return flag;
			}
			return TipoEnCoolDown(m_Tipo, ObtenerModificadorDeCoolDown(m_Tipo, val));
		}

		protected sealed override bool ReaccionarCalculo(TCalculo calculo)
		{
			bool num = ReaccionarAEstimuloEnPartesPrivadas(calculo);
			if (num)
			{
				ApplyCoolDownPorTipo(m_Tipo);
			}
			return num;
		}

		protected abstract bool ReaccionarAEstimuloEnPartesPrivadas(TCalculo calculo);

		private bool EstimulandoPartePrivada(TCalculo calculo)
		{
			int item = (int)ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			bool flag = m_partesDeTetas.Contains(item);
			bool flag2 = m_partesDeNalgas.Contains(item);
			bool flag3 = m_partesDeVientre.Contains(item);
			bool flag4 = m_partesDePezones.Contains(item);
			bool flag5 = m_partesDeAno.Contains(item);
			bool flag6 = m_partesDeVagina.Contains(item);
			if (flag || flag2 || flag3 || flag4 || flag5 || flag6)
			{
				OnCalculoEnEnPartePrivada(calculo);
				if (flag && IncluirTetas(calculo))
				{
					return true;
				}
				if (flag2 && IncluirNalgas(calculo))
				{
					return true;
				}
				if (flag3 && IncluirVientre(calculo))
				{
					return true;
				}
				if (flag4 && IncluirPezones(calculo))
				{
					return true;
				}
				if (flag5 && IncluirAno(calculo))
				{
					return true;
				}
				if (flag6 && IncluirVagina(calculo))
				{
					return true;
				}
				return false;
			}
			return false;
		}

		private bool EstimulandoTetas(ICalculoDeInteracionEstimulante calculo)
		{
			int item = (int)ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			if (m_partesDeTetas.Contains(item))
			{
				return true;
			}
			return false;
		}

		private bool EstimulandoNalgas(ICalculoDeInteracionEstimulante calculo)
		{
			int item = (int)ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			if (m_partesDeNalgas.Contains(item))
			{
				return true;
			}
			return false;
		}

		private bool EstimulandoVientre(ICalculoDeInteracionEstimulante calculo)
		{
			int item = (int)ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			if (m_partesDeVientre.Contains(item))
			{
				return true;
			}
			return false;
		}

		private bool EstimulandoVagina(ICalculoDeInteracionEstimulante calculo)
		{
			int item = (int)ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			if (m_partesDeVagina.Contains(item))
			{
				return true;
			}
			return false;
		}

		private bool EstimulandoAno(ICalculoDeInteracionEstimulante calculo)
		{
			int item = (int)ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			if (m_partesDeAno.Contains(item))
			{
				return true;
			}
			return false;
		}

		private bool EstimulandoPezones(ICalculoDeInteracionEstimulante calculo)
		{
			int item = (int)ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			if (m_partesDePezones.Contains(item))
			{
				return true;
			}
			return false;
		}

		[Obsolete]
		private bool ListContains(InteracionEstimulanteBasica estimulo, HashSetList<int> buscando)
		{
			for (int i = 0; i < buscando.Count; i++)
			{
				int parte = buscando[i];
				if (estimulo.ContineParte((ParteDelCuerpoHumano)parte))
				{
					return true;
				}
			}
			return false;
		}

		[Obsolete("", true)]
		protected float ChangeModPorEmo(ICalculoDeInteracionEstimulante calculo)
		{
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.None:
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.asombro:
			case ReaccionHumana.asco:
			case ReaccionHumana.arousal:
			case ReaccionHumana.tristeza:
			case ReaccionHumana.miedo:
			case ReaccionHumana.alegria:
			case ReaccionHumana.felicidad:
			case ReaccionHumana.alivio:
			case ReaccionHumana.aburrimiento:
				return 0f;
			case ReaccionHumana.decepcion:
				return 1f;
			case ReaccionHumana.placer:
				return 0.1f;
			case ReaccionHumana.rabia:
				return 1.2f;
			case ReaccionHumana.dolor:
				return 1.1f;
			default:
				throw new ArgumentOutOfRangeException(calculo.emocion.reaccion.ToString());
			}
		}

		private void ApplyCoolDownPorTipo(Tipo tipo)
		{
			switch (tipo)
			{
			case Tipo.None:
				throw new InvalidOperationException();
			case Tipo.nalgas:
				m_NalgasCoolDown.ApplyNext(baseConfig.coolDownGeneral);
				break;
			case Tipo.ano:
				m_AnoCoolDown.ApplyNext(baseConfig.coolDownGeneral);
				break;
			case Tipo.vientre:
				m_VientreCoolDown.ApplyNext(baseConfig.coolDownGeneral);
				break;
			case Tipo.vagina:
				m_VaginaCoolDown.ApplyNext(baseConfig.coolDownGeneral);
				break;
			case Tipo.tetas:
				m_TetasCoolDown.ApplyNext(baseConfig.coolDownGeneral);
				break;
			case Tipo.pezones:
				m_PezonesCoolDown.ApplyNext(baseConfig.coolDownGeneral);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		private bool TipoEnCoolDown(Tipo tipo, float modificador)
		{
			return tipo switch
			{
				Tipo.None => throw new InvalidOperationException(), 
				Tipo.nalgas => m_NalgasCoolDown.IsOn(modificador), 
				Tipo.ano => m_AnoCoolDown.IsOn(modificador), 
				Tipo.vientre => m_VientreCoolDown.IsOn(modificador), 
				Tipo.vagina => m_VaginaCoolDown.IsOn(modificador), 
				Tipo.tetas => m_TetasCoolDown.IsOn(modificador), 
				Tipo.pezones => m_PezonesCoolDown.IsOn(modificador), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		protected bool TryObtenerParaUsar(Tipo tipo, Side handSide, out Interaccion interaccion)
		{
			Interaccion interaccion2 = null;
			Interaccion interaccion3 = null;
			switch (tipo)
			{
			case Tipo.None:
				throw new InvalidOperationException();
			case Tipo.nalgas:
			case Tipo.ano:
				if (handSide == Side.R && !m_InteraccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparColaConManoDerecha, out interaccion2))
				{
					interaccion2 = null;
				}
				if (handSide == Side.L && !m_InteraccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparColaConManoIzquierda, out interaccion3))
				{
					interaccion3 = null;
				}
				break;
			case Tipo.tetas:
			case Tipo.pezones:
				if (handSide == Side.R && !m_InteraccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparSenosConManoDerecha, out interaccion2))
				{
					interaccion2 = null;
				}
				if (handSide == Side.L && !m_InteraccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparSenosConManoIzquierda, out interaccion3))
				{
					interaccion3 = null;
				}
				break;
			case Tipo.vientre:
			case Tipo.vagina:
				if (handSide == Side.R && !m_InteraccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparVagConManoDerecha, out interaccion2))
				{
					interaccion2 = null;
				}
				if (handSide == Side.L && !m_InteraccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparVagConManoIzquierda, out interaccion3))
				{
					interaccion3 = null;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			switch (handSide)
			{
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			case Side.L:
				interaccion = interaccion3;
				break;
			case Side.R:
				interaccion = interaccion2;
				break;
			default:
				throw new ArgumentOutOfRangeException(handSide.ToString());
			}
			return interaccion != null;
		}

		protected bool YaSeEstaTapando(Tipo tipo, out Interaccion ejecutandose)
		{
			Interaccion ejecutandose2;
			switch (tipo)
			{
			case Tipo.None:
				throw new InvalidOperationException();
			case Tipo.nalgas:
			case Tipo.ano:
				if (m_InteraccionesBasicasDeFemale.Ejecutandose(InteraccionSegundariaName.taparColaConManoDerecha, out ejecutandose2))
				{
					ejecutandose = ejecutandose2;
					return true;
				}
				if (m_InteraccionesBasicasDeFemale.Ejecutandose(InteraccionSegundariaName.taparColaConManoIzquierda, out ejecutandose2))
				{
					ejecutandose = ejecutandose2;
					return true;
				}
				break;
			case Tipo.tetas:
			case Tipo.pezones:
				if (m_InteraccionesBasicasDeFemale.Ejecutandose(InteraccionSegundariaName.taparSenosConManoDerecha, out ejecutandose2))
				{
					ejecutandose = ejecutandose2;
					return true;
				}
				if (m_InteraccionesBasicasDeFemale.Ejecutandose(InteraccionSegundariaName.taparSenosConManoIzquierda, out ejecutandose2))
				{
					ejecutandose = ejecutandose2;
					return true;
				}
				break;
			case Tipo.vientre:
			case Tipo.vagina:
				if (m_InteraccionesBasicasDeFemale.Ejecutandose(InteraccionSegundariaName.taparVagConManoDerecha, out ejecutandose2))
				{
					ejecutandose = ejecutandose2;
					return true;
				}
				if (m_InteraccionesBasicasDeFemale.Ejecutandose(InteraccionSegundariaName.taparVagConManoIzquierda, out ejecutandose2))
				{
					ejecutandose = ejecutandose2;
					return true;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			ejecutandose = null;
			return false;
		}

		private Tipo ObtenerTipo(ICalculoDeInteracionEstimulante calculo)
		{
			if (EstimulandoTetas(calculo))
			{
				return Tipo.tetas;
			}
			if (EstimulandoNalgas(calculo))
			{
				return Tipo.nalgas;
			}
			if (EstimulandoVientre(calculo))
			{
				return Tipo.vientre;
			}
			if (EstimulandoPezones(calculo))
			{
				return Tipo.pezones;
			}
			if (EstimulandoAno(calculo))
			{
				return Tipo.ano;
			}
			if (EstimulandoVagina(calculo))
			{
				return Tipo.vagina;
			}
			return Tipo.None;
		}
	}
}
