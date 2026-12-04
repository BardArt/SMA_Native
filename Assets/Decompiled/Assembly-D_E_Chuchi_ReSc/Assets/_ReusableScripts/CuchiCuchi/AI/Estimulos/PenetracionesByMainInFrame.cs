using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public class PenetracionesByMainInFrame : EstimuloInFrame
	{
		private interface IPenetracionPartsSetter
		{
			ParteQuePuedeEstimular estimulanteParte { set; }

			ParteQuePuedeEstimular estimulanteParteInvertida { set; }
		}

		[Serializable]
		public class Penetracion : IClearable, IPenetracionPartsSetter
		{
			private bool m_esSimulacionInstance;

			public FemalePenetracionTipo tipo;

			[SerializeField]
			private ParteQuePuedeEstimular m_estimulanteParte;

			[SerializeField]
			private ParteQuePuedeEstimular m_estimulanteParteInvertida;

			[SerializeField]
			private EstimuloPenetrante m_estimulo = new EstimuloPenetrante();

			[SerializeField]
			private EstimuloPenetrante m_estimuloInverted = new EstimuloPenetrante();

			ParteQuePuedeEstimular IPenetracionPartsSetter.estimulanteParte
			{
				set
				{
					m_estimulanteParte = value;
				}
			}

			ParteQuePuedeEstimular IPenetracionPartsSetter.estimulanteParteInvertida
			{
				set
				{
					m_estimulanteParteInvertida = value;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte => m_estimulanteParte;

			public ParteQuePuedeEstimular estimulanteParteInvertida => m_estimulanteParteInvertida;

			public EstimuloPenetrante estimulo => m_estimulo;

			public EstimuloPenetrante estimuloInverted => m_estimuloInverted;

			public Penetracion()
			{
				m_esSimulacionInstance = false;
			}

			public Penetracion(bool esSimulacionInstance)
			{
				m_esSimulacionInstance = esSimulacionInstance;
			}

			public void SetEstimuloInstance(EstimuloPenetrante instance, EstimuloPenetrante instanceInverted, ParteQuePuedeEstimular EstimulanteParte, ParteQuePuedeEstimular EstimulanteParteInvertida)
			{
				m_estimulo = instance;
				m_estimuloInverted = instanceInverted;
				m_estimulanteParte = EstimulanteParte;
				m_estimulanteParteInvertida = EstimulanteParteInvertida;
			}

			public void Clear()
			{
				m_estimulanteParte = ParteQuePuedeEstimular.pene;
				m_estimulanteParteInvertida = ParteQuePuedeEstimular.pene;
				if (m_estimulo.estimulado != null)
				{
					m_estimulo.Clear();
				}
				if (m_estimuloInverted.estimulado != null)
				{
					m_estimuloInverted.Clear();
				}
			}
		}

		private ICharPenetrationInformerV2 m_CharPenetrationInformer;

		[ReadOnlyUI]
		[SerializeField]
		private Penetracion m_vagTemp;

		[ReadOnlyUI]
		[SerializeField]
		private Penetracion m_anusTemp;

		[ReadOnlyUI]
		[SerializeField]
		private Penetracion m_facialTemp;

		[NonSerialized]
		private Penetracion m_vag;

		[NonSerialized]
		private Penetracion m_anus;

		[NonSerialized]
		private Penetracion m_facial;

		private Func<EstimuloPenetrante> m_estimuloGetter;

		[ReadOnlyUI]
		[SerializeField]
		private List<Penetracion> m_penetracionesEnFrame = new List<Penetracion>();

		private PoolDeInteraccionEstimulante<EstimuloPenetrante> m_poolDePenetrantes = new PoolDeInteraccionEstimulante<EstimuloPenetrante>();

		private IFemaleCharacterIdleable m_Idleable;

		public bool estimulosInFrame
		{
			get
			{
				if (m_vag == null && m_anus == null)
				{
					return m_facial != null;
				}
				return true;
			}
		}

		public IReadOnlyList<Penetracion> penetracionesEnFrame => m_penetracionesEnFrame;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Idleable = m_character.GetComponentInChildren<IFemaleCharacterIdleable>();
			if (m_Idleable == null)
			{
				throw new ArgumentNullException("m_Idleable", "m_Idleable null reference.");
			}
			m_CharPenetrationInformer = m_character.GetComponentInChildren<ICharPenetrationInformerV2>();
			m_estimuloGetter = m_poolDePenetrantes.GetItem;
			if (m_CharPenetrationInformer == null)
			{
				throw new ArgumentNullException("m_CharPenetrationInformer", "m_CharPenetrationInformer null reference.");
			}
			m_vagTemp = new Penetracion();
			m_vagTemp.tipo = FemalePenetracionTipo.vag;
			m_anusTemp = new Penetracion();
			m_anusTemp.tipo = FemalePenetracionTipo.anus;
			m_facialTemp = new Penetracion();
			m_facialTemp.tipo = FemalePenetracionTipo.facial;
		}

		public void ObtenerPenetraciones(ICollection<Penetracion> result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (m_vag != null)
			{
				result.Add(m_vag);
			}
			if (m_anus != null)
			{
				result.Add(m_anus);
			}
			if (m_facial != null)
			{
				result.Add(m_facial);
			}
		}

		protected sealed override void OnUpdateEstimulo(EmocionesFemeninas emos)
		{
			m_penetracionesEnFrame.Clear();
			Character current = MainChar.current;
			Procesar(current, m_anusTemp, ref m_anus, m_CharPenetrationInformer.anus);
			Procesar(current, m_vagTemp, ref m_vag, m_CharPenetrationInformer.vag);
			Procesar(current, m_facialTemp, ref m_facial, m_CharPenetrationInformer.facial);
			if (!(current != null))
			{
				return;
			}
			IReadOnlyList<ICharacter> slavesDe = Singleton<CharacteresActivos>.instance.GetSlavesDe(current);
			if (slavesDe == null)
			{
				return;
			}
			for (int i = 0; i < slavesDe.Count; i++)
			{
				ICharacter main = slavesDe[i];
				if (m_anus == null)
				{
					Procesar(main, m_anusTemp, ref m_anus, m_CharPenetrationInformer.anus);
				}
				if (m_vag == null)
				{
					Procesar(main, m_vagTemp, ref m_vag, m_CharPenetrationInformer.vag);
				}
				if (m_facial == null)
				{
					Procesar(main, m_facialTemp, ref m_facial, m_CharPenetrationInformer.facial);
				}
			}
		}

		private void Procesar(ICharacter main, Penetracion temp, ref Penetracion penetracion, IPenetrationInformerV2 informer)
		{
			if (!informer.isPenetrated || main == null || informer.penetradoPor == null || informer.penetradoPor.inmediateOwner != main)
			{
				temp.Clear();
				penetracion = null;
				return;
			}
			if (penetracion?.estimulo != null)
			{
				((IInteracionEstimulanteInversible)penetracion.estimulo).ClearInvertedCopy();
			}
			if (penetracion?.estimuloInverted != null)
			{
				((IInteracionEstimulanteInversible)penetracion.estimuloInverted).ClearOriginalCopy();
			}
			ProcesarSingle(main, temp, ref penetracion, informer);
			if (penetracion != null && (m_Idleable.enAutoInteraccionCoitalHead || m_Idleable.enAutoInteraccionCoitalHips))
			{
				ProcesarSingleInv(main, penetracion, informer);
			}
		}

		private void ProcesarSingle(ICharacter main, Penetracion temp, ref Penetracion penetracion, IPenetrationInformerV2 informer)
		{
			EstimuloPenetrante estimulo = temp.estimulo;
			if (!informer.CargarPenetracionAEstimulo(main, estimulo))
			{
				temp.Clear();
				penetracion = null;
				return;
			}
			ParteQuePuedeEstimular parteQuePuedeEstimular = main.ParteQuePuedeEstimularDeTransform(estimulo.transformEstimulante);
			if (parteQuePuedeEstimular == ParteQuePuedeEstimular.None)
			{
				temp.Clear();
				penetracion = null;
				return;
			}
			((IPenetracionPartsSetter)temp).estimulanteParte = parteQuePuedeEstimular;
			temp.tipo = informer.@enum;
			penetracion = temp;
			if (penetracion != null)
			{
				m_penetracionesEnFrame.Add(penetracion);
			}
		}

		private void ProcesarSingleInv(ICharacter main, Penetracion Penetracion, IPenetrationInformerV2 informer)
		{
			if (informer.CargarPenetracionAEstimuloInvertido(main, Penetracion.estimuloInverted, Penetracion.estimulo, Penetracion.estimulanteParte))
			{
				ParteQuePuedeEstimular estimulanteParteInvertida;
				switch (Penetracion.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed))
				{
				case ParteDelCuerpoHumano.bocaInterno:
					estimulanteParteInvertida = ParteQuePuedeEstimular.boca;
					break;
				case ParteDelCuerpoHumano.vag:
					estimulanteParteInvertida = ParteQuePuedeEstimular.propSexToy;
					break;
				case ParteDelCuerpoHumano.ano:
					estimulanteParteInvertida = ParteQuePuedeEstimular.noEspecificada;
					break;
				default:
					Debug.LogException(new ArgumentOutOfRangeException(Penetracion.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString()));
					return;
				}
				((IPenetracionPartsSetter)Penetracion).estimulanteParteInvertida = estimulanteParteInvertida;
			}
		}
	}
}
