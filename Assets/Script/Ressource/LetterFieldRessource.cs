using TMPro;
using UnityEngine;

namespace Script.Ressource
{
    public class LetterFieldRessource : MonoBehaviour
    {
        [SerializeField] private TextMeshPro tmpField;

        public Vector3 GetRandomLetter(out int i)
        {
            i = Random.Range(0, tmpField.textInfo.characterCount);
            print(tmpField.textInfo.characterCount);
            return tmpField.transform.TransformPoint(tmpField.textInfo.characterInfo[i].bottomLeft);
        }

        public void ReplaceLetter(int i)
        {
            print($"{tmpField.text[i]} : {i}");
            var text = tmpField.text.ToCharArray();
            text[i] = ' ';
            tmpField.text = new string(text);
            print($"{tmpField.text[i]} : {i}");
        }

        public void ChangeText(string newText)
        {
            tmpField.text = newText;
        }
    }
}