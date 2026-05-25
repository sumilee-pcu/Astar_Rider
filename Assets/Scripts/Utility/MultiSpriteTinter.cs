using UnityEngine;
using DeliveryKing.Entities;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// Restaurant.cs 가 자신의 SpriteRenderer 색만 바꿔도,
    /// 자식 SpriteRenderer 들(지붕·문)이 같은 색으로 따라가게 한다.
    /// </summary>
    public class MultiSpriteTinter : MonoBehaviour
    {
        private SpriteRenderer source;
        private SpriteRenderer[] targets;
        private Color lastColor = Color.clear;

        public void Init(SpriteRenderer[] targets)
        {
            this.targets = targets;
            source = GetComponent<SpriteRenderer>();
        }

        private void LateUpdate()
        {
            if (source == null || targets == null) return;
            if (source.color == lastColor) return;
            lastColor = source.color;
            foreach (var t in targets) if (t != null) t.color = source.color;
        }
    }
}
