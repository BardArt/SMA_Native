using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Hair", "US")]
	public sealed class AlteracionesDependientesDeMeshDeCabelloGeneral : HolderDualDeAlteradores<AlteradorGenericoDeIndex, AlteradorGenericoDirectoSingleConInicial>
	{
		private ControlladorDeCabelloGpu m_ControlladorDeCabelloGpu;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeCabelloGpu = this.GetComponentEnCharacter<ControlladorDeCabelloGpu>();
			if (m_ControlladorDeCabelloGpu == null)
			{
				throw new ArgumentNullException("m_ControlladorDeCabelloGpu", "m_ControlladorDeCabelloGpu null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDeIndex> resultado)
		{
			AlteradorGenericoDeIndex alteradorGenericoDeIndex = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Reemplazador_StyloDeCabello, this, delegate
			{
				if (m_ControlladorDeCabelloGpu.estiloPrefab == null)
				{
					m_ControlladorDeCabelloGpu.flagCambiarStyloAIndex = 0;
					m_ControlladorDeCabelloGpu.ActualizarStylo();
				}
				return m_ControlladorDeCabelloGpu.IndexDeCurrentStyloDeCabello();
			}, () => m_ControlladorDeCabelloGpu.cantidadDeStylosDeCabello, delegate(int v)
			{
				m_ControlladorDeCabelloGpu.flagCambiarStyloAIndex = v;
				m_ControlladorDeCabelloGpu.ActualizarStylo();
			});
			alteradorGenericoDeIndex.esVolatil = true;
			resultado.Add(alteradorGenericoDeIndex);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoSingleConInicial> resultado)
		{
			AlteradorGenericoDirectoSingleConInicial item = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CerdasDeCabello, this, delegate(float a)
			{
				m_ControlladorDeCabelloGpu.radioDeCerdas.SetBase(a);
				m_ControlladorDeCabelloGpu.ActualizarRadioDeCerdas();
				m_ControlladorDeCabelloGpu.ReDibujar();
			}, () => m_ControlladorDeCabelloGpu.radioDeCerdas.@base, 0f, 1f);
			resultado.Add(item);
			AlteradorGenericoDirectoSingleConInicial item2 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_RisosDeCabello, this, delegate(float a)
			{
				m_ControlladorDeCabelloGpu.risosScale.SetBase(a);
				m_ControlladorDeCabelloGpu.ActualizarRisos();
				m_ControlladorDeCabelloGpu.ReDibujar();
			}, () => m_ControlladorDeCabelloGpu.risosScale.@base, 0f, 1f);
			AlteradorGenericoDirectoSingleConInicial item3 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Incrementador_FrequenciaRisosDeCabello, this, delegate(float a)
			{
				m_ControlladorDeCabelloGpu.risosFrequency.SetBase(a);
				m_ControlladorDeCabelloGpu.ActualizarRisos();
				m_ControlladorDeCabelloGpu.ReDibujar();
			}, () => m_ControlladorDeCabelloGpu.risosFrequency.@base, 0f, 1f);
			AlteradorGenericoDirectoSingleConInicial item4 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AxisDeRisosDeCabello, this, delegate(float a)
			{
				m_ControlladorDeCabelloGpu.risosAxis.SetBase(a);
				m_ControlladorDeCabelloGpu.ActualizarRisos();
				m_ControlladorDeCabelloGpu.ReDibujar();
			}, () => m_ControlladorDeCabelloGpu.risosAxis.@base, 0f, 1f);
			AlteradorGenericoDirectoSingleConInicial item5 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Interpolador_CabelloTip, this, delegate(float a)
			{
				a = MathfExtension.Clamp01(a, 0.2f, 0.8f);
				m_ControlladorDeCabelloGpu.tipInterpolation.SetBase(a);
				m_ControlladorDeCabelloGpu.ActualizarInterpalacion();
				m_ControlladorDeCabelloGpu.ReDibujar();
			}, () => m_ControlladorDeCabelloGpu.tipInterpolation.@base, 0f, 1f);
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
			resultado.Add(item5);
		}
	}
}
