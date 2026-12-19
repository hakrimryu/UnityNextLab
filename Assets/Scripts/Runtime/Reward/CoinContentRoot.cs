using UnityEngine;

namespace UnityNextLab.Reward
{
    // Root asset for a content-directory build; the Build Analysis window can then trace
    // Coin.png -> M_CoinSprite -> this root through its "Referenced By" tree.
    [CreateAssetMenu(menuName = "UnityNextLab/Coin Content Root")]
    public class CoinContentRoot : ScriptableObject
    {
        public Material CoinMaterial;
    }
}
