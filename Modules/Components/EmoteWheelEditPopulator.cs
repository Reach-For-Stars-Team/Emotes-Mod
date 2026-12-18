using System;
using System.Collections.Generic;
using System.Linq;
using AchievementsAPI.API;
using EmotesMod.Modules.Achievements;
using EmotesMod.Modules.ScriptableObjects;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace EmotesMod.Modules.Components
{
    public class EmoteWheelEditPopulator(IntPtr ptr) : EmoteWheelPopulator(ptr)
    {
        public Il2CppReferenceField<DraggableBehaviour> dragButtonPrefab;
        public Il2CppReferenceField<DraggableReleaseArea> dragButtonWheelPrefab;
        public Il2CppReferenceField<Transform> nonEquippedContainer;
        private CircleArrange _arrange;

        private void Start()
        {
            _arrange = GetComponent<CircleArrange>();
            nonEquippedContainer.Value.GetComponent<DraggableReleaseArea>().onlyAllowOneAtATime = false;
            Populate();
            foreach (var emote in GetUnequipped())
            {
                var btn = Instantiate(dragButtonPrefab.Value, nonEquippedContainer.Value);
                btn.GetComponentInChildren<EmoteButton>()?.Initialize(emote);
            }

            nonEquippedContainer.Value.GetComponent<DraggableReleaseArea>().onRelease = new(_ =>
            {
                UpdateConfig();
            });
        }

        public override void Populate()
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
            foreach (var emote in GetPage(index))
            {
                var btn = Instantiate(dragButtonWheelPrefab.Value, transform);
                btn.GetComponentInChildren<EmoteButton>()?.Initialize(emote);
                Instantiate(separatorPrefab.Value, transform);
                btn.transform.localScale /= 2;
                btn.transform.GetChild(0).localScale *= 2;
                btn.onRelease = _ =>
                {
                    UpdateConfig();
                };
            }
            _arrange?.UpdateChildren();
        }
        
        private List<Emote> GetPage(int i)
        {
            var pages = EmotesPlugin.Instance.EmotesPageConfig.Value.Split("\n");
            var page = pages[i].Split(";");

            List<Emote> emotes = new();
            foreach (var emoteName in page)
            {
                var emote = EmotesModAssets.AllEmotes.Find(x => x.name == emoteName);
                if (!emote) continue;
                if (emote.isLegacy && !EmotesPlugin.Instance.LegacyEmotes.Value) continue;
                if (emote.isAchievementLocked)
                {
                    if (!EmotesPlugin.AchievementsEnabled) continue;
                    if (AchievementsCompat.IsLocked(emote)) continue;
                }
                emotes.Add(emote);
            }
            return emotes.Take(8).ToList();
        }
        private List<Emote> GetUnequipped()
        {
            var unequipped = EmotesModAssets.AllEmotes
                .Where(x => !EmotesPlugin.Instance.EmotesPageConfig.Value.Contains(x.name)).ToList();
            if (!EmotesPlugin.AchievementsEnabled) unequipped = unequipped.Where(AchievementsCompat.IsUnlocked).ToList();
            else
            {
                foreach (var emote in EmotesModAssets.AllEmotes.Where(AchievementsCompat.IsLocked))
                {
                    unequipped.Remove(emote);
                }
            }
            if (!EmotesPlugin.Instance.LegacyEmotes.Value) unequipped = unequipped.Where(x => !x.isLegacy).ToList();
            return unequipped;
        }
        
        public override void PopulateNext()
        {
            index++;
            if (index >= 3) index = 0;
            Populate();
        }
        
        public override void PopulatePrevious()
        {
            index--;
            if (index < 0) index = 2;
            Populate();
        }
        
        public void UpdateConfig()
        {
            var sb = new System.Text.StringBuilder();
            int c = 0;

            for (int i = 0; i < transform.childCount && c < 8; i++)
            {
                var child = transform.GetChild(i);

                if (child.GetComponent<DraggableReleaseArea>() == null) continue;

                var button = child.GetComponentInChildren<EmoteButton>();
                sb.Append(button != null && button.Emote != null ? button.Emote.name : String.Empty).Append(';');
                c++;
            }

            var entry = EmotesPlugin.Instance.EmotesPageConfig;
            var pages = entry.Value.Split('\n').ToList();
            while (pages.Count < 3) pages.Add("");

            pages[index] = sb.ToString();
            entry.Value = string.Join("\n", pages);
        }
    }
}