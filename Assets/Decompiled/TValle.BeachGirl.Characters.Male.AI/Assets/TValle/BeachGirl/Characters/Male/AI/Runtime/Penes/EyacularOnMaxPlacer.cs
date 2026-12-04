using System;
using System.Collections;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Buffers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Penes
{
	public class EyacularOnMaxPlacer : AplicableCustomMonobehaviour, IBufferDeMaxValueListiner
	{
		[ReadOnlyUI]
		[SerializeField]
		private Penis m_penis;

		[ReadOnlyUI]
		[SerializeField]
		private PlacerMale m_placer;

		private BufferDeMaxEmocion m_buffer;

		[ReadOnlyUI]
		[SerializeField]
		private SemenParaPene m_particulas;

		[Obsolete("", true)]
		public float particleGrabModPorPenetrando = 0.01f;

		[Obsolete("", true)]
		public float particleVelModPorPenetrando = 0.1f;

		[Obsolete("", true)]
		public float particleCantidadModPorPenetrando = 0.2f;

		public float angleChangeOnEmit = 15f;

		public float angleReduccionVelocidad = 20f;

		private ModificadorDeFloat m_angleChangeMod;

		private CoroutineCapsule m_CoroutineReducirAngulo;

		private ModificadorDeBool m_puedeReducir;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			int c = 0;
			while (m_penis == null || !m_penis.isStared)
			{
				if (m_penis == null)
				{
					m_penis = this.GetComponentEnCharacter<Penis>(includeInactive: true);
				}
				c++;
				if (c > 100)
				{
					break;
				}
				yield return null;
			}
			if (m_penis == null)
			{
				throw new ArgumentNullException("m_penis", "m_penis null reference.");
			}
			m_placer = this.GetComponentEnCharacter<PlacerMale>();
			if (m_placer == null)
			{
				throw new ArgumentNullException("m_placer", "m_placer null reference.");
			}
			m_buffer = m_placer.GetComponent<BufferDeMaxEmocion>();
			if (m_buffer == null)
			{
				throw new ArgumentNullException("m_buffer", "m_buffer null reference.");
			}
			m_particulas = this.GetComponentEnCharacter<SemenParaPene>();
			if (m_particulas == null)
			{
				throw new ArgumentNullException("m_particulas", "m_particulas null reference.");
			}
			ReductorDeEmocionValueEnMaxEmocionValue componentInChildren = m_placer.GetComponentInChildren<ReductorDeEmocionValueEnMaxEmocionValue>();
			m_puedeReducir = componentInChildren.puedeReducirValue.ObtenerModificadorNotNull(this);
			m_particulas.eyaculated += M_particulas_eyaculated;
			m_particulas.emiting += M_particulas_emiting;
			m_particulas.emited += M_particulas_emited;
			m_buffer.Add(this);
			m_CoroutineReducirAngulo = new CoroutineCapsule(this, new CoroutineCapsuleConfig
			{
				autoRestart = false
			});
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_particulas != null)
			{
				m_particulas.eyaculated -= M_particulas_eyaculated;
				m_particulas.emiting -= M_particulas_emiting;
				m_particulas.emited -= M_particulas_emited;
			}
			m_puedeReducir?.TryRemoverDeOwner();
			m_buffer?.Remove(this);
		}

		void IBufferDeMaxValueListiner.OnEnqueue()
		{
		}

		bool IBufferDeMaxValueListiner.OnMaxValue()
		{
			if (!base.isActiveAndEnabled)
			{
				return true;
			}
			if (m_penis.hidden)
			{
				return true;
			}
			if (m_particulas.eyaculando)
			{
				return false;
			}
			m_puedeReducir.valor.valor = false;
			m_angleChangeMod = m_penis.anguloContraGravedadAdder.ObtenerModificadorNotNull(this);
			if (!m_particulas.TryEyacular(1f.Random(0.1f), 1f.Random(0.1f)))
			{
				return false;
			}
			m_CoroutineReducirAngulo.Start(ReducirAnglePenisCourutine());
			return true;
		}

		private void M_particulas_emiting(int cantidadDeParticulas, int cantidadDeEmiciones, int currentEmicion, ref SemenParaPene.EmitingMods mods, SemenParaPene sender)
		{
			if (m_penis.wasBlocked)
			{
				mods.Abort();
			}
		}

		private void M_particulas_emited(int cantidadDeParticulas, int cantidadDeEmiciones, int currentEmicion, ref SemenParaPene.EmitingMods mods, SemenParaPene sender)
		{
			float num = (1f - Mathf.InverseLerp(1f, cantidadDeEmiciones, currentEmicion)).OutPow(2f);
			m_angleChangeMod.valor.valor += num * angleChangeOnEmit.Random(0.2f);
		}

		private IEnumerator ReducirAnglePenisCourutine()
		{
			while (true)
			{
				yield return null;
				m_angleChangeMod.valor.valor = Mathf.MoveTowards(m_angleChangeMod.valor.valor, 0f, Time.deltaTime * angleReduccionVelocidad);
			}
		}

		private void M_particulas_eyaculated(SemenParaPene obj)
		{
			if (m_CoroutineReducirAngulo.ejecutandose)
			{
				m_CoroutineReducirAngulo.Stop();
			}
			m_puedeReducir.valor.valor = true;
			m_angleChangeMod?.TryRemoverDeOwner();
			m_angleChangeMod = null;
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Eyacular"
			};
		}

		protected override void OnAplicar()
		{
			if (base.isStared)
			{
				((IBufferDeMaxValueListiner)this).OnMaxValue();
			}
		}

		string IBufferDeMaxValueListiner.name => base.name;
	}
}
