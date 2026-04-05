namespace DungeonMaster.Core.Tests.Dice;

internal static class DiceTestConstants
{
    public const int MinD4 = 1;
    public const int MaxD4 = 4;
    public const int MinD6 = 1;
    public const int MaxD6 = 6;
    public const int MinD8 = 1;
    public const int MaxD8 = 8;
    public const int MinD20 = 1;
    public const int MaxD20 = 20;
    public const int MinD100 = 1;
    public const int MaxD100 = 100;

    public const int ThreeDiceSumMin = 3;
    public const int ThreeDiceSumMax = 18;

    public const int PositiveModifier = 3;
    public const int NegativeModifier = -2;

    public const int D6PlusThreeMin = 4;   // 1 + 3
    public const int D6PlusThreeMax = 9;   // 6 + 3
    public const int D6MinusOneMin = 0;    // 1 - 1
    public const int D6MinusOneMax = 5;    // 6 - 1

    public const int LargeModifier = 1000;

    public const int RollIterationsForDistributionTest = 1000;
    public const double ExpectedFaceFrequency = 1.0 / 6.0;
    public const double DistributionTolerance = 0.05;

    public const string SimpleD20Expression = "1d20";
    public const string ThreeD6Expression = "3d6";
    public const string D20PlusFiveExpression = "1d20+5";
    public const string D8MinusTwoExpression = "1d8-2";
    public const string ShorthandD20Expression = "d20";
    public const string D6PlusThreeExpression = "1d6+3";
    public const string D6MinusOneExpression = "1d6-1";
    public const string D100Expression = "1d100";
    public const string D20PlusLargeModifierExpression = "1d20+1000";

    public const string InvalidExpression = "notadice";
    public const string ZeroDiceExpression = "0d6";
    public const string NegativeDiceExpression = "-1d6";
    public const string UnknownDieTypeExpression = "1d7";
    public const string MultipleModifiersExpression = "2d6+3+1";
    public const string ExpressionWithSpace = "2d6 +3";

    public const string RolledBy = "test-player";
    public const string OverrideReason = "House rule: reroll per player request";
    public const int OverrideValue = 20;
}
