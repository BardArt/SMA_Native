using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[Serializable]
	public abstract class Efecto
	{
		[SerializeField]
		[HideInInspector]
		protected string m_label = string.Empty;

		public abstract string id { get; }

		public abstract string argumentoID { get; }

		public abstract void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster);

		public abstract void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster);

		public abstract void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster);
	}
	[Serializable]
	public abstract class Efecto<T, TArg> : Efecto where T : Efecto<T, TArg>
	{
		public static readonly string ID;

		public static readonly string ID_Arg;

		public sealed override string id => ID;

		public sealed override string argumentoID => ID_Arg;

		static Efecto()
		{
			ID = typeof(T).Name;
			ID_Arg = typeof(TArg).Name;
		}

		public Efecto()
		{
			m_label = ID;
		}
	}
}
