using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Virtuales
{
	[LabelLocalizado("<i>Virtuals:</i> Sounds", "US")]
	public sealed class AlteracionesDeSonidosExpulsiones : HolderDualDeAlteradores<AlteradorGenericoConInicial, AlteradorGenericoDeIndex>
	{
		private CharacterPitchDeExpulsiones m_CharacterPitchDeExpulsiones;

		private ModificadorDeFloat m_modPitchVocal;

		private ModificadorDeFloat m_modPitchNazal;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CharacterPitchDeExpulsiones = this.GetComponentEnRoot<CharacterPitchDeExpulsiones>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_modPitchVocal = m_CharacterPitchDeExpulsiones.modificableVocal.ObtenerModificadorNotNull(this);
			m_modPitchNazal = m_CharacterPitchDeExpulsiones.modificableNasal.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modPitchVocal.TryRemoverDeOwner();
			m_modPitchNazal.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			AlteradorGenericoConInicial item = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Virtual_PitchNasal, this, delegate(float v)
			{
				m_modPitchNazal.valor.valor = v;
			}, () => 1f, 0.94f, 1.16f);
			AlteradorGenericoConInicial item2 = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Virtual_PitchVocal, this, delegate(float v)
			{
				m_modPitchVocal.valor.valor = v;
			}, () => 1f, 0.88f, 1.12f);
			resultado.Add(item);
			resultado.Add(item2);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDeIndex> resultado)
		{
			AlteradorGenericoDeIndex item = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Virtual_ExpresionesSonidoTipo, this, delegate
			{
				if (m_CharacterPitchDeExpulsiones.expresionesSonidosIndex < 0)
				{
					m_CharacterPitchDeExpulsiones.flagCambiarExpresionesSonidosIndex = Random.Range(0, m_CharacterPitchDeExpulsiones.cantidadDeExpresionesConSonidos);
					m_CharacterPitchDeExpulsiones.ActualizarExpresionesSonidosIndex();
				}
				return m_CharacterPitchDeExpulsiones.expresionesSonidosIndex;
			}, () => m_CharacterPitchDeExpulsiones.cantidadDeExpresionesConSonidos, delegate(int v)
			{
				m_CharacterPitchDeExpulsiones.flagCambiarExpresionesSonidosIndex = v;
				m_CharacterPitchDeExpulsiones.ActualizarExpresionesSonidosIndex();
			});
			resultado.Add(item);
		}
	}
}
