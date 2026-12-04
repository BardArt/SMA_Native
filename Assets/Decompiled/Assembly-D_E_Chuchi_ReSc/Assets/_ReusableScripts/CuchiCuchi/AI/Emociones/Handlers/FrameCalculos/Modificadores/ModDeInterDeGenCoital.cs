using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores
{
	public sealed class ModDeInterDeGenCoital : CustomMonobehaviour, IModDeInterDeGenCoitalProfundidad, IModDeInterDeGenCoitalAnchura, IModDeInterDeGenCoitalPenVel, IModDeInterDeGenTactil, IHolesRangosClamp
	{
		public abstract class FemaleHoleRangoBase : IHoleRangoEspecifico
		{
			public abstract float min { get; }

			public abstract float max { get; }
		}

		public class FemaleHoleRangoEspecifico : FemaleHoleRangoBase
		{
			[NonSerialized]
			private ModifcadorDeIntervalo m_modinter;

			public override float min => m_modinter.min;

			public override float max => m_modinter.max;

			public FemaleHoleRangoEspecifico(ModifcadorDeIntervalo modinter)
			{
				m_modinter = modinter;
			}
		}

		public class FemaleHoleRangos : IHoleRangos
		{
			[NonSerialized]
			public FemaleHoleRangoBase motion;

			[NonSerialized]
			[Obsolete("reemplazado por internals y hard  points", true)]
			public FemaleHoleRangoBase profundidad;

			[NonSerialized]
			public FemaleHoleRangoBase anchura;

			IHoleRangoEspecifico IHoleRangos.motion => motion;

			[Obsolete("reemplazado por internals y hard  points", true)]
			IHoleRangoEspecifico IHoleRangos.profundidad => profundidad;

			IHoleRangoEspecifico IHoleRangos.anchura => anchura;
		}

		[SerializeField]
		private ModifcadorDeIntervalo m_desgastePenVelDeVag;

		[SerializeField]
		private ModifcadorDeIntervalo m_desgastePenVelDeAnus;

		[SerializeField]
		private ModifcadorDeIntervalo m_desgastePenVelDeBoca;

		[Obsolete("ahora es controllado por fondo", true)]
		private ModifcadorDeIntervalo m_desgasteProdundidadDeVag;

		[Obsolete("ahora es controllado por fondo", true)]
		private ModifcadorDeIntervalo m_desgasteProdundidadDeAnus;

		[SerializeField]
		private ModifcadorDeIntervalo m_desgasteProdundidadDeBoca;

		[SerializeField]
		private ModifcadorDeIntervalo m_desgasteAnchuraDeVag;

		[SerializeField]
		private ModifcadorDeIntervalo m_desgasteAnchuraDeAnus;

		[SerializeField]
		private ModifcadorDeIntervalo m_desgasteAnchuraDeBoca;

		private IHolesDesgastables m_IHolesDesgastables;

		private Personalidad m_personalidad;

		[NonSerialized]
		public FemaleHoleRangos vag;

		[NonSerialized]
		public FemaleHoleRangos anus;

		[NonSerialized]
		public FemaleHoleRangos garganta;

		private float bodyHolesVirtualEnduranceMod => m_personalidad.GetTraitScore(TraitHumano.bodyHolesVirtualEndurance) switch
		{
			HumanTraitScore.normal => 1f, 
			HumanTraitScore.alto => 1.1f, 
			HumanTraitScore.muyAlto => 1.2f, 
			HumanTraitScore.bajo => 0.9090909f, 
			HumanTraitScore.muyBajo => 5f / 6f, 
			_ => throw new ArgumentOutOfRangeException(m_personalidad.GetTraitScore(TraitHumano.bodyHolesVirtualEndurance).ToString()), 
		};

		IHoleRangos IHolesRangosClamp.vag => vag;

		IHoleRangos IHolesRangosClamp.anus => anus;

		IHoleRangos IHolesRangosClamp.garganta => garganta;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_desgastePenVelDeVag == null)
			{
				throw new NullReferenceException();
			}
			if (m_desgastePenVelDeAnus == null)
			{
				throw new NullReferenceException();
			}
			if (m_desgastePenVelDeBoca == null)
			{
				throw new NullReferenceException();
			}
			if (m_desgasteProdundidadDeBoca == null)
			{
				throw new NullReferenceException();
			}
			if (m_desgasteAnchuraDeAnus == null)
			{
				throw new NullReferenceException();
			}
			if (m_desgasteAnchuraDeVag == null)
			{
				throw new NullReferenceException();
			}
			if (m_desgasteAnchuraDeBoca == null)
			{
				throw new NullReferenceException();
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			m_IHolesDesgastables = this.GetComponentEnRoot<IHolesDesgastables>();
			if (m_IHolesDesgastables == null)
			{
				throw new ArgumentNullException("m_IHolesDesgastables", "m_IHolesDesgastables null reference.");
			}
			vag = new FemaleHoleRangos
			{
				motion = new FemaleHoleRangoEspecifico(m_desgastePenVelDeVag),
				anchura = new FemaleHoleRangoEspecifico(m_desgasteAnchuraDeVag)
			};
			anus = new FemaleHoleRangos
			{
				motion = new FemaleHoleRangoEspecifico(m_desgastePenVelDeAnus),
				anchura = new FemaleHoleRangoEspecifico(m_desgasteAnchuraDeAnus)
			};
			garganta = new FemaleHoleRangos
			{
				motion = new FemaleHoleRangoEspecifico(m_desgastePenVelDeBoca),
				anchura = new FemaleHoleRangoEspecifico(m_desgasteAnchuraDeBoca)
			};
		}

		[Obsolete("no se usan ya", true)]
		void IModDeInterDeGenCoitalProfundidad.Modificar(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float num = bodyHolesVirtualEnduranceMod;
			intervalo = tipo switch
			{
				FemalePenetracionTipo.anus => (!m_desgasteProdundidadDeAnus) ? intervalo : m_desgasteProdundidadDeAnus.Modificar(intervalo, m_IHolesDesgastables.anus.profundidad.currentAI * num), 
				FemalePenetracionTipo.vag => (!m_desgasteProdundidadDeVag) ? intervalo : m_desgasteProdundidadDeVag.Modificar(intervalo, m_IHolesDesgastables.vag.profundidad.currentAI * num), 
				FemalePenetracionTipo.facial => (!m_desgasteProdundidadDeBoca) ? intervalo : m_desgasteProdundidadDeBoca.Modificar(intervalo, m_IHolesDesgastables.boca.profundidad.currentAI * num), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		[Obsolete("no se usan ya", true)]
		void IModDeInterDeGenCoitalAnchura.Modificar(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float num = bodyHolesVirtualEnduranceMod;
			intervalo = tipo switch
			{
				FemalePenetracionTipo.anus => (!m_desgasteAnchuraDeAnus) ? intervalo : m_desgasteAnchuraDeAnus.Modificar(intervalo, m_IHolesDesgastables.anus.anchura.currentAI * num), 
				FemalePenetracionTipo.vag => (!m_desgasteAnchuraDeVag) ? intervalo : m_desgasteAnchuraDeVag.Modificar(intervalo, m_IHolesDesgastables.vag.anchura.currentAI * num), 
				FemalePenetracionTipo.facial => (!m_desgasteAnchuraDeBoca) ? intervalo : m_desgasteAnchuraDeBoca.Modificar(intervalo, m_IHolesDesgastables.boca.anchura.currentAI * num), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		[Obsolete("no se usan ya", true)]
		void IModDeInterDeGenCoitalPenVel.Modificar(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float num = bodyHolesVirtualEnduranceMod;
			intervalo = tipo switch
			{
				FemalePenetracionTipo.anus => (!m_desgastePenVelDeAnus) ? intervalo : m_desgastePenVelDeAnus.Modificar(intervalo, m_IHolesDesgastables.anus.motion.currentAI * num), 
				FemalePenetracionTipo.vag => (!m_desgastePenVelDeVag) ? intervalo : m_desgastePenVelDeVag.Modificar(intervalo, m_IHolesDesgastables.vag.motion.currentAI * num), 
				FemalePenetracionTipo.facial => (!m_desgastePenVelDeBoca) ? intervalo : m_desgastePenVelDeBoca.Modificar(intervalo, m_IHolesDesgastables.boca.motion.currentAI * num), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		[Obsolete("no se usan ya", true)]
		void IModDeInterDeGenTactil.Modificar(ReaccionHumana reacc, ParteDelCuerpoHumano estimuladaParte, ref RangeValueV2 intervalo)
		{
			float currentAI;
			ModifcadorDeIntervalo modifcadorDeIntervalo;
			if (estimuladaParte.EsCoitoOral())
			{
				currentAI = m_IHolesDesgastables.boca.motion.currentAI;
				modifcadorDeIntervalo = m_desgastePenVelDeBoca;
			}
			else if (estimuladaParte.EsCoitoVaginal())
			{
				currentAI = m_IHolesDesgastables.vag.motion.currentAI;
				modifcadorDeIntervalo = m_desgastePenVelDeVag;
			}
			else
			{
				if (!estimuladaParte.EsCoitoAnal())
				{
					return;
				}
				currentAI = m_IHolesDesgastables.anus.motion.currentAI;
				modifcadorDeIntervalo = m_desgastePenVelDeAnus;
			}
			if (modifcadorDeIntervalo != null)
			{
				float num = bodyHolesVirtualEnduranceMod;
				RangeValueV2 rangeValueV = modifcadorDeIntervalo.Modificar(intervalo, currentAI * num);
				intervalo = rangeValueV;
			}
		}

		[Obsolete("reemplazado por internals y hard  points", true)]
		private float GetMaxCoitalProfundidad(FemalePenetracionTipo tipo)
		{
			float num = bodyHolesVirtualEnduranceMod;
			return tipo switch
			{
				FemalePenetracionTipo.anus => Mathf.Lerp(anus.profundidad.min, anus.profundidad.max, m_IHolesDesgastables.anus.profundidad.currentAI * num), 
				FemalePenetracionTipo.vag => Mathf.Lerp(vag.profundidad.min, vag.profundidad.max, m_IHolesDesgastables.vag.profundidad.currentAI * num), 
				FemalePenetracionTipo.facial => m_desgasteProdundidadDeBoca.Lerp(m_IHolesDesgastables.boca.profundidad.currentAI * num), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		private float GetMaxCoitalAnchura(FemalePenetracionTipo tipo)
		{
			float num = bodyHolesVirtualEnduranceMod;
			return tipo switch
			{
				FemalePenetracionTipo.anus => m_desgasteAnchuraDeAnus.Lerp(m_IHolesDesgastables.anus.anchura.currentAI * num), 
				FemalePenetracionTipo.vag => m_desgasteAnchuraDeVag.Lerp(m_IHolesDesgastables.vag.anchura.currentAI * num), 
				FemalePenetracionTipo.facial => m_desgasteAnchuraDeBoca.Lerp(m_IHolesDesgastables.boca.anchura.currentAI * num), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		private float GetMaxCoitalMotion(FemalePenetracionTipo tipo)
		{
			float num = bodyHolesVirtualEnduranceMod;
			return tipo switch
			{
				FemalePenetracionTipo.anus => m_desgastePenVelDeAnus.Lerp(m_IHolesDesgastables.anus.motion.currentAI * num), 
				FemalePenetracionTipo.vag => m_desgastePenVelDeVag.Lerp(m_IHolesDesgastables.vag.motion.currentAI * num), 
				FemalePenetracionTipo.facial => m_desgastePenVelDeBoca.Lerp(m_IHolesDesgastables.boca.motion.currentAI * num), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		private bool TryGetMaxTactil(ParteDelCuerpoHumano estimuladaParte, ParteQuePuedeEstimular estimulante, out float max)
		{
			max = -1f;
			bool flag = estimulante.EsHumpingParte();
			float currentAI;
			ModifcadorDeIntervalo modifcadorDeIntervalo;
			if (estimuladaParte.EsCoitoOral() || (flag && estimuladaParte.EsAproximadoOral()))
			{
				currentAI = m_IHolesDesgastables.boca.motion.currentAI;
				modifcadorDeIntervalo = m_desgastePenVelDeBoca;
			}
			else if (estimuladaParte.EsCoitoVaginal())
			{
				currentAI = m_IHolesDesgastables.vag.motion.currentAI;
				modifcadorDeIntervalo = m_desgastePenVelDeVag;
			}
			else if (estimuladaParte.EsCoitoAnal())
			{
				currentAI = m_IHolesDesgastables.anus.motion.currentAI;
				modifcadorDeIntervalo = m_desgastePenVelDeAnus;
			}
			else
			{
				if (!flag || (!estimuladaParte.EsEntrepierna() && !estimuladaParte.EsTrasero()))
				{
					return false;
				}
				if (m_IHolesDesgastables.vag.motion.currentAI >= m_IHolesDesgastables.anus.motion.currentAI)
				{
					currentAI = m_IHolesDesgastables.vag.motion.currentAI;
					modifcadorDeIntervalo = m_desgastePenVelDeVag;
				}
				else
				{
					currentAI = m_IHolesDesgastables.anus.motion.currentAI;
					modifcadorDeIntervalo = m_desgastePenVelDeAnus;
				}
			}
			float num = bodyHolesVirtualEnduranceMod;
			max = modifcadorDeIntervalo.Lerp(currentAI * num);
			return true;
		}

		[Obsolete("reemplazado por internals y hard  points", true)]
		void IModDeInterDeGenCoitalProfundidad.Max(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float maxCoitalProfundidad = GetMaxCoitalProfundidad(tipo);
			intervalo = RangeValueV2.SetMaxWithCeilAndKeepLength(ref intervalo, maxCoitalProfundidad, 0.55f);
		}

		[Obsolete("reemplazado por internals y hard  points", true)]
		void IModDeInterDeGenCoitalProfundidad.StackIfGreater(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float maxCoitalProfundidad = GetMaxCoitalProfundidad(tipo);
			intervalo = RangeValueV2.SetMinWithCeilAndKeepLength(ref intervalo, maxCoitalProfundidad, 0.45f);
		}

		void IModDeInterDeGenCoitalAnchura.Max(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float maxCoitalAnchura = GetMaxCoitalAnchura(tipo);
			intervalo = RangeValueV2.SetMaxWithCeilAndKeepLength(ref intervalo, maxCoitalAnchura, 0.55f);
		}

		void IModDeInterDeGenCoitalAnchura.StackIfGreater(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float maxCoitalAnchura = GetMaxCoitalAnchura(tipo);
			intervalo = RangeValueV2.SetMinWithCeilAndKeepLength(ref intervalo, maxCoitalAnchura, 0.45f);
		}

		void IModDeInterDeGenCoitalPenVel.Max(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float maxCoitalMotion = GetMaxCoitalMotion(tipo);
			intervalo = RangeValueV2.SetMaxWithCeilAndKeepLength(ref intervalo, maxCoitalMotion, 0.55f);
		}

		void IModDeInterDeGenCoitalPenVel.StackIfGreater(ReaccionHumana reacc, FemalePenetracionTipo tipo, ref RangeValueV2 intervalo)
		{
			float maxCoitalMotion = GetMaxCoitalMotion(tipo);
			intervalo = RangeValueV2.SetMinWithCeilAndKeepLength(ref intervalo, maxCoitalMotion, 0.45f);
		}

		void IModDeInterDeGenTactil.Max(ReaccionHumana reacc, ParteDelCuerpoHumano estimuladaParte, ParteQuePuedeEstimular estimulante, ref RangeValueV2 intervalo)
		{
			if (TryGetMaxTactil(estimuladaParte, estimulante, out var max))
			{
				intervalo = RangeValueV2.SetMaxWithCeilAndKeepLength(ref intervalo, max, 0.55f);
			}
		}

		void IModDeInterDeGenTactil.StackIfGreater(ReaccionHumana reacc, ParteDelCuerpoHumano estimuladaParte, ParteQuePuedeEstimular estimulante, ref RangeValueV2 intervalo)
		{
			if (TryGetMaxTactil(estimuladaParte, estimulante, out var max))
			{
				intervalo = RangeValueV2.SetMinWithCeilAndKeepLength(ref intervalo, max, 0.45f);
			}
		}
	}
}
