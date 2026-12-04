using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Estimulos;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	public class TouchedBy<TtocanteObjeto, TownerSiendoTocado, Tcollision, Ttoque> : EstimuledBy<Ttoque, TtocanteObjeto, TownerSiendoTocado>, ITouchedByCharacter where TtocanteObjeto : TocanteObjeto where TownerSiendoTocado : MonoBehaviour, ISideable, IBoneReferenceable where Tcollision : ColisionBasicaV2, new() where Ttoque : TouchedBy<TtocanteObjeto, TownerSiendoTocado, Tcollision, Ttoque>.TouchStats, new()
	{
		public class Config
		{
			public BuscarEn buscarEn;

			public bool buscarEnPadres;
		}

		public enum BuscarEn
		{
			colliders,
			rigids
		}

		[Serializable]
		public class TouchStats : Touch, IClearable
		{
			private static HashSet<Rigidbody> RigidTemp = new HashSet<Rigidbody>();

			private static HashSet<Collider> ColliderTemp = new HashSet<Collider>();

			public TtocanteObjeto subject => (TtocanteObjeto)base.estimulante;

			public TownerSiendoTocado touched => (TownerSiendoTocado)base.estimulado;

			public Transform touchingTransform => base.transformEstimulante;

			public Transform touchedBone => base.transformEstimulado;

			public List<Tcollision> collisions { get; private set; }

			public override void Clear()
			{
				base.Clear();
				base.maxMaxEmulatedRelativeStepVelocity = 0f;
				base.maxTotalEmulatedRelativeStepVelocity = 0f;
				base.side = Side.none;
				if (base.colliders != null)
				{
					base.colliders.Clear();
				}
				if (base.rigids != null)
				{
					base.rigids.Clear();
				}
				if (collisions != null)
				{
					collisions.Clear();
				}
				base.tipoDeEstimulo = TipoDeEstimulo.tactil;
			}

			protected virtual void CargarPartesTocadas()
			{
				throw new NotImplementedException();
			}

			public virtual void Poblar(TtocanteObjeto touchingMono, TownerSiendoTocado touchedMono, IParteDelCuerpoHumanoPrioridades touchedMonoPrioridades, List<Tcollision> collisionesDelToque, bool limpiar)
			{
				if (base.colliders == null)
				{
					base.colliders = new List<Collider>(10);
				}
				if (base.rigids == null)
				{
					base.rigids = new List<Rigidbody>(10);
				}
				if (collisions == null)
				{
					collisions = new List<Tcollision>(10);
				}
				if (limpiar)
				{
					Clear();
				}
				try
				{
					int num = 0;
					float num2 = 0f;
					float num3 = 0f;
					Vector3 zero = Vector3.zero;
					Vector3 zero2 = Vector3.zero;
					Vector3 zero3 = Vector3.zero;
					Vector3 value = default(Vector3);
					Vector3 vector = default(Vector3);
					Vector3 zero4 = Vector3.zero;
					Vector3 zero5 = Vector3.zero;
					bool esParaCollisionesConPhysicsEngine = TouchedBy<TtocanteObjeto, TownerSiendoTocado, Tcollision, Ttoque>.esParaCollisionesConPhysicsEngine;
					if (collisionesDelToque.Count == 0)
					{
						throw new NotSupportedException();
					}
					int num4 = 0;
					for (int i = 0; i < collisionesDelToque.Count; i++)
					{
						Tcollision val = collisionesDelToque[i];
						if (!val.poblado)
						{
							throw new NotSupportedException("no se puede usar una collision no poblada.");
						}
						Vector3 normalized = val.normalDeSuperficie.ObtenerVectorGlobal().normalized;
						Vector3 vector2 = val.point.ObtenerVectorGlobal();
						if (i <= 0 || !(vector + normalized == Vector3.zero))
						{
							value += vector2;
							vector += normalized;
							num4++;
							if (val.rigidbodyChocandonos != null && RigidTemp.Add(val.rigidbodyChocandonos))
							{
								base.rigids.Add(val.rigidbodyChocandonos);
							}
							if (ColliderTemp.Add(val.colliderChocandonos))
							{
								base.colliders.Add(val.colliderChocandonos);
							}
							collisions.Add(val);
							if (num2 < val.velocidadMagEmuladaRelativa)
							{
								num2 = val.velocidadMagEmuladaRelativa;
							}
							zero += val.nosotrosVelocitySaver.metrosPorSegundo;
							zero2 += val.otherVelocitySaver.metrosPorSegundo;
							zero3 += val.velocidadEmuladaRelativa;
							num3 += val.velocidadMagEmuladaRelativa;
							if (TouchedBy<TtocanteObjeto, TownerSiendoTocado, Tcollision, Ttoque>.esParaCollisionesConPhysicsEngine)
							{
								ColisionPhysicaV2 colisionPhysicaV = val as ColisionPhysicaV2;
								zero4 += colisionPhysicaV.data.impulse;
								zero5 += colisionPhysicaV.data.relativeVelocity;
								num += colisionPhysicaV.data.contactCount;
							}
							else
							{
								num++;
							}
						}
					}
					if (collisions.Count == 0 || num4 == 0)
					{
						throw new InvalidOperationException();
					}
					if (vector == Vector3.zero)
					{
						throw new NotSupportedException();
					}
					vector = vector.normalized;
					value /= (float)num4;
					zero /= (float)num4;
					zero2 /= (float)num4;
					zero3 /= (float)num4;
					zero4 /= (float)num4;
					zero5 /= (float)num4;
					Transform transform = ((base.rigids.Count != 0 && touchingMono.tipo != ObjetoEstimulante.Tipo.collider) ? base.rigids[0].transform : base.colliders[0].transform);
					DefinirReferencias(touchedMono, touchedMonoPrioridades, touchingMono, transform, null);
					DefinirTransformsYVectores(touched.bone, vector, value);
					base.maxMaxEmulatedRelativeStepVelocity = num2;
					base.maxTotalEmulatedRelativeStepVelocity = num3;
					base.side = ObtenerSide(touchingMono, touchedMono, collisionesDelToque);
					CargarPartesTocadas();
					base.tipoDeEstimulo = TipoDeEstimulo.tactil;
					base.velocidadEstimuladoEmulada = zero;
					base.velocidadEstimulanteEmulada = zero2;
					base.velocidadRelativaEmulada = zero3;
					base.velocidadRelativaPhysics = zero5;
					base.velocidadRelativaPhysicsMagnitud = zero5.magnitude;
					base.impulsoPhysics = zero4;
					base.esDePhysicsEngine = esParaCollisionesConPhysicsEngine;
					base.cantidadDeContanctos = num;
				}
				finally
				{
					RigidTemp.Clear();
					ColliderTemp.Clear();
				}
			}

			protected virtual Side ObtenerSide(TtocanteObjeto sub, TownerSiendoTocado owner, List<Tcollision> cols)
			{
				return owner.side;
			}

			private static float Energia(float sqrVelocidad, float masa)
			{
				return 0.5f * masa * sqrVelocidad;
			}
		}

		public static readonly bool esParaCollisionesConPhysicsEngine;

		private IHistorialColisiones<Tcollision> m_historial;

		private Config m_config;

		private SimplePoolDeCollection<List<Tcollision>, Tcollision> m_poolDeListaDeCollisiones;

		private Dictionary<TtocanteObjeto, List<Tcollision>> m_collisionesDeTipo = new Dictionary<TtocanteObjeto, List<Tcollision>>();

		private SimplePoolDeCollection<List<TtocanteObjeto>, TtocanteObjeto> m_poolDeListaDeTocantes;

		private Dictionary<ICharacter, List<TtocanteObjeto>> m_tocantesRegistradosDeCharacter = new Dictionary<ICharacter, List<TtocanteObjeto>>();

		private List<Tcollision> m_listCollisionsTemp = new List<Tcollision>();

		protected sealed override bool clearBeforeUpdating => true;

		protected sealed override bool soloUnCalculoPorFrame => true;

		protected sealed override bool syncUpdate => true;

		protected sealed override float maxTimeWaitingAsyncUpdate => 0f;

		static TouchedBy()
		{
			esParaCollisionesConPhysicsEngine = typeof(ColisionPhysicaV2).IsAssignableFrom(typeof(Tcollision));
		}

		public TouchedBy(TownerSiendoTocado owner, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, IHistorialColisiones<Tcollision> historial, Config config)
			: base(owner, PrioridadesDeObjetoEstimulado)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config", "config null reference.");
			}
			if (historial == null)
			{
				throw new ArgumentNullException("historial", "historial null reference.");
			}
			m_historial = historial;
			m_config = config;
			m_poolDeListaDeCollisiones = new SimplePoolDeCollection<List<Tcollision>, Tcollision>();
			m_poolDeListaDeTocantes = new SimplePoolDeCollection<List<TtocanteObjeto>, TtocanteObjeto>();
		}

		protected override bool AsyncUpdating()
		{
			return false;
		}

		protected sealed override bool OnUpdating()
		{
			if (base.OnUpdating())
			{
				return m_historial.lastStateCount > 0;
			}
			return false;
		}

		protected sealed override void LoadEstimulantes(List<TtocanteObjeto> resultado)
		{
			m_historial.InLastStateGetBy(resultado, m_config.buscarEnPadres, m_config.buscarEn == BuscarEn.rigids, m_listCollisionsTemp);
		}

		public override bool EstaIgnorandoA(TtocanteObjeto estimulante)
		{
			if (base.EstaIgnorandoA(estimulante))
			{
				return true;
			}
			return estimulante.deshabilitadoParaTocar;
		}

		protected sealed override bool EstimulanteCargadoEsValido(TtocanteObjeto estimulante, int index)
		{
			Tcollision item = m_listCollisionsTemp[index];
			List<Tcollision> item2 = m_poolDeListaDeCollisiones.GetItem();
			item2.Add(item);
			m_collisionesDeTipo.Add(estimulante, item2);
			return true;
		}

		protected sealed override void OnEstimulanteDuplicado(TtocanteObjeto estimulante, int index)
		{
			Tcollision item = m_listCollisionsTemp[index];
			m_collisionesDeTipo[estimulante].Add(item);
		}

		protected sealed override void OnEstimulanteIgnorado(TtocanteObjeto estimulante)
		{
		}

		protected sealed override void PoblarEstimuloDeEstimulante(TtocanteObjeto estimulante, Ttoque emptyEstimulo)
		{
			emptyEstimulo.Poblar(collisionesDelToque: m_collisionesDeTipo[estimulante], touchingMono: estimulante, touchedMono: base.estimulado, touchedMonoPrioridades: base.prioridadesDeObjetoEstimulado, limpiar: true);
		}

		protected sealed override void OnUpdated()
		{
			for (int i = 0; i < objetosEstimulantes.Count; i++)
			{
				TtocanteObjeto val = objetosEstimulantes[i] as TtocanteObjeto;
				ICharacter character = val?.character;
				if (character != null)
				{
					if (!m_tocantesRegistradosDeCharacter.TryGetValue(character, out var value))
					{
						value = m_poolDeListaDeTocantes.GetItem();
						m_tocantesRegistradosDeCharacter.Add(character, value);
					}
					value.Add(val);
				}
			}
			base.OnUpdated();
		}

		protected sealed override void FinallyUpdated()
		{
			m_listCollisionsTemp.Clear();
		}

		public bool ContieneEstimulosDeCharacter<T_estimulo>(ICharacter estimulanteCharacter, List<T_estimulo> estimulosResultado) where T_estimulo : InteracionEstimulanteBasica
		{
			bool result = false;
			if (!m_tocantesRegistradosDeCharacter.TryGetValue(estimulanteCharacter, out var value))
			{
				return false;
			}
			for (int i = 0; i < value.Count; i++)
			{
				TtocanteObjeto estimulante = value[i];
				if (ContieneEstimuloV3<T_estimulo>(estimulante, out var estimulo))
				{
					estimulosResultado.Add(estimulo);
					result = true;
				}
			}
			return result;
		}

		public bool TryInyectar<T_estimulo>(ICharacter estimulanteCharacter, TtocanteObjeto tocante, T_estimulo estimulo) where T_estimulo : InteracionEstimulanteBasica
		{
			if (estimulosDeObjetosEstimulante.Contains(tocante))
			{
				return false;
			}
			if (!m_tocantesRegistradosDeCharacter.TryGetValue(estimulanteCharacter, out var value))
			{
				value = new List<TtocanteObjeto>();
				value.Add(tocante);
				m_tocantesRegistradosDeCharacter.Add(estimulanteCharacter, value);
			}
			else if (!value.Contains(tocante))
			{
				value.Add(tocante);
			}
			estimulosDeObjetosEstimulante.Add(tocante, estimulo);
			return true;
		}

		protected sealed override bool Clearing()
		{
			foreach (KeyValuePair<TtocanteObjeto, List<Tcollision>> item in m_collisionesDeTipo)
			{
				m_poolDeListaDeCollisiones.ReturnItem(item.Value);
			}
			m_collisionesDeTipo.Clear();
			foreach (KeyValuePair<ICharacter, List<TtocanteObjeto>> item2 in m_tocantesRegistradosDeCharacter)
			{
				m_poolDeListaDeTocantes.ReturnItem(item2.Value);
			}
			m_tocantesRegistradosDeCharacter.Clear();
			return true;
		}

		protected sealed override void Cleared()
		{
		}

		protected override object ParceEstimulante(object estimulante)
		{
			return estimulante;
		}
	}
}
