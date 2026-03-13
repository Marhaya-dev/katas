using System.Net.NetworkInformation;

namespace BowlingGame.Tests
{
    public class BowlingGameTest
    {
        private readonly Game game;

        public BowlingGameTest()
        {
            game = new Game();
        }

        [Fact]
        //Gutter ball = jogada em que a bola cai na canaleta → 0 pinos derrubados.
        public void TestGutterGame()
        {
            int numberOfRolls = 20;
            int pinsPerRoll = 0;

            RollMany(numberOfRolls, pinsPerRoll);

            Assert.Equal(0, game.Score());
        }

        private void RollMany(int rolls, int pins)
        {
            for (int i = 0; i < rolls; i++)
            {
                game.Roll(pins);
            }
        }

        [Fact]
        public void TestAllOnes()
        {
            int numberOfRolls = 20;
            int pinsPerRoll = 1;

            RollMany(numberOfRolls, pinsPerRoll);

            Assert.Equal(20, game.Score());
        }

        [Fact]
        public void TestOneSpare()
        {
            int numberOfRolls = 17;
            int pinsPerRoll = 0;
            RollSpare();
            game.Roll(3); // Próximo lançamento após o spare

            RollMany(numberOfRolls, pinsPerRoll); // Resto dos lançamentos

            Assert.Equal(16, game.Score()); // 10 (spare) + 3 (bônus) + 3 (próximo lançamento)
        }

        [Fact]
        public void TestOneStrike()
        {
            int numberOfRolls = 18; // A última jogada do strike é contada como um lançamento, então precisamos de 18 lançamentos restantes para completar o jogo
            int pinsPerRoll = 0;
            RollStrike();
            game.Roll(3); // Próximo lançamento após o strike
            game.Roll(4); // Próximo lançamento após o strike

            RollMany(numberOfRolls, pinsPerRoll); // Resto dos lançamentos

            Assert.Equal(24, game.Score()); // 10 (strike) + 3 (bônus) + 4 (bônus) + 3 + 4
        }

        [Fact]
        public void TestPerfectGame()
        {
            int numberOfRolls = 12; // Em um jogo perfeito, o jogador faz 12 strikes (10 frames + 2 lançamentos extras no 10º frame)
            int pinsPerRoll = 10;
            RollMany(numberOfRolls, pinsPerRoll);
            Assert.Equal(300, game.Score());
        }

        private void RollStrike()
        {
            game.Roll(10);
        }

        private void RollSpare()
        {
            game.Roll(5);
            game.Roll(5);
        }
    }
}