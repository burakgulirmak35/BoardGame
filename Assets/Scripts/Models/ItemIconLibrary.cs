using UnityEngine;

namespace MonopolyGO.Models
{
    [CreateAssetMenu(fileName = "ItemIconLibrary", menuName = "MonopolyGO/Item Icon Library")]
    public class ItemIconLibrary : ScriptableObject
    {
        [SerializeField] private Sprite _appleSprite;
        [SerializeField] private Sprite _pearSprite;
        [SerializeField] private Sprite _strawberrySprite;

        public Sprite GetSprite(ItemType type) => type switch
        {
            ItemType.Apple      => _appleSprite,
            ItemType.Pear       => _pearSprite,
            ItemType.Strawberry => _strawberrySprite,
            _                   => null
        };
    }
}
