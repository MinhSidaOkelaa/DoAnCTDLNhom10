namespace DoAnCTDLNhom10
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStackInfo = new System.Windows.Forms.Label();
            this.lblInputHint = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.RichTextBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnPaste = new System.Windows.Forms.Button();
            this.btnPeek = new System.Windows.Forms.Button();
            this.btnClearStack = new System.Windows.Forms.Button();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLength = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSortAlgo = new System.Windows.Forms.Label();
            this.cboAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblSortBy = new System.Windows.Forms.Label();
            this.cboSortBy = new System.Windows.Forms.ComboBox();
            this.btnSort = new System.Windows.Forms.Button();
            this.lblSortTime = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(30, 60, 114);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(784, 48);
            this.lblTitle.Text = "   SMART CLIPBOARD MANAGER";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblStackInfo
            this.lblStackInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStackInfo.ForeColor = System.Drawing.Color.FromArgb(30, 60, 114);
            this.lblStackInfo.Location = new System.Drawing.Point(14, 55);
            this.lblStackInfo.Name = "lblStackInfo";
            this.lblStackInfo.Size = new System.Drawing.Size(250, 22);
            this.lblStackInfo.Text = "Stack: 0 muc";

            // lblInputHint
            this.lblInputHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInputHint.ForeColor = System.Drawing.Color.Gray;
            this.lblInputHint.Location = new System.Drawing.Point(14, 80);
            this.lblInputHint.Name = "lblInputHint";
            this.lblInputHint.Size = new System.Drawing.Size(300, 20);
            this.lblInputHint.Text = "Nhap van ban vao day roi nhan Copy:";

            // txtInput
            this.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInput.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtInput.Location = new System.Drawing.Point(14, 102);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(520, 100);
            this.txtInput.TabIndex = 0;
            this.txtInput.Text = "";

            // btnCopy
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCopy.ForeColor = System.Drawing.Color.White;
            this.btnCopy.Location = new System.Drawing.Point(550, 102);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(210, 40);
            this.btnCopy.TabIndex = 1;
            this.btnCopy.Text = "COPY (Push)";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);

            // btnPaste
            this.btnPaste.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.btnPaste.FlatAppearance.BorderSize = 0;
            this.btnPaste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaste.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPaste.ForeColor = System.Drawing.Color.White;
            this.btnPaste.Location = new System.Drawing.Point(550, 150);
            this.btnPaste.Name = "btnPaste";
            this.btnPaste.Size = new System.Drawing.Size(210, 40);
            this.btnPaste.TabIndex = 2;
            this.btnPaste.Text = "PASTE (Pop)";
            this.btnPaste.UseVisualStyleBackColor = false;
            this.btnPaste.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaste.Click += new System.EventHandler(this.btnPaste_Click);

            // btnPeek
            this.btnPeek.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnPeek.FlatAppearance.BorderSize = 0;
            this.btnPeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPeek.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.btnPeek.Location = new System.Drawing.Point(14, 210);
            this.btnPeek.Name = "btnPeek";
            this.btnPeek.Size = new System.Drawing.Size(120, 34);
            this.btnPeek.TabIndex = 3;
            this.btnPeek.Text = "PEEK (Xem)";
            this.btnPeek.UseVisualStyleBackColor = false;
            this.btnPeek.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPeek.Click += new System.EventHandler(this.btnPeek_Click);

            // btnClearStack
            this.btnClearStack.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnClearStack.FlatAppearance.BorderSize = 0;
            this.btnClearStack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearStack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearStack.ForeColor = System.Drawing.Color.White;
            this.btnClearStack.Location = new System.Drawing.Point(144, 210);
            this.btnClearStack.Name = "btnClearStack";
            this.btnClearStack.Size = new System.Drawing.Size(120, 34);
            this.btnClearStack.TabIndex = 4;
            this.btnClearStack.Text = "XOA STACK";
            this.btnClearStack.UseVisualStyleBackColor = false;
            this.btnClearStack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearStack.Click += new System.EventHandler(this.btnClearStack_Click);

            // lblHistoryTitle
            this.lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(30, 60, 114);
            this.lblHistoryTitle.Location = new System.Drawing.Point(14, 258);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Size = new System.Drawing.Size(400, 22);
            this.lblHistoryTitle.Text = "LICH SU CLIPBOARD (History)";

            // dgvHistory
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AllowUserToResizeRows = false;
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSTT, this.colContent, this.colLength, this.colTime});
            this.dgvHistory.Location = new System.Drawing.Point(14, 283);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(750, 200);
            this.dgvHistory.TabIndex = 5;
            this.dgvHistory.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHistory_CellDoubleClick);

            // colSTT
            this.colSTT.HeaderText = "STT";
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            this.colSTT.FillWeight = 15;

            // colContent
            this.colContent.HeaderText = "Noi dung";
            this.colContent.Name = "colContent";
            this.colContent.ReadOnly = true;
            this.colContent.FillWeight = 55;

            // colLength
            this.colLength.HeaderText = "Do dai";
            this.colLength.Name = "colLength";
            this.colLength.ReadOnly = true;
            this.colLength.FillWeight = 15;

            // colTime
            this.colTime.HeaderText = "Thoi gian copy";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            this.colTime.FillWeight = 15;

            // lblSortAlgo
            this.lblSortAlgo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSortAlgo.Location = new System.Drawing.Point(14, 495);
            this.lblSortAlgo.Name = "lblSortAlgo";
            this.lblSortAlgo.Size = new System.Drawing.Size(80, 22);
            this.lblSortAlgo.Text = "Thuat toan:";
            this.lblSortAlgo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // cboAlgorithm
            this.cboAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlgorithm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboAlgorithm.Location = new System.Drawing.Point(95, 495);
            this.cboAlgorithm.Name = "cboAlgorithm";
            this.cboAlgorithm.Size = new System.Drawing.Size(160, 23);
            this.cboAlgorithm.TabIndex = 6;

            // lblSortBy
            this.lblSortBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSortBy.Location = new System.Drawing.Point(270, 495);
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.Size = new System.Drawing.Size(75, 22);
            this.lblSortBy.Text = "Tieu chi:";
            this.lblSortBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // cboSortBy
            this.cboSortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSortBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboSortBy.Location = new System.Drawing.Point(345, 495);
            this.cboSortBy.Name = "cboSortBy";
            this.cboSortBy.Size = new System.Drawing.Size(170, 23);
            this.cboSortBy.TabIndex = 7;

            // btnSort
            this.btnSort.BackColor = System.Drawing.Color.FromArgb(111, 66, 193);
            this.btnSort.FlatAppearance.BorderSize = 0;
            this.btnSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSort.ForeColor = System.Drawing.Color.White;
            this.btnSort.Location = new System.Drawing.Point(530, 492);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(110, 28);
            this.btnSort.TabIndex = 8;
            this.btnSort.Text = "SAP XEP";
            this.btnSort.UseVisualStyleBackColor = false;
            this.btnSort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);

            // lblSortTime
            this.lblSortTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSortTime.ForeColor = System.Drawing.Color.FromArgb(111, 66, 193);
            this.lblSortTime.Location = new System.Drawing.Point(650, 495);
            this.lblSortTime.Name = "lblSortTime";
            this.lblSortTime.Size = new System.Drawing.Size(120, 22);
            this.lblSortTime.Text = "";
            this.lblSortTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.ClientSize = new System.Drawing.Size(784, 531);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblStackInfo);
            this.Controls.Add(this.lblInputHint);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnPaste);
            this.Controls.Add(this.btnPeek);
            this.Controls.Add(this.btnClearStack);
            this.Controls.Add(this.lblHistoryTitle);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.lblSortAlgo);
            this.Controls.Add(this.cboAlgorithm);
            this.Controls.Add(this.lblSortBy);
            this.Controls.Add(this.cboSortBy);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.lblSortTime);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Clipboard Manager - Do An CTDL Nhom 10";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStackInfo;
        private System.Windows.Forms.Label lblInputHint;
        private System.Windows.Forms.RichTextBox txtInput;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnPaste;
        private System.Windows.Forms.Button btnPeek;
        private System.Windows.Forms.Button btnClearStack;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLength;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.Label lblSortAlgo;
        private System.Windows.Forms.ComboBox cboAlgorithm;
        private System.Windows.Forms.Label lblSortBy;
        private System.Windows.Forms.ComboBox cboSortBy;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Label lblSortTime;
    }
}