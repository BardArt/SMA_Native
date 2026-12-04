using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeScalaDeBoneEnDobleAxis : AlteradorPorcentajeDoble
	{
		private Axis aAxis;

		private Axis bAxis;

		[SerializeField]
		private float aAxisMin;

		[SerializeField]
		private float aAxisMax;

		[SerializeField]
		private float bAxisMin;

		[SerializeField]
		private float bAxisMax;

		private ScaladorLocalDeBone<AlteradorDeScalaDeBoneEnDobleAxis> m_scalador;

		public sealed override bool applyAtStart => false;

		public AlteradorDeScalaDeBoneEnDobleAxis(string name, HolderDeAlteradores holder, Transform bone, Axis aAxis, Axis bAxis, float aAxisMin, float aAxisMax, float bAxisMin, float bAxisMax)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_scalador = new ScaladorLocalDeBone<AlteradorDeScalaDeBoneEnDobleAxis>(this, bone);
			this.aAxis = aAxis;
			this.bAxis = bAxis;
			this.aAxisMin = aAxisMin;
			this.aAxisMax = aAxisMax;
			this.bAxisMin = bAxisMin;
			this.bAxisMax = bAxisMax;
		}

		protected override void ResetToStart()
		{
			ResetValores();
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

		public override string GetLabelDeValorIndex(int index)
		{
			return index switch
			{
				0 => aAxis.ToString(), 
				1 => bAxis.ToString(), 
				_ => index.ToString(), 
			};
		}

		protected sealed override void ApplyDefault()
		{
			m_scalador.ScalarADefault();
		}

		protected sealed override void Apply(float aModPolarizado, float bModPolarizado)
		{
			m_scalador.Scalar(aAxis, bAxis, aAxisMin, aAxisMax, bAxisMin, bAxisMax, aModPolarizado, bModPolarizado);
		}

		protected sealed override void Applyed()
		{
		}
	}
}
