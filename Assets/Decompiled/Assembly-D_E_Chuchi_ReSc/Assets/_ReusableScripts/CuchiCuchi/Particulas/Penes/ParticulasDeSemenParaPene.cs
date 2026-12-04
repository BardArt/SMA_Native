using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas.Penes
{
	[Obsolete("", true)]
	public class ParticulasDeSemenParaPene : AplicableBehaviour
	{
		public struct EmitingMods
		{
			private bool m_abort;

			public LayerMask layerMask;

			public float cantidad;

			public float velocidad;

			public float gravedad;

			public static EmitingMods @default => new EmitingMods
			{
				cantidad = 1f,
				velocidad = 1f,
				gravedad = 1f,
				layerMask = 0
			};

			public bool aborting => m_abort;

			public void Abort()
			{
				m_abort = true;
			}
		}

		public delegate void EmitingHandler(int cantidadDeParticulas, int cantidadDeEmiciones, int currentEmicion, ref EmitingMods mod, ParticulasDeSemenParaPene sender);

		public Transform followTarget;

		public Quaternion followRotationOffset;

		private ParticleSystem m_ParticleSystem;

		private Penis m_pene;

		private CoroutineCapsule eyac;

		private WaitForFixedUpdate waitFixed = new WaitForFixedUpdate();

		private SemenParticles m_SemenParticles;

		public int cantidadDeContracciones = 6;

		public int cantidadDeEmiciones = 150;

		public float eyaculacionContraccionCoolDown = 0.666f;

		public float eyaculacionAumentoCoolDownPorCadaContraccion = 1.33f;

		public float eyaculacionDisminicionDeParticulasPorCadaContraccion = 0.666f;

		public float eyaculacionDisminicionDeVelocidadPorCadaContraccion = 0.666f;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_eyaculando;

		[SerializeField]
		private float m_startGravity;

		[SerializeField]
		private float m_startSpeedMin;

		[SerializeField]
		private float m_startSpeedMax;

		private ParticleSystem.MinMaxCurve m_defaultStartSpeed;

		private ParticleSystem.MinMaxCurve m_defaultStartGravity;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.fixedUpdate1;

		public Penis penis => m_pene;

		public bool eyaculando => m_eyaculando;

		public override string aplicarButtonString => "Eyacular";

		public event Action<ParticulasDeSemenParaPene> eyaculating;

		public event Action<ParticulasDeSemenParaPene> eyaculated;

		public event EmitingHandler emiting;

		public event EmitingHandler emited;

		protected override void AwakeUnityEvent()
		{
			m_eyaculando = false;
			base.AwakeUnityEvent();
			eyac = new CoroutineCapsule(this);
			SetInicializable();
			SetManualStart();
		}

		public void Init(Penis pene)
		{
			if (pene == null)
			{
				throw new ArgumentNullException("pene", "pene null reference.");
			}
			m_pene = pene;
			if (pene.isStared)
			{
				Iniciar();
			}
			else
			{
				pene.stared += Pene_stared;
			}
		}

		private void Pene_stared(object obj)
		{
			Iniciar();
		}

		private void Iniciar()
		{
			Transform tipBone = m_pene.penisLinearChain.tipBone;
			if (tipBone == null)
			{
				throw new ArgumentNullException("tip", "tip null reference.");
			}
			base.transform.rotation = tipBone.rotation;
			base.transform.position = tipBone.position;
			base.transform.localScale = Vector3.one;
			followTarget = tipBone;
			m_ParticleSystem = UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.semenParaPene);
			m_ParticleSystem.name = "Semen De " + m_pene.name;
			m_ParticleSystem.transform.parent = base.transform;
			m_ParticleSystem.transform.localRotation = Quaternion.identity;
			m_ParticleSystem.transform.localPosition = Vector3.zero;
			m_ParticleSystem.transform.localScale = Vector3.one;
			m_SemenParticles = m_ParticleSystem.GetComponent<SemenParticles>();
			m_defaultStartSpeed = m_ParticleSystem.main.startSpeed;
			m_defaultStartSpeed.mode = ParticleSystemCurveMode.TwoConstants;
			m_startSpeedMin = m_defaultStartSpeed.constantMin;
			m_startSpeedMax = m_defaultStartSpeed.constantMax;
			m_defaultStartGravity = m_ParticleSystem.main.gravityModifier;
			m_defaultStartGravity.mode = ParticleSystemCurveMode.Constant;
			m_startGravity = m_defaultStartGravity.constant;
			if (m_SemenParticles == null)
			{
				throw new ArgumentNullException("m_SemenParticles", "m_SemenParticles null reference.");
			}
			ParticleSystem.MainModule main = m_ParticleSystem.main;
			main.playOnAwake = false;
			m_ParticleSystem.gameObject.SetActive(value: false);
			m_ParticleSystem.gameObject.SetActive(value: true);
			m_ParticleSystem.Stop();
			Initialize();
			ManualStart();
		}

		public void Eyacular(float cantidadMod = 1f, float velMod = 1f, float grabMod = 1f)
		{
			if (!eyac.ejecutandose && !m_eyaculando)
			{
				eyac.Start(EyacCo(cantidadMod, velMod, grabMod));
			}
		}

		private IEnumerator EyacCo(float cantidadMod, float velMod, float gravMod)
		{
			m_eyaculando = true;
			float num = 1f.Random(0.2f);
			m_defaultStartSpeed.constantMax = m_startSpeedMax * velMod * num;
			m_defaultStartSpeed.constantMin = m_startSpeedMin * velMod * num;
			m_defaultStartGravity.constantMin = m_startGravity * gravMod;
			ParticleSystem.MainModule main = m_ParticleSystem.main;
			main.startSpeed = m_defaultStartSpeed;
			main.gravityModifier = m_defaultStartGravity;
			this.eyaculating?.Invoke(this);
			int cantidadContrac = UnityEngine.Random.Range(-1, 1) + cantidadDeContracciones;
			float coolDownConstract = eyaculacionContraccionCoolDown;
			int cantidadEmicion = (int)((float)cantidadDeEmiciones * UnityEngine.Random.Range(0.666f, 1.5f) * cantidadMod);
			for (int i = 0; i < cantidadContrac; i++)
			{
				if (i > 0)
				{
					coolDownConstract *= eyaculacionAumentoCoolDownPorCadaContraccion;
					cantidadEmicion = (int)((float)cantidadEmicion * eyaculacionDisminicionDeParticulasPorCadaContraccion);
					m_defaultStartSpeed.constantMax *= eyaculacionDisminicionDeVelocidadPorCadaContraccion;
					m_defaultStartSpeed.constantMin *= eyaculacionDisminicionDeVelocidadPorCadaContraccion;
					yield return new WaitForSeconds(coolDownConstract.Random(0.333f));
				}
				yield return waitFixed;
				EmitingMods mod = EmitingMods.@default;
				ParticleSystem.MinMaxCurve defaultStartSpeed = m_defaultStartSpeed;
				int num2 = cantidadEmicion;
				ParticleSystem.MinMaxCurve defaultStartGravity = m_defaultStartGravity;
				int layerMaskToSemenNoHoles = MapaSingleton<ConfiguracionGlobal>.instance.layers.layerMaskToSemenNoHoles;
				this.emiting?.Invoke(num2, cantidadContrac, i + 1, ref mod, this);
				if (mod.aborting)
				{
					break;
				}
				num2 = (int)((float)num2 * mod.cantidad);
				defaultStartSpeed.constantMax *= mod.velocidad;
				defaultStartSpeed.constantMin *= mod.velocidad;
				defaultStartGravity.constant *= mod.gravedad;
				layerMaskToSemenNoHoles |= (int)mod.layerMask;
				main.startSpeed = defaultStartSpeed;
				main.gravityModifier = defaultStartGravity;
				ParticleSystem.CollisionModule collision = m_ParticleSystem.collision;
				collision.collidesWith = layerMaskToSemenNoHoles;
				m_ParticleSystem.Emit(num2);
				m_SemenParticles.flagToSkipUpdate = true;
				this.emited?.Invoke(num2, cantidadContrac, i + 1, ref mod, this);
			}
			m_eyaculando = false;
			if (eyac.ejecutandose)
			{
				eyac.Stop();
			}
			this.eyaculated?.Invoke(this);
		}

		public override void OnUpdateEvent1()
		{
			if (!m_pene.hidden && !(followTarget == null))
			{
				if (followRotationOffset != Quaternion.identity)
				{
					base.transform.SetPositionAndRotation(followTarget.position, followTarget.rotation * followRotationOffset);
				}
				else
				{
					base.transform.SetPositionAndRotation(followTarget.position, followTarget.rotation);
				}
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			Eyacular();
		}
	}
}
