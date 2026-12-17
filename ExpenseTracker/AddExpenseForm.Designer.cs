
using System.Drawing;
using System.Windows.Forms;

namespace ExpenseTracker
{
    partial class AddExpenseForm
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
            tabExpense = new TabControl();
            tabManual = new TabPage();

            lblManualHeading = new Label();
            grpExpenseDetails = new GroupBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblAmount = new Label();
            txtAmount = new TextBox();

            grpReceiptAttachment = new GroupBox();
            lblReceipt = new Label();
            btnBrowse = new Button();
            lblReceiptPath = new Label();

            btnCancel = new Button();
            btnSave = new Button();

            tabScan = new TabPage();
            btnSaveScannedExpense = new Button();
            lblScanHeading = new Label();
            lblScanStatus = new Label();
            btnClearScan = new Button();
            btnExtractText = new Button();
            txtExtractedText = new TextBox();
            lblExtractedTitle = new Label();
            picReceipt = new PictureBox();
            lblPreviewTitle = new Label();
            btnUploadReceipt = new Button();
            lblUploadTitle = new Label();
            lblScanInstructions = new Label();

            tabExpense.SuspendLayout();
            tabManual.SuspendLayout();
            grpExpenseDetails.SuspendLayout();
            grpReceiptAttachment.SuspendLayout();
            tabScan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picReceipt).BeginInit();
            SuspendLayout();

            // 
            // Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 246, 242);
            ClientSize = new Size(760, 510);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            Name = "AddExpenseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Expense";

            // 
            // Tab control
            // 
            tabExpense.Controls.Add(tabManual);
            tabExpense.Controls.Add(tabScan);
            tabExpense.Font = new Font("Segoe UI", 9F);
            tabExpense.ItemSize = new Size(120, 32);
            tabExpense.Location = new Point(8, 8);
            tabExpense.Name = "tabExpense";
            tabExpense.SelectedIndex = 0;
            tabExpense.Size = new Size(744, 494);
            tabExpense.SizeMode = TabSizeMode.Fixed;
            tabExpense.TabIndex = 0;

            // 
            // Manual Entry tab
            // 
            tabManual.BackColor = Color.FromArgb(247, 246, 242);
            tabManual.Controls.Add(lblManualHeading);
            tabManual.Controls.Add(grpExpenseDetails);
            tabManual.Controls.Add(grpReceiptAttachment);
            tabManual.Controls.Add(btnCancel);
            tabManual.Controls.Add(btnSave);
            tabManual.Location = new Point(4, 36);
            tabManual.Name = "tabManual";
            tabManual.Padding = new Padding(3);
            tabManual.Size = new Size(736, 454);
            tabManual.TabIndex = 0;
            tabManual.Text = "Manual Entry";

            // 
            // Heading
            // 
            lblManualHeading.AutoSize = true;
            lblManualHeading.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            lblManualHeading.ForeColor = Color.FromArgb(43, 52, 48);
            lblManualHeading.Location = new Point(25, 17);
            lblManualHeading.Name = "lblManualHeading";
            lblManualHeading.Size = new Size(191, 31);
            lblManualHeading.TabIndex = 26;
            lblManualHeading.Text = "Add an expense";

            // 
            // Expense Details section
            // 
            grpExpenseDetails.BackColor = Color.FromArgb(251, 250, 247);
            grpExpenseDetails.Controls.Add(lblDate);
            grpExpenseDetails.Controls.Add(dtpDate);
            grpExpenseDetails.Controls.Add(lblCategory);
            grpExpenseDetails.Controls.Add(cmbCategory);
            grpExpenseDetails.Controls.Add(lblDescription);
            grpExpenseDetails.Controls.Add(txtDescription);
            grpExpenseDetails.Controls.Add(lblAmount);
            grpExpenseDetails.Controls.Add(txtAmount);
            grpExpenseDetails.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpExpenseDetails.ForeColor = Color.FromArgb(63, 93, 75);
            grpExpenseDetails.Location = new Point(25, 65);
            grpExpenseDetails.Name = "grpExpenseDetails";
            grpExpenseDetails.Padding = new Padding(12);
            grpExpenseDetails.Size = new Size(675, 237);
            grpExpenseDetails.TabIndex = 30;
            grpExpenseDetails.TabStop = false;
            grpExpenseDetails.Text = "  Expense Details  ";

            // Date
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(70, 78, 73);
            lblDate.Location = new Point(20, 36);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(34, 15);
            lblDate.TabIndex = 13;
            lblDate.Text = "Date";

            dtpDate.Font = new Font("Segoe UI", 9.5F);
            dtpDate.Location = new Point(20, 59);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(275, 24);
            dtpDate.TabIndex = 14;

            // Category
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(70, 78, 73);
            lblCategory.Location = new Point(345, 36);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(58, 15);
            lblCategory.TabIndex = 15;
            lblCategory.Text = "Category";

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9.5F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(345, 59);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(295, 25);
            cmbCategory.TabIndex = 16;

            // Description
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(70, 78, 73);
            lblDescription.Location = new Point(20, 103);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(70, 15);
            lblDescription.TabIndex = 17;
            lblDescription.Text = "Description";

            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 9.5F);
            txtDescription.Location = new Point(20, 126);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(620, 42);
            txtDescription.TabIndex = 18;

            // Amount
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblAmount.ForeColor = Color.FromArgb(70, 78, 73);
            lblAmount.Location = new Point(20, 187);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(53, 15);
            lblAmount.TabIndex = 19;
            lblAmount.Text = "Amount";

            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Font = new Font("Segoe UI", 10F);
            txtAmount.Location = new Point(20, 208);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(180, 25);
            txtAmount.TabIndex = 20;

            // 
            // Receipt Attachment section
            // 
            grpReceiptAttachment.BackColor = Color.FromArgb(251, 250, 247);
            grpReceiptAttachment.Controls.Add(lblReceipt);
            grpReceiptAttachment.Controls.Add(btnBrowse);
            grpReceiptAttachment.Controls.Add(lblReceiptPath);
            grpReceiptAttachment.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpReceiptAttachment.ForeColor = Color.FromArgb(63, 93, 75);
            grpReceiptAttachment.Location = new Point(25, 313);
            grpReceiptAttachment.Name = "grpReceiptAttachment";
            grpReceiptAttachment.Padding = new Padding(12);
            grpReceiptAttachment.Size = new Size(675, 80);
            grpReceiptAttachment.TabIndex = 31;
            grpReceiptAttachment.TabStop = false;
            grpReceiptAttachment.Text = "  Receipt Attachment  ";

            lblReceipt.AutoSize = true;
            lblReceipt.Font = new Font("Segoe UI", 9F);
            lblReceipt.ForeColor = Color.FromArgb(70, 78, 73);
            lblReceipt.Location = new Point(20, 36);
            lblReceipt.Name = "lblReceipt";
            lblReceipt.Size = new Size(116, 15);
            lblReceipt.TabIndex = 21;
            lblReceipt.Text = "Attach a receipt (optional)";

            btnBrowse.BackColor = Color.FromArgb(232, 235, 229);
            btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(210, 216, 207);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnBrowse.ForeColor = Color.FromArgb(54, 76, 61);
            btnBrowse.Location = new Point(335, 29);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(95, 30);
            btnBrowse.TabIndex = 22;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = false;

            lblReceiptPath.AutoSize = true;
            lblReceiptPath.Font = new Font("Segoe UI", 8.5F);
            lblReceiptPath.ForeColor = Color.FromArgb(117, 124, 118);
            lblReceiptPath.Location = new Point(445, 37);
            lblReceiptPath.Name = "lblReceiptPath";
            lblReceiptPath.Size = new Size(119, 15);
            lblReceiptPath.TabIndex = 23;
            lblReceiptPath.Text = "No receipt selected";

            // 
            // Manual action buttons
            // 
            btnSave.BackColor = Color.FromArgb(63, 93, 75);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(478, 407);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(105, 32);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save Expense";
            btnSave.UseVisualStyleBackColor = false;

            btnCancel.BackColor = Color.FromArgb(232, 235, 229);
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(210, 216, 207);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.ForeColor = Color.FromArgb(65, 73, 68);
            btnCancel.Location = new Point(595, 407);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(105, 32);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            // 
            // Scan Receipt tab - unchanged layout
            // 
            tabScan.BackColor = Color.FromArgb(247, 246, 242);
            tabScan.Controls.Add(btnSaveScannedExpense);
            tabScan.Controls.Add(lblScanHeading);
            tabScan.Controls.Add(lblScanStatus);
            tabScan.Controls.Add(btnClearScan);
            tabScan.Controls.Add(btnExtractText);
            tabScan.Controls.Add(txtExtractedText);
            tabScan.Controls.Add(lblExtractedTitle);
            tabScan.Controls.Add(picReceipt);
            tabScan.Controls.Add(lblPreviewTitle);
            tabScan.Controls.Add(btnUploadReceipt);
            tabScan.Controls.Add(lblUploadTitle);
            tabScan.Controls.Add(lblScanInstructions);
            tabScan.Location = new Point(4, 36);
            tabScan.Name = "tabScan";
            tabScan.Padding = new Padding(3);
            tabScan.Size = new Size(736, 454);
            tabScan.TabIndex = 1;
            tabScan.Text = "Scan Receipt";

            // Save scanned expense
            btnSaveScannedExpense.BackColor = Color.FromArgb(63, 93, 75);
            btnSaveScannedExpense.FlatAppearance.BorderSize = 0;
            btnSaveScannedExpense.FlatStyle = FlatStyle.Flat;
            btnSaveScannedExpense.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSaveScannedExpense.ForeColor = Color.White;
            btnSaveScannedExpense.Location = new Point(595, 390);
            btnSaveScannedExpense.Name = "btnSaveScannedExpense";
            btnSaveScannedExpense.Size = new Size(105, 34);
            btnSaveScannedExpense.TabIndex = 11;
            btnSaveScannedExpense.Text = "Save Expense";
            btnSaveScannedExpense.UseVisualStyleBackColor = false;
            btnSaveScannedExpense.Click += btnSaveScannedExpense_Click;

            // Scan heading
            lblScanHeading.AutoSize = true;
            lblScanHeading.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            lblScanHeading.ForeColor = Color.FromArgb(43, 52, 48);
            lblScanHeading.Location = new Point(25, 19);
            lblScanHeading.Name = "lblScanHeading";
            lblScanHeading.Size = new Size(133, 31);
            lblScanHeading.TabIndex = 10;
            lblScanHeading.Text = "Scan receipt";

            // Scan instructions
            lblScanInstructions.AutoSize = true;
            lblScanInstructions.Font = new Font("Segoe UI", 9F);
            lblScanInstructions.ForeColor = Color.FromArgb(117, 124, 118);
            lblScanInstructions.Location = new Point(28, 56);
            lblScanInstructions.Name = "lblScanInstructions";
            lblScanInstructions.Size = new Size(394, 15);
            lblScanInstructions.TabIndex = 0;
            lblScanInstructions.Text = "Upload a receipt to extract its text and add the expense.";

            // Upload title
            lblUploadTitle.AutoSize = true;
            lblUploadTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUploadTitle.ForeColor = Color.FromArgb(70, 78, 73);
            lblUploadTitle.Location = new Point(28, 94);
            lblUploadTitle.Name = "lblUploadTitle";
            lblUploadTitle.Size = new Size(93, 15);
            lblUploadTitle.TabIndex = 1;
            lblUploadTitle.Text = "1. Upload receipt";

            // Upload button
            btnUploadReceipt.BackColor = Color.FromArgb(232, 235, 229);
            btnUploadReceipt.FlatAppearance.BorderColor = Color.FromArgb(210, 216, 207);
            btnUploadReceipt.FlatStyle = FlatStyle.Flat;
            btnUploadReceipt.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnUploadReceipt.ForeColor = Color.FromArgb(54, 76, 61);
            btnUploadReceipt.Location = new Point(143, 87);
            btnUploadReceipt.Name = "btnUploadReceipt";
            btnUploadReceipt.Size = new Size(100, 30);
            btnUploadReceipt.TabIndex = 2;
            btnUploadReceipt.Text = "Browse";
            btnUploadReceipt.UseVisualStyleBackColor = false;

            // Preview title
            lblPreviewTitle.AutoSize = true;
            lblPreviewTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPreviewTitle.ForeColor = Color.FromArgb(43, 52, 48);
            lblPreviewTitle.Location = new Point(28, 139);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(119, 19);
            lblPreviewTitle.TabIndex = 3;
            lblPreviewTitle.Text = "2. Receipt preview";

            // Receipt picture
            picReceipt.BackColor = Color.White;
            picReceipt.BorderStyle = BorderStyle.FixedSingle;
            picReceipt.Location = new Point(28, 168);
            picReceipt.Name = "picReceipt";
            picReceipt.Size = new Size(300, 200);
            picReceipt.SizeMode = PictureBoxSizeMode.Zoom;
            picReceipt.TabIndex = 4;
            picReceipt.TabStop = false;

            // Extracted text title
            lblExtractedTitle.AutoSize = true;
            lblExtractedTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblExtractedTitle.ForeColor = Color.FromArgb(43, 52, 48);
            lblExtractedTitle.Location = new Point(355, 139);
            lblExtractedTitle.Name = "lblExtractedTitle";
            lblExtractedTitle.Size = new Size(116, 19);
            lblExtractedTitle.TabIndex = 5;
            lblExtractedTitle.Text = "3. Detected text";

            // Extracted text
            txtExtractedText.BackColor = Color.White;
            txtExtractedText.BorderStyle = BorderStyle.FixedSingle;
            txtExtractedText.Font = new Font("Consolas", 9F);
            txtExtractedText.Location = new Point(355, 168);
            txtExtractedText.Multiline = true;
            txtExtractedText.Name = "txtExtractedText";
            txtExtractedText.ReadOnly = true;
            txtExtractedText.ScrollBars = ScrollBars.Vertical;
            txtExtractedText.Size = new Size(345, 200);
            txtExtractedText.TabIndex = 6;

            // Scan status
            lblScanStatus.AutoSize = true;
            lblScanStatus.Font = new Font("Segoe UI", 8.5F);
            lblScanStatus.ForeColor = Color.FromArgb(117, 124, 118);
            lblScanStatus.Location = new Point(28, 403);
            lblScanStatus.Name = "lblScanStatus";
            lblScanStatus.Size = new Size(128, 15);
            lblScanStatus.TabIndex = 9;
            lblScanStatus.Text = "No receipt uploaded";

            // Detect text
            btnExtractText.BackColor = Color.FromArgb(232, 235, 229);
            btnExtractText.FlatAppearance.BorderColor = Color.FromArgb(210, 216, 207);
            btnExtractText.FlatStyle = FlatStyle.Flat;
            btnExtractText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnExtractText.ForeColor = Color.FromArgb(54, 76, 61);
            btnExtractText.Location = new Point(355, 390);
            btnExtractText.Name = "btnExtractText";
            btnExtractText.Size = new Size(105, 34);
            btnExtractText.TabIndex = 7;
            btnExtractText.Text = "Detect Text";
            btnExtractText.UseVisualStyleBackColor = false;

            // Clear scan
            btnClearScan.BackColor = Color.FromArgb(232, 235, 229);
            btnClearScan.FlatAppearance.BorderColor = Color.FromArgb(210, 216, 207);
            btnClearScan.FlatStyle = FlatStyle.Flat;
            btnClearScan.Font = new Font("Segoe UI", 9F);
            btnClearScan.ForeColor = Color.FromArgb(65, 73, 68);
            btnClearScan.Location = new Point(474, 390);
            btnClearScan.Name = "btnClearScan";
            btnClearScan.Size = new Size(90, 34);
            btnClearScan.TabIndex = 8;
            btnClearScan.Text = "Clear";
            btnClearScan.UseVisualStyleBackColor = false;

            // 
            // Add controls and finish
            // 
            Controls.Add(tabExpense);

            tabExpense.ResumeLayout(false);
            tabManual.ResumeLayout(false);
            tabManual.PerformLayout();
            grpExpenseDetails.ResumeLayout(false);
            grpExpenseDetails.PerformLayout();
            grpReceiptAttachment.ResumeLayout(false);
            grpReceiptAttachment.PerformLayout();
            tabScan.ResumeLayout(false);
            tabScan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picReceipt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabExpense;
        private TabPage tabManual;
        private TabPage tabScan;

        private Button btnCancel;
        private Button btnSave;
        private Label lblReceiptPath;
        private Button btnBrowse;
        private Label lblReceipt;
        private TextBox txtAmount;
        private Label lblAmount;
        private TextBox txtDescription;
        private Label lblDescription;
        private ComboBox cmbCategory;
        private Label lblCategory;
        private DateTimePicker dtpDate;
        private Label lblDate;

        private Label lblScanInstructions;
        private Label lblPreviewTitle;
        private Button btnUploadReceipt;
        private Label lblUploadTitle;
        private Label lblScanStatus;
        private Button btnClearScan;
        private Button btnExtractText;
        private TextBox txtExtractedText;
        private Label lblExtractedTitle;
        private PictureBox picReceipt;
        private Label lblManualHeading;
        private Label lblScanHeading;
        private Button btnSaveScannedExpense;

        private GroupBox grpExpenseDetails;
        private GroupBox grpReceiptAttachment;
    }
}
