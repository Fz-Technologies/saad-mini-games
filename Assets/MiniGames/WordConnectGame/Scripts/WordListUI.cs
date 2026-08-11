namespace MiniGame_WordConnect
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;

    public class WordListUI : MonoBehaviour
    {
        [SerializeField] private GameObject wordSlotPrefab;
        [SerializeField] private Transform wordListParent;

        private Dictionary<string, GameObject> wordSlots = new Dictionary<string, GameObject>();

        public void BuildWordList(List<string> words)
        {
            // Clear existing slots
            ClearWordList();

            // Create new slots
            foreach (string word in words)
            {
                GameObject slotObj = Instantiate(wordSlotPrefab, wordListParent);
                Text textComponent = slotObj.GetComponentInChildren<Text>();
                
                if (textComponent != null)
                {
                    // Show as underscores initially
                    textComponent.text = GetUnderscoreString(word.Length);
                    textComponent.color = Color.white;
                }

                wordSlots[word] = slotObj;
            }
        }

        public void MarkWordFound(string word)
        {
            if (wordSlots.ContainsKey(word))
            {
                GameObject slot = wordSlots[word];
                Text textComponent = slot.GetComponentInChildren<Text>();
                Image background = slot.GetComponent<Image>();

                if (textComponent != null)
                {
                    textComponent.text = word;
                    textComponent.color = Color.white;
                }

                if (background != null)
                {
                    background.color = new Color(0.18f, 0.49f, 0.2f, 1f);
                }
            }
        }

        private void ClearWordList()
        {
            foreach (var slot in wordSlots.Values)
            {
                Destroy(slot);
            }
            wordSlots.Clear();
        }

        private string GetUnderscoreString(int length)
        {
            string result = "";
            for (int i = 0; i < length; i++)
            {
                result += "_ ";
            }
            return result.Trim();
        }
    }
}
