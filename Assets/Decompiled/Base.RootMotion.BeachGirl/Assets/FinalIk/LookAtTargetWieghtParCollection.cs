using System;
using UnityEngine;

namespace Assets.FinalIk
{
	[SerializeField]
	public class LookAtTargetWieghtParCollection
	{
		public delegate bool EvaluadorDeRango(Vector3 origenPosition, Vector3 bodyForward, Vector3 targetPosition);

		public LookAtTargetWieghtPar master;

		private HashSetList<LookAtTargetWieghtPar> m_pares = new HashSetList<LookAtTargetWieghtPar>();

		public void Add(LookAtTargetWieghtPar par)
		{
			m_pares.Add(par);
		}

		public void Remove(LookAtTargetWieghtPar par)
		{
			m_pares.Remove(par);
		}

		public bool ExisteTarget()
		{
			if (master != null && master.LookAtTarget.esValido && master.weight > 0f)
			{
				return true;
			}
			for (int i = 0; i < m_pares.Count; i++)
			{
				LookAtTargetWieghtPar lookAtTargetWieghtPar = m_pares[i];
				if (lookAtTargetWieghtPar.LookAtTarget.esValido && lookAtTargetWieghtPar.weight > 0f)
				{
					return true;
				}
			}
			return false;
		}

		public void CalcularCurrentTarget(Vector3 posicionGlobalOrigen, Vector3 bodyForward, out Vector3 target, EvaluadorDeRango evaluadorEnRango, out float wSuma, out float lookAtVelocityMod)
		{
			lookAtVelocityMod = 1f;
			float lookAtVelocityMod2 = 1f;
			float lookAtVelocityMod3 = 1f;
			float cantidad = 0f;
			wSuma = 0f;
			Vector3 dirResult = Vector3.zero;
			Vector3 dirResult2 = Vector3.zero;
			float num = 0f;
			if (master != null && master.LookAtTarget.esValido && master.weight > 0f)
			{
				float cantidad2 = 0f;
				if (UpdatePar(master, posicionGlobalOrigen, bodyForward, evaluadorEnRango, ref lookAtVelocityMod2, ref dirResult, ref cantidad2, ref wSuma))
				{
					num = master.weight;
					if (master.weight >= 1f)
					{
						lookAtVelocityMod = lookAtVelocityMod2;
						target = posicionGlobalOrigen + dirResult;
						return;
					}
				}
			}
			for (int i = 0; i < m_pares.Count; i++)
			{
				UpdatePar(m_pares[i], posicionGlobalOrigen, bodyForward, evaluadorEnRango, ref lookAtVelocityMod3, ref dirResult2, ref cantidad, ref wSuma);
			}
			lookAtVelocityMod = Mathf.Lerp(lookAtVelocityMod3, lookAtVelocityMod2, num);
			if (cantidad > 0f && num == 0f)
			{
				dirResult2 /= cantidad;
				target = posicionGlobalOrigen + dirResult2;
			}
			else if (cantidad > 0f && num > 0f)
			{
				dirResult2 /= cantidad;
				target = posicionGlobalOrigen + Vector3.Lerp(dirResult2, dirResult, num);
			}
			else if (cantidad == 0f && num > 0f)
			{
				lookAtVelocityMod = lookAtVelocityMod2;
				target = posicionGlobalOrigen + dirResult;
			}
			else
			{
				target = Vector3.zero;
			}
		}

