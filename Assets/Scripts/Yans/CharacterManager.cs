using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class CharacterManager : MonoBehaviour
{
    [SerializeField] private RawImage characterBodyStanding;
    [SerializeField] private RawImage characterFaceStanding;
    [SerializeField] private Character[] Characters;
    
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private RawImage NameSpace;

    [SerializeField] private LinePresenter linePresenter;

    private string lastSpeaker = "";

    private int ShowFaceNum = 0;
    private int ShowBodyNum = 0;

    private bool autoCharacterStanding = true;

    private void Update()
    {
        if (!autoCharacterStanding)
            return;
        if (speakerName == null || characterBodyStanding == null)
            return;

        if(speakerName.text == "Narration")
        {
            //HideSpeakerName();
            ChSpriteActive(false);
        }
        //else
            //ShowSpeakerName();

        lastSpeaker = speakerName.text;
        Debug.Log("last speaker : "+lastSpeaker);
        foreach (var ch in Characters)
        {
            if (ch.characterName == lastSpeaker)
            {
                var h_sprite = ch.GetFaceSprite(ShowFaceNum);
                var b_sprite = ch.GetBodySprite(ShowBodyNum);
                //현재 표시중인 스프라이트와 불러온 스프라이트가 다르면 바꾼다.
                if (characterFaceStanding.texture != h_sprite)
                    characterFaceStanding.texture = h_sprite;
                if(characterBodyStanding.texture != b_sprite)
                    characterBodyStanding.texture = b_sprite;
                ChSpriteActive(true);
                return;
            }
        }
        //스프라이트가 결국 없음 => 숨김
        ChSpriteActive(false);
    }

    public void HideSpeakerName()
    {
        linePresenter.showCharacterNameInLine = false;
        NameSpace.gameObject.SetActive(false);
    }

    public void ShowSpeakerName()
    {
        linePresenter.showCharacterNameInLine= true;
        NameSpace.gameObject.SetActive(true);
    }

    public void AutoSpeakerChange(bool istrue)
    {
        autoCharacterStanding = istrue;
        characterBodyStanding.gameObject.SetActive(istrue);
    }

    private void ChSpriteActive(bool istrue)
    {
        characterFaceStanding.gameObject.SetActive(istrue);
        characterBodyStanding.gameObject.SetActive(istrue);
        //캐릭터 보여주기 숫자가 0이면 Face 숨김.(0번 Face는 앞으로 모두 none으로 비워둘것)
        if(ShowFaceNum == 0)
            characterFaceStanding.gameObject.SetActive(false);
    }

    public void PoseChange(int num)
    {
        ShowFaceNum = 0;
        ShowBodyNum = num;
    }
}
