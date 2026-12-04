using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Males
{
	public class MaleHandFingerSizeModPorShapes : ModificadorDeVolumenPorShapes, IHandFingerSizeModPorShapes
	{
		[Serializable]
		public class HandFingerSizeModificacion : ModificacionInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaDeMaleBlendShapes), "fieldsEditor")]
			private string m_shape;

			[SerializeField]
			private ModificadorDeFloat m_modificador;

			public override string normbreDeShape => MapaSingleton<MapaDeMaleBlendShapes>.instance.ObtenerValorDeField(m_shape);

			public void Init(Animator anim, int index, MaleHandFingerSizeModPorShapes holder)
			{
				m_modificador = holder.m_overallModificable.ObtenerModificadorNotNull(index);
				Init(anim, holder);
			}

			protected override void Destroyed()
			{
				m_modificador?.TryRemoverDeOwner();
			}

			protected override void Updated(float mod)
			{
				m_modificador.valor.valor = mod;
			}
		}

		[SerializeField]
		private List<HandFingerSizeModificacion> m_modsInfos = new List<HandFingerSizeModificacion>();

		[SerializeField]
		private ModificableDeFloat m_overallModificable = new ModificableDeFloat(1f);

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentOverallMod;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public override IReadOnlyList<ModificacionInfo> infos => m_modsInfos;

		public float currentOverallMod => m_currentOverallMod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			for (int i = 0; i < m_modsInfos.Count; i++)
			{
				HandFingerSizeModificacion handFingerSizeModificacion = m_modsInfos[i];
				handFingerSizeModificacion.Init(componentEnRoot.bodyAnimator, i, this);
				if (!handFingerSizeModificacion.isValid)
				{
					Debug.LogError("HandFingerSizeModificacion no es valida.");
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			Actualizar();
			m_currentOverallMod = m_overallModificable.ModificarValor(1f);
		}
	}
}
