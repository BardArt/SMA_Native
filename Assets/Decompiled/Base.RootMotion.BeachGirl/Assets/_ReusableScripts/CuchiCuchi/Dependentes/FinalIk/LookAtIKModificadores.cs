using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(LookAtIK))]
	[RequireComponent(typeof(LookAtManagerV2))]
	[Obsolete("", true)]
	public class LookAtIKModificadores : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			[Serializable]
			public class Modificadores
			{
				[Serializable]
				public class ModificadorAnglePar
				{
					public Weights modificador = new Weights
					{
						head = 1f,
						body = 1f
					};

					public Weights anguloParaAplicarMod = new Weights
					{
						head = 20f,
						body = 20f
					};
				}

				[Serializable]
				public class ModificadorAngleParClaped
				{
					public WeightsClamped modificador = new WeightsClamped
					{
						head = 1f,
						body = 1f
					};

					public Weights anguloParaAplicarMod = new Weights
					{
						head = 20f,
						body = 20f
					};
				}

				public ModificadorAnglePar mirandoJustoAlFrente = new ModificadorAnglePar
				{
					anguloParaAplicarMod = new Weights
					{
						head = 25f,
						body = 25f
					},
					modificador = new Weights
					{
						head = 0.65f,
						body = 0.65f
					}
				};

				public ModificadorAnglePar mirandoAtras = new ModificadorAnglePar
				{
					anguloParaAplicarMod = new Weights
					{
						head = 25f,
						body = 25f
					},
					modificador = new Weights
					{
						head = 1f,
						body = 1f
					}
				};

				public ModificadorAnglePar mirandoArriba = new ModificadorAnglePar
				{
					anguloParaAplicarMod = new Weights
					{
						head = 15f,
						body = 15f
					},
					modificador = new Weights
					{
						head = 0.85f,
						body = 0.85f
					}
				};

				public ModificadorAngleParClaped mirandoMuyArriba = new ModificadorAngleParClaped
				{
					anguloParaAplicarMod = new Weights
					{
						head = 25f,
						body = 25f
					},
					modificador = new WeightsClamped
					{
						head = 1.333f,
						body = 1.333f,
						clampBody = 1f,
						clampHead = 1f
					}
				};

				public ModificadorAnglePar mirandoAbajo = new ModificadorAnglePar
				{
					anguloParaAplicarMod = new Weights
					{
						head = 25f,
						body = 25f
					},
					modificador = new Weights
					{
						head = 1.1f,
						body = 1.1f
					}
				};

				public ModificadorAngleParClaped mirandoMuyAbajo = new ModificadorAngleParClaped
				{
					anguloParaAplicarMod = new Weights
					{
						head = 25f,
						body = 25f
					},
					modificador = new WeightsClamped
					{
						head = 1.1f,
						body = 1.1f,
						clampBody = 1f,
						clampHead = 1f
					}
				};
			}

			[Range(0f, 1f)]
			public float correcionDeAlturaCuandoTargetAtras = 1f;

			[Range(0f, 1f)]
			public float correcionDeAlturaCuandoTargetMaxDot = 0.25f;

			public bool debugDrawcorrecionDeAltura;

			[Range(0f, 1000f)]
			public float SetModificadoresVelocity = 0.5f;

			public float horizontalFixAngle = 0.08f;

			public Modificadores modificadores = new Modificadores();
		}

		[Serializable]
		public class WeightsClamped : Weights
		{
			[SerializeField]
			[Range(0f, 10f)]
			private float m_clampBody = 1f;

			[SerializeField]
			[Range(0f, 10f)]
			private float m_clampHead = 1f;

			public float clampBody
			{
				get
				{
					return m_clampBody;
				}
				set
				{
					m_clampBody = value;
				}
			}

			public float clampHead
			{
				get
				{
					return m_clampHead;
				}
				set
				{
					m_clampHead = value;
				}
			}

			public void SetSmoothClampBody(float value, float velocity, bool smoothEnds = true, float distanceToSmooth = 0.25f)
			{
				float num = 1f;
				if (smoothEnds)
				{
					num = Mathf.Clamp01(Mathf.Abs(clampBody - value) / distanceToSmooth).InPow(1.2f);
				}
				clampBody = Mathf.MoveTowards(clampBody, value, Time.deltaTime * velocity * num);
			}

			public void SetSmoothClampHead(float value, float velocity, bool smoothEnds = true, float distanceToSmooth = 0.25f)
			{
				float num = 1f;
				if (smoothEnds)
				{
					num = Mathf.Clamp01(Mathf.Abs(clampHead - value) / distanceToSmooth).InPow(1.2f);
				}
				clampHead = Mathf.MoveTowards(clampHead, value, Time.deltaTime * velocity * num);
			}

			public override void ResetSmooth(float velocity)
			{
				base.ResetSmooth(velocity);
				if (clampBody != 1f)
				{
					clampBody = Mathf.MoveTowards(clampBody, 1f, Time.deltaTime * velocity);
				}
				if (clampHead != 1f)
				{
					clampHead = Mathf.MoveTowards(clampHead, 1f, Time.deltaTime * velocity);
				}
			}

			public override void Reset()
			{
				base.Reset();
				clampBody = 1f;
				clampHead = 1f;
			}
		}

		[Serializable]
		public class Weights
		{
			[SerializeField]
			[Range(0f, 50f)]
			private float m_head = 1f;

			[SerializeField]
			[Range(0f, 50f)]
			private float m_body = 1f;

			[NonSerialized]
			[Obsolete]
			[Range(0f, 50f)]
			private float m_eyes = 1f;

			public float head
			{
				get
				{
					return m_head;
				}
				set
				{
					m_head = value;
				}
			}

			public float body
			{
				get
				{
					return m_body;
				}
				set
				{
					m_body = value;
				}
			}

			[Obsolete]
			public float eyes
			{
				get
				{
					return m_eyes;
				}
				set
				{
					m_eyes = value;
				}
			}

			public Weights Copia()
			{
				return (Weights)MemberwiseClone();
			}

			public void SetSmoothHead(float value, float velocity, bool smoothEnds = true, float distanceToSmooth = 0.25f)
			{
				float num = 1f;
				if (smoothEnds)
				{
					num = Mathf.Clamp01(Mathf.Abs(head - value) / distanceToSmooth).InPow(1.2f);
				}
				head = Mathf.MoveTowards(head, value, Time.deltaTime * velocity * num);
			}

			public void SetSmoothBody(float value, float velocity, bool smoothEnds = true, float distanceToSmooth = 0.25f)
			{
				float num = 1f;
				if (smoothEnds)
				{
					num = Mathf.Clamp01(Mathf.Abs(body - value) / distanceToSmooth).InPow(1.2f);
				}
				body = Mathf.MoveTowards(body, value, Time.deltaTime * velocity * num);
			}

			public virtual void ResetSmooth(float velocity)
			{
				if (head != 1f)
				{
					head = Mathf.MoveTowards(head, 1f, Time.deltaTime * velocity);
				}
				if (body != 1f)
				{
					body = Mathf.MoveTowards(body, 1f, Time.deltaTime * velocity);
				}
			}

			public virtual void Reset()
			{
				head = 1f;
				body = 1f;
			}
		}

		[SerializeField]
		private SmoothWeight m_internalWeight;

		[SerializeField]
		private WeightsClamped m_defaults = new WeightsClamped();

		[SerializeField]
		private Weights m_atrasWeightsMods = new Weights();

		[SerializeField]
		private Weights m_arribaWeightsMods = new Weights();

		[SerializeField]
		private Weights m_abajoWeightsMods = new Weights();

		[SerializeField]
		private WeightsClamped m_muyAbajoWeightsMods = new WeightsClamped();

		[SerializeField]
		private WeightsClamped m_muyArribaWeightsMods = new WeightsClamped();

		[SerializeField]
		private Weights m_justoAlFrenteWeightsMods = new Weights();

		public Config config = new Config();

		private LookAtIK m_LookAtIK;

		private LookAtManagerV2 m_LookAtManagerV2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LookAtManagerV2 = GetComponent<LookAtManagerV2>();
			m_LookAtIK = GetComponent<LookAtIK>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_LookAtManagerV2.targetCalculed += M_LookAtManagerV2_targetCalculado;
			m_LookAtManagerV2.lookAtIKUpdated += M_LookAtManagerV2_Updated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_LookAtManagerV2.targetCalculed -= M_LookAtManagerV2_targetCalculado;
			m_LookAtManagerV2.lookAtIKUpdated -= M_LookAtManagerV2_Updated;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_defaults.body = m_LookAtIK.solver.bodyWeight;
			m_defaults.head = m_LookAtIK.solver.headWeight;
			m_defaults.clampHead = m_LookAtIK.solver.clampWeightHead;
			m_defaults.clampBody = m_LookAtIK.solver.clampWeight;
		}

		private void M_LookAtManagerV2_targetCalculado(LookAtManagerV2.TargetCalculadoEventArgs args)
		{
			if (config.correcionDeAlturaCuandoTargetAtras <= 0f)
			{
				m_internalWeight.ZeroSmooth(config.SetModificadoresVelocity * 3f);
				return;
			}
			Vector3 headPosition = args.vectoresConAnimacionYPrimerIk.headPosition;
			Vector3 normalized = args.vectoresConAnimacionYPrimerIk.promedioForward.normalized;
			Vector3 vector = args.vectoresConAnimacionYPrimerIk.promedioUp.normalized;
			Vector3 normalized2 = (args.IKPosition - headPosition).normalized;
			if (!(Vector3.Dot(normalized, normalized2) < 0f))
			{
				m_internalWeight.ZeroSmooth(config.SetModificadoresVelocity * 3f);
				return;
			}
			Quaternion ownWorldRotation = Quaternion.LookRotation(normalized, vector);
			Math3dTvalle.GetDirectionAngle(out var vertical, out var horizontal, ownWorldRotation, normalized2);
			if (horizontal > 170f)
			{
				vector = Vector3.RotateTowards(vector, normalized, config.horizontalFixAngle, 0f);
			}
			_ = config.debugDrawcorrecionDeAltura;
			Vector3 vector2 = Math3d.ProjectPointOnPlane(vector, headPosition, args.IKPosition);
			float num = Vector3.Dot(normalized, (vector2 - headPosition).normalized);
			if (num > 0f)
			{
				m_internalWeight.ZeroSmooth(config.SetModificadoresVelocity * 3f);
				return;
			}
			num *= -1f;
			m_internalWeight.SetSmooth(1f, config.SetModificadoresVelocity * 3f);
			float num2 = config.correcionDeAlturaCuandoTargetAtras * m_internalWeight.valor;
			float num3 = 1f;
			if (vertical > 0f)
			{
				num3 = 1f - Mathf.InverseLerp(30f, 90f, vertical);
				num3 = num3.OutPow(2f);
			}
			num2 *= num3;
			if (num < config.correcionDeAlturaCuandoTargetMaxDot)
			{
				num2 *= Mathf.InverseLerp(0f, config.correcionDeAlturaCuandoTargetMaxDot, num);
			}
			if (num2 < 1f)
			{
				vector2 = Vector3.Slerp(args.IKPosition, vector2, num2);
			}
			args.IKPosition = vector2;
			_ = config.debugDrawcorrecionDeAltura;
		}

		private void M_LookAtManagerV2_Updated(LookAtManagerV2 obj)
		{
			UpdateWieghts();
		}

		public void UpdateWieghts()
		{
			UpdateWieghtsAtras();
			UpdateWieghtsVertical();
			UpdateWieghtsAlFrente();
			m_LookAtIK.solver.bodyWeight = Mathf.Clamp01(m_defaults.body * m_abajoWeightsMods.body * m_muyAbajoWeightsMods.body * m_arribaWeightsMods.body * m_muyArribaWeightsMods.body * m_atrasWeightsMods.body * m_justoAlFrenteWeightsMods.body);
			m_LookAtIK.solver.headWeight = Mathf.Clamp01(m_defaults.head * m_abajoWeightsMods.head * m_muyAbajoWeightsMods.head * m_arribaWeightsMods.head * m_muyArribaWeightsMods.head * m_atrasWeightsMods.head * m_justoAlFrenteWeightsMods.head);
			m_LookAtIK.solver.clampWeight = Mathf.Clamp01(m_defaults.clampBody * m_muyAbajoWeightsMods.clampBody * m_muyArribaWeightsMods.clampBody);
			m_LookAtIK.solver.clampWeightHead = Mathf.Clamp01(m_defaults.clampHead * m_muyAbajoWeightsMods.clampHead * m_muyArribaWeightsMods.clampHead);
		}

		private void UpdateWieghtsAlFrente()
		{
			float num = Mathf.Abs(m_LookAtManagerV2.targetHorizontalAngle);
			float head = config.modificadores.mirandoJustoAlFrente.modificador.head;
			float body = config.modificadores.mirandoJustoAlFrente.modificador.body;
			float head2 = config.modificadores.mirandoJustoAlFrente.anguloParaAplicarMod.head;
			float body2 = config.modificadores.mirandoJustoAlFrente.anguloParaAplicarMod.body;
			float value = Mathf.Abs(m_LookAtManagerV2.targetVerticalAngle);
			float t = Mathf.InverseLerp(head2, head2 * 2f, value);
			float t2 = Mathf.InverseLerp(body2, body2 * 2f, value);
			float t3 = Mathf.Lerp(num / head2, 1f, t);
			float t4 = Mathf.Lerp(num / body2, 1f, t2);
			m_justoAlFrenteWeightsMods.SetSmoothHead(Mathf.Lerp(head, 1f, t3), config.SetModificadoresVelocity);
			m_justoAlFrenteWeightsMods.SetSmoothBody(Mathf.Lerp(body, 1f, t4), config.SetModificadoresVelocity);
		}

		private void UpdateWieghtsVertical()
		{
			float num = Mathf.Abs(m_LookAtManagerV2.targetVerticalAngle);
			if (num > 90f)
			{
				m_abajoWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				m_arribaWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
			}
			else if (m_LookAtManagerV2.targetVerticalAngle < 0f)
			{
				m_arribaWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				m_muyArribaWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				m_abajoWeightsMods.SetSmoothHead(Mathf.Lerp(1f, config.modificadores.mirandoAbajo.modificador.head, num / config.modificadores.mirandoAbajo.anguloParaAplicarMod.head), config.SetModificadoresVelocity);
				m_abajoWeightsMods.SetSmoothBody(Mathf.Lerp(1f, config.modificadores.mirandoAbajo.modificador.body, num / config.modificadores.mirandoAbajo.anguloParaAplicarMod.body), config.SetModificadoresVelocity);
				if (m_LookAtManagerV2.targetVerticalAngle < -40f)
				{
					m_muyAbajoWeightsMods.SetSmoothHead(Mathf.Lerp(1f, config.modificadores.mirandoMuyAbajo.modificador.head, (num - 40f) / config.modificadores.mirandoMuyAbajo.anguloParaAplicarMod.head), config.SetModificadoresVelocity);
					m_muyAbajoWeightsMods.SetSmoothBody(Mathf.Lerp(1f, config.modificadores.mirandoMuyAbajo.modificador.body, (num - 40f) / config.modificadores.mirandoMuyAbajo.anguloParaAplicarMod.body), config.SetModificadoresVelocity);
					m_muyAbajoWeightsMods.SetSmoothClampHead(Mathf.Lerp(1f, config.modificadores.mirandoMuyAbajo.modificador.clampHead, (num - 40f) / config.modificadores.mirandoMuyAbajo.anguloParaAplicarMod.head), config.SetModificadoresVelocity * 1.5f);
					m_muyAbajoWeightsMods.SetSmoothClampBody(Mathf.Lerp(1f, config.modificadores.mirandoMuyAbajo.modificador.clampBody, (num - 40f) / config.modificadores.mirandoMuyAbajo.anguloParaAplicarMod.body), config.SetModificadoresVelocity * 1.5f);
				}
				else
				{
					m_muyAbajoWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				}
			}
			else if (m_LookAtManagerV2.targetVerticalAngle > 0f)
			{
				m_abajoWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				m_muyAbajoWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				m_arribaWeightsMods.SetSmoothHead(Mathf.Lerp(1f, config.modificadores.mirandoArriba.modificador.head, num / config.modificadores.mirandoArriba.anguloParaAplicarMod.head), config.SetModificadoresVelocity);
				m_arribaWeightsMods.SetSmoothBody(Mathf.Lerp(1f, config.modificadores.mirandoArriba.modificador.body, num / config.modificadores.mirandoArriba.anguloParaAplicarMod.body), config.SetModificadoresVelocity);
				if (m_LookAtManagerV2.targetVerticalAngle > 40f)
				{
					m_muyArribaWeightsMods.SetSmoothHead(Mathf.Lerp(1f, config.modificadores.mirandoMuyArriba.modificador.head, (num - 40f) / config.modificadores.mirandoMuyArriba.anguloParaAplicarMod.head), config.SetModificadoresVelocity);
					m_muyArribaWeightsMods.SetSmoothBody(Mathf.Lerp(1f, config.modificadores.mirandoMuyArriba.modificador.body, (num - 40f) / config.modificadores.mirandoMuyArriba.anguloParaAplicarMod.body), config.SetModificadoresVelocity);
					m_muyArribaWeightsMods.SetSmoothClampHead(Mathf.Lerp(1f, config.modificadores.mirandoMuyArriba.modificador.clampHead, (num - 40f) / config.modificadores.mirandoMuyArriba.anguloParaAplicarMod.head), config.SetModificadoresVelocity * 1.5f);
					m_muyArribaWeightsMods.SetSmoothClampBody(Mathf.Lerp(1f, config.modificadores.mirandoMuyArriba.modificador.clampBody, (num - 40f) / config.modificadores.mirandoMuyArriba.anguloParaAplicarMod.body), config.SetModificadoresVelocity * 1.5f);
				}
				else
				{
					m_muyArribaWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				}
			}
		}

		private void UpdateWieghtsAtras()
		{
			float num = Mathf.Abs(m_LookAtManagerV2.targetHorizontalAngle);
			if (num < 90f)
			{
				m_atrasWeightsMods.ResetSmooth(config.SetModificadoresVelocity);
				return;
			}
			float num2 = num - 90f;
			float head = config.modificadores.mirandoAtras.modificador.head;
			float body = config.modificadores.mirandoAtras.modificador.body;
			head = Mathf.Lerp(1f, head, num2 / config.modificadores.mirandoAtras.anguloParaAplicarMod.head);
			body = Mathf.Lerp(1f, body, num2 / config.modificadores.mirandoAtras.anguloParaAplicarMod.body);
			m_atrasWeightsMods.SetSmoothHead(head, config.SetModificadoresVelocity);
			m_atrasWeightsMods.SetSmoothBody(body, config.SetModificadoresVelocity);
		}
	}
}
