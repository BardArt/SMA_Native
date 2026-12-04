using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion.Modificadores;
using Assets._ReusableScripts.Respiracion.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Respiracion.Holders
{
	[LabelLocalizado("<i>Virtuals:</i> Breathing", "US")]
	public sealed class AlteracionesDeRespiracion : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		private SonidoDeRespiracion m_SonidoDeRespiracion;

		private RespiracionEngineModificadorDeExhalacionModoSegunFrecuencia m_ExhaFreqUmbral;

		private RespiracionEngineModificadorDeInhalacionModoSegunFrecuencia m_InhaFreqUmbral;

		private ModificadorDeFloat m_freqToBocaExhaMod;

		private ModificadorDeFloat m_freqToBocaInhaMod;

		private ModificadorDeFloat m_volNasalMod;

		private ModificadorDeFloat m_volBocalMod;

		[Obsolete("", true)]
		private ModificadorDeFloat m_pitchNasalMod;

		[Obsolete("", true)]
		private ModificadorDeFloat m_pitchBocalMod;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SonidoDeRespiracion = this.GetComponentEnRoot<SonidoDeRespiracion>();
			if (m_SonidoDeRespiracion == null)
			{
				throw new ArgumentNullException("m_SonidoDeRespiracion", "m_SonidoDeRespiracion null reference.");
			}
			m_ExhaFreqUmbral = this.GetComponentEnRoot<RespiracionEngineModificadorDeExhalacionModoSegunFrecuencia>();
			if (m_ExhaFreqUmbral == null)
			{
				throw new ArgumentNullException("m_ExhaFreqUmbral", "m_ExhaFreqUmbral null reference.");
			}
			m_InhaFreqUmbral = this.GetComponentEnRoot<RespiracionEngineModificadorDeInhalacionModoSegunFrecuencia>();
			if (m_InhaFreqUmbral == null)
			{
				throw new ArgumentNullException("m_InhaFreqUmbral", "m_InhaFreqUmbral null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_freqToBocaExhaMod = m_ExhaFreqUmbral.modificable.ObtenerModificadorNotNull(this);
			m_freqToBocaInhaMod = m_InhaFreqUmbral.modificable.ObtenerModificadorNotNull(this);
			m_volNasalMod = m_SonidoDeRespiracion.volumenModificableNasal.ObtenerModificadorNotNull(this);
			m_volBocalMod = m_SonidoDeRespiracion.volumenModificableVocal.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_freqToBocaExhaMod.TryRemoverDeOwner();
			m_freqToBocaInhaMod.TryRemoverDeOwner();
			m_volNasalMod.TryRemoverDeOwner();
			m_volBocalMod.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			AlteradorGenericoConInicial item = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Virtual_FreqToBocaExha, this, delegate(float v)
			{
				m_freqToBocaExhaMod.valor.valor = v;
			}, () => 1f, 0.2f, 2f);
			AlteradorGenericoConInicial item2 = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Virtual_FreqToBocaInha, this, delegate(float v)
			{
				m_freqToBocaInhaMod.valor.valor = v;
			}, () => 1f, 0.15f, 1.5f);
			AlteradorGenericoConInicial item3 = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Virtual_VolNasal, this, delegate(float v)
			{
				m_volNasalMod.valor.valor = v;
			}, () => 1f, 0.7f, 1.1f);
			AlteradorGenericoConInicial item4 = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Virtual_VolBocal, this, delegate(float v)
			{
				m_volBocalMod.valor.valor = v;
			}, () => 1f, 0.8f, 1.1f);
			resultado.Add(item);
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
		}
	}
}
