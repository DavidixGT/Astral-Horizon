using UnityEngine;
using Gui.Theme.Wrappers;
using UnityEngine.UI;

namespace EHNEW.UI
{
    public class ShipItem : MonoBehaviour
    {
        [SerializeField] private ThemedImage _icon;
        [SerializeField] private Text _name;
        [SerializeField] private Text _classText;
        public void SetIconSprite(Sprite Sprite) => _icon.sprite = Sprite;
        public void SetIconColor(Color Color) => _icon.color = Color;
        public void SetIconLocalScale(Vector3 LocalScale) => _icon.rectTransform.localScale = LocalScale;
        public void SetName(string ShipName) => _name.text = ShipName;
        public void SetClassText(string ClassText) => _classText.text = ClassText;
    }
}