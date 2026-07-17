/**
 * FlowCode Simulation Engine
 * Manages the state machine and UI synchronization
 */
const state = {
  currentStep: -1,
  isRunning: false,
  vars: {
    a: null,
    b: null,
    sum: null
  },
  nodes: [
    { id: 'node-start', type: 'start', label: 'BẮT ĐẦU', explain: 'Chương trình C++ bắt đầu từ hàm main().' },
    { id: 'node-declare', type: 'process', label: 'Khai báo', explain: 'Cấp phát bộ nhớ cho 3 biến kiểu số nguyên (int).' },
    { id: 'node-input', type: 'input', label: 'Nhập a, b', explain: 'Chương trình đang đợi bạn nhập giá trị từ bàn phím.' },
    { id: 'node-process', type: 'process', label: 'sum = a + b', explain: 'CPU thực hiện phép cộng và lưu kết quả vào biến sum.' },
    { id: 'node-output', type: 'output', label: 'Xuất sum', explain: 'In giá trị của biến sum ra màn hình console.' },
    { id: 'node-end', type: 'end', label: 'KẾT THÚC', explain: 'Chương trình kết thúc thành công (return 0).' }
  ],
  inputQueue: []
};
// UI Elements
const els = {
  nodes: document.querySelectorAll('.flow-node'),
  explanation: document.getElementById('explanation-text'),
  console: document.getElementById('console-output'),
  varA: document.getElementById('val-a'),
  varB: document.getElementById('val-b'),
  varSum: document.getElementById('val-sum'),
  btnRun: document.getElementById('run-btn'),
  btnStep: document.getElementById('step-btn'),
  btnReset: document.getElementById('reset-btn'),
  inputOverlay: document.getElementById('input-overlay'),
  inputField: document.getElementById('input-field'),
  inputSubmit: document.getElementById('input-submit')
};
/**
 * Update UI based on current state
 */
function syncUI() {
  // Update Flowchart highlights
  els.nodes.forEach(node => node.classList.remove('active'));
  if (state.currentStep >= 0 && state.currentStep < state.nodes.length) {
    const currentNodeId = state.nodes[state.currentStep].id;
    const nodeEl = document.getElementById(currentNodeId);
    if (nodeEl) nodeEl.classList.add('active');
    // Update Explanation
    els.explanation.textContent = state.nodes[state.currentStep].explain;
  }
  // Update Variable Table
  els.varA.textContent = state.vars.a !== null ? state.vars.a : '?';
  els.varB.textContent = state.vars.b !== null ? state.vars.b : '?';
  els.varSum.textContent = state.vars.sum !== null ? state.vars.sum : '?';
  // Toggle buttons
  els.btnRun.disabled = state.isRunning;
  els.btnStep.disabled = state.isRunning || state.currentStep >= state.nodes.length - 1;
}
/**
 * Log to simulator console
 */
function logToConsole(msg, type = 'info') {
  const div = document.createElement('div');
  div.textContent = msg;
  if (type === 'error') div.className = 'text-red-400';
  if (type === 'input') div.className = 'text-blue-400';
  els.console.appendChild(div);
  els.console.scrollTop = els.console.scrollHeight;
}
/**
 * Reset simulation
 */
function resetSimulation() {
  state.currentStep = -1;
  state.isRunning = false;
  state.vars.a = null;
  state.vars.b = null;
  state.vars.sum = null;
  state.inputQueue = [];
  els.console.innerHTML = '<div class="text-slate-500 italic mb-2">// Chương trình đã được reset.</div>';
  els.inputOverlay.classList.add('hidden');
  syncUI();
}
/**
 * Execute a single logic step
 */
async function performStep() {
  state.currentStep++;
  syncUI();
  const node = state.nodes[state.currentStep];
  if (!node) return;
  switch (node.id) {
    case 'node-start':
      logToConsole("Bắt đầu chương trình...");
      break;
    case 'node-declare':
      state.vars.a = 0;
      state.vars.b = 0;
      state.vars.sum = 0;
      logToConsole("Khai báo biến: int a, b, sum;");
      break;
    case 'node-input':
      return new Promise((resolve) => {
        els.inputOverlay.classList.remove('hidden');
        els.inputField.focus();
        const handleSubmit = () => {
          const val = els.inputField.value;
          if (val === "") return;
          if (state.inputQueue.length === 0) {
            state.vars.a = parseInt(val);
            logToConsole(`cin >> a; (Giá trị: ${val})`, 'input');
            state.inputQueue.push(val);
            els.inputField.value = "";
            els.inputField.placeholder = "Nhập tiếp số b...";
          } else {
            state.vars.b = parseInt(val);
            logToConsole(`cin >> b; (Giá trị: ${val})`, 'input');
            els.inputOverlay.classList.add('hidden');
            els.inputField.value = "";
            els.inputField.placeholder = "Nhập số...";
            state.inputQueue = []; // Clear for next run
            els.inputSubmit.removeEventListener('click', handleSubmit);
            syncUI();
            resolve();
          }
        };
        els.inputSubmit.addEventListener('click', handleSubmit);
      });
    case 'node-process':
      state.vars.sum = state.vars.a + state.vars.b;
      logToConsole(`Tính toán: sum = ${state.vars.a} + ${state.vars.b} = ${state.vars.sum}`);
      break;
    case 'node-output':
      logToConsole(`cout << "Tong la: " << ${state.vars.sum} << endl;`);
      logToConsole(`>>> Kết quả: ${state.vars.sum}`);
      break;
    case 'node-end':
      logToConsole("Chương trình hoàn tất.");
      state.isRunning = false;
      break;
  }
  syncUI();
}
/**
 * Run full simulation with delays
 */
async function runSimulation() {
  if (state.isRunning) return;
  state.isRunning = true;
  while (state.currentStep < state.nodes.length - 1) {
    await performStep();
    // Short delay for visual effect
    if (state.currentStep < state.nodes.length - 1) {
      await new Promise(r => setTimeout(r, 1000));
    }
    // If waiting for input, the loop is paused by the promise in performStep
  }
  state.isRunning = false;
  syncUI();
}
// Event Listeners
els.btnStep.addEventListener('click', performStep);
els.btnRun.addEventListener('click', runSimulation);
els.btnReset.addEventListener('click', resetSimulation);
// Handle Enter key in input field
els.inputField.addEventListener('keypress', (e) => {
  if (e.key === 'Enter') els.inputSubmit.click();
});
// Initial Sync
syncUI();