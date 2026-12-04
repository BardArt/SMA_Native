using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Memoria
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDeRegistroDeCanI : CustomMonobehaviour
	{
		[Obsolete("", true)]
		private const string caressOffset = "caressOffset";

		[Obsolete("", true)]
		private const string caressNegada = "caressNegada";

		[Obsolete("", true)]
		private const string caressAceptada = "caressAceptada";

		private const string Offset_KEY = "_Offset";

		private const string Negada_KEY = "_Negada";

		private const string Aceptada_KEY = "_Aceptada";

		private MemoriaDeCharacterGeneralTemporal m_memoria;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_memoria = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_memoria == null)
			{
				throw new ArgumentNullException("m_memoria", "m_memoria null reference.");
			}
		}

		[Obsolete("", true)]
		public void RegistrarCaressNegada(ParteDelCuerpoHumano parte)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "caressNegada", parte.ToString());
		}

		[Obsolete("", true)]
		public void BorrarCaressNegada(ParteDelCuerpoHumano parte)
		{
			MemoriaDeCharacterBase.Borrar(m_memoria, "caressNegada", parte.ToString());
		}

		[Obsolete("", true)]
		public bool EstaRegistradaCaressNegada(ParteDelCuerpoHumano parte)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "caressNegada", parte.ToString());
		}

		[Obsolete("", true)]
		public void RegistrarCaressAceptada(ParteDelCuerpoHumano parte)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(m_memoria, "caressAceptada", parte.ToString());
		}

		[Obsolete("", true)]
		public bool EstaRegistrardaCaressAceptada(ParteDelCuerpoHumano parte)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(m_memoria, "caressAceptada", parte.ToString());
		}

		[Obsolete("", true)]
		public void RegistrarCaressOffset(IEnumerable<ParteDelCuerpoHumano> partes, float offset)
		{
			foreach (ParteDelCuerpoHumano parte in partes)
			{
				MemoriaDeCharacterBase.Registrar(m_memoria, "caressOffset", parte.ToString(), offset);
			}
		}

		[Obsolete("", true)]
		public float ObtenerCaressOffsetRegistrado(IEnumerable<ParteDelCuerpoHumano> partes)
		{
			int num = 0;
			float num2 = 0f;
			foreach (ParteDelCuerpoHumano parte in partes)
			{
				float num3 = MemoriaDeCharacterBase.LeerFloat(m_memoria, "caressOffset", parte.ToString(), -1f);
				if (num3 >= 0f)
				{
					num2 += num3;
					num++;
				}
			}
			if (num <= 0)
			{
				return -1f;
			}
			return num2 / (float)num;
		}

		public void RegistrarEstimuloffset(IEnumerable<ParteDelCuerpoHumano> partes, TipoDeEstimulo tipoDeEstimulo, int tipoDeEstimuloEspecifico, float offset)
		{
			foreach (ParteDelCuerpoHumano parte in partes)
			{
				MemoriaDeCharacterBase.Registrar(m_memoria, string.Join("_", (int)tipoDeEstimulo, tipoDeEstimuloEspecifico, "_Offset"), parte.ToString(), offset);
			}
		}

		public float ObtenerEstimuloOffsetRegistrado(IEnumerable<ParteDelCuerpoHumano> partes, TipoDeEstimulo tipoDeEstimulo, int tipoDeEstimuloEspecifico)
		{
			int num = 0;
			float num2 = 0f;
			foreach (ParteDelCuerpoHumano parte in partes)
			{
				float num3 = MemoriaDeCharacterBase.LeerFloat(m_memoria, string.Join("_", (int)tipoDeEstimulo, tipoDeEstimuloEspecifico, "_Offset"), parte.ToString(), -1f);
				if (num3 >= 0f)
				{
					num2 += num3;
					num++;
				}
			}
			if (num <= 0)
			{
				return -1f;
			}
			return num2 / (float)num;
		}

		[Obsolete("", true)]
		public void RegistrarCaressPreguntada(ParteDelCuerpoHumano parte)
		{
		}

		[Obsolete("", true)]
		public bool EstaRegistrardaCaressPreguntada(ParteDelCuerpoHumano parte)
		{
			throw new NotSupportedException();
		}
	}
}
