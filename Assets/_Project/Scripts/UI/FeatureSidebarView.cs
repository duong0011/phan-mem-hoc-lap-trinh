using System;
using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.UI
{
    [Serializable]
    public class FeatureMenuItem
    {
        public AppFeature feature;
        public string label;
    }

    public class FeatureSidebarView : MonoBehaviour
    {
        [SerializeField] private MainLayoutController layoutController;
        [SerializeField] private FeatureButtonView buttonPrefab;
        [SerializeField] private Transform buttonRoot;
        [SerializeField] private FeatureMenuItem[] menuItems;

        private readonly List<FeatureButtonView> buttons = new List<FeatureButtonView>();
        private AppFeature activeFeature;

        private void Start()
        {
            BuildMenu();
        }

        private void BuildMenu()
        {
            foreach (FeatureMenuItem item in menuItems)
            {
                FeatureButtonView button = Instantiate(buttonPrefab, buttonRoot);
                button.Initialize(item.feature, item.label, SelectFeature);
                buttons.Add(button);
            }
        }

        private void SelectFeature(AppFeature feature)
        {
            activeFeature = feature;
            layoutController.SelectFeature(feature);
            RefreshActiveState();
        }

        private void RefreshActiveState()
        {
            for (int i = 0; i < menuItems.Length && i < buttons.Count; i++)
            {
                buttons[i].SetActiveState(menuItems[i].feature == activeFeature);
            }
        }
    }
}
