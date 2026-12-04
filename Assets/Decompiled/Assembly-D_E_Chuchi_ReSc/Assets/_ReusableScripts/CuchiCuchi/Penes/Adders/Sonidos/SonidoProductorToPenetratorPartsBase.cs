using System.Collections.Generic;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Adders;

namespace Assets._ReusableScripts.CuchiCuchi.Penes.Adders.Sonidos
{
	public abstract class SonidoProductorToPenetratorPartsBase<TProductor, TPenetrator> : SonidoBehaviourAdder<TProductor> where TProductor : SonidoProductor where TPenetrator : Penetrador
	{
		private List<TProductor> m_added;

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		public override int updateEvent1Index => 0;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			textura = TexturaDeObjetoSonoro.skin;
			forma = FormaDeObjetoSonoro.macisa;
		}

		public override void OnUpdateEvent1()
		{
			TryAdd();
		}

		private void TryAdd()
		{
			TPenetrator componentEnRoot = this.GetComponentEnRoot<TPenetrator>();
			if (componentEnRoot == null || !componentEnRoot.isStared)
			{
				return;
			}
			m_added = new List<TProductor>();
			foreach (PenisPart item in componentEnRoot.enumerator)
			{
				TProductor componentNotNull = item.physicBone.GetComponentNotNull<TProductor>();
				m_added.Add(componentNotNull);
				SetConfig(componentNotNull);
				OnSonidoProductorAdded(componentNotNull);
			}
			OnAddBehaviour();
		}

		protected override void AddBehaviour()
		{
		}

		protected abstract void OnSonidoProductorAdded(TProductor added);
	}
}
