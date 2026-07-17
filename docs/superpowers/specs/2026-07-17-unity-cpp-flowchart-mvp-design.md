# Ke Hoach Thuc Hien Phan Mem Mo Phong Hoc Lap Trinh C++ Bang Flowchart Tren Unity

## 1. Tong quan du an

Phan mem la ung dung mo phong truc quan phuc vu hoc sinh cap 3 hoc nhap mon lap trinh C++. Muc tieu chinh la giup hoc sinh hieu luong xu ly cua chuong trinh, cach bien thay doi gia tri, cach input/output hoat dong va cach cac phep toan co ban duoc thuc thi thong qua so do khoi/flowchart.

Ung dung duoc xay dung hoan toan bang UI trong Unity. Bo cuc tong the theo dang hai vung: cot trai la danh sach cac tinh nang/bai hoc/module co trong phan mem; vung phai la khu vuc hien thi noi dung trien khai chi tiet cua tinh nang dang duoc chon. Cach bo cuc nay giup phan mem giong mot bang dieu khien hoc tap: hoc sinh chon noi dung o ben trai va quan sat, thuc hanh, mo phong, kiem tra o ben phai.

Phien ban MVP khong bien dich va khong chay C++ that. Thay vao do, phan mem mo phong logic chuong trinh bang cac buoc thuc thi duoc dinh nghia san trong du lieu bai hoc. Cach lam nay phu hop voi Unity, an toan cho phong may, khong can cai compiler, de kiem soat noi dung va de mo rong bai hoc ve sau.

Nen tang uu tien:

- Giai doan 1: Windows PC offline.
- Giai doan 2: WebGL neu kien truc UI va du lieu on dinh.

Nguon luc phat trien:

- Mot nguoi thuc hien toan bo.
- Pham vi MVP can gon, uu tien module loi, tranh cac tinh nang phuc tap nhu dang nhap, server, bien dich C++ that, keo tha flowchart tu do nang cao.

## 2. Muc tieu MVP

Phan mem day du se bao gom nhieu nhom tinh nang phuc vu hoc lap trinh va tin hoc truc quan. De phu hop voi mot nguoi phat trien, viec trien khai can chia theo giai doan: MVP lam khung UI, du lieu va engine mo phong loi; cac tinh nang lon hon duoc bo sung theo tung module ma khong pha vo kien truc ban dau.

MVP can dat cac muc tieu sau:

- Co khung ung dung Unity UI theo bo cuc hai vung: menu tinh nang ben trai, noi dung chi tiet ben phai.
- Co cac trang noi dung chi tiet cho danh sach bai hoc, chi tiet bai hoc, mo phong, kiem tra va ket qua.
- Co he thong du lieu bai hoc tach khoi code bang ScriptableObject, co the bo sung bai moi ma khong sua nhieu logic.
- Co engine mo phong flowchart co kha nang chay tung buoc, tam dung, tiep tuc, reset va highlight khoi dang thuc thi.
- Co bang bien hien thi ten bien, kieu du lieu va gia tri hien tai.
- Co output gia lap hien thi ket qua chuong trinh.
- Co bai kiem tra ngan cuoi bai gom trac nghiem, du doan output va chon/dien khoi thieu.
- Co luu tien do cuc bo tren may: bai da hoan thanh, diem kiem tra, ngay/luc hoc gan nhat.

## 2.1. Tap tinh nang day du can dam bao trong kien truc

Kien truc phan mem phai du kha nang mo rong de bao phu day du cac tinh nang sau:

1. Mo phong khai niem, thuat toan va quy trinh tin hoc
   - Hien thi cac mo hinh tuong tac giup hoc sinh va giao vien quan sat truc quan.
   - Cho phep thay doi tham so dau vao va quan sat ket qua.
   - Co giai thich tung buoc de tang kha nang ghi nho kien thuc.

2. Mo phong thuat toan lap trinh bang so do khoi
   - Bieu dien thuat toan bang flowchart.
   - Highlight tung khoi theo luong thuc thi.
   - Hien bang bien, input, output va giai thich tung buoc.
   - Ho tro cac thuat toan nhap mon truoc, sau do mo rong sang tim kiem va sap xep.

3. Bai tap mo phong thao tac he dieu hanh, phan mem ung dung va cong cu tin hoc co ban
   - Mo phong thao tac file/folder, shortcut, cua so, menu, copy/paste, tim kiem file.
   - Mo phong thao tac tren phan mem ung dung co ban nhu soan thao van ban, bang tinh, trinh chieu o muc don gian.
   - Cho hoc sinh lam theo nhiem vu va nhan phan hoi dung/sai.

4. Thi nghiem ao khoa hoc may tinh
   - Mo phong mang may tinh: may tram, switch/router, goi tin, duong truyen, ket noi thanh cong/that bai.
   - Mo phong thuat toan tim kiem: tuyen tinh, nhi phan.
   - Mo phong thuat toan sap xep: noi bot, chon, chen.
   - Cho phep dieu chinh tham so nhu mang dau vao, toc do chay, so nut mang, trang thai ket noi.

5. Moi truong hoc tap an toan
   - Moi thao tac chi dien ra trong mo phong, khong anh huong he dieu hanh that.
   - Hoc sinh co the thu sai, reset va lam lai nhieu lan.
   - Giao vien co the dung lam minh hoa tren lop ma khong can thiet bi/mang that.

