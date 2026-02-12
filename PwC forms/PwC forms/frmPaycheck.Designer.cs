namespace PwC_forms
{
    partial class frmPaycheck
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPaycheck));
            this.lstPaySlip = new System.Windows.Forms.ListBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.textEmployeeID = new System.Windows.Forms.TextBox();
            this.btnMainMenu = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsddNavigation = new System.Windows.Forms.ToolStripDropDownButton();
            this.tsbtnAddEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnRemoveEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnReports = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnQuiz = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnMedicalForm = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstPaySlip
            // 
            this.lstPaySlip.BackColor = System.Drawing.SystemColors.Control;
            this.lstPaySlip.Font = new System.Drawing.Font("Microsoft Uighur", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstPaySlip.FormattingEnabled = true;
            this.lstPaySlip.ItemHeight = 63;
            this.lstPaySlip.Location = new System.Drawing.Point(12, 255);
            this.lstPaySlip.Name = "lstPaySlip";
            this.lstPaySlip.Size = new System.Drawing.Size(842, 382);
            this.lstPaySlip.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(14, 123);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(208, 54);
            this.label8.TabIndex = 62;
            this.label8.Text = "Enter Username";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 72);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(343, 63);
            this.label1.TabIndex = 61;
            this.label1.Text = "Search for an Employee";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(16, 182);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(324, 68);
            this.btnSearch.TabIndex = 60;
            this.btnSearch.Text = "Search Employee";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(244, 135);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 26);
            this.txtSearch.TabIndex = 59;
            // 
            // textEmployeeID
            // 
            this.textEmployeeID.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEmployeeID.Location = new System.Drawing.Point(50, 100);
            this.textEmployeeID.Name = "textEmployeeID";
            this.textEmployeeID.Size = new System.Drawing.Size(114, 53);
            this.textEmployeeID.TabIndex = 57;
            // 
            // btnMainMenu
            // 
            this.btnMainMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.btnMainMenu.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainMenu.Location = new System.Drawing.Point(860, 489);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(324, 68);
            this.btnMainMenu.TabIndex = 63;
            this.btnMainMenu.Text = "Main Menu";
            this.btnMainMenu.UseVisualStyleBackColor = false;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(952, 72);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(236, 192);
            this.pictureBox2.TabIndex = 64;
            this.pictureBox2.TabStop = false;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.Transparent;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsddNavigation,
            this.toolStripButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1200, 38);
            this.toolStrip1.TabIndex = 65;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsddNavigation
            // 
            this.tsddNavigation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsddNavigation.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddEmployees,
            this.tsbtnRemoveEmployees,
            this.tsbtnReports,
            this.tsbtnQuiz,
            this.tsbtnMedicalForm,
            this.tsbtnMainMenu});
            this.tsddNavigation.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F);
            this.tsddNavigation.Image = ((System.Drawing.Image)(resources.GetObject("tsddNavigation.Image")));
            this.tsddNavigation.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsddNavigation.Name = "tsddNavigation";
            this.tsddNavigation.Size = new System.Drawing.Size(42, 33);
            this.tsddNavigation.Text = "Navigation";
            // 
            // tsbtnAddEmployees
            // 
            this.tsbtnAddEmployees.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnAddEmployees.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnAddEmployees.Image")));
            this.tsbtnAddEmployees.Name = "tsbtnAddEmployees";
            this.tsbtnAddEmployees.Size = new System.Drawing.Size(270, 50);
            this.tsbtnAddEmployees.Text = "Add Employees";
            this.tsbtnAddEmployees.Click += new System.EventHandler(this.tsbtnAddEmployees_Click);
            // 
            // tsbtnRemoveEmployees
            // 
            this.tsbtnRemoveEmployees.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnRemoveEmployees.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnRemoveEmployees.Image")));
            this.tsbtnRemoveEmployees.Name = "tsbtnRemoveEmployees";
            this.tsbtnRemoveEmployees.Size = new System.Drawing.Size(270, 50);
            this.tsbtnRemoveEmployees.Text = "Edit Employees";
            this.tsbtnRemoveEmployees.Click += new System.EventHandler(this.tsbtnRemoveEmployees_Click);
            // 
            // tsbtnReports
            // 
            this.tsbtnReports.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnReports.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnReports.Image")));
            this.tsbtnReports.Name = "tsbtnReports";
            this.tsbtnReports.Size = new System.Drawing.Size(270, 50);
            this.tsbtnReports.Text = "Reports";
            this.tsbtnReports.Click += new System.EventHandler(this.tsbtnReports_Click);
            // 
            // tsbtnQuiz
            // 
            this.tsbtnQuiz.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F);
            this.tsbtnQuiz.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnQuiz.Image")));
            this.tsbtnQuiz.Name = "tsbtnQuiz";
            this.tsbtnQuiz.Size = new System.Drawing.Size(270, 50);
            this.tsbtnQuiz.Text = "Quiz";
            this.tsbtnQuiz.Click += new System.EventHandler(this.tsbtnQuiz_Click);
            // 
            // tsbtnMedicalForm
            // 
            this.tsbtnMedicalForm.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F);
            this.tsbtnMedicalForm.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnMedicalForm.Image")));
            this.tsbtnMedicalForm.Name = "tsbtnMedicalForm";
            this.tsbtnMedicalForm.Size = new System.Drawing.Size(270, 50);
            this.tsbtnMedicalForm.Text = "Medical Form";
            this.tsbtnMedicalForm.Click += new System.EventHandler(this.tsbtnMedicalForm_Click);
            // 
            // tsbtnMainMenu
            // 
            this.tsbtnMainMenu.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F);
            this.tsbtnMainMenu.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnMainMenu.Image")));
            this.tsbtnMainMenu.Name = "tsbtnMainMenu";
            this.tsbtnMainMenu.Size = new System.Drawing.Size(270, 50);
            this.tsbtnMainMenu.Text = "Main Menu";
            this.tsbtnMainMenu.Click += new System.EventHandler(this.tsbtnMainMenu_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(34, 33);
            this.toolStripButton1.Text = "Help";
            this.toolStripButton1.ToolTipText = "Help";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // frmPaycheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrange;
            this.BackgroundImage = global::PwC_forms.Properties.Resources.Background;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.textEmployeeID);
            this.Controls.Add(this.lstPaySlip);
            this.Name = "frmPaycheck";
            this.Text = "Paycheck";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstPaySlip;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox textEmployeeID;
        private System.Windows.Forms.Button btnMainMenu;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton tsddNavigation;
        private System.Windows.Forms.ToolStripMenuItem tsbtnAddEmployees;
        private System.Windows.Forms.ToolStripMenuItem tsbtnRemoveEmployees;
        private System.Windows.Forms.ToolStripMenuItem tsbtnReports;
        private System.Windows.Forms.ToolStripMenuItem tsbtnQuiz;
        private System.Windows.Forms.ToolStripMenuItem tsbtnMedicalForm;
        private System.Windows.Forms.ToolStripMenuItem tsbtnMainMenu;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
    }
}