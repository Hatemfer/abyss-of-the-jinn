using System;

namespace AbyssOfTheJinn.Data
{
    [Serializable]
    public class RiddleQuestion
    {
        public string questionKey;
        public string choiceAKey;
        public string choiceBKey;
        public string choiceCKey;
        public int correctChoiceIndex;

        public RiddleQuestion(string q, string a, string b, string c, int correct)
        {
            questionKey = q;
            choiceAKey = a;
            choiceBKey = b;
            choiceCKey = c;
            correctChoiceIndex = correct;
        }
    }

    public static class LevelRiddleBank
    {
        public static RiddleQuestion[] GetRiddlesForLevel(int levelNumber)
        {
            switch (levelNumber)
            {
                case 2:
                    return new[]
                    {
                        new RiddleQuestion("l2_q1", "l2_q1_a", "l2_q1_b", "l2_q1_c", 1),
                        new RiddleQuestion("l2_q2", "l2_q2_a", "l2_q2_b", "l2_q2_c", 0),
                        new RiddleQuestion("l2_q3", "l2_q3_a", "l2_q3_b", "l2_q3_c", 2),
                    };
                case 3:
                    return new[]
                    {
                        new RiddleQuestion("l3_q1", "l3_q1_a", "l3_q1_b", "l3_q1_c", 0),
                        new RiddleQuestion("l3_q2", "l3_q2_a", "l3_q2_b", "l3_q2_c", 1),
                        new RiddleQuestion("l3_q3", "l3_q3_a", "l3_q3_b", "l3_q3_c", 2),
                    };
                default:
                    return new[]
                    {
                        new RiddleQuestion("l1_q1", "l1_q1_a", "l1_q1_b", "l1_q1_c", 0),
                        new RiddleQuestion("l1_q2", "l1_q2_a", "l1_q2_b", "l1_q2_c", 1),
                        new RiddleQuestion("l1_q3", "l1_q3_a", "l1_q3_b", "l1_q3_c", 2),
                    };
            }
        }
    }
}
