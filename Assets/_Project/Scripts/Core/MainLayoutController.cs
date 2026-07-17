using Project.UI;
using UnityEngine;

namespace Project.Core
{
    public class MainLayoutController : MonoBehaviour
    {
        [SerializeField] private ContentAreaController contentArea;
        [SerializeField] private AppFeature defaultFeature = AppFeature.Overview;

        private void Start()
        {
            SelectFeature(defaultFeature);
        }

        public void SelectFeature(AppFeature feature)
        {
            if (contentArea == null)
            {
                Debug.LogError("ContentAreaController is not assigned.");
                return;
            }

            contentArea.ShowFeature(feature);
        }
    }
}
