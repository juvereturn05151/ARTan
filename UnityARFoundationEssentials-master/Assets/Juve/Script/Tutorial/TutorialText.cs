using UnityEngine;

[CreateAssetMenu(fileName = "Tutorial Text", menuName = "Tutorial Text")]
public class TutorialText : ScriptableObject
{
    [SerializeField]
    string text = "";

    public string _text
    {
        get
        {
            return this.text;
        }
        set
        {
            text = value;
        }
    }

    [SerializeField]
    Sprite picture;

    public Sprite _picture
    {
        get
        {
            return this.picture;
        }
        set
        {
            picture = value;
        }
    }

}
