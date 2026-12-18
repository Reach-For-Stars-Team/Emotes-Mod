using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;
using UnityEngine.UI;

namespace EmotesMod.Modules.Components
{
    public class EmoteWheelPopulator : MonoBehaviour
    {
        public Il2CppReferenceField<GameObject> separatorPrefab;
        public Il2CppReferenceField<Button> buttonPrefab;
        public List<GameObject> objects = new();
        public int index = 0;
        public CircleArrange circleArrange;

        public EmoteWheelPopulator(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            circleArrange = GetComponent<CircleArrange>();
            Populate();
        }

        public virtual void Populate()
        {
            if (!circleArrange)
            {
                Start();
                return;
            }
            foreach (var button in objects)
            {
                Destroy(button.gameObject);
            }
            objects.Clear();
            bool isMainPage = index == 0;
            int i = 0;
            foreach (var emote in EmotesModAssets.GetEmoteGroups()[index])
            {
                if (emote == null) continue;
                var btn = Instantiate(buttonPrefab.Value, transform);
                btn.GetComponent<EmoteButton>()?.Initialize(emote, isMainPage ? i : -1);
                objects.Add(btn.gameObject);
                objects.Add(Instantiate(separatorPrefab.Value, transform));
                i++;
            }
            circleArrange.UpdateChildren();
        }

        public virtual void PopulateNext()
        {
            index++;
            if (index >= EmotesModAssets.PagesCount) index = 0;
            Populate();
        }
        
        public virtual void PopulatePrevious()
        {
            index--;
            if (index < 0) index = EmotesModAssets.GetEmoteGroups().Count - 1;
            Populate();
        }
    }
}