6. Mo phong lap trinh tuong tac
   - Cho hoc sinh thuc hanh voi code gia C++ hoac cac khoi lenh mo phong.
   - Cho phep chay thu bang engine mo phong noi bo, khong can compiler C++ trong MVP.
   - Kiem tra ket qua bang bo test/input-output don gian.
   - Ve sau co the bo sung trinh soan thao code va bien dich that neu can.

## 2.2. Chien luoc trien khai theo giai doan

De dam bao day du tinh nang nhung van kha thi, chia phan mem thanh cac module phat trien doc lap:

- Giai doan 1: Khung UI hai vung, quan ly bai hoc, flowchart playback, bang bien/output, quiz va luu tien do.
- Giai doan 2: Them flowchart co dieu kien/vong lap, cac bai thuat toan tim kiem, sap xep, so nguyen to, max/min.
- Giai doan 3: Them module mo phong thao tac he dieu hanh va phan mem ung dung co ban.
- Giai doan 4: Them thi nghiem ao khoa hoc may tinh, bat dau voi mo phong mang may tinh va goi tin.
- Giai doan 5: Them mo phong lap trinh tuong tac nang cao, code gia C++, bo test va kiem tra ket qua.

## 3. Pham vi tinh nang

### 3.1. Tinh nang can co trong MVP

1. Khung UI chinh hai vung
   - Ben trai: danh sach tinh nang co trong phan mem.
   - Ben phai: noi dung chi tiet cua tinh nang dang duoc chon.
   - Cac tinh nang ben trai gom Hoc lap trinh C++, Mo phong flowchart, Bai kiem tra, Tien do hoc tap, Huong dan.
   - Nut thoat ung dung co the dat o cuoi cot trai hoac thanh tren cung.

2. Danh sach bai hoc
   - Hien thi 2-3 bai mau.
   - Moi bai co ten, mo ta ngan, trang thai chua hoc/da hoc/hoan thanh.
   - Cho phep vao chi tiet bai hoc.

3. Chi tiet bai hoc
   - Hien thi muc tieu bai hoc.
   - Hien thi ly thuyet ngan, tap trung vao kien thuc can de hieu bai mo phong.
   - Co nut bat dau mo phong.

4. Man hinh mo phong flowchart
   - Flowchart nam o trung tam.
   - Bang bien va output nam ben phai.
   - Thanh dieu khien nam phia duoi gom Run, Pause, Step, Reset.
   - Neu bai co input, cho hoc sinh nhap gia tri truoc khi chay.
   - Khoi dang thuc thi duoc highlight ro rang.
   - Sau moi buoc, bang bien va output cap nhat theo du lieu mo phong.

5. Kiem tra cuoi bai
   - Trac nghiem nhanh ve khai niem, thu tu thuc thi, bien va phep toan.
   - Cau hoi du doan output khi biet input.
   - Cau hoi chon/dien khoi thieu trong flowchart.
   - Cham diem don gian va hien dap an/giai thich.

6. Ket qua bai hoc
   - Hien diem kiem tra.
   - Hien trang thai hoan thanh.
   - Cho phep hoc lai, lam lai quiz hoac quay ve danh sach bai.

7. Luu tien do cuc bo
   - Luu bang PlayerPrefs hoac file JSON cuc bo.
   - Du lieu toi thieu: lessonId, completed, bestScore, lastPlayedAt.

### 3.2. Tinh nang de sau MVP

- Bien dich/chay C++ that.
- Tai khoan hoc sinh/giao vien.
- Dong bo server.
- Cong cu tao bai hoc cho giao vien.
- Keo tha flowchart tu do phuc tap.
- Mo phong 3D hoac game hoa nang.
- Bang xep hang, huy hieu, ban do hoc tap.

### 3.3. Danh muc tinh nang day du cua phan mem

Cot trai cua UI nen phan loai cac tinh nang theo danh muc sau de bao phu toan bo muc tieu san pham:

1. `Tong quan`
   - Gioi thieu phan mem.
   - Hien tien do hoc tap tong quat.
   - Dieu huong nhanh den cac module.

2. `Hoc lap trinh C++`
   - Bai hoc nhap mon C++.
   - Bien, kieu du lieu, nhap/xuat, toan tu, dieu kien, vong lap.
   - Cac bai mo phong flowchart gan voi tung bai hoc.

3. `Mo phong thuat toan`
   - Flowchart cho cac bai co ban.
   - Tim kiem tuyen tinh, tim kiem nhi phan.
   - Sap xep noi bot, sap xep chon, sap xep chen.
   - Dem, tong, max/min, so nguyen to.

4. `Thuc hanh he dieu hanh`
   - Mo phong desktop, cua so, file/folder.
   - Bai tap thao tac copy, paste, rename, delete, search.
   - Bai tap tao thu muc va sap xep tep theo yeu cau.

5. `Cong cu tin hoc co ban`
   - Mo phong thao tac tren trinh soan thao van ban.
   - Mo phong bang tinh co ban: o tinh, cong thuc don gian, tinh tong/trung binh.
   - Mo phong trinh chieu co ban: tao slide, chen noi dung, sap xep slide.

6. `Thi nghiem ao khoa hoc may tinh`
   - Mo phong mang may tinh va truyen goi tin.
   - Mo phong cau truc du lieu don gian neu can: mang, ngan xep, hang doi.
   - Cho phep dieu chinh tham so va quan sat ket qua.

7. `Lap trinh tuong tac`
   - Mo phong code gia C++.
   - Chay thu bang engine mo phong noi bo.
   - Kiem tra output voi input mau.
   - So sanh code gia voi flowchart.

