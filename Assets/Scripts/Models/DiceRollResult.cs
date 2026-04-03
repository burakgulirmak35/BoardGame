using System.Collections.Generic;
using System.Linq;

namespace MonopolyGO.Models
{
    public class DiceRollResult
    {
        public IReadOnlyList<int> Values { get; }
        public int Sum => Values.Sum();

        public DiceRollResult(IEnumerable<int> values)
        {
            Values = new List<int>(values);
        }
    }
}
