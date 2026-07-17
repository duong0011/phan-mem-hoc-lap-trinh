using System;
using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.UI
{
    [Serializable]
    public class FeaturePanelBinding
    {
        public AppFeature feature;
        public BasePanel panel;
    }

    public class ContentAreaController : MonoBehaviour
    {
        [SerializeField] private FeaturePanelBinding[] bindings;

        private readonly Dictionary<AppFeature, BasePanel> panels = new Dictionary<AppFeature, BasePanel>();
        private BasePanel activePanel;

        private void Awake()
        {
            panels.Clear();
            foreach (FeaturePanelBinding binding in bindings)
            {
                if (binding.panel == null)
                {
                    continue;
                }

                panels[binding.feature] = binding.panel;
                binding.panel.Hide();
            }
        }

        public void ShowFeature(AppFeature feature)
        {
            if (activePanel != null)
            {
                activePanel.Hide();
            }

            if (!panels.TryGetValue(feature, out BasePanel nextPanel))
            {
                Debug.LogWarning($"No content panel registered for feature {feature}");
                return;
            }

            activePanel = nextPanel;
            activePanel.Show();
        }
    }
}
