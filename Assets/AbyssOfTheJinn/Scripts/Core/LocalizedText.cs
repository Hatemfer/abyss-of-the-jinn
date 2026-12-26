using UnityEngine;
using UnityEngine.UI;

namespace AbyssOfTheJinn.Core
{
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        public string key;
        private Text _text;

        private void Awake() => _text = GetComponent<Text>();
        private void OnEnable() => Refresh();

        public void Refresh()
        {
            if (_text == null) _text = GetComponent<Text>();
            if (_text != null && !string.IsNullOrEmpty(key))
                _text.text = LocalizationService.Get(key);
        }
    }
}
