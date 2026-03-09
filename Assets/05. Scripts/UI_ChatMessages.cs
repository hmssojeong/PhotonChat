using UnityEngine;

public class UI_ChatMessages : MonoBehaviour
{
    private void Start()
    {
        ChatManager.OnNewMessage += OnNewMessage;
    }


    private void OnNewMessage(ChatMessage message)
    {
        // todo: 1. 메세지 타입에 따라 프리팹을 생성 후 내용을 채워주고,
        //       2. 스크롤을 가장 아래로 내린다.
        //       3. 심화 : 무한 스크롤을 적용한다.
        
        switch (message.Type)
        {
            case ChatType.System:
                break;
            
            case ChatType.Other:
                break;
            
            case ChatType.Mine:
                break;
        }
    }
}
