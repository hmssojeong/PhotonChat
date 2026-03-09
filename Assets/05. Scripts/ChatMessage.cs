using System;
using UnityEngine;

public enum ChatType
{
    Mine,
    Other,
    System,
}

public class ChatMessage
{
    public readonly ChatType Type;
    public readonly string Message;
    public readonly DateTime Time;

    private ChatMessage(ChatType type, string message)
    {
        Type = type;
        Message = message;
        Time = DateTime.Now;
    }

    // 객체의 생성을 캡슐화
    
    public static ChatMessage CreateMine(string message)
    {
        return new ChatMessage(ChatType.Mine, message);
    }
    
    public static ChatMessage CreateOther(string message)
    {
        return new ChatMessage(ChatType.Other, message);
    }
    
    public static ChatMessage CreateSystem(string message)
    {
        return new ChatMessage(ChatType.System, message);
    }
}
