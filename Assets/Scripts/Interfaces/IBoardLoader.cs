using MonopolyGO.Models;

namespace MonopolyGO.Interfaces
{
    public interface IBoardLoader
    {
        BoardData Load(string resourcePath);
    }
}