8. `Bai kiem tra`
   - Trac nghiem.
   - Du doan output.
   - Dien khoi thieu.
   - Nhiem vu thao tac tren UI mo phong.

9. `Tien do hoc tap`
   - Diem bai hoc.
   - Bai da hoan thanh.
   - Lan hoc gan nhat.

10. `Huong dan su dung`
    - Huong dan dieu huong.
    - Huong dan doc flowchart.
    - Huong dan lam bai tap mo phong.

## 4. Noi dung bai hoc mau

MVP nen co 3 bai mau de chung minh day du luong tuyen tinh nhap, xu ly, xuat:

### 4.1. Bai 1: Tinh tong hai so

- Kien thuc: bien, kieu du lieu `int`, nhap du lieu, phep cong, xuat ket qua.
- Input: `a`, `b`.
- Xu ly: `sum = a + b`.
- Output: `Tong = sum`.
- Flowchart: Start -> Input a,b -> Process sum = a + b -> Output sum -> End.

### 4.2. Bai 2: Tinh dien tich hinh chu nhat

- Kien thuc: bien, phep nhan, y nghia cong thuc.
- Input: `width`, `height`.
- Xu ly: `area = width * height`.
- Output: `Dien tich = area`.
- Flowchart: Start -> Input width,height -> Process area = width * height -> Output area -> End.

### 4.3. Bai 3: Doi don vi met sang centimet

- Kien thuc: bien, phep nhan voi hang so, output.
- Input: `meter`.
- Xu ly: `centimeter = meter * 100`.
- Output: `centimeter`.
- Flowchart: Start -> Input meter -> Process centimeter = meter * 100 -> Output centimeter -> End.

## 5. Kien truc module trong Unity

### 5.1. Lesson Module

Trach nhiem:

- Doc danh sach `LessonData`.
- Cung cap du lieu cho man hinh danh sach bai, chi tiet bai, mo phong va quiz.
- Quan ly bai hoc hien tai.

Thanh phan de xuat:

- `LessonData`: ScriptableObject chua thong tin bai hoc.
- `LessonDatabase`: ScriptableObject chua danh sach bai hoc.
- `LessonManager`: MonoBehaviour quan ly viec chon bai va truyen du lieu sang cac man hinh.

### 5.2. Flowchart Simulation Module

Trach nhiem:

- Sinh UI node flowchart tu du lieu.
- Ve/quan ly ket noi giua cac node.
- Dieu khien qua trinh mo phong theo danh sach step.
- Highlight node dang chay.
- Phat su kien khi bien/output thay doi.

Thanh phan de xuat:

- `FlowchartView`: tao va hien thi cac node.
- `FlowchartNodeView`: UI cua tung node.
- `FlowchartConnectionView`: UI/line noi node.
- `SimulationController`: dieu khien Run, Pause, Step, Reset.
- `SimulationRuntime`: luu trang thai step hien tai, bien hien tai va output hien tai.

### 5.3. Variable State Module

Trach nhiem:

- Luu danh sach bien trong luc mo phong.
- Cap nhat bien theo tung step.
- Hien thi bang bien ben phai.

Thanh phan de xuat:

- `VariableState`: class du lieu runtime gom name, type, value.
- `VariableTableView`: render danh sach bien.
- `VariableRowView`: hien thi mot dong bien.

### 5.4. Input Module

Trach nhiem:

- Doc danh sach input can nhap tu `LessonData`.
- Tao o nhap gia tri tuong ung.
- Validate du lieu co ban theo kieu `int`, `float`, `string`.
- Dua gia tri input vao `SimulationRuntime` khi bat dau chay.

Thanh phan de xuat:

- `InputPanelView`.
- `InputFieldView`.
- `InputValidator`.

### 5.5. Output Module

Trach nhiem:

- Hien output gia lap cua chuong trinh.
- Cho phep reset output khi chay lai.

Thanh phan de xuat:

- `OutputPanelView`.

### 5.6. Quiz Module

Trach nhiem:

- Hien cau hoi cuoi bai.
- Nhan dap an hoc sinh.
- Cham diem.
- Hien giai thich sau khi nop bai.

Thanh phan de xuat:

- `QuizData` va `QuizQuestionData`.
- `QuizController`.
- `QuestionView`.
- `QuizResultView`.

### 5.7. Progress Save Module

Trach nhiem:

- Luu tien do cuc bo.
- Doc tien do khi mo ung dung.
- Cap nhat diem tot nhat sau khi lam quiz.

Thanh phan de xuat:

- `ProgressData`.
- `ProgressService`.
- `LocalProgressRepository`.

### 5.8. UI Navigation Module

Trach nhiem:

- Quan ly bo cuc UI hai vung.
- Dieu huong theo lua chon tinh nang o cot trai.
- Cap nhat noi dung chi tiet o vung phai ma khong can tao qua nhieu scene rieng.
- Giu cac panel noi dung tach biet, de bao tri.

Thanh phan de xuat:

- `MainLayoutController`.
- `FeatureSidebarView`.
- `ContentAreaController`.
- `ScreenManager` hoac `PanelManager`.
- `BaseScreen`.
- Cac panel noi dung: `LessonListPanel`, `LessonDetailPanel`, `SimulationPanel`, `QuizPanel`, `ProgressPanel`, `GuidePanel`, `ResultPanel`.

### 5.9. Operating System Simulation Module

Trach nhiem:

