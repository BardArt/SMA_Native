using System;

namespace com.ootii.Geometry
{
	public struct FloatValue
	{
		public const int TREND_CONSTANT = 0;

		public const int TREND_DECREASING = 1;

		public const int TREND_INCREASING = 2;

		private int mSampleCount;

		private float mValue;

		private float mPrevValue;

		private float mSum;

		private float mAverage;

		private float mTrendValue;

		private int mTrendDirection;

		private float[] mSamples;

		private float mDefault;

		private int mIndex;

		public int SampleCount
		{
			get
			{
				return mSampleCount;
			}
			set
			{
				mSampleCount = ((value <= 0) ? 1 : value);
				if (mSamples == null || mSamples.Length != mSampleCount)
				{
					Resize(mSampleCount, mDefault);
				}
			}
		}

		public float Value
		{
			get
			{
				return mValue;
			}
			set
			{
				Add(value);
			}
		}

		public float PrevValue => mPrevValue;

		public float Sum => mSum;

		public float Average => mAverage;

		public float TrendValue => mTrendValue;

		public int TrendDirection => mTrendDirection;

		public FloatValue(float rValue)
		{
			mSampleCount = 10;
			mValue = 0f;
			mPrevValue = 0f;
			mSum = 0f;
			mAverage = 0f;
			mDefault = 0f;
			mTrendDirection = 0;
			mTrendValue = 0f;
			mIndex = -1;
			mSamples = null;
			Resize(mSampleCount, mDefault);
			Add(rValue);
		}

		public FloatValue(float rValue, int rSampleCount)
		{
			mSampleCount = rSampleCount;
			mValue = 0f;
			mPrevValue = 0f;
			mSum = 0f;
			mAverage = 0f;
			mDefault = 0f;
			mTrendDirection = 0;
			mTrendValue = 0f;
			mIndex = -1;
			mSamples = null;
			Resize(mSampleCount, mDefault);
			Add(rValue);
		}

		public void Clear(float rValue = 0f)
		{
			for (int i = 0; i < mSampleCount; i++)
			{
				mSamples[i] = rValue;
			}
			mValue = rValue;
			mPrevValue = rValue;
			mAverage = rValue;
			mTrendDirection = 0;
			mTrendValue = rValue;
			mIndex = -1;
		}

		public float Replace(float rValue)
		{
			mIndex--;
			if (mIndex < 0)
			{
				mIndex = mSampleCount - 1;
			}
			return Add(rValue);
		}

		public float Add(float rValue)
		{
			if (mSampleCount == 0)
			{
				Resize(10, mDefault);
			}
			mPrevValue = mValue;
			mValue = rValue;
			if (mValue == mPrevValue)
			{
				if (mTrendDirection != 0)
				{
					mTrendValue = mValue;
				}
				mTrendDirection = 0;
			}
			else if (mValue < mPrevValue)
			{
				if (mTrendDirection != 1)
				{
					mTrendValue = mValue;
				}
				mTrendDirection = 1;
			}
			else if ((float)mTrendDirection > mPrevValue)
			{
				if (mTrendDirection != 2)
				{
					mTrendValue = mValue;
				}
				mTrendDirection = 2;
			}
			mIndex++;
			if (mIndex >= mSampleCount)
			{
				mIndex = 0;
			}
			mSamples[mIndex] = mValue;
			mSum = 0f;
			for (int i = 0; i < mSampleCount; i++)
			{
				mSum += mSamples[i];
			}
			mAverage = mSum / (float)mSampleCount;
			return mAverage;
		}

		private void Resize(int rSize, float rDefault)
		{
			int num = 0;
			float[] array = new float[rSize];
			if (mSamples != null)
			{
				num = mSamples.Length;
				Array.Copy(mSamples, array, Math.Min(num, rSize));
				for (int i = num; i < rSize; i++)
				{
					array[i] = rDefault;
				}
			}
			mSamples = array;
			mSampleCount = mSamples.Length;
			mIndex = -1;
		}

		public static implicit operator FloatValue(float rValue)
		{
			return new FloatValue(rValue);
		}
	}
}
