using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas.Skins
{
	[RequireComponent(typeof(HitSkinBasica))]
	public class SkinSensibleASemen : CustomUpdatedMonobehaviourBase, ISemenRegistrable
	{
		public sealed class TocadoPorSemenDeChar : TocadoPorSemenDeCharacter<ICharacter, HitSkinBasica>
		{
			public TocadoPorSemenDeChar(TipoDeSemen paraTipo, HitSkinBasica estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, SkinSensibleASemen skin)
				: base(paraTipo, estimulado, PrioridadesDeObjetoEstimulado, skin)
			{
			}

			protected override object ParceEstimulante(object estimulante)
			{
				if (estimulante is Penis)
				{
					return ((Penis)estimulante).inmediateOwner;
				}
				return estimulante;
			}

			protected override bool TryGetParteDelCuerpoHumanoDeObjectoPenetrado(IPenetrable penetrado, out ParteDelCuerpoHumano parte)
			{
				parte = ParteDelCuerpoHumano.pecho;
				if (!base.estimulado.requiereBodyPartEnumCalculo.HasValue)
				{
					return false;
				}
				parte = base.estimulado.requiereBodyPartEnumCalculo.Value.ParseAParteHumana();
				return true;
			}
		}

		public bool debugDraw;

		private HitSkinBasica m_HitSkinBasica;

		[Obsolete("", true)]
		private ParticulasDeSemenParaSkins m_ParticulasDeSemenParaSkins;

		private List<SemenHit> m_hits = new List<SemenHit>();

		private SimplePoolDeClearables<SemenHit> m_poolDeSemenHits = new SimplePoolDeClearables<SemenHit>();

		private TocadoPorSemenDeChar m_TocadoPorSemenDeMaleChar;

		private TocadoPorSemenDeChar m_TocadoPorWaterDeMaleChar;

		private TocadoPorSemenDeChar m_TocadoPorLubeDeMaleChar;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		private static List<ParteDelCuerpoHumano> m_TempParteDelCuerpoHumano = new List<ParteDelCuerpoHumano>();

		public sealed override int updateEvent1Index => 69;

		public HitSkinBasica hitSkinBasica => m_HitSkinBasica;

		public List<SemenHit> hits => m_hits;

		public TocadoPorSemenDeChar tocadoPorSemenDeMaleChar => m_TocadoPorSemenDeMaleChar;

		public TocadoPorSemenDeChar tocadoPorWaterDeMaleChar => m_TocadoPorWaterDeMaleChar;

		public TocadoPorSemenDeChar tocadoPorLubeDeMaleChar => m_TocadoPorLubeDeMaleChar;

		public event Action<SemenHit> onContactoRegistrado;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HitSkinBasica = GetComponent<HitSkinBasica>();
			if (m_HitSkinBasica == null)
			{
				throw new ArgumentNullException("m_HitSkinBasica", "m_HitSkinBasica null reference.");
			}
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			m_TocadoPorSemenDeMaleChar = new TocadoPorSemenDeChar(TipoDeSemen.semen, m_HitSkinBasica, m_PrioridadesDeObjetoEstimulado, this);
			m_TocadoPorWaterDeMaleChar = new TocadoPorSemenDeChar(TipoDeSemen.water, m_HitSkinBasica, m_PrioridadesDeObjetoEstimulado, this);
			m_TocadoPorLubeDeMaleChar = new TocadoPorSemenDeChar(TipoDeSemen.lubricante, m_HitSkinBasica, m_PrioridadesDeObjetoEstimulado, this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Clear();
		}

		private void Clear()
		{
			for (int i = 0; i < m_hits.Count; i++)
			{
				m_poolDeSemenHits.ReturnItem(m_hits[i]);
			}
			m_hits.Clear();
		}

		public sealed override void OnUpdateEvent1()
		{
			m_TocadoPorSemenDeMaleChar.Update_();
			m_TocadoPorWaterDeMaleChar.Update_();
			m_TocadoPorLubeDeMaleChar.Update_();
			Clear();
		}

		public void RegistrarContacto(IPeneSimple Owner, TipoDeSemen tipo, Vector3 wPosition, Vector3 wNormal, Vector3 velocity, IReadOnlyList<BodyPartEnum> impactadas)
		{
			ParteDelCuerpoHumano parteImpactada;
			if (impactadas == null || impactadas.Count == 0)
			{
				HitSkin hitSkin = m_HitSkinBasica as HitSkin;
				if (hitSkin != null)
				{
					parteImpactada = Singleton<FemaleHeroBodyPartHitCalculador>.instance.DefaultResult(hitSkin.hitParte).ParseAParteHumana();
				}
				else
				{
					if (!m_HitSkinBasica.requiereBodyPartEnumCalculo.HasValue)
					{
						return;
					}
					parteImpactada = m_HitSkinBasica.requiereBodyPartEnumCalculo.Value.ParseAParteHumana();
				}
			}
			else
			{
				try
				{
					for (int i = 0; i < impactadas.Count; i++)
					{
						m_TempParteDelCuerpoHumano.Add(impactadas[i].ParseAParteHumana());
					}
					parteImpactada = m_TempParteDelCuerpoHumano.ObtenerLaDeMayorPrioridadTactilFixed(Sexo.femenino);
				}
				finally
				{
					m_TempParteDelCuerpoHumano.Clear();
				}
			}
			SemenHit item = m_poolDeSemenHits.GetItem();
			item.parteImpactada = parteImpactada;
			item.tipo = tipo;
			item.velocidad = velocity.magnitude;
			item.pene = Owner;
			item.intersection = wPosition;
			item.normal = wNormal;
			m_hits.Add(item);
			this.onContactoRegistrado?.Invoke(item);
		}

		[Obsolete("", true)]
		private float ObtenerVelocidad(int count, List<ParticleCollisionEvent> collisionEvents, out Vector3 punto, out Vector3 normal)
		{
			float num = 0f;
			punto = Vector3.zero;
			normal = Vector3.zero;
			int num2 = Mathf.Min(count, 5);
			for (int i = 0; i < num2; i++)
			{
				ParticleCollisionEvent particleCollisionEvent = collisionEvents[i];
				num += particleCollisionEvent.velocity.magnitude;
				punto += particleCollisionEvent.intersection;
				normal += particleCollisionEvent.normal;
			}
			punto /= (float)num2;
			normal = normal.normalized;
			return num / (float)num2;
		}

		[Obsolete("", true)]
		private BodyPartEnum ObtenerPartEnum(HitSkin skin, int count, List<ParticleCollisionEvent> collisionEvents)
		{
			if (count <= 0)
			{
				return Singleton<FemaleHeroBodyPartHitCalculador>.instance.DefaultResult(skin.hitParte);
			}
			bool queriesHitBackfaces = Physics.queriesHitBackfaces;
			Physics.queriesHitBackfaces = true;
			int num = Mathf.Min(count, 5);
			bool flag = false;
			Vector3 zero = Vector3.zero;
			Vector3 vector = Vector3.zero;
			float num2 = 0.1f;
			try
			{
				for (int i = 0; i < num; i++)
				{
					ParticleCollisionEvent particleCollisionEvent = collisionEvents[i];
					Collider collider = particleCollisionEvent.colliderComponent as Collider;
					if (collider == null)
					{
						continue;
					}
					if (!m_HitSkinBasica.skinCollidersSet.Contains(collider))
					{
						Debug.LogWarning("Hit skin: " + m_HitSkinBasica.name + ". no contiene collider: " + collider.name, collider);
						continue;
					}
					Ray ray = new Ray(particleCollisionEvent.intersection + particleCollisionEvent.normal * 0.02f, -particleCollisionEvent.normal);
					_ = debugDraw;
					if (collider.Raycast(ray, out var hitInfo, 0.04f) && Singleton<FemaleHeroBodyPartHitCalculador>.instance.CalcularParteImpactada(skin.hitParte, hitInfo, out var result))
					{
						_ = debugDraw;
						return result;
					}
				}
				flag = true;
				int num3 = Mathf.Min(count, 30);
				for (int j = 0; j < num3; j++)
				{
					ParticleCollisionEvent particleCollisionEvent2 = collisionEvents[j];
					zero += particleCollisionEvent2.intersection;
					vector += particleCollisionEvent2.normal;
				}
				zero /= (float)num3;
				vector = vector.normalized;
				for (int k = 0; k < 3; k++)
				{
					float num4 = num2 * (float)(k + 1);
					for (int l = 0; l < m_HitSkinBasica.skinColliders.Count; l++)
					{
						Collider collider2 = m_HitSkinBasica.skinColliders[l];
						if (!(collider2 == null))
						{
							Ray ray2 = new Ray(zero + vector * (num4 * 0.5f), -vector);
							_ = debugDraw;
							if (collider2.Raycast(ray2, out var hitInfo2, num4) && Singleton<FemaleHeroBodyPartHitCalculador>.instance.CalcularParteImpactada(skin.hitParte, hitInfo2, out var result2))
							{
								_ = debugDraw;
								return result2;
							}
						}
					}
				}
			}
			finally
			{
				Physics.queriesHitBackfaces = queriesHitBackfaces;
			}
			Debug.LogError("Nose encontro BodyPartEnum de hit de particulas de semen chocando", this);
			if (Application.isEditor)
			{
				HashSet<Component> hashSet = new HashSet<Component>();
				for (int m = 0; m < num; m++)
				{
					ParticleCollisionEvent particleCollisionEvent3 = collisionEvents[m];
					new Ray(particleCollisionEvent3.intersection + particleCollisionEvent3.normal * 0.02f, -particleCollisionEvent3.normal);
					hashSet.Add(particleCollisionEvent3.colliderComponent);
				}
				if (flag)
				{
					for (int n = 0; n < 3; n++)
					{
						float num5 = num2 * (float)(n + 1);
						for (int num6 = 0; num6 < m_HitSkinBasica.skinColliders.Count; num6++)
						{
							new Ray(zero + vector * (num5 * 0.5f), -vector);
						}
					}
				}
				Debug.LogError("Particulas Chocando Contra:", this);
				foreach (Component item in hashSet)
				{
					Debug.LogError(item.name, item);
				}
				Debug.Break();
			}
			return Singleton<FemaleHeroBodyPartHitCalculador>.instance.DefaultResult(skin.hitParte);
		}
	}
}