- Mo phong moi truong desktop an toan trong UI.
- Mo phong file, folder, cua so, menu ngu canh va cac thao tac co ban.
- Tao nhiem vu thao tac nhu tao thu muc, doi ten file, sao chep, di chuyen, xoa, tim kiem.
- Cham dung/sai dua tren trang thai mo phong, khong tac dong file that tren may.

Thanh phan de xuat:

- `VirtualDesktopPanel`.
- `VirtualFileSystemModel`.
- `VirtualFileItemView`.
- `OperatingTaskData`.
- `OperatingTaskValidator`.

### 5.10. Application Tools Simulation Module

Trach nhiem:

- Mo phong cac cong cu tin hoc co ban bang UI don gian.
- Ho tro bai tap thao tac trong trinh soan thao van ban, bang tinh va trinh chieu.
- Cham ket qua dua tren trang thai UI mo phong.

Thanh phan de xuat:

- `WordProcessorSimulationPanel`.
- `SpreadsheetSimulationPanel`.
- `PresentationSimulationPanel`.
- `ToolTaskData`.
- `ToolTaskValidator`.

### 5.11. Virtual Lab Module

Trach nhiem:

- Quan ly cac thi nghiem ao khoa hoc may tinh.
- Cung cap tham so dau vao va vung quan sat ket qua.
- Dung chung co che step/run/reset voi Simulation Module neu phu hop.

Thanh phan de xuat:

- `VirtualLabData`.
- `VirtualLabPanel`.
- `ParameterControlPanel`.
- `LabRuntime`.
- `LabResultView`.

### 5.12. Network Simulation Module

Trach nhiem:

- Mo phong mang may tinh bang cac node thiet bi va duong ket noi.
- Mo phong goi tin di chuyen tu may gui den may nhan.
- Cho phep thay doi so thiet bi, trang thai ket noi va quan sat ket qua truyen.

Thanh phan de xuat:

- `NetworkTopologyData`.
- `NetworkDeviceView`.
- `PacketView`.
- `NetworkSimulationController`.

### 5.13. Interactive Programming Module

Trach nhiem:

- Hien code gia C++ hoac cac khoi lenh tuong ung voi flowchart.
- Cho hoc sinh chay thu bang engine mo phong noi bo.
- So sanh output voi dap an mong doi.
- Ve sau co the mo rong thanh trinh soan thao code that.

Thanh phan de xuat:

- `PseudoCodePanel`.
- `CodeStepHighlighter`.
- `TestCaseData`.
- `TestCaseRunner`.
- `CodeFlowchartMapper`.

## 6. Mo hinh du lieu

Khuyen nghi dung ScriptableObject cho MVP. Neu can WebGL hoac import noi dung dong ve sau, co the them lop JSON importer sau.

### 6.1. LessonData

```csharp
public class LessonData : ScriptableObject
{
    public string id;
    public string title;
    public string description;
    public string[] objectives;
    public string theoryText;
    public InputFieldData[] inputFields;
    public FlowchartData flowchart;
    public QuizData quiz;
}
```

### 6.2. InputFieldData

```csharp
public class InputFieldData
{
    public string variableName;
    public string displayName;
    public ValueType valueType;
    public string defaultValue;
}
```

### 6.3. FlowchartData

```csharp
public class FlowchartData
{
    public string startNodeId;
    public FlowchartNodeData[] nodes;
    public FlowchartConnectionData[] connections;
    public SimulationStepData[] steps;
}
```

### 6.4. FlowchartNodeData

```csharp
public class FlowchartNodeData
{
    public string id;
    public FlowchartNodeType type;
    public string title;
    public string content;
    public Vector2 position;
}
```

Loai node can co trong MVP:

- `Start`
- `Input`
- `Process`
- `Output`
- `End`

Loai node de sau MVP:

- `Decision`
- `LoopStart`
- `LoopEnd`

### 6.5. SimulationStepData

```csharp
public class SimulationStepData
{
    public string activeNodeId;
    public VariableUpdateData[] variableUpdates;
    public string outputAppend;
    public string explanation;
}
```

### 6.6. VariableUpdateData

```csharp
public class VariableUpdateData
{
    public string variableName;
    public string valueExpression;
}
```

Trong MVP, `valueExpression` chi can ho tro bieu thuc don gian:

- Gan truc tiep tu input: `input:a`.
- Cong: `a + b`.
- Nhan: `width * height`, `meter * 100`.

Khong can parser C++ day du.

### 6.7. QuizQuestionData

```csharp
public class QuizQuestionData
{
    public QuizQuestionType type;
    public string questionText;
    public string[] options;
    public int correctOptionIndex;
    public string correctTextAnswer;
    public string explanation;
}
```

Loai cau hoi MVP:

- `MultipleChoice`
- `PredictOutput`
- `FillMissingBlock`

### 6.8. SimulationActivityData

De cac tinh nang khac nhau dung chung mot khung du lieu, nen co lop mo ta hoat dong mo phong tong quat.

```csharp
public class SimulationActivityData : ScriptableObject
{
    public string id;
    public string title;
    public SimulationCategory category;
    public string description;
    public string[] objectives;
    public ParameterData[] parameters;
    public QuizData quiz;
}
```

Loai `SimulationCategory`:

- `ProgrammingFlowchart`
- `AlgorithmVisualization`
- `OperatingSystemPractice`
- `ApplicationToolPractice`
- `VirtualComputerScienceLab`
- `InteractiveProgramming`

### 6.9. ParameterData

```csharp
public class ParameterData
{
    public string id;
    public string label;
    public ValueType valueType;
    public string defaultValue;
    public string minValue;
    public string maxValue;
}
```

