using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Delegados;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Head 1", "US")]
	public sealed class AlteracionesDeMeshDeCabezaGeneral : HolderDualDeAlteradores<AlteradorDeScalaDeBone, AlteradorGenericoSingle>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 neckMinScala = new Vector3(0.85f, 0.85f, 0.85f);

			public Vector3 neckMaxScala = new Vector3(1.15f, 1.15f, 1.15f);

			public float maximaDistanciaDeCuello = 1.25f;

			public float minimaDistanciaDeCuello = 0.66f;
		}

		public Medidas medidas = new Medidas();

		protected Character m_character;

		private AlteradorDelegadoDeDistanciaEntreCuellos m_AlteradorDelegadoDeDistanciaEntreCuellos;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_AlteradorDelegadoDeDistanciaEntreCuellos = this.GetComponentEnRoot<AlteradorDelegadoDeDistanciaEntreCuellos>();
			if (m_AlteradorDelegadoDeDistanciaEntreCuellos == null)
			{
				throw new ArgumentNullException("m_AlteradorDelegadoDeDistanciaEntreCuellos", "m_AlteradorDelegadoDeDistanciaEntreCuellos null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.none, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cuello, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.neck01_DEF.Get_FullName, medidas.neckMinScala, medidas.neckMaxScala, ignorarScalaDeParent: false));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoSingle> resultado)
		{
			AlteradorGenericoSingle item = new AlteradorGenericoSingle(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Cuello, this, delegate(float v)
			{
				m_AlteradorDelegadoDeDistanciaEntreCuellos.mod = v;
			}, () => 1f, medidas.minimaDistanciaDeCuello, medidas.maximaDistanciaDeCuello);
			resultado.Add(item);
		}
	}
}
