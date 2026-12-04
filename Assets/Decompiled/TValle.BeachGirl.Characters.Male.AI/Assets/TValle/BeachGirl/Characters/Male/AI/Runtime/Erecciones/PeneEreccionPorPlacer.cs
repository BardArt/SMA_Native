using System;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Erecciones
{
	public class PeneEreccionPorPlacer : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			[Range(0f, 105f)]
			public float maxEreccion = 105f;

			[Range(0f, 100f)]
			public float placerParaFullEreccion = 25f;
		}

		public Config config = new Config();

		[SerializeField]
		private ModificableDeFloat m_modificadorDeMaxEreccion = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificadorDePlacerNecesarioParaFullEreccion = new ModificableDeFloat(1f);

		private Penis m_Penis;

		private PlacerMale m_PlacerMale;

		private ModificadorDeFloat m_modsDeAumentosDespuesDeMaxValor;

		public ModificableDeFloat modificadorDeMaxEreccion => m_modificadorDeMaxEreccion;

		public ModificableDeFloat modificadorDePlacerNecesarioParaFullEreccion => m_modificadorDePlacerNecesarioParaFullEreccion;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_PlacerMale = this.GetComponentEnCharacter<PlacerMale>();
			m_Penis = this.GetComponentEnCharacter<Penis>();
			if (m_PlacerMale == null)
			{
				throw new ArgumentNullException("m_PlacerMale", "m_PlacerMale null reference.");
			}
			if (m_Penis == null)
			{
				throw new ArgumentNullException("m_Penis", "m_Penis null reference.");
			}
			m_PlacerMale.afterUpdate += M_PlacerMale_afterUpdate;
			m_modsDeAumentosDespuesDeMaxValor = m_PlacerMale.modificarAumentosDespuesDeValorRealDe.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_PlacerMale != null)
			{
				m_PlacerMale.afterUpdate -= M_PlacerMale_afterUpdate;
			}
			m_modsDeAumentosDespuesDeMaxValor?.TryRemoverDeOwner();
		}

		private void M_PlacerMale_afterUpdate(Emocion obj)
		{
			if (base.isActiveAndEnabled)
			{
				float total = obj.value.total;
				float num = m_modificadorDePlacerNecesarioParaFullEreccion.ModificarValor(config.placerParaFullEreccion);
				num = ((num >= 100f) ? 0f : num);
				m_modsDeAumentosDespuesDeMaxValor.valor.valor = num;
				float t = Mathf.InverseLerp(0f, num, total);
				float b = m_modificadorDeMaxEreccion.ModificarValor(config.maxEreccion);
				float erectionTarget = Mathf.Lerp(1f, b, t);
				m_Penis.SetErectionTarget(erectionTarget);
			}
		}
	}
}