Dung cho cac thi nghiem ao co tham so nhu kich thuoc mang, toc do mo phong, so may trong mang, trang thai ket noi.

### 6.10. TaskValidationData

```csharp
public class TaskValidationData
{
    public string id;
    public string instruction;
    public string expectedStateExpression;
    public string successMessage;
    public string failureMessage;
}
```

Dung cho bai tap thao tac he dieu hanh, cong cu tin hoc co ban va lap trinh tuong tac. Vi du `expectedStateExpression` co the mo ta rang trong desktop mo phong phai ton tai thu muc `BaiTap` hoac output phai bang `Tong = 8`.

## 7. Co che mo phong thuat toan

### 7.1. Nguyen tac mo phong

Phan mem khong phan tich code C++ that. Moi bai hoc duoc dinh nghia bang danh sach node flowchart va danh sach buoc mo phong. Moi buoc cho biet node nao dang chay, bien nao thay doi, output nao duoc them va giai thich nao can hien thi.

Quy trinh chay:

1. Hoc sinh nhap input.
2. `SimulationController` reset runtime state.
3. Runtime tao bien ban dau tu input.
4. Khi bam Step hoac Run, controller lay step tiep theo.
5. Flowchart highlight `activeNodeId`.
6. Variable module ap dung `variableUpdates`.
7. Output module them `outputAppend` neu co.
8. Explanation panel hien giai thich ngan.
9. Neu het step, hien trang thai hoan thanh mo phong.

### 7.2. Thuat toan Step

Pseudo-code:

```text
StepSimulation():
    if currentStepIndex >= steps.count:
        mark simulation as finished
        return

    step = steps[currentStepIndex]
    highlight node with step.activeNodeId

    for each update in step.variableUpdates:
        value = EvaluateExpression(update.valueExpression, variables, inputs)
        variables[update.variableName] = value

    if step.outputAppend is not empty:
        output += ResolveTemplate(step.outputAppend, variables)

    show step.explanation
    refresh variable table
    refresh output panel
    currentStepIndex += 1
```

### 7.3. Thuat toan Run tu dong

Pseudo-code:

```text
RunSimulation():
    isRunning = true
    while isRunning and not finished:
        StepSimulation()
        wait stepDelay seconds
```

Trong Unity, nen dung Coroutine:

```csharp
IEnumerator RunRoutine()
{
    isRunning = true;
    while (isRunning && !IsFinished)
    {
        StepSimulation();
        yield return new WaitForSeconds(stepDelay);
    }
}
```

### 7.4. Thuat toan Reset

Pseudo-code:

```text
ResetSimulation():
    stop running coroutine
    currentStepIndex = 0
    clear variables
    clear output
    clear highlighted node
    reload input default values
    refresh UI
```

### 7.5. Xu ly bieu thuc don gian

MVP chi can `SimpleExpressionEvaluator`, khong can parser lon.

Ho tro:

- Gia tri so: `100`, `3.14`.
- Lay input: `input:a`.
- Lay bien da co: `a`, `b`, `sum`.
- Phep toan 2 toan hang: `a + b`, `width * height`, `meter * 100`.

Pseudo-code:

```text
EvaluateExpression(expr):
    if expr starts with "input:":
        return input value by name

    if expr is variable name:
        return variable value

    if expr is number:
        return number

    split expr by operator +, -, *, /
    leftValue = EvaluateToken(left)
    rightValue = EvaluateToken(right)
    return ApplyOperator(leftValue, operator, rightValue)
```

## 8. Thiet ke UI/UX

### 8.1. Huong thiet ke chung

Giao dien can ro rang, de doc, phu hop hoc sinh cap 3 va phong may. Khong can game hoa nang. Can uu tien tinh truc quan, trang thai ro rang va it gay roi. Phan mem duoc xay dung hoan toan tren Unity UI, khong can the gioi 3D trong MVP.

Bo cuc chinh cua ung dung la hai vung:

- Cot trai: danh sach cac tinh nang/module cua phan mem.
- Vung phai: khu vuc trien khai chi tiet cua tinh nang dang duoc chon.

Cot trai luon hien thi de hoc sinh biet minh dang o dau va co the chuyen nhanh giua cac tinh nang. Vung phai thay doi noi dung theo lua chon, vi du khi chon `Hoc lap trinh C++` thi hien danh sach bai hoc, khi chon mot bai thi hien chi tiet bai, khi chon `Mo phong flowchart` thi hien flowchart va bang bien.

Nguyen tac:

- Moi man hinh chi tap trung vao mot muc tieu.
- Nut chinh noi bat, vi du `Bat dau mo phong`, `Chay`, `Tiep theo`.
- Flowchart co mau sac phan biet loai khoi.
- Khoi dang chay co vien sang hoac nen sang.
- Bang bien cap nhat co hieu ung nhe de hoc sinh nhan ra thay doi.
- Font de doc, co the dung TextMeshPro.

### 8.2. Main Layout hai vung

Bo cuc:

- Cot trai chiem khoang 22-28% chieu rong man hinh.
- Vung phai chiem khoang 72-78% chieu rong man hinh.
- Cot trai co nen dam hon hoac mau rieng de tach khoi noi dung.
- Vung phai co header hien ten tinh nang/bai hoc dang mo.
- Tren man hinh nho hoac WebGL sau nay, cot trai co the thu gon thanh menu icon.

Cot trai gom cac muc:

