using MonopolyGO.Models;

namespace MonopolyGO.Interfaces
{
    public interface IDiceRoller
    {
        DiceRollResult Roll(int[] requestedValues);
    }
}
