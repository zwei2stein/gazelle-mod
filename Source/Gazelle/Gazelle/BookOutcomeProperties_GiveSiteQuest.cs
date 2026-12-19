using RimWorld;

namespace Gazelle
{
    public class BookOutcomeProperties_GiveSiteQuest : BookOutcomeProperties
    {
        public List<QuestScriptDef> quests = new List<QuestScriptDef>();

        // Vanilla map uses 12500.
        public float questMtbTicks = 12500f;

        public override Type DoerClass => typeof(BookOutcomeDoer_GiveSiteQuest);
    }
}