- `Tong quan`
- `Hoc lap trinh C++`
- `Mo phong flowchart`
- `Mo phong thuat toan`
- `Thuc hanh he dieu hanh`
- `Cong cu tin hoc co ban`
- `Thi nghiem ao khoa hoc may tinh`
- `Lap trinh tuong tac`
- `Bai kiem tra`
- `Tien do hoc tap`
- `Huong dan su dung`
- `Thoat`

Trang thai muc trong cot trai:

- Normal: muc chua chon.
- Active: muc dang duoc mo, co mau nen noi bat.
- Completed: neu la bai hoc da hoan thanh, co dau tick hoac diem.

Vung phai gom:

- Header: ten tinh nang, mo ta ngan, nut quay lai neu dang o chi tiet bai.
- Content body: noi dung chinh cua tinh nang.
- Footer/action bar: nut hanh dong chinh nhu `Bat dau mo phong`, `Lam bai kiem tra`, `Luu ket qua`.

### 8.3. Tong quan / Main Dashboard

Thanh phan:

- Tieu de ung dung.
- Mo ta ngan ve muc tieu phan mem.
- Card tom tat so bai hoc, so bai da hoan thanh, diem tot nhat.
- Nut `Bat dau hoc` de mo muc `Hoc lap trinh C++`.
- Huong dan nhanh: chon bai -> doc ly thuyet -> xem flowchart -> lam kiem tra.

### 8.4. Hoc lap trinh C++ / Lesson List Panel

Thanh phan:

- Danh sach card bai hoc.
- Moi card gom ten bai, mo ta ngan, trang thai, diem tot nhat neu co.
- Nut vao chi tiet bai hoc.
- Bo loc don gian theo nhom kien thuc neu sau nay co nhieu bai.

### 8.5. Lesson Detail Panel

Thanh phan:

- Tieu de bai.
- Muc tieu hoc tap.
- Ly thuyet ngan.
- Vi du C++ dang minh hoa, chi de doc, khong chay that.
- Nut `Bat dau mo phong`.

### 8.6. Mo phong flowchart / Simulation Panel

Bo cuc:

- Cot trai cua ung dung van la danh sach tinh nang.
- Trong vung phai, khu vuc trung tam la flowchart.
- Ben phai noi bo cua vung phai la bang bien, output va giai thich buoc hien tai.
- Phia duoi vung phai la nut Run, Pause, Step, Reset, thanh toc do neu can.

Thanh phan flowchart:

- Start/End: hinh oval.
- Input/Output: hinh binh hanh.
- Process: hinh chu nhat.
- Decision de sau MVP: hinh thoi.

Trang thai node:

- Normal: mau nen nhe.
- Active: mau sang, vien dam, co the them hieu ung pulse nhe.
- Completed: mau xanh nhe hoac dau tick.

### 8.7. Bai kiem tra / Quiz Panel

Thanh phan:

- Cau hoi hien tung cau.
- Lua chon dap an.
- Nut `Kiem tra` hoac `Tiep theo`.
- Sau khi tra loi, hien dung/sai va giai thich ngan.

### 8.8. Ket qua / Result Panel

Thanh phan:

- Diem so.
- So cau dung/tong cau.
- Danh gia ngan: can on lai/dat/rat tot.
- Nut `Hoc lai`, `Lam lai quiz`, `Ve danh sach bai`.

### 8.9. Tien do hoc tap / Progress Panel

Thanh phan:

- Danh sach bai hoc da hoc.
- Diem cao nhat tung bai.
- Trang thai chua hoc/dang hoc/hoan thanh.
- Tong so bai da hoan thanh.

### 8.10. Huong dan su dung / Guide Panel

Thanh phan:

- Huong dan cach chon bai hoc.
- Huong dan cach doc flowchart.
- Giai thich nut Run, Pause, Step, Reset.
- Giai thich bang bien va output.

### 8.11. Mo phong thuat toan / Algorithm Simulation Panel

Thanh phan:

- Danh sach thuat toan: tim kiem, sap xep, dem, tong, max/min, so nguyen to.
- Vung nhap tham so: mang so, gia tri can tim, toc do chay.
- Vung mo phong truc quan: cac o mang, con tro dang xet, phan tu dang so sanh.
- Bang trang thai: chi so `i`, `j`, gia tri tam, so lan so sanh, ket qua.
- Nut Run, Pause, Step, Reset.

### 8.12. Thuc hanh he dieu hanh / Operating System Practice Panel

Thanh phan:

- Desktop mo phong nam trong vung phai.
- Thanh taskbar, icon file/folder, cua so file explorer gia lap.
- Bang nhiem vu ben canh hoac phia tren: vi du `Tao thu muc BaiTap va doi ten file input.txt thanh data.txt`.
- Nut `Kiem tra thao tac`, `Lam lai`, `Goi y`.
- Phan hoi dung/sai dua tren trang thai desktop mo phong.

### 8.13. Cong cu tin hoc co ban / Application Tools Panel

Thanh phan:

- Danh sach cong cu mo phong: soan thao van ban, bang tinh, trinh chieu.
- Vung thao tac UI gia lap cua tung cong cu.
- Bang yeu cau bai tap.
- Nut kiem tra ket qua.
- Vung phan hoi va goi y sua loi.

### 8.14. Thi nghiem ao khoa hoc may tinh / Virtual Lab Panel

Thanh phan:

