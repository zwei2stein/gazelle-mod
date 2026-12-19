using RimWorld;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.Grammar;

namespace Gazelle
{
    // vanilla BookOutcomeDoer_GiveQuest
    [StaticConstructorOnStartup]
    public class BookOutcomeDoer_GiveSiteQuest : BookOutcomeDoer
    {
        private bool hasQuest;
        private bool questGiven;
        private QuestScriptDef questDef;
        private Quest quest;
        private bool giveNext;

        private static readonly Texture2D ViewQuestCommandTex = ContentFinder<Texture2D>.Get("UI/Commands/ViewQuest");

        public new BookOutcomeProperties_GiveSiteQuest Props => (BookOutcomeProperties_GiveSiteQuest)props;

        public override bool DoesProvidesOutcome(Pawn reader)
        {
            return hasQuest && !questGiven;
        }

        public override bool BenefitDetailsCanChange(Pawn reader = null)
        {
            return hasQuest && !questGiven;
        }

        public override string GetBenefitsString(Pawn reader = null)
        {
            if (!hasQuest)
                return null;

            var text = " - " + "BookHasQuest".Translate();
            if (questGiven)
                text = (text + " (" + "DiscoveredQuest".Translate() + ")").Colorize(Color.gray);

            return text.Resolve();
        }

        public override void OnBookGenerated(Pawn author = null)
        {
            // Keep the picked quest if the book text is generated again, so the text keeps matching it.
            if (questDef == null)
                questDef = PickQuestDef();

            hasQuest = questDef != null;
        }

        public override void OnReadingTick(Pawn reader, float factor)
        {
            if (!hasQuest || questGiven)
                return;

            if (giveNext || Rand.MTBEventOccurs(Props.questMtbTicks, 1f, 1f))
                GenerateQuest(reader);
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            if (quest != null)
            {
                yield return new Command_Action
                {
                    defaultLabel = "CommandViewQuest".Translate(quest.name),
                    defaultDesc = "CommandViewQuestDesc".Translate(),
                    icon = ViewQuestCommandTex,
                    action = delegate
                    {
                        Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Quests);
                        ((MainTabWindow_Quests)MainButtonDefOf.Quests.TabWindow).Select(quest);
                    }
                };
            }
            else if (hasQuest && !questGiven && DebugSettings.godMode)
            {
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Give quest",
                    icon = TexUI.Placeholder,
                    action = delegate { giveNext = true; }
                };
            }
        }

        public override IEnumerable<RulePack> GetTopicRulePacks()
        {
            if (hasQuest && questDef?.questSubjectRules != null)
                yield return questDef.questSubjectRules;
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref hasQuest, "hasQuest");
            Scribe_Values.Look(ref questGiven, "questGiven");
            Scribe_Defs.Look(ref questDef, "questDef");
            Scribe_References.Look(ref quest, "quest");
        }

        private QuestScriptDef PickQuestDef()
        {
            if (Props.quests.TryRandomElementByWeight(q => q.rootSelectionWeight, out QuestScriptDef picked))
                return picked;

            return null;
        }

        private void GenerateQuest(Pawn reader)
        {
            giveNext = false;

            // Quest def can be missing if it gets cherrypicked away.
            if (questDef == null)
                questDef = PickQuestDef();

            if (questDef == null)
            {
                return;
            }

            var vars = new Slate();
            vars.Set("points", StorytellerUtility.DefaultThreatPointsNow(reader.Map));
            vars.Set("discoveryMethod", "QuestDiscoveredFromBook".Translate(Book.Named("BOOK"), reader.Named("READER")));

            // Vanilla skips this check. If it fails, a later roll tries again.
            if (!questDef.CanRun(vars, reader.Map))
                return;

            quest = QuestUtility.GenerateQuestAndMakeAvailable(questDef, vars);
            questGiven = true;

            Messages.Message(
                "MessageBookGaveQuest".Translate(quest.name, Book.Named("BOOK"), reader.Named("READER")),
                MessageTypeDefOf.PositiveEvent);

            if (!quest.hidden && quest.root.sendAvailableLetter)
                QuestUtility.SendLetterQuestAvailable(quest, vars.Get<string>("discoveryMethod"));
        }
    }
}
