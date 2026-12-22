namespace StudentAchievementSystem
{
    partial class frmRemedialSupport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSupportTitle = new Label();
            dgvRemedialSupport = new DataGridView();
            btnRefresh = new Button();
            btnPrint = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRemedialSupport).BeginInit();
            SuspendLayout();
            // 
            // lblSupportTitle
            // 
            lblSupportTitle.AutoSize = true;
            lblSupportTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSupportTitle.Location = new Point(194, 38);
            lblSupportTitle.Name = "lblSupportTitle";
            lblSupportTitle.Size = new Size(214, 21);
            lblSupportTitle.TabIndex = 0;
            lblSupportTitle.Text = "الطلاب المحتاجين للدعم العلاجي";
            // 
            // dgvRemedialSupport
            // 
            dgvRemedialSupport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRemedialSupport.Location = new Point(30, 103);
            dgvRemedialSupport.Name = "dgvRemedialSupport";
            dgvRemedialSupport.Size = new Size(629, 266);
            dgvRemedialSupport.TabIndex = 1;
            dgvRemedialSupport.CellClick += dgvRemedialSupport_CellClick;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(51, 391);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(122, 39);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "تحديث القائمة ";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(445, 386);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(110, 36);
            btnPrint.TabIndex = 3;
            btnPrint.Text = "طباعة التقرير";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // frmRemedialSupport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPrint);
            Controls.Add(btnRefresh);
            Controls.Add(dgvRemedialSupport);
            Controls.Add(lblSupportTitle);
            Name = "frmRemedialSupport";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "الطلاب المحتاجين لدعم العلاجي";
            Load += frmRemedialSupport_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRemedialSupport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSupportTitle;
        private DataGridView dgvRemedialSupport;
        private Button btnRefresh;
        private Button btnPrint;
    }
}