- Danh sach thi nghiem: mang may tinh, goi tin, cau truc du lieu don gian.
- Vung tham so: so node, trang thai ket noi, toc do goi tin, mang dau vao.
- Vung mo phong: topo mang, goi tin, duong truyen, trang thai thanh cong/that bai.
- Log su kien de hoc sinh theo doi tung buoc.
- Nut Run, Pause, Step, Reset.

### 8.15. Lap trinh tuong tac / Interactive Programming Panel

Thanh phan:

- Vung code gia C++ hoac cac dong lenh C++ minh hoa.
- Vung flowchart lien ket voi code.
- Vung input/output va test case.
- Nut chay thu bang engine mo phong noi bo.
- Ket qua so sanh output thuc te va output mong doi.

## 9. Cau truc thu muc de xuat

```text
Assets/
  _Project/
    Scripts/
      Core/
      Lessons/
      Flowchart/
      Simulation/
      Algorithms/
      OperatingSystem/
      ApplicationTools/
      VirtualLabs/
      InteractiveProgramming/
      Quiz/
      Progress/
      UI/
    ScriptableObjects/
      Lessons/
      Databases/
    Prefabs/
      UI/
      Flowchart/
      AlgorithmVisuals/
      VirtualDesktop/
      VirtualLabs/
    Scenes/
      Main.unity
    Art/
      Icons/
      Sprites/
    Resources/
```

Ghi chu:

- Dat code rieng trong `Assets/_Project/Scripts` de tach khoi asset mac dinh cua Unity.
- Dung mot scene `Main.unity` cho MVP, quan ly man hinh bang UI panels.
- ScriptableObject bai hoc nam trong `Assets/_Project/ScriptableObjects/Lessons`.

## 10. Cac buoc thuc hien MVP

MVP uu tien tao khung UI va module loi de tat ca tinh nang day du co vi tri trong phan mem. Trong giai doan dau, mot so module lon co the chi co man hinh khung noi dung tam thoi gom mo ta, du lieu mau va mot demo nho. Sau do moi module duoc nang cap dan ma khong can doi lai bo cuc tong the.

### Giai doan 1: Chuan bi project va UI khung

Cong viec:

- Tao thu muc `_Project`.
- Tao scene `Main`.
- Tao Canvas, EventSystem, camera va UI root.
- Tao `MainLayoutController`, `FeatureSidebarView`, `ContentAreaController`.
- Tao cot trai gom day du danh muc tinh nang: Tong quan, Hoc lap trinh C++, Mo phong thuat toan, Thuc hanh he dieu hanh, Cong cu tin hoc co ban, Thi nghiem ao, Lap trinh tuong tac, Bai kiem tra, Tien do, Huong dan.
- Tao cac panel noi dung ben phai, co the bat dau bang khung noi dung tam thoi cho cac module chua trien khai sau.
- Tao flow dieu huong trong cung mot scene: chon muc ben trai -> doi panel ben phai.

Ket qua mong doi:

- Chay ung dung va chuyen duoc giua cac tinh nang bang cot trai.
- Vung phai hien dung noi dung hoac khung noi dung tam thoi cua tinh nang dang chon.

### Giai doan 2: Tao du lieu bai hoc

Cong viec:

- Tao cac class ScriptableObject: `LessonData`, `LessonDatabase`, `FlowchartData`, `QuizData`.
- Tao 2-3 bai hoc mau.
- Tao UI hien danh sach bai hoc tu `LessonDatabase`.

Ket qua mong doi:

- Danh sach bai hoc hien dung theo du lieu.
- Bam vao bai nao thi chi tiet bai do hien dung noi dung.

### Giai doan 3: Xay dung flowchart UI

Cong viec:

- Tao prefab node flowchart.
- Tao cac style cho Start, Input, Process, Output, End.
- Tao `FlowchartView` sinh node theo `FlowchartData`.
- Tao ket noi giua cac node bang UI line don gian, uu tien duong thang co mui ten giua cac node lien tiep.

Ket qua mong doi:

- Vao man hinh mo phong thay flowchart dung vi tri va noi dung.

### Giai doan 4: Xay dung Simulation Runtime

Cong viec:

- Tao `SimulationRuntime` luu currentStepIndex, variables, output.
- Tao `SimulationController` cho Run, Pause, Step, Reset.
- Tao co che highlight node active.
- Tao `SimpleExpressionEvaluator` cho phep toan don gian.

Ket qua mong doi:

- Bam Step thi flowchart chay tung buoc.
- Bam Run thi tu dong chay theo thoi gian.
- Bang bien va output cap nhat dung.

### Giai doan 5: Xay dung input, variable table va output panel

Cong viec:

- Tao input panel theo `InputFieldData`.
- Validate input co ban.
- Tao bang bien.
- Tao output panel.
- Ket noi input vao runtime.

Ket qua mong doi:

- Hoc sinh nhap duoc gia tri.
- Mo phong dung voi input da nhap.

### Giai doan 6: Xay dung Quiz Module

Cong viec:

- Tao du lieu quiz cho tung bai.
- Tao UI cau hoi.
- Cham diem.
- Hien giai thich dap an.

Ket qua mong doi:

- Sau mo phong, hoc sinh lam quiz va nhan diem.

### Giai doan 7: Luu tien do cuc bo

Cong viec:

- Tao `ProgressData`.
- Tao `ProgressService`.
- Luu va doc tien do bang JSON file hoac PlayerPrefs.
- Cap nhat lesson card theo tien do.

Ket qua mong doi:

- Thoat va mo lai ung dung van giu diem/trang thai hoan thanh.

### Giai doan 8: Hoan thien UI va kiem thu

Cong viec:

