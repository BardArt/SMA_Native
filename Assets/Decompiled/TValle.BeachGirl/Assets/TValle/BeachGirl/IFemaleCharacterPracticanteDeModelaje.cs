using System;

namespace Assets.TValle.BeachGirl
{
	public interface IFemaleCharacterPracticanteDeModelaje
	{
		bool ejecutandose { get; }

		bool sessionEsPracticable { get; }

		bool completed { get; }

		string practiceGotoID { get; }

		event Action onTermino;

		void Comenzar();

		bool Concluido();

		void ForzarTerminar(bool detenerPose);
	}
}
