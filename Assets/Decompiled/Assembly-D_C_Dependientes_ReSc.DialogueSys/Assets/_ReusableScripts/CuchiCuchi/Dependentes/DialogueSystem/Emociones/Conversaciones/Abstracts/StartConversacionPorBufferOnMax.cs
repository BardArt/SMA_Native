using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones.Abstracts
{
	public abstract class StartConversacionPorBufferOnMax : StartConversacionPorEmocionBase, IBufferDeMaxValueListiner
	{
		[NonSerialized]
		private BufferDeMaxValue m_buffer;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_buffer = InitBuffer();
			if (m_buffer == null)
			{
				throw new ArgumentNullException("m_buffer", "m_buffer null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_buffer.Add(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_buffer != null)
			{
				m_buffer.Remove(this);
			}
		}

		protected abstract BufferDeMaxValue InitBuffer();

		void IBufferDeMaxValueListiner.OnEnqueue()
		{
		}

		bool IBufferDeMaxValueListiner.OnMaxValue()
		{
			if (!base.isActiveAndEnabled)
			{
				return true;
			}
			int num;
			if (m_CharacterPuedeConversar?.puedeConversar ?? true)
			{
				num = ((!base.conversando) ? 1 : 0);
				if (num != 0)
				{
					StartConversacion();
				}
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		string IBufferDeMaxValueListiner.name => base.name;
	}
}
