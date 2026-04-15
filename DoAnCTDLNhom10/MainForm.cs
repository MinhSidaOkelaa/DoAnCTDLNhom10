using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace DoAnCTDLNhom10
{
    public partial class MainForm : Form
    {
        private MyStack clipboardStack = new MyStack();
        private ClipboardItem[] historyArray;

        public MainForm()
        {
            InitializeComponent();

            cboAlgorithm.Items.AddRange(new string[]
            {
                "Bubble Sort",
                "Selection Sort",
                "Insertion Sort",
                "Quick Sort",
                "Merge Sort",
                "Heap Sort"
            });
            cboAlgorithm.SelectedIndex = 0;

            cboSortBy.Items.AddRange(new string[]
            {
                "Theo do dai (ngan -> dai)",
                "Theo thu tu A-Z",
                "Theo thoi gian copy"
            });
            cboSortBy.SelectedIndex = 0;

            UpdateStackInfo();
        }

        // ===== COPY (Push) =====
        private void btnCopy_Click(object sender, EventArgs e)
        {
            string text = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Vui long nhap van ban truoc khi Copy!",
                    "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClipboardItem item = new ClipboardItem(text);
            clipboardStack.Push(item);
            UpdateStackInfo();
            RefreshHistory();
            txtInput.Clear();
            txtInput.Focus();

            MessageBox.Show(
                "Da COPY thanh cong!\n\n" +
                "Noi dung: \"" + Truncate(text, 60) + "\"\n" +
                "Do dai: " + item.Length + " ky tu\n" +
                "Thoi gian: " + item.CopiedTime.ToString("HH:mm:ss"),
                "COPY (Push)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===== PASTE (Pop) =====
        private void btnPaste_Click(object sender, EventArgs e)
        {
            if (clipboardStack.IsEmpty())
            {
                MessageBox.Show("Stack dang rong! Khong co gi de Paste.",
                    "Stack rong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClipboardItem item = clipboardStack.Pop();
            txtInput.Text = item.Content;
            UpdateStackInfo();
            RefreshHistory();

            MessageBox.Show(
                "Da PASTE (Pop) thanh cong!\n\n" +
                "Noi dung: \"" + Truncate(item.Content, 60) + "\"\n" +
                "Duoc copy luc: " + item.CopiedTime.ToString("HH:mm:ss"),
                "PASTE (Pop)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===== PEEK =====
        private void btnPeek_Click(object sender, EventArgs e)
        {
            ClipboardItem topItem = clipboardStack.Peek();
            if (topItem == null)
            {
                MessageBox.Show("Stack dang rong!",
                    "Peek", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Phan tu tren DINH Stack (khong xoa):\n\n" +
                "\"" + Truncate(topItem.Content, 100) + "\"\n\n" +
                "Do dai: " + topItem.Length + " ky tu\n" +
                "Copy luc: " + topItem.CopiedTime.ToString("HH:mm:ss"),
                "PEEK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===== XOA STACK =====
        private void btnClearStack_Click(object sender, EventArgs e)
        {
            if (clipboardStack.IsEmpty())
            {
                MessageBox.Show("Stack da rong!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Ban co chac muon xoa toan bo " + clipboardStack.Count + " muc trong Stack?",
                "Xac nhan xoa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                clipboardStack.Clear();
                UpdateStackInfo();
                RefreshHistory();
                MessageBox.Show("Da xoa toan bo Stack!", "Hoan tat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ===== SAP XEP =====
        private void btnSort_Click(object sender, EventArgs e)
        {
            if (historyArray == null || historyArray.Length == 0)
            {
                MessageBox.Show("Khong co du lieu de sap xep!\nHay Copy vai muc truoc.",
                    "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sortBy = "length";
            switch (cboSortBy.SelectedIndex)
            {
                case 0: sortBy = "length"; break;
                case 1: sortBy = "alpha"; break;
                case 2: sortBy = "time"; break;
            }

            Stopwatch sw = new Stopwatch();
            sw.Start();

            switch (cboAlgorithm.SelectedIndex)
            {
                case 0: SortManager.BubbleSort(historyArray, sortBy); break;
                case 1: SortManager.SelectionSort(historyArray, sortBy); break;
                case 2: SortManager.InsertionSort(historyArray, sortBy); break;
                case 3: SortManager.QuickSort(historyArray, 0, historyArray.Length - 1, sortBy); break;
                case 4: SortManager.MergeSort(historyArray, 0, historyArray.Length - 1, sortBy); break;
                case 5: SortManager.HeapSort(historyArray, sortBy); break;
            }

            sw.Stop();
            DisplayHistory(historyArray);
            lblSortTime.Text = sw.ElapsedMilliseconds + " ms";

            MessageBox.Show(
                "Da sap xep thanh cong!\n\n" +
                "Thuat toan: " + cboAlgorithm.SelectedItem.ToString() + "\n" +
                "Tieu chi: " + cboSortBy.SelectedItem.ToString() + "\n" +
                "Thoi gian: " + sw.ElapsedMilliseconds + " ms\n" +
                "So phan tu: " + historyArray.Length,
                "Ket qua sap xep", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===== DOUBLE CLICK dong trong bang -> lay noi dung =====
        private void dgvHistory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvHistory.Rows.Count)
            {
                string content = dgvHistory.Rows[e.RowIndex].Cells["colContent"].Value.ToString();
                txtInput.Text = content;
            }
        }

        // ===== CAC HAM HO TRO =====
        private void UpdateStackInfo()
        {
            lblStackInfo.Text = "Stack: " + clipboardStack.Count + " muc";
        }

        private void RefreshHistory()
        {
            historyArray = clipboardStack.ToArray();
            DisplayHistory(historyArray);
            lblSortTime.Text = "";
        }

        private void DisplayHistory(ClipboardItem[] items)
        {
            dgvHistory.Rows.Clear();
            for (int i = 0; i < items.Length; i++)
            {
                dgvHistory.Rows.Add(
                    (i + 1).ToString(),
                    items[i].Content,
                    items[i].Length.ToString(),
                    items[i].CopiedTime.ToString("HH:mm:ss dd/MM/yyyy")
                );
            }
        }

        private string Truncate(string text, int maxLength)
        {
            if (text.Length <= maxLength) return text;
            return text.Substring(0, maxLength) + "...";
        }
    }
}
