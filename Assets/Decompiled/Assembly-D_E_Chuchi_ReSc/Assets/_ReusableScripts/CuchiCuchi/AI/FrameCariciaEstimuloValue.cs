using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	[Obsolete]
	public class FrameCariciaEstimuloValue : FrameStimuloValue<CharTouchEnum>
	{
		public EstimuloTactilData anus = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData ass = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData boob = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData chest = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData facial = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData hand = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData head = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData hips = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData others = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData upperLegs = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData vag = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData waist = EstimuloTactilData.nuevaInstancia;

		public static FrameCariciaEstimuloValue nuevaInstancia => new FrameCariciaEstimuloValue();

		private FrameCariciaEstimuloValue()
		{
		}

		public override void Clear()
		{
			try
			{
				anus.Clear();
				ass.Clear();
				boob.Clear();
				chest.Clear();
				facial.Clear();
				hand.Clear();
				head.Clear();
				hips.Clear();
				others.Clear();
				upperLegs.Clear();
				vag.Clear();
				waist.Clear();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public override void AcumularSession(Emocion.SessionDeEstimulo session)
		{
			AcumularSessionDeTipo(ref anus, session);
			AcumularSessionDeTipo(ref ass, session);
			AcumularSessionDeTipo(ref boob, session);
			AcumularSessionDeTipo(ref chest, session);
			AcumularSessionDeTipo(ref facial, session);
			AcumularSessionDeTipo(ref hand, session);
			AcumularSessionDeTipo(ref head, session);
			AcumularSessionDeTipo(ref hips, session);
			AcumularSessionDeTipo(ref others, session);
			AcumularSessionDeTipo(ref upperLegs, session);
			AcumularSessionDeTipo(ref vag, session);
			AcumularSessionDeTipo(ref waist, session);
		}

		public override CharTouchEnum GetMaxEnum()
		{
			if (anus.estimulo > 0f)
			{
				return CharTouchEnum.anus;
			}
			if (vag.estimulo > 0f)
			{
				return CharTouchEnum.vag;
			}
			if (ass.estimulo > 0f)
			{
				return CharTouchEnum.ass;
			}
			if (boob.estimulo > 0f)
			{
				return CharTouchEnum.boob;
			}
			if (upperLegs.estimulo > 0f)
			{
				return CharTouchEnum.upperLegs;
			}
			if (hips.estimulo > 0f)
			{
				return CharTouchEnum.hips;
			}
			if (facial.estimulo > 0f)
			{
				return CharTouchEnum.facial;
			}
			if (waist.estimulo > 0f)
			{
				return CharTouchEnum.waist;
			}
			if (chest.estimulo > 0f)
			{
				return CharTouchEnum.chest;
			}
			if (hand.estimulo > 0f)
			{
				return CharTouchEnum.hand;
			}
			if (head.estimulo > 0f)
			{
				return CharTouchEnum.head;
			}
			if (others.estimulo > 0f)
			{
				return CharTouchEnum.others;
			}
			throw new InvalidOperationException("no se puede solicitar este procedimiento sin ningun estimulo");
		}

		public override EstimuloTactilData GetMaxEstimuloData()
		{
			if (anus.estimulo > 0f)
			{
				return anus;
			}
			if (vag.estimulo > 0f)
			{
				return vag;
			}
			if (ass.estimulo > 0f)
			{
				return ass;
			}
			if (boob.estimulo > 0f)
			{
				return boob;
			}
			if (upperLegs.estimulo > 0f)
			{
				return upperLegs;
			}
			if (hips.estimulo > 0f)
			{
				return hips;
			}
			if (facial.estimulo > 0f)
			{
				return facial;
			}
			if (waist.estimulo > 0f)
			{
				return waist;
			}
			if (chest.estimulo > 0f)
			{
				return chest;
			}
			if (hand.estimulo > 0f)
			{
				return hand;
			}
			if (head.estimulo > 0f)
			{
				return head;
			}
			if (others.estimulo > 0f)
			{
				return others;
			}
			throw new InvalidOperationException("no se puede solicitar este procedimiento sin ningun estimulo");
		}

		protected override float total()
		{
			try
			{
				return anus.estimulo + ass.estimulo + boob.estimulo + chest.estimulo + facial.estimulo + hand.estimulo + head.estimulo + hips.estimulo + others.estimulo + upperLegs.estimulo + vag.estimulo + waist.estimulo;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public override PartesHumanasParaAi GetMaxEstimuloParte()
		{
			return GetMaxEnum().Parse(GetMaxEstimuloData());
		}
	}
}
