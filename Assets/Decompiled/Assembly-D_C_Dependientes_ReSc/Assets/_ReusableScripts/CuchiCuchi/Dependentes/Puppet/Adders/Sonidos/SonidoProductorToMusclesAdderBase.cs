using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Adders;
using RootMotion.Dynamics;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Adders.Sonidos
{
	public abstract class SonidoProductorToMusclesAdderBase<TProductor> : SonidoBehaviourAdder<TProductor> where TProductor : SonidoProductor
	{
		private List<TProductor> m_added;

		public List<MuscleTexturaPar> texturaOverrides = new List<MuscleTexturaPar>();

		public List<MuscleFormaPar> formaOverrides = new List<MuscleFormaPar>();

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			textura = TexturaDeObjetoSonoro.skin;
			forma = FormaDeObjetoSonoro.macisa;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			PuppetMaster componentEnRoot = this.GetComponentEnRoot<PuppetMaster>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("puppet", "puppet null reference.");
			}
			if (componentEnRoot.initiated)
			{
				OnAddBehaviour();
			}
			else
			{
				componentEnRoot.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(componentEnRoot.OnPostInitiate, new PuppetMaster.UpdateDelegate(base.OnAddBehaviour));
			}
		}

		protected override void AddBehaviour()
		{
			PuppetMaster componentEnRoot = this.GetComponentEnRoot<PuppetMaster>();
			componentEnRoot.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(componentEnRoot.OnPostInitiate, new PuppetMaster.UpdateDelegate(base.OnAddBehaviour));
			m_added = new List<TProductor>();
			for (int i = 0; i < componentEnRoot.muscles.Length; i++)
			{
				Muscle m = componentEnRoot.muscles[i];
				TProductor componentNotNull = m.rigidbody.GetComponentNotNull<TProductor>();
				SetConfig(componentNotNull);
				MuscleTexturaPar muscleTexturaPar = texturaOverrides.FirstOrDefault((MuscleTexturaPar par) => par.muscle == m.props.group);
				MuscleFormaPar muscleFormaPar = formaOverrides.FirstOrDefault((MuscleFormaPar par) => par.muscle == m.props.group);
				if (muscleTexturaPar != null)
				{
					componentNotNull.textura = muscleTexturaPar.textura;
				}
				if (muscleFormaPar != null)
				{
					componentNotNull.forma = muscleFormaPar.forma;
				}
				m_added.Add(componentNotNull);
				OnSonidoProductorAdded(componentNotNull);
			}
		}

		protected abstract void OnSonidoProductorAdded(TProductor added);
	}
}
