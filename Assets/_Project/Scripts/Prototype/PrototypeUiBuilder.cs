using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Prototype
{
    public class PrototypeUiBuilder : MonoBehaviour
    {
        private readonly Dictionary<string, GameObject> panels = new Dictionary<string, GameObject>();
        private readonly List<Button> sidebarButtons = new List<Button>();

        private Transform contentRoot;
        private TMP_Text headerText;
        private TMP_Text explanationText;
        private TMP_Text variableText;
        private TMP_Text outputText;
        private readonly List<Image> flowNodes = new List<Image>();
        private int currentStep;

        private readonly string[] featureKeys =
        {
            "overview",
            "cpp",
            "algorithm",
            "os",
            "tools",
            "lab",
            "interactive",
            "quiz",
            "progress",
            "guide"
        };

        private readonly string[] featureLabels =
        {
            "Tong quan",
            "Hoc lap trinh C++",
            "Mo phong thuat toan",
            "Thuc hanh he dieu hanh",
            "Cong cu tin hoc co ban",
            "Thi nghiem ao",
            "Lap trinh tuong tac",
            "Bai kiem tra",
            "Tien do hoc tap",
            "Huong dan"
        };

        private void Start()
        {
            Build();
        }

        [ContextMenu("Build Prototype UI")]
        public void Build()
        {
            ClearChildren(transform);
            EnsureEventSystem();

            Canvas canvas = CreateCanvas();
            GameObject root = CreatePanel("PrototypeRoot", canvas.transform, new Color(0.94f, 0.96f, 0.98f));
            Stretch(root.GetComponent<RectTransform>());

            GameObject sidebar = CreatePanel("FeatureSidebar", root.transform, new Color(0.08f, 0.12f, 0.18f));
            RectTransform sidebarRect = sidebar.GetComponent<RectTransform>();
            sidebarRect.anchorMin = new Vector2(0f, 0f);
            sidebarRect.anchorMax = new Vector2(0f, 1f);
            sidebarRect.pivot = new Vector2(0f, 0.5f);
            sidebarRect.sizeDelta = new Vector2(320f, 0f);
            sidebarRect.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup sidebarLayout = sidebar.AddComponent<VerticalLayoutGroup>();
            sidebarLayout.padding = new RectOffset(18, 18, 20, 20);
            sidebarLayout.spacing = 8f;
            sidebarLayout.childControlHeight = false;
            sidebarLayout.childForceExpandHeight = false;

            TMP_Text title = CreateText("AppTitle", sidebar.transform, "MO PHONG\nTIN HOC", 26, FontStyles.Bold, Color.white);
            title.alignment = TextAlignmentOptions.Center;
            title.rectTransform.sizeDelta = new Vector2(0f, 82f);

            GameObject content = CreatePanel("ContentArea", root.transform, new Color(0.94f, 0.96f, 0.98f));
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.offsetMin = new Vector2(320f, 0f);
            contentRect.offsetMax = Vector2.zero;

            headerText = CreateText("Header", content.transform, string.Empty, 28, FontStyles.Bold, new Color(0.08f, 0.12f, 0.18f));
            RectTransform headerRect = headerText.rectTransform;
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.offsetMin = new Vector2(30f, -90f);
            headerRect.offsetMax = new Vector2(-30f, -20f);

            GameObject body = CreatePanel("PanelRoot", content.transform, Color.clear);
            RectTransform bodyRect = body.GetComponent<RectTransform>();
            bodyRect.anchorMin = new Vector2(0f, 0f);
            bodyRect.anchorMax = new Vector2(1f, 1f);
            bodyRect.offsetMin = new Vector2(30f, 30f);
            bodyRect.offsetMax = new Vector2(-30f, -105f);
            contentRoot = body.transform;

            for (int i = 0; i < featureKeys.Length; i++)
            {
                int index = i;
                Button button = CreateSidebarButton(sidebar.transform, featureLabels[i]);
                button.onClick.AddListener(() => ShowFeature(featureKeys[index], featureLabels[index], index));
                sidebarButtons.Add(button);
            }

            CreateOverviewPanel();
            CreateCppPanel();
            CreateStaticFeaturePanel("algorithm", "Mo phong thuat toan", "Mo phong tim kiem, sap xep, dem, tinh tong, max/min va so nguyen to. Hoc sinh co the thay doi mang dau vao, toc do chay va quan sat tung buoc so sanh/hoan doi.");
            CreateStaticFeaturePanel("os", "Thuc hanh he dieu hanh", "Mo phong desktop an toan voi file, folder, cua so, menu va cac thao tac copy, paste, rename, delete, search. Hoc sinh lam nhiem vu ma khong anh huong may that.");
            CreateStaticFeaturePanel("tools", "Cong cu tin hoc co ban", "Mo phong soan thao van ban, bang tinh va trinh chieu. Moi bai tap co yeu cau thao tac, nut kiem tra ket qua va phan hoi dung/sai.");
            CreateStaticFeaturePanel("lab", "Thi nghiem ao khoa hoc may tinh", "Mo phong mang may tinh, goi tin, topo ket noi va tham so thiet bi. Hoc sinh thay doi tham so de quan sat ket qua thanh cong hoac loi ket noi.");
            CreateStaticFeaturePanel("interactive", "Lap trinh tuong tac", "Hien code gia C++, flowchart lien ket, input/output va test case. Ban MVP chay bang engine mo phong noi bo, khong can compiler C++.");
            CreateStaticFeaturePanel("quiz", "Bai kiem tra", "Bao gom trac nghiem, du doan output va dien khoi thieu trong flowchart. Ket qua duoc dung de cap nhat tien do hoc tap.");
            CreateStaticFeaturePanel("progress", "Tien do hoc tap", "Hien bai da hoan thanh, diem tot nhat va lan hoc gan nhat. Ban dau luu cuc bo tren may bang PlayerPrefs hoac JSON.");
            CreateStaticFeaturePanel("guide", "Huong dan", "Chon tinh nang ben trai, xem noi dung ben phai. Trong mo phong, dung Run de chay tu dong, Step de xem tung buoc, Reset de lam lai.");

            ShowFeature("overview", "Tong quan", 0);
        }

        private Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("PrototypeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private void CreateOverviewPanel()
        {
            GameObject panel = CreateContentPanel("overview");
            AddTitleBody(panel.transform, "Phan mem mo phong truc quan phuc vu hoc tap", "Prototype nay the hien bo cuc chinh cua phan mem: ben trai la cac tinh nang, ben phai la noi dung trien khai chi tiet. Module C++ co demo flowchart chay tung buoc; cac module khac da co khung UI ro rang de phat trien tiep.");
            CreateCardRow(panel.transform, new[]
            {
                "Flowchart C++\nMo phong bien, input, process va output.",
                "Thuat toan\nTim kiem, sap xep, dem, tong, max/min.",
                "Moi truong an toan\nThu sai, reset, lam lai khong anh huong may that."
            });
        }

        private void CreateCppPanel()
        {
            GameObject panel = CreateContentPanel("cpp");

            GameObject simulationArea = CreatePanel("SimulationArea", panel.transform, Color.clear);
            Stretch(simulationArea.GetComponent<RectTransform>());

            GameObject flowArea = CreatePanel("FlowchartArea", simulationArea.transform, new Color(1f, 1f, 1f));
            RectTransform flowRect = flowArea.GetComponent<RectTransform>();
            flowRect.anchorMin = new Vector2(0f, 0.16f);
            flowRect.anchorMax = new Vector2(0.68f, 1f);
            flowRect.offsetMin = Vector2.zero;
            flowRect.offsetMax = new Vector2(-18f, 0f);

            TMP_Text lessonTitle = CreateText("LessonTitle", flowArea.transform, "Bai mau: Tinh tong hai so", 24, FontStyles.Bold, new Color(0.08f, 0.12f, 0.18f));
            lessonTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            lessonTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            lessonTitle.rectTransform.offsetMin = new Vector2(24f, -70f);
            lessonTitle.rectTransform.offsetMax = new Vector2(-24f, -20f);

            string[] nodeTexts = { "Start", "Input\na = 3, b = 5", "Process\nsum = a + b", "Output\nTong = 8", "End" };
            flowNodes.Clear();
            for (int i = 0; i < nodeTexts.Length; i++)
            {
                Image node = CreateFlowNode(flowArea.transform, nodeTexts[i], new Vector2(0f, 230f - i * 105f));
                flowNodes.Add(node);
            }

            GameObject stateArea = CreatePanel("StateArea", simulationArea.transform, new Color(0.98f, 0.99f, 1f));
            RectTransform stateRect = stateArea.GetComponent<RectTransform>();
            stateRect.anchorMin = new Vector2(0.68f, 0.16f);
            stateRect.anchorMax = new Vector2(1f, 1f);
            stateRect.offsetMin = new Vector2(18f, 0f);
            stateRect.offsetMax = Vector2.zero;

            variableText = CreateText("Variables", stateArea.transform, "Bang bien\n", 20, FontStyles.Normal, new Color(0.08f, 0.12f, 0.18f));
            variableText.rectTransform.anchorMin = new Vector2(0f, 0.62f);
            variableText.rectTransform.anchorMax = new Vector2(1f, 1f);
            variableText.rectTransform.offsetMin = new Vector2(20f, 0f);
            variableText.rectTransform.offsetMax = new Vector2(-20f, -20f);

            outputText = CreateText("Output", stateArea.transform, "Output\n", 20, FontStyles.Normal, new Color(0.08f, 0.12f, 0.18f));
            outputText.rectTransform.anchorMin = new Vector2(0f, 0.33f);
            outputText.rectTransform.anchorMax = new Vector2(1f, 0.62f);
            outputText.rectTransform.offsetMin = new Vector2(20f, 0f);
            outputText.rectTransform.offsetMax = new Vector2(-20f, -10f);

            explanationText = CreateText("Explanation", stateArea.transform, "Giai thich buoc", 18, FontStyles.Italic, new Color(0.22f, 0.28f, 0.36f));
            explanationText.rectTransform.anchorMin = new Vector2(0f, 0f);
            explanationText.rectTransform.anchorMax = new Vector2(1f, 0.33f);
            explanationText.rectTransform.offsetMin = new Vector2(20f, 20f);
            explanationText.rectTransform.offsetMax = new Vector2(-20f, -10f);

            GameObject controls = CreatePanel("Controls", simulationArea.transform, new Color(0.9f, 0.94f, 0.98f));
            RectTransform controlsRect = controls.GetComponent<RectTransform>();
            controlsRect.anchorMin = new Vector2(0f, 0f);
            controlsRect.anchorMax = new Vector2(1f, 0.13f);
            controlsRect.offsetMin = Vector2.zero;
            controlsRect.offsetMax = Vector2.zero;
            HorizontalLayoutGroup controlLayout = controls.AddComponent<HorizontalLayoutGroup>();
            controlLayout.padding = new RectOffset(20, 20, 18, 18);
            controlLayout.spacing = 12f;
            controlLayout.childControlWidth = false;
            controlLayout.childForceExpandWidth = false;

            CreateActionButton(controls.transform, "Step", StepFlowchart);
            CreateActionButton(controls.transform, "Reset", ResetFlowchart);
            CreateActionButton(controls.transform, "Run demo", RunDemoInstant);
            ResetFlowchart();
        }

        private void CreateStaticFeaturePanel(string key, string title, string body)
        {
            GameObject panel = CreateContentPanel(key);
            AddTitleBody(panel.transform, title, body);
            CreateCardRow(panel.transform, new[]
            {
                "Trang thai\nDa co khung UI prototype.",
                "Trien khai tiep\nKet noi data va runtime rieng cho module.",
                "Muc tieu\nTuong tac, co tham so, co phan hoi ket qua."
            });
        }

        private GameObject CreateContentPanel(string key)
        {
            GameObject panel = CreatePanel(key + "Panel", contentRoot, Color.clear);
            Stretch(panel.GetComponent<RectTransform>());
            panels[key] = panel;
            panel.SetActive(false);
            return panel;
        }

        private void ShowFeature(string key, string title, int buttonIndex)
        {
            foreach (GameObject panel in panels.Values)
            {
                panel.SetActive(false);
            }

            if (panels.TryGetValue(key, out GameObject activePanel))
            {
                activePanel.SetActive(true);
            }

            headerText.text = title;
            for (int i = 0; i < sidebarButtons.Count; i++)
            {
                Image image = sidebarButtons[i].GetComponent<Image>();
                image.color = i == buttonIndex ? new Color(0.16f, 0.42f, 0.66f) : new Color(0.12f, 0.16f, 0.22f);
            }
        }

        private void StepFlowchart()
        {
            string[] variables =
            {
                "Bang bien\n",
                "Bang bien\na = 3\nb = 5",
                "Bang bien\na = 3\nb = 5\nsum = 8",
                "Bang bien\na = 3\nb = 5\nsum = 8",
                "Bang bien\na = 3\nb = 5\nsum = 8"
            };

            string[] outputs =
            {
                "Output\n",
                "Output\n",
                "Output\n",
                "Output\nTong = 8",
                "Output\nTong = 8"
            };

            string[] explanations =
            {
                "Bat dau chuong trinh.",
                "Doc input va tao bien a, b.",
                "Thuc hien phep cong sum = a + b.",
                "In ket qua ra man hinh.",
                "Ket thuc chuong trinh."
            };

            if (currentStep >= flowNodes.Count)
            {
                return;
            }

            for (int i = 0; i < flowNodes.Count; i++)
            {
                flowNodes[i].color = i < currentStep ? new Color(0.66f, 0.9f, 0.68f) : Color.white;
            }

            flowNodes[currentStep].color = new Color(1f, 0.82f, 0.25f);
            variableText.text = variables[currentStep];
            outputText.text = outputs[currentStep];
            explanationText.text = explanations[currentStep];
            currentStep++;
        }

        private void ResetFlowchart()
        {
            currentStep = 0;
            foreach (Image node in flowNodes)
            {
                node.color = Color.white;
            }

            variableText.text = "Bang bien\n";
            outputText.text = "Output\n";
            explanationText.text = "Bam Step de quan sat tung buoc thuc thi.";
        }

        private void RunDemoInstant()
        {
            ResetFlowchart();
            for (int i = 0; i < flowNodes.Count; i++)
            {
                StepFlowchart();
            }
        }

        private void AddTitleBody(Transform parent, string title, string body)
        {
            TMP_Text titleText = CreateText("PanelTitle", parent, title, 30, FontStyles.Bold, new Color(0.08f, 0.12f, 0.18f));
            titleText.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleText.rectTransform.offsetMin = new Vector2(20f, -70f);
            titleText.rectTransform.offsetMax = new Vector2(-20f, -10f);

            TMP_Text bodyText = CreateText("PanelBody", parent, body, 21, FontStyles.Normal, new Color(0.18f, 0.24f, 0.32f));
            bodyText.rectTransform.anchorMin = new Vector2(0f, 0.52f);
            bodyText.rectTransform.anchorMax = new Vector2(1f, 0.9f);
            bodyText.rectTransform.offsetMin = new Vector2(20f, 0f);
            bodyText.rectTransform.offsetMax = new Vector2(-20f, 0f);
        }

        private void CreateCardRow(Transform parent, string[] cards)
        {
            GameObject row = CreatePanel("CardRow", parent, Color.clear);
            RectTransform rowRect = row.GetComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0f, 0.05f);
            rowRect.anchorMax = new Vector2(1f, 0.48f);
            rowRect.offsetMin = new Vector2(20f, 20f);
            rowRect.offsetMax = new Vector2(-20f, -10f);
            HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 18f;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            foreach (string card in cards)
            {
                GameObject cardObject = CreatePanel("FeatureCard", row.transform, Color.white);
                CreateText("CardText", cardObject.transform, card, 21, FontStyles.Normal, new Color(0.08f, 0.12f, 0.18f));
            }
        }

        private Image CreateFlowNode(Transform parent, string text, Vector2 position)
        {
            GameObject node = CreatePanel("FlowNode", parent, Color.white);
            RectTransform rect = node.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(260f, 74f);
            rect.anchoredPosition = position;
            Image image = node.GetComponent<Image>();
            image.sprite = null;
            TMP_Text label = CreateText("NodeText", node.transform, text, 18, FontStyles.Bold, new Color(0.08f, 0.12f, 0.18f));
            Stretch(label.rectTransform);
            label.alignment = TextAlignmentOptions.Center;
            return image;
        }

        private Button CreateSidebarButton(Transform parent, string text)
        {
            Button button = CreateActionButton(parent, text, null);
            button.GetComponent<LayoutElement>().preferredHeight = 48f;
            return button;
        }

        private Button CreateActionButton(Transform parent, string text, UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = CreatePanel(text + "Button", parent, new Color(0.12f, 0.16f, 0.22f));
            Button button = buttonObject.AddComponent<Button>();
            LayoutElement layout = buttonObject.AddComponent<LayoutElement>();
            layout.preferredWidth = 170f;
            layout.preferredHeight = 52f;
            TMP_Text label = CreateText("Label", buttonObject.transform, text, 18, FontStyles.Bold, Color.white);
            Stretch(label.rectTransform);
            label.alignment = TextAlignmentOptions.Center;
            if (action != null)
            {
                button.onClick.AddListener(action);
            }

            return button;
        }

        private TMP_Text CreateText(string name, Transform parent, string text, int size, FontStyles style, Color color)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            TMP_Text tmp = textObject.GetComponent<TMP_Text>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.TopLeft;
            tmp.enableWordWrapping = true;
            Stretch(tmp.rectTransform);
            tmp.rectTransform.offsetMin = new Vector2(18f, 18f);
            tmp.rectTransform.offsetMax = new Vector2(-18f, -18f);
            return tmp;
        }

        private GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            Image image = panel.GetComponent<Image>();
            image.color = color;
            return panel;
        }

        private void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(parent.GetChild(i).gameObject);
            }

            panels.Clear();
            sidebarButtons.Clear();
            flowNodes.Clear();
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }
}