- Lam ro mau sac node, trang thai active/completed.
- Kiem tra cac kich thuoc man hinh Windows thong dung.
- Sua loi dieu huong, reset, input rong/sai kieu.
- Kiem tra 2-3 bai mau tu dau den cuoi.

Ket qua mong doi:

- MVP co the demo lien tuc: chon bai -> doc ly thuyet -> mo phong -> quiz -> luu ket qua.

### Giai doan 9: Bo sung khung noi dung co cau truc cho cac tinh nang lon

Cong viec:

- Tao panel `AlgorithmSimulationPanel` voi danh sach thuat toan va mot demo mang tinh.
- Tao panel `OperatingSystemPracticePanel` voi desktop mo phong don gian va 1 nhiem vu mau.
- Tao panel `ApplicationToolsPanel` voi mo ta cac cong cu se mo phong.
- Tao panel `VirtualLabPanel` voi mo ta thi nghiem mang may tinh va tham so mau.
- Tao panel `InteractiveProgrammingPanel` hien code gia C++ lien ket voi bai flowchart hien co.

Ket qua mong doi:

- Phan mem the hien day du cau truc tinh nang theo yeu cau.
- Cac module chua hoan thien van co vi tri, UI va huong trien khai ro rang.
- Khi tiep tuc phat trien, chi can thay khung noi dung tam thoi bang logic mo phong that.

## 11. Timeline goi y cho mot nguoi

Neu lam ban MVP gon nhung van co day du khung tinh nang, co the chia trong 5 tuan:

### Tuan 1: Khung ung dung va du lieu

- Tao cau truc thu muc.
- Tao scene, MainLayoutController va cot trai danh muc tinh nang.
- Tao LessonData/LessonDatabase.
- Tao panel tong quan, danh sach bai, chi tiet bai.

### Tuan 2: Flowchart UI va mo phong buoc

- Tao node prefab.
- Render flowchart tu du lieu.
- Tao SimulationController.
- Hoan thanh Step, Run, Pause, Reset.

### Tuan 3: Bang bien, input, output va quiz

- Tao input panel.
- Tao variable table va output panel.
- Tao SimpleExpressionEvaluator.
- Tao Quiz Module.

### Tuan 4: Luu tien do, noi dung mau va polish

- Tao 2-3 bai hoc mau hoan chinh.
- Luu tien do cuc bo.
- Hoan thien UI.
- Test toan bo flow.

### Tuan 5: Khung cac tinh nang mo rong va build demo

- Tao panel mo phong thuat toan.
- Tao panel thuc hanh he dieu hanh.
- Tao panel cong cu tin hoc co ban.
- Tao panel thi nghiem ao khoa hoc may tinh.
- Tao panel lap trinh tuong tac.
- Build Windows demo.

## 12. Rui ro va cach giam rui ro

### Rui ro 1: Co gang lam parser C++ qua som

- Tac dong: vuot pham vi, kho debug, mat nhieu thoi gian.
- Giai phap: chi dung step data va expression evaluator don gian trong MVP.

### Rui ro 2: UI flowchart keo tha qua phuc tap

- Tac dong: ton thoi gian vao drag/drop va validation.
- Giai phap: MVP chi can playback flowchart co san; keo tha de giai doan sau.

### Rui ro 3: Noi dung hard-code gay kho mo rong

- Tac dong: them bai moi phai sua code.
- Giai phap: tat ca bai hoc, node, step, quiz nam trong ScriptableObject.

### Rui ro 4: WebGL yeu cau toi uu som

- Tac dong: lam phuc tap build pipeline.
- Giai phap: uu tien Windows PC truoc, tranh API khong ho tro WebGL de sau nay de chuyen.

## 13. Tieu chi hoan thanh MVP

MVP duoc xem la hoan thanh khi:

- Co it nhat 2 bai hoc mau chay duoc tu dau den cuoi.
- Hoc sinh co the nhap input, chay flowchart tung buoc va xem bang bien/output thay doi.
- Co quiz cuoi bai va cham diem dung.
- Ket qua hoc tap duoc luu cuc bo.
- UI cot trai hien day du cac nhom tinh nang cua phan mem.
- Vung phai co panel noi dung cho tung nhom tinh nang, trong do module C++/flowchart co demo hoat dong that, cac module lon khac co khung UI va mo ta trien khai ro rang.
- Build Windows chay duoc doc lap.
- Code module ro rang, bai hoc moi co the them bang ScriptableObject ma khong can sua engine mo phong.

## 14. Huong mo rong sau MVP

Sau khi MVP on dinh, co the mo rong theo thu tu:

1. Them node Decision de mo phong cau lenh `if/else`.
2. Them node Loop de mo phong `for`, `while`.
3. Them bai thuat toan co ban: max/min, dem, tong 1..n, so nguyen to.
4. Them tim kiem tuyen tinh, tim kiem nhi phan va sap xep voi mo phong mang.
5. Nang cap module thuc hanh he dieu hanh voi nhieu nhiem vu file/folder.
6. Nang cap module cong cu tin hoc co ban voi bai tap van ban, bang tinh, trinh chieu.
7. Them thi nghiem ao mang may tinh voi goi tin va topo tuy chinh.
8. Them che do dien khoi thieu trong flowchart.
9. Them che do keo tha flowchart don gian.
10. Them lap trinh tuong tac voi code gia C++, test case va so sanh output.
11. Them import/export JSON cho noi dung bai hoc.
12. Build WebGL va toi uu giao dien cho trinh duyet.
