namespace SubscriptionTracker.Forms
{
    partial class SubscriptionDialog
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblCategory = null!;
        private ComboBox cmbCategory = null!;
        private Label lblPrice = null!;
        private NumericUpDown numPrice = null!;
        private Label lblNextPayment = null!;
        private DateTimePicker dtpNextPayment = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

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
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblNextPayment = new Label();
            dtpNextPayment = new DateTimePicker();
            lblNote = new Label();
            txtNote = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();

            // lblName
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Text = "Název předplatného:";

            // txtName
            txtName.Location = new Point(20, 42);
            txtName.Name = "txtName";
            txtName.Size = new Size(340, 27);
            txtName.TabIndex = 0;

            // lblCategory
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(20, 82);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Kategorie:";

            // cmbCategory
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(20, 104);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(340, 28);
            cmbCategory.TabIndex = 1;

            // lblPrice
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 144);
            lblPrice.Name = "lblPrice";
            lblPrice.Text = "Měsíční cena (Kč):";

            // numPrice
            numPrice.DecimalPlaces = 2;
            numPrice.Increment = 10M;
            numPrice.Location = new Point(20, 166);
            numPrice.Maximum = 1000000M;
            numPrice.Minimum = 0M;
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(160, 27);
            numPrice.TabIndex = 2;
            numPrice.ThousandsSeparator = true;

            // lblNextPayment
            lblNextPayment.AutoSize = true;
            lblNextPayment.Location = new Point(196, 144);
            lblNextPayment.Name = "lblNextPayment";
            lblNextPayment.Text = "Další platba:";

            // dtpNextPayment
            dtpNextPayment.Format = DateTimePickerFormat.Short;
            dtpNextPayment.Location = new Point(196, 166);
            dtpNextPayment.Name = "dtpNextPayment";
            dtpNextPayment.Size = new Size(164, 27);
            dtpNextPayment.TabIndex = 3;

            // lblNote
            lblNote.AutoSize = true;
            lblNote.Location = new Point(20, 206);
            lblNote.Name = "lblNote";
            lblNote.Text = "Poznámka (volitelné):";

            // txtNote
            txtNote.Location = new Point(20, 228);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(340, 60);
            txtNote.TabIndex = 4;

            // btnSave
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(174, 306);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 34);
            btnSave.TabIndex = 5;
            btnSave.Text = "Uložit";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;

            // btnCancel
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(270, 306);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 34);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Zrušit";
            btnCancel.UseVisualStyleBackColor = true;

            // SubscriptionDialog
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(380, 358);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNote);
            Controls.Add(lblNote);
            Controls.Add(dtpNextPayment);
            Controls.Add(lblNextPayment);
            Controls.Add(numPrice);
            Controls.Add(lblPrice);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SubscriptionDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Předplatné";
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
