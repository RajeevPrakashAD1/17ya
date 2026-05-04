using System;

namespace SeventeenYA
{
    [Serializable]
    public class DiaryEntry
    {
        public string id;
        public string text;
        public int loopCountStamp;

        public DiaryEntry(string id, string text, int loop)
        {
            this.id = id;
            this.text = text;
            this.loopCountStamp = loop;
        }
    }
}