		private static bool UpdatePar(LookAtTargetWieghtPar par, Vector3 posicionGlobalOrigen, Vector3 bodyForward, EvaluadorDeRango evaluadorEnRango, ref float lookAtVelocityMod, ref Vector3 dirResult, ref float cantidad, ref float wSuma, float wMod = 1f)
		{
			if (wMod == 0f)
			{
				return true;
			}
			if (par.weight <= 0f || !par.LookAtTarget.esValido)
			{
				return false;
			}
			float num = (par.weight = Mathf.Clamp01(par.weight)) * wMod;
			par.LookAtTarget.Update();
			Vector3 vector = par.LookAtTarget.posicionGlobal - posicionGlobalOrigen;
			if (ExtendedMonoBehaviour.AlmostEqual(vector.sqrMagnitude, 0f, 1E-06f))
			{
				return false;
			}
			if (par.LookAtTarget.config.usarMaxAngleDeVision && evaluadorEnRango != null && !evaluadorEnRango(posicionGlobalOrigen, bodyForward, par.LookAtTarget.posicionGlobal))
			{
				return false;
			}
			lookAtVelocityMod *= par.LookAtTarget.config.lookAtVelocityMod;
			vector *= num;
			dirResult += vector;
			cantidad += 1f;
			wSuma += num;
			return true;
		}

		public static bool CalcularCurrentTargetConPrioridad(LookAtTargetWieghtParCollection master, LookAtTargetWieghtParCollection slave, EvaluadorDeRango evaluadorEnRango, Vector3 bodyForward, Vector3 posicionGlobalOrigen, out Vector3 resultado, out float wSuma, out float lookAtVelocityMod)
		{
			lookAtVelocityMod = 1f;
			bool flag = master.ExisteTarget();
			bool flag2 = slave.ExisteTarget();
			if (!flag && !flag2)
			{
				wSuma = 0f;
				resultado = Vector3.zero;
				return false;
			}
			Vector3 target = Vector3.zero;
			float wSuma2 = 0f;
			float lookAtVelocityMod2 = 1f;
			if (flag)
			{
				master.CalcularCurrentTarget(posicionGlobalOrigen, bodyForward, out target, evaluadorEnRango, out wSuma2, out lookAtVelocityMod2);
				flag = flag && wSuma2 > 0f;
			}
			Vector3 target2 = Vector3.zero;
			float wSuma3 = 0f;
			float lookAtVelocityMod3 = 1f;
			if (flag2)
			{
				if (wSuma2 < 1f)
				{
					slave.CalcularCurrentTarget(posicionGlobalOrigen, bodyForward, out target2, evaluadorEnRango, out wSuma3, out lookAtVelocityMod3);
				}
				flag2 = flag2 && wSuma3 > 0f;
			}
			if (!flag && !flag2)
			{
				wSuma = 0f;
				resultado = Vector3.zero;
				return false;
			}
			if (flag && (wSuma2 >= 1f || !flag2))
			{
				lookAtVelocityMod *= lookAtVelocityMod2;
				wSuma = wSuma2;
				resultado = target;
				return true;
			}
			if (flag2 && !flag)
			{
				lookAtVelocityMod *= lookAtVelocityMod3;
				wSuma = wSuma3;
				resultado = target2;
				return true;
			}
			if (flag && flag2)
			{
				lookAtVelocityMod = lookAtVelocityMod2 * lookAtVelocityMod3;
				wSuma = wSuma2 + wSuma3;
				resultado = Vector3.Lerp(target2, target, wSuma2);
				return true;
			}
			throw new NotSupportedException();
		}

		public static bool CalcularCurrentTargetConPrioridad(LookAtTargetWieghtParCollection master, LookAtTargetWieghtParCollection slave, EvaluadorDeRango evaluadorEnRango, Vector3 bodyForward, Vector3 posicionGlobalOrigen, out Vector3 resultado, out float wSuma, out float lookAtVelocityMod, float minDistance)
		{
			if (!CalcularCurrentTargetConPrioridad(master, slave, evaluadorEnRango, bodyForward, posicionGlobalOrigen, out resultado, out wSuma, out lookAtVelocityMod))
			{
				return false;
			}
			Vector3 vector = resultado - posicionGlobalOrigen;
			if (minDistance <= 0f || vector.sqrMagnitude >= minDistance * minDistance)
			{
				return true;
			}
			vector = vector.normalized * minDistance;
			resultado = posicionGlobalOrigen + vector;
			return true;
		}
	}
}
