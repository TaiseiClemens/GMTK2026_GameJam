using System.Collections.Generic;
using YamlDotNet.Serialization;


[System.Serializable]
public class DialogueData
{
    public Dictionary<string, List<Dialogue>> Interactions;
}

public class Dialogue
{
    public string DialogueName;
    public int DialogueID;
    public string Text;
    public Response[] Replies;
    public string NextDialogue;
    public bool Swayed;
}

public class Response
{
    public string Text;
    public string NextDialogue;
}