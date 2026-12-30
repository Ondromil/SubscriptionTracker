namespace SubscriptionTracker.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel tlpDashboard = null!;
        private Panel pnlCardCount = null!;
        private Panel pnlCardCountAccent = null!;
        private Label lblCountTitle = null!;
        private Label lblCountValue = null!;
        private Label lblCountSubtitle = null!;

        private Panel pnlCardMonthlyCost = null!;
        private Panel pnlCardMonthlyCostAccent = null!;
        private Label lblMonthlyCostTitle = null!;
        private Label lblMonthlyCostValue = null!;
        private Label lblMonthlyCostSubtitle = null!;

        private Panel pnlCardNextPayment = null!;
        private Panel pnlCardNextPaymentAccent = null!;
        private Label lblNextPaymentTitle = null!;
        private Label lblNextPaymentValue = null!;
        private Label lblNextPaymentSubtitle = null!;

        private Panel pnlToolbar = null!;
        private FlowLayoutPanel flpFilters = null!;
        private FlowLayoutPanel flpActions = null!;
        private Label lblCategoryFilter = null!;
        private ComboBox cmbCategoryFilter = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnMarkPaid = null!;
        private Button btnDelete = null!;

        private Panel pnlGridContainer = null!;
        private DataGridView dgvSubscriptions = null!;
        private Panel pnlFooter = null!;
        private Label lblFilterSummary = null!;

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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            tlpDashboard = new TableLayoutPanel();
            pnlCardCount = new Panel();
            lblCountSubtitle = new Label();
            lblCountValue = new Label();
            lblCountTitle = new Label();
            pnlCardCountAccent = new Panel();
            pnlCardMonthlyCost = new Panel();
            lblMonthlyCostSubtitle = new Label();
            lblMonthlyCostValue = new Label();
            lblMonthlyCostTitle = new Label();
            pnlCardMonthlyCostAccent = new Panel();
            pnlCardNextPayment = new Panel();
            lblNextPaymentSubtitle = new Label();
            lblNextPaymentValue = new Label();
            lblNextPaymentTitle = new Label();
            pnlCardNextPaymentAccent = new Panel();
            pnlToolbar = new Panel();
            flpFilters = new FlowLayoutPanel();
            lblCategoryFilter = new Label();
            cmbCategoryFilter = new ComboBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            flpActions = new FlowLayoutPanel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnMarkPaid = new Button();
            btnDelete = new Button();
            pnlGridContainer = new Panel();
            dgvSubscriptions = new DataGridView();
            pnlFooter = new Panel();
            lblFilterSummary = new Label();
            tlpDashboard.SuspendLayout();
            pnlCardCount.SuspendLayout();
            pnlCardMonthlyCost.SuspendLayout();
            pnlCardNextPayment.SuspendLayout();
            pnlToolbar.SuspendLayout();
            flpFilters.SuspendLayout();
            flpActions.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // tlpDashboard
            // 
            tlpDashboard.ColumnCount = 3;
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
            tlpDashboard.Controls.Add(pnlCardCount, 0, 0);
            tlpDashboard.Controls.Add(pnlCardMonthlyCost, 1, 0);
            tlpDashboard.Controls.Add(pnlCardNextPayment, 2, 0);
            tlpDashboard.Dock = DockStyle.Top;
            tlpDashboard.Location = new Point(0, 0);
            tlpDashboard.Name = "tlpDashboard";
            tlpDashboard.Padding = new Padding(16, 16, 16, 8);
            tlpDashboard.RowCount = 1;
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashboard.Size = new Size(1040, 136);
            tlpDashboard.TabIndex = 2;
            tlpDashboard.Paint += tlpDashboard_Paint;
            // 
            // pnlCardCount
            // 
            pnlCardCount.BackColor = Color.White;
            pnlCardCount.BorderStyle = BorderStyle.FixedSingle;
            pnlCardCount.Controls.Add(lblCountSubtitle);
            pnlCardCount.Controls.Add(lblCountValue);
            pnlCardCount.Controls.Add(lblCountTitle);
            pnlCardCount.Controls.Add(pnlCardCountAccent);
            pnlCardCount.Dock = DockStyle.Fill;
            pnlCardCount.Location = new Point(16, 16);
            pnlCardCount.Margin = new Padding(0, 0, 10, 0);
            pnlCardCount.Name = "pnlCardCount";
            pnlCardCount.Size = new Size(325, 112);
            pnlCardCount.TabIndex = 0;
            // 
            // lblCountSubtitle
            // 
            lblCountSubtitle.Dock = DockStyle.Fill;
            lblCountSubtitle.Font = new Font("Segoe UI", 9F);
            lblCountSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblCountSubtitle.Location = new Point(0, 74);
            lblCountSubtitle.Name = "lblCountSubtitle";
            lblCountSubtitle.Padding = new Padding(14, 2, 14, 0);
            lblCountSubtitle.Size = new Size(323, 36);
            lblCountSubtitle.TabIndex = 0;
            lblCountSubtitle.Text = "aktivních předplatných";
            // 
            // lblCountValue
            // 
            lblCountValue.Dock = DockStyle.Top;
            lblCountValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCountValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblCountValue.Location = new Point(0, 32);
            lblCountValue.Name = "lblCountValue";
            lblCountValue.Padding = new Padding(12, 2, 14, 0);
            lblCountValue.Size = new Size(323, 42);
            lblCountValue.TabIndex = 1;
            lblCountValue.Text = "0";
            // 
            // lblCountTitle
            // 
            lblCountTitle.Dock = DockStyle.Top;
            lblCountTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCountTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblCountTitle.Location = new Point(0, 4);
            lblCountTitle.Name = "lblCountTitle";
            lblCountTitle.Padding = new Padding(14, 10, 14, 0);
            lblCountTitle.Size = new Size(323, 28);
            lblCountTitle.TabIndex = 2;
            lblCountTitle.Text = "CELKEM PŘEDPLATNÝCH";
            // 
            // pnlCardCountAccent
            // 
            pnlCardCountAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlCardCountAccent.Dock = DockStyle.Top;
            pnlCardCountAccent.Location = new Point(0, 0);
            pnlCardCountAccent.Name = "pnlCardCountAccent";
            pnlCardCountAccent.Size = new Size(323, 4);
            pnlCardCountAccent.TabIndex = 3;
            // 
            // pnlCardMonthlyCost
            // 
            pnlCardMonthlyCost.BackColor = Color.White;
            pnlCardMonthlyCost.BorderStyle = BorderStyle.FixedSingle;
            pnlCardMonthlyCost.Controls.Add(lblMonthlyCostSubtitle);
            pnlCardMonthlyCost.Controls.Add(lblMonthlyCostValue);
            pnlCardMonthlyCost.Controls.Add(lblMonthlyCostTitle);
            pnlCardMonthlyCost.Controls.Add(pnlCardMonthlyCostAccent);
            pnlCardMonthlyCost.Dock = DockStyle.Fill;
            pnlCardMonthlyCost.Location = new Point(356, 16);
            pnlCardMonthlyCost.Margin = new Padding(5, 0, 5, 0);
            pnlCardMonthlyCost.Name = "pnlCardMonthlyCost";
            pnlCardMonthlyCost.Size = new Size(325, 112);
            pnlCardMonthlyCost.TabIndex = 1;
            // 
            // lblMonthlyCostSubtitle
            // 
            lblMonthlyCostSubtitle.Dock = DockStyle.Fill;
            lblMonthlyCostSubtitle.Font = new Font("Segoe UI", 9F);
            lblMonthlyCostSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblMonthlyCostSubtitle.Location = new Point(0, 74);
            lblMonthlyCostSubtitle.Name = "lblMonthlyCostSubtitle";
            lblMonthlyCostSubtitle.Padding = new Padding(14, 2, 14, 0);
            lblMonthlyCostSubtitle.Size = new Size(323, 36);
            lblMonthlyCostSubtitle.TabIndex = 0;
            lblMonthlyCostSubtitle.Text = "0 Kč / rok";
            // 
            // lblMonthlyCostValue
            // 
            lblMonthlyCostValue.Dock = DockStyle.Top;
            lblMonthlyCostValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblMonthlyCostValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblMonthlyCostValue.Location = new Point(0, 32);
            lblMonthlyCostValue.Name = "lblMonthlyCostValue";
            lblMonthlyCostValue.Padding = new Padding(12, 2, 14, 0);
            lblMonthlyCostValue.Size = new Size(323, 42);
            lblMonthlyCostValue.TabIndex = 1;
            lblMonthlyCostValue.Text = "0 Kč";
            // 
            // lblMonthlyCostTitle
            // 
            lblMonthlyCostTitle.Dock = DockStyle.Top;
            lblMonthlyCostTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMonthlyCostTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblMonthlyCostTitle.Location = new Point(0, 4);
            lblMonthlyCostTitle.Name = "lblMonthlyCostTitle";
            lblMonthlyCostTitle.Padding = new Padding(14, 10, 14, 0);
            lblMonthlyCostTitle.Size = new Size(323, 28);
            lblMonthlyCostTitle.TabIndex = 2;
            lblMonthlyCostTitle.Text = "MĚSÍČNÍ NÁKLADY";
            // 
            // pnlCardMonthlyCostAccent
            // 
            pnlCardMonthlyCostAccent.BackColor = Color.FromArgb(16, 185, 129);
            pnlCardMonthlyCostAccent.Dock = DockStyle.Top;
            pnlCardMonthlyCostAccent.Location = new Point(0, 0);
            pnlCardMonthlyCostAccent.Name = "pnlCardMonthlyCostAccent";
            pnlCardMonthlyCostAccent.Size = new Size(323, 4);
            pnlCardMonthlyCostAccent.TabIndex = 3;
            // 
            // pnlCardNextPayment
            // 
            pnlCardNextPayment.BackColor = Color.White;
            pnlCardNextPayment.BorderStyle = BorderStyle.FixedSingle;
            pnlCardNextPayment.Controls.Add(lblNextPaymentSubtitle);
            pnlCardNextPayment.Controls.Add(lblNextPaymentValue);
            pnlCardNextPayment.Controls.Add(lblNextPaymentTitle);
            pnlCardNextPayment.Controls.Add(pnlCardNextPaymentAccent);
            pnlCardNextPayment.Dock = DockStyle.Fill;
            pnlCardNextPayment.Location = new Point(696, 16);
            pnlCardNextPayment.Margin = new Padding(10, 0, 0, 0);
            pnlCardNextPayment.Name = "pnlCardNextPayment";
            pnlCardNextPayment.Size = new Size(328, 112);
            pnlCardNextPayment.TabIndex = 2;
            // 
            // lblNextPaymentSubtitle
            // 
            lblNextPaymentSubtitle.AutoEllipsis = true;
            lblNextPaymentSubtitle.Dock = DockStyle.Fill;
            lblNextPaymentSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNextPaymentSubtitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblNextPaymentSubtitle.Location = new Point(0, 74);
            lblNextPaymentSubtitle.Name = "lblNextPaymentSubtitle";
            lblNextPaymentSubtitle.Padding = new Padding(14, 2, 14, 0);
            lblNextPaymentSubtitle.Size = new Size(326, 36);
            lblNextPaymentSubtitle.TabIndex = 0;
            lblNextPaymentSubtitle.Text = "Přidejte první předplatné";
            // 
            // lblNextPaymentValue
            // 
            lblNextPaymentValue.AutoEllipsis = true;
            lblNextPaymentValue.Dock = DockStyle.Top;
            lblNextPaymentValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblNextPaymentValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblNextPaymentValue.Location = new Point(0, 32);
            lblNextPaymentValue.Name = "lblNextPaymentValue";
            lblNextPaymentValue.Padding = new Padding(12, 4, 14, 0);
            lblNextPaymentValue.Size = new Size(326, 42);
            lblNextPaymentValue.TabIndex = 1;
            lblNextPaymentValue.Text = "Žádné platby";
            // 
            // lblNextPaymentTitle
            // 
            lblNextPaymentTitle.Dock = DockStyle.Top;
            lblNextPaymentTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNextPaymentTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblNextPaymentTitle.Location = new Point(0, 4);
            lblNextPaymentTitle.Name = "lblNextPaymentTitle";
            lblNextPaymentTitle.Padding = new Padding(14, 10, 14, 0);
            lblNextPaymentTitle.Size = new Size(326, 28);
            lblNextPaymentTitle.TabIndex = 2;
            lblNextPaymentTitle.Text = "NEJBLIŽŠÍ PLATBA";
            // 
            // pnlCardNextPaymentAccent
            // 
            pnlCardNextPaymentAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlCardNextPaymentAccent.Dock = DockStyle.Top;
            pnlCardNextPaymentAccent.Location = new Point(0, 0);
            pnlCardNextPaymentAccent.Name = "pnlCardNextPaymentAccent";
            pnlCardNextPaymentAccent.Size = new Size(326, 4);
            pnlCardNextPaymentAccent.TabIndex = 3;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(flpFilters);
            pnlToolbar.Controls.Add(flpActions);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 136);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(16, 10, 16, 8);
            pnlToolbar.Size = new Size(1040, 56);
            pnlToolbar.TabIndex = 1;
            // 
            // flpFilters
            // 
            flpFilters.AutoSize = true;
            flpFilters.Controls.Add(lblCategoryFilter);
            flpFilters.Controls.Add(cmbCategoryFilter);
            flpFilters.Controls.Add(lblSearch);
            flpFilters.Controls.Add(txtSearch);
            flpFilters.Dock = DockStyle.Left;
            flpFilters.Location = new Point(16, 10);
            flpFilters.Name = "flpFilters";
            flpFilters.Size = new Size(453, 38);
            flpFilters.TabIndex = 0;
            flpFilters.WrapContents = false;
            // 
            // lblCategoryFilter
            // 
            lblCategoryFilter.AutoSize = true;
            lblCategoryFilter.Location = new Point(0, 7);
            lblCategoryFilter.Margin = new Padding(0, 7, 6, 0);
            lblCategoryFilter.Name = "lblCategoryFilter";
            lblCategoryFilter.Size = new Size(68, 17);
            lblCategoryFilter.TabIndex = 0;
            lblCategoryFilter.Text = "Kategorie:";
            // 
            // cmbCategoryFilter
            // 
            cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryFilter.FormattingEnabled = true;
            cmbCategoryFilter.Location = new Point(74, 3);
            cmbCategoryFilter.Margin = new Padding(0, 3, 14, 0);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(155, 25);
            cmbCategoryFilter.TabIndex = 0;
            cmbCategoryFilter.SelectedIndexChanged += CmbCategoryFilter_SelectedIndexChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(243, 7);
            lblSearch.Margin = new Padding(0, 7, 6, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(49, 17);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Hledat:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(298, 3);
            txtSearch.Margin = new Padding(0, 3, 0, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Název nebo poznámka...";
            txtSearch.Size = new Size(155, 25);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // flpActions
            // 
            flpActions.AutoSize = true;
            flpActions.Controls.Add(btnAdd);
            flpActions.Controls.Add(btnEdit);
            flpActions.Controls.Add(btnMarkPaid);
            flpActions.Controls.Add(btnDelete);
            flpActions.Dock = DockStyle.Right;
            flpActions.Location = new Point(590, 10);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(434, 38);
            flpActions.TabIndex = 1;
            flpActions.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 0);
            btnAdd.Margin = new Padding(0, 0, 8, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(92, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+ Přidat";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(100, 0);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(86, 34);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Upravit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnMarkPaid
            // 
            btnMarkPaid.BackColor = Color.White;
            btnMarkPaid.FlatStyle = FlatStyle.Flat;
            btnMarkPaid.Location = new Point(194, 0);
            btnMarkPaid.Margin = new Padding(0, 0, 8, 0);
            btnMarkPaid.Name = "btnMarkPaid";
            btnMarkPaid.Size = new Size(146, 34);
            btnMarkPaid.TabIndex = 4;
            btnMarkPaid.Text = "Zaplaceno (+1 měs.)";
            btnMarkPaid.UseVisualStyleBackColor = false;
            btnMarkPaid.Click += BtnMarkPaid_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.FromArgb(220, 38, 38);
            btnDelete.Location = new Point(348, 0);
            btnDelete.Margin = new Padding(0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(86, 34);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Smazat";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.Controls.Add(dgvSubscriptions);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(0, 192);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(16, 4, 16, 4);
            pnlGridContainer.Size = new Size(1040, 396);
            pnlGridContainer.TabIndex = 0;
            // 
            // dgvSubscriptions
            // 
            dgvSubscriptions.AllowUserToAddRows = false;
            dgvSubscriptions.AllowUserToDeleteRows = false;
            dgvSubscriptions.AllowUserToResizeRows = false;
            dgvSubscriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubscriptions.BackgroundColor = Color.White;
            dgvSubscriptions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSubscriptions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvSubscriptions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvSubscriptions.ColumnHeadersHeight = 38;
            dgvSubscriptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvSubscriptions.DefaultCellStyle = dataGridViewCellStyle4;
            dgvSubscriptions.Dock = DockStyle.Fill;
            dgvSubscriptions.EnableHeadersVisualStyles = false;
            dgvSubscriptions.GridColor = Color.FromArgb(229, 231, 235);
            dgvSubscriptions.Location = new Point(16, 4);
            dgvSubscriptions.MultiSelect = false;
            dgvSubscriptions.Name = "dgvSubscriptions";
            dgvSubscriptions.ReadOnly = true;
            dgvSubscriptions.RowHeadersVisible = false;
            dgvSubscriptions.RowTemplate.Height = 34;
            dgvSubscriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubscriptions.Size = new Size(1008, 388);
            dgvSubscriptions.TabIndex = 6;
            dgvSubscriptions.CellDoubleClick += DgvSubscriptions_CellDoubleClick;
            dgvSubscriptions.SelectionChanged += DgvSubscriptions_SelectionChanged;
            dgvSubscriptions.KeyDown += DgvSubscriptions_KeyDown;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(lblFilterSummary);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 588);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1040, 32);
            pnlFooter.TabIndex = 3;
            // 
            // lblFilterSummary
            // 
            lblFilterSummary.AutoSize = true;
            lblFilterSummary.ForeColor = Color.FromArgb(107, 114, 128);
            lblFilterSummary.Location = new Point(16, 6);
            lblFilterSummary.Name = "lblFilterSummary";
            lblFilterSummary.Size = new Size(129, 17);
            lblFilterSummary.TabIndex = 0;
            lblFilterSummary.Text = "Zobrazeno celkem: 0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1040, 620);
            Controls.Add(pnlGridContainer);
            Controls.Add(pnlToolbar);
            Controls.Add(tlpDashboard);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(960, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Správce předplatných";
            FormClosing += MainForm_FormClosing;
            tlpDashboard.ResumeLayout(false);
            pnlCardCount.ResumeLayout(false);
            pnlCardMonthlyCost.ResumeLayout(false);
            pnlCardNextPayment.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            flpFilters.ResumeLayout(false);
            flpFilters.PerformLayout();
            flpActions.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }
    }
}
