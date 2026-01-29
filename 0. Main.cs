using System;
using CHARACTER;
using DIRECTOR;

namespace ReadyForBattle
{
    class Program
    {
        static void Main(String[] args)
        {
            Kerrigan.RESET();
            Fenix.RESET();

            Director.BattleGround();

            Director.Congratulation();

            Console.WriteLine("아무 단추나 눌러 종료하시라요...");
            Console.ReadLine();
        }
    }
}