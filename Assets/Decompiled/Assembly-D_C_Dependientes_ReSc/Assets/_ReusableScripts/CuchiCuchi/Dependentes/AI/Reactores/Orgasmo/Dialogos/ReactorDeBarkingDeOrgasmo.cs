using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Abstract;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.ExclamacionesDiags;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.MaxEmoValue;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orgasmo.Dialogos
{
	public class ReactorDeBarkingDeOrgasmo : ReactorDeBarkingBasicoConMultipleBarks
	{
		public enum TipoDeBark
		{
			[Obsolete("", true)]
			expresion,
			barkPresente,
			barkPasado
		}

		public enum Tipo
		{
			None,
			[Obsolete("", true)]
			soloExpresionPresente,
			soloBarkPresente,
			soloBarkPasado,
			[Obsolete("", true)]
			expresionPresenteAndBarkPasado,
			[Obsolete("", true)]
			barkPresenteAndExpresionPasado
		}

		[ReadOnlyUI]
		[SerializeField]
		private float m_duracionDeCurrentOrgasmo;

		[ReadOnlyUI]
		[SerializeField]
		private Tipo m_currentTipo;

		private IDuracionDeOrgasmo m_DuracionDeOrgasmo;

		[NonSerialized]
		private bool m_primerOrgasmo = true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DuracionDeOrgasmo = this.GetComponentEnRoot<IDuracionDeOrgasmo>();
			if (m_DuracionDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_DuracionDeOrgasmo", "m_DuracionDeOrgasmo null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return calculo.EsOrgasmo();
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override int BarksParaCalculo(ICalculoDeEstimulo calculo)
		{
			float num = ReactorDeBarkingHandler.ModSegunPersonalidad.ValueDePersonalidadRasgoDefaultOne(m_handler.personalidad.extroversion, 0.5f);
			bool flag = calculo is ICalculoDeInteracionEstimulante;
			int num2;
			int num3;
			if (!m_primerOrgasmo)
			{
				if (flag)
				{
					num2 = ((88f * num).ProcPorcentaje() ? 1 : 0);
					if (num2 != 0)
					{
						goto IL_004a;
					}
				}
				else
				{
					num2 = 0;
				}
				num3 = 0;
				goto IL_005c;
			}
			num2 = 1;
			goto IL_004a;
			IL_004a:
			num3 = (20f.ProcPorcentaje() ? 1 : 0);
			goto IL_005c;
			IL_005c:
			bool flag2 = (byte)num3 != 0;
			if (num2 == 0)
			{
				m_currentTipo = Tipo.None;
			}
			else if (flag2)
			{
				m_currentTipo = Tipo.soloBarkPresente;
			}
			else
			{
				m_currentTipo = Tipo.soloBarkPasado;
			}
			m_duracionDeCurrentOrgasmo = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo * 1.05f;
			m_handler.controller.ClearBark();
			m_handler.controller.FlagMinPrioridad(2147483637, m_duracionDeCurrentOrgasmo);
			return m_currentTipo switch
			{
				Tipo.None => 0, 
				Tipo.soloBarkPresente => 1, 
				Tipo.soloBarkPasado => 1, 
				_ => throw new ArgumentOutOfRangeException(m_currentTipo.ToString()), 
			};
		}

		protected override float ObtenerPrioridadMod(int barkIndex, ICalculoDeEstimulo calculoConEstado)
		{
			return 1f;
		}

		protected override int PrioridadOverrideParaIndex(int barkIndex, int calculada, ICalculoDeEstimulo calculo)
		{
			return int.MaxValue - barkIndex;
		}

		protected override int ObtenerIntensidad(int barkIndex, ICalculoDeEstimuloConEstado calculoConEstado)
		{
			return 0;
		}

		protected override float DelayParaIndex(int barkIndex, ICalculoDeEstimulo calculoConEstado)
		{
			TipoDeBark tipoDeBark = ObtnerTipoDeBark(barkIndex, m_currentTipo);
			return tipoDeBark switch
			{
				TipoDeBark.barkPresente => 0f, 
				TipoDeBark.barkPasado => m_duracionDeCurrentOrgasmo, 
				_ => throw new ArgumentOutOfRangeException(tipoDeBark.ToString()), 
			};
		}

		protected override float DuracionModParaIndex(int barkIndex, ICalculoDeEstimulo calculo)
		{
			TipoDeBark tipoDeBark = ObtnerTipoDeBark(barkIndex, m_currentTipo);
			return tipoDeBark switch
			{
				TipoDeBark.barkPresente => 1.25f, 
				TipoDeBark.barkPasado => 1f, 
				_ => throw new ArgumentOutOfRangeException(tipoDeBark.ToString()), 
			};
		}

		protected override void LoadDialogosHandler(int barkIndex, out object productor, List<DialogoInfo> resultado, ICalculoDeEstimulo calculo, Localizacion cultura, object lastProductor, ReactorDeBarkingHandler handler)
		{
			productor = null;
			float value = ReactorDeBarkingHandler.ModSegunPersonalidad.ValueDePersonalidadRasgoDefaultOne(m_handler.personalidad.extroversion, 1f);
			value = MathfExtension.InverseLerpConMedio(0.5f, 1f, 2f, value);
			TipoDeBark tipoDeBark = ObtnerTipoDeBark(barkIndex, m_currentTipo);
			IDialogosDePersonalidades dialogosDePersonalidades = (IDialogosDePersonalidades)(productor = tipoDeBark switch
			{
				TipoDeBark.barkPresente => GetSingleBarkPresente(value, calculo), 
				TipoDeBark.barkPasado => GetSingleBarkPasado(value, calculo), 
				_ => throw new ArgumentOutOfRangeException(tipoDeBark.ToString()), 
			});
			if (dialogosDePersonalidades == null)
			{
				Debug.LogException(new ArgumentNullException("Singleton", "IDialogosDePersonalidades es nullo"), this);
			}
			else
			{
				dialogosDePersonalidades.ObtenerDialogos(resultado, handler.personalidad.currentPersonalidad.personalidad.rasgos, cultura, calculo, handler.last);
			}
		}

		protected override bool OnCalculoZeroBarksParaCalculo(ICalculoDeEstimulo calculoReaccionado)
		{
			return m_handler.controller.MuteClearing(m_duracionDeCurrentOrgasmo);
		}

		protected override void OnCalculoReaccionado(ICalculoDeEstimulo calculoReaccionado, bool reaccionadoResultado)
		{
			if (reaccionadoResultado)
			{
				m_primerOrgasmo = false;
				baseConfig.coolDownGeneral = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo;
			}
		}

		protected static TipoDeBark ObtnerTipoDeBark(int barkIndex, Tipo tipo)
		{
			switch (tipo)
			{
			case Tipo.soloBarkPresente:
				if (barkIndex > 0)
				{
					throw new IndexOutOfRangeException();
				}
				return TipoDeBark.barkPresente;
			case Tipo.soloBarkPasado:
				if (barkIndex > 0)
				{
					throw new IndexOutOfRangeException();
				}
				return TipoDeBark.barkPasado;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		private IDialogosDePersonalidades GetSingleExpresion(float verb, ICalculoDeEstimulo calculo)
		{
			bool flag = true;
			if (true && verb < 0.3333f)
			{
				return Singleton<DialogosDePersonalidadesExclamacionCortaLongitud>.IsInScene ? Singleton<DialogosDePersonalidadesExclamacionCortaLongitud>.instance : null;
			}
			if (flag && verb > 0.6666f)
			{
				return Singleton<DialogosDePersonalidadesExclamacionLargaLongitud>.IsInScene ? Singleton<DialogosDePersonalidadesExclamacionLargaLongitud>.instance : null;
			}
			return Singleton<DialogosDePersonalidadesExclamacionMedianaLongitud>.IsInScene ? Singleton<DialogosDePersonalidadesExclamacionMedianaLongitud>.instance : null;
		}

		private IDialogosDePersonalidades GetSingleBarkPresente(float verb, ICalculoDeEstimulo calculo)
		{
			bool flag = true;
			if (true && verb < 0.3333f)
			{
				return Singleton<DiagsPresenteDeMaxEmocionValueCortaLongitud>.IsInScene ? Singleton<DiagsPresenteDeMaxEmocionValueCortaLongitud>.instance : null;
			}
			if (flag && verb > 0.6666f)
			{
				return Singleton<DiagsPresenteDeMaxEmocionValueLargaLongitud>.IsInScene ? Singleton<DiagsPresenteDeMaxEmocionValueLargaLongitud>.instance : null;
			}
			return Singleton<DiagsPresenteDeMaxEmocionValueMedianaLongitud>.IsInScene ? Singleton<DiagsPresenteDeMaxEmocionValueMedianaLongitud>.instance : null;
		}

		private IDialogosDePersonalidades GetSingleBarkPasado(float verb, ICalculoDeEstimulo calculo)
		{
			bool flag = true;
			if (true && verb < 0.3333f)
			{
				return Singleton<DiagsPasadoDeMaxEmocionValueCortaLongitud>.IsInScene ? Singleton<DiagsPasadoDeMaxEmocionValueCortaLongitud>.instance : null;
			}
			if (flag && verb > 0.6666f)
			{
				return Singleton<DiagsPasadoDeMaxEmocionValueLargaLongitud>.IsInScene ? Singleton<DiagsPasadoDeMaxEmocionValueLargaLongitud>.instance : null;
			}
			return Singleton<DiagsPasadoDeMaxEmocionValueMedianaLongitud>.IsInScene ? Singleton<DiagsPasadoDeMaxEmocionValueMedianaLongitud>.instance : null;
		}
	}
}
