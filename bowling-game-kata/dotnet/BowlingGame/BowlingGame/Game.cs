namespace BowlingGame
{
    public class Game
    {
        private readonly int[] rolls = new int[21]; // Armazena os pinos derrubados em cada lançamento
        private int currentRoll = 0; // Índice do lançamento atual

        public void Roll(int pins)
        {
            rolls[currentRoll++] = pins; // Armazena o número de pinos derrubados no lançamento atual
        }

        public int Score()
        {
            int score = 0;
            int frameIndex = 0;

            for (int frame = 0; frame < 10; frame++)
            {
                if (IsStrike(frameIndex))
                {
                    score += 10 + StrikeBonus(frameIndex);
                    frameIndex++;
                }
                else if (IsSpare(frameIndex))
                {
                    score += 10 + SpareBonus(frameIndex);
                    frameIndex += 2;
                }
                else
                {
                    score += SumOfBallsInFrame(frameIndex);
                    frameIndex += 2;
                }
            }

            return score;
        }

        private int SumOfBallsInFrame(int frameIndex)
        {
            return rolls[frameIndex] + rolls[frameIndex + 1]; // Retorna a soma dos pinos derrubados nos dois lançamentos de um frame
        }

        private int SpareBonus(int frameIndex)
        {
            return rolls[frameIndex + 2]; // Retorna o bônus do spare, que é o número de pinos derrubados no próximo lançamento
        }

        private int StrikeBonus(int frameIndex)
        {
            return rolls[frameIndex + 1] + rolls[frameIndex + 2]; // Retorna o bônus do strike, que é a soma dos pinos derrubados nos próximos dois lançamentos
        }

        private bool IsStrike(int frameIndex)
        {
            return rolls[frameIndex] == 10; // Verifica se o lançamento atual é um strike, ou seja, se derrubou todos os 10 pinos em um único lançamento
        }

        private bool IsSpare(int frameIndex)
        {
            return rolls[frameIndex] +
                   rolls[frameIndex + 1] == 10; // Verifica se o frame atual é um spare, ou seja, se a soma dos pinos derrubados nos dois lançamentos do frame é igual a 10
        }
    }
}
