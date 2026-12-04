using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeScalaDeBoneIndividual : AlteradorPorcentajeCuadruple
	{
		protected Vector3 m_minima;

		protected Vector3 m_maxima;

		private ScaladorLocalDeBone<AlteradorDeScalaDeBoneIndividual> m_scalador;

		public sealed override bool applyAtStart => false;

		public AlteradorDeScalaDeBoneIndividual(string name, HolderDeAlteradores holder, Transform bone, Vector3 minima, Vector3 maxima)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_minima = minima;
			m_maxima = maxima;
			m_scalador = new ScaladorLocalDeBone<AlteradorDeScalaDeBoneIndividual>(this, bone);
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
		}

		protected sealed override void ApplyDefault()
		{
			m_scalador.ScalarADefault();
		}

		public override string GetLabelDeValorIndex(int index)
		{
			return index switch
			{
				0 => "Overall", 
				1 => "x", 
				2 => "y", 
				3 => "z", 
				_ => index.ToString(), 
			};
		}

		protected sealed override void Apply(float aModPolarizado, float bModPolarizado, float cModPolarizado, float dModPolarizado)
		{
			m_scalador.Scalar(m_minima, m_maxima, aModPolarizado, bModPolarizado, cModPolarizado, dModPolarizado);
		}

		protected sealed override void OnStart()
		{
		}

		protected sealed override bool Updating()
		{
			return true;
		}

		protected sealed override void Updated()
		{
		}

		protected sealed override void Applyed()
		{
		}
	}
}
