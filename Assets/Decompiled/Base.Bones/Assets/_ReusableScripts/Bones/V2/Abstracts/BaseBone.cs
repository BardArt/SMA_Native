using Assets._ReusableScripts.Bones.V2.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2.Abstracts
{
	public abstract class BaseBone : CustomUpdatedMonobehaviourBase
	{
		public bool controlaPosicionLocal;

		public bool controlaRotacionLocal;

		public bool controlaScalaLocal;

		public bool ignorarLocalScalaDeParent;

		public float modificadoresPositionWeigth = 1f;

		public float modificadoresPositionWeigth2;

		public float modificadoresRotationWeigth = 1f;

		public float modificadoresRotationWeigth2;

		public float modificadoresEscaleWeigth = 1f;

		public float modificadorSpeedNext = 1f;

		private ModificableDePosicionLocalDeBone m_modificablePosicionLocal;

		private ModificableDeRotationLocalDeBone m_modificableRotationLocal;

		private ModificableDeScalaLocalDeBone m_modificableScalaLocal;

		public override int updateEvent2Index => 51;

		public abstract Vector3 initialLocalPosition { get; }

		public abstract Vector3 initialLocalScale { get; }

		public abstract Vector3 parentInitialLocalScale { get; }

		public abstract Quaternion initialLocalRotation { get; }

		public abstract RootBone rootBone { get; }

		public abstract bool isRoot { get; }

		public Vector3 currentLocalScaleMod
		{
			get
			{
				Vector3 otro = initialLocalScale;
				return base.transform.localScale.Dividir(otro);
			}
		}

		public Vector3 parentCurrentLocalScaleMod
		{
			get
			{
				Vector3 otro = parentInitialLocalScale;
				return base.transform.parent.localScale.Dividir(otro);
			}
		}

		public ModificableDePosicionLocalDeBone modificableDePosicionLocal
		{
			get
			{
				if ((object)m_modificablePosicionLocal == null)
				{
					m_modificablePosicionLocal = this.GetComponentNotNull<ModificableDePosicionLocalDeBone>();
				}
				return m_modificablePosicionLocal;
			}
		}

		public ModificableDeRotationLocalDeBone modificableDeRotationLocal
		{
			get
			{
				if ((object)m_modificableRotationLocal == null)
				{
					m_modificableRotationLocal = this.GetComponentNotNull<ModificableDeRotationLocalDeBone>();
				}
				return m_modificableRotationLocal;
			}
		}

		public ModificableDeScalaLocalDeBone modificableDeScalaLocal
		{
			get
			{
				if ((object)m_modificableScalaLocal == null)
				{
					m_modificableScalaLocal = this.GetComponentNotNull<ModificableDeScalaLocalDeBone>();
				}
				return m_modificableScalaLocal;
			}
		}

		public void Actualziar()
		{
			float num = modificadorSpeedNext;
			ActualziarPosition();
			modificadorSpeedNext = num;
			ActualizarRotacion();
			modificadorSpeedNext = num;
			ActualizarScala();
			modificadorSpeedNext = 1f;
		}

		public void ActualziarPosition()
		{
			if (controlaPosicionLocal && m_modificablePosicionLocal != null)
			{
				m_modificablePosicionLocal.w1 = Mathf.MoveTowards(m_modificablePosicionLocal.w1, modificadoresPositionWeigth, Time.deltaTime * 4f * modificadorSpeedNext);
				m_modificablePosicionLocal.w2 = Mathf.MoveTowards(m_modificablePosicionLocal.w2, modificadoresPositionWeigth2, Time.deltaTime * 4f * modificadorSpeedNext);
				m_modificablePosicionLocal.Actualziar();
			}
			modificadorSpeedNext = 1f;
		}

		public void ActualizarRotacion()
		{
			if (controlaRotacionLocal && m_modificableRotationLocal != null)
			{
				m_modificableRotationLocal.w1 = Mathf.MoveTowards(m_modificableRotationLocal.w1, modificadoresRotationWeigth, Time.deltaTime * 4f * modificadorSpeedNext);
				m_modificableRotationLocal.w2 = Mathf.MoveTowards(m_modificableRotationLocal.w2, modificadoresRotationWeigth2, Time.deltaTime * 4f * modificadorSpeedNext);
				m_modificableRotationLocal.Actualizar();
			}
			modificadorSpeedNext = 1f;
		}

		public void ActualizarScala()
		{
			if (controlaScalaLocal && m_modificableScalaLocal != null)
			{
				m_modificableScalaLocal.w = Mathf.MoveTowards(m_modificableScalaLocal.w, modificadoresEscaleWeigth, Time.deltaTime * 4f * modificadorSpeedNext);
				m_modificableScalaLocal.Actualizar();
			}
			modificadorSpeedNext = 1f;
		}

		public override void OnUpdateEvent2()
		{
			Actualziar();
		}
	}
}
