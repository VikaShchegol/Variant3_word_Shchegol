namespace variant_3_word
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            panelMain = new Panel();
            btnClear = new Button();
            btnStart = new Button();
            lblStatus = new Label();
            txtLog = new RichTextBox();
            panelHeader.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(52, 73, 94);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(900, 85);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(410, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Індивідуальне завдання №3";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(245, 247, 250);
            panelMain.Controls.Add(btnClear);
            panelMain.Controls.Add(btnStart);
            panelMain.Controls.Add(lblStatus);
            panelMain.Controls.Add(txtLog);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 85);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(900, 465);
            panelMain.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(231, 76, 60);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(657, 28);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(180, 48);
            btnClear.TabIndex = 3;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(39, 174, 96);
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(432, 28);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(200, 48);
            btnStart.TabIndex = 2;
            btnStart.Text = "Запустити редактор";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatus.Location = new Point(30, 40);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(234, 25);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Статус: очікування запуску";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.White;
            txtLog.BorderStyle = BorderStyle.FixedSingle;
            txtLog.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtLog.Location = new Point(30, 98);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(807, 329);
            txtLog.TabIndex = 0;
            txtLog.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 550);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            MinimumSize = new Size(850, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Варіант 3 - Microsoft Word";
            Load += Form1_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelMain;
        private RichTextBox txtLog;
        private Label lblStatus;
        private Button btnStart;
        private Button btnClear;
    }
}