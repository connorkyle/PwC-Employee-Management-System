
namespace PwC_forms
{
    partial class frmEmployeeQuiz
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmployeeQuiz));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnMainMenu = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsddNavigation = new System.Windows.Forms.ToolStripDropDownButton();
            this.tsbtnAddEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnRemoveEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnReports = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnMedicalForm = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnPaycheck = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlText;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 26F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(496, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 68);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quiz Setup";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(444, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(312, 58);
            this.label2.TabIndex = 1;
            this.label2.Text = "Search for an Employee";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(480, 285);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(232, 58);
            this.label3.TabIndex = 2;
            this.label3.Text = "Enter Username:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.SystemColors.ControlText;
            this.lblName.Font = new System.Drawing.Font("Microsoft Uighur", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.SystemColors.Control;
            this.lblName.Location = new System.Drawing.Point(16, 278);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(144, 63);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "lblName";
            this.lblName.Visible = false;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Uighur", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(454, 415);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(285, 60);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "Search Employee";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.btnStart.Font = new System.Drawing.Font("Microsoft Uighur", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(454, 529);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(285, 60);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "Start Quiz";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Visible = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnMainMenu
            // 
            this.btnMainMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.btnMainMenu.Font = new System.Drawing.Font("Microsoft Uighur", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainMenu.Location = new System.Drawing.Point(874, 598);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(285, 60);
            this.btnMainMenu.TabIndex = 7;
            this.btnMainMenu.Text = "Main Menu";
            this.btnMainMenu.UseVisualStyleBackColor = false;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(454, 346);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(283, 43);
            this.txtSearch.TabIndex = 8;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(910, 52);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(234, 189);
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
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
            this.toolStrip1.TabIndex = 25;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsddNavigation
            // 
            this.tsddNavigation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsddNavigation.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddEmployees,
            this.tsbtnRemoveEmployees,
            this.tsbtnReports,
            this.tsbtnMedicalForm,
            this.tsbtnPaycheck,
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
            // tsbtnMedicalForm
            // 
            this.tsbtnMedicalForm.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F);
            this.tsbtnMedicalForm.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnMedicalForm.Image")));
            this.tsbtnMedicalForm.Name = "tsbtnMedicalForm";
            this.tsbtnMedicalForm.Size = new System.Drawing.Size(270, 50);
            this.tsbtnMedicalForm.Text = "Medical Form";
            this.tsbtnMedicalForm.Click += new System.EventHandler(this.tsbtnMedicalForm_Click);
            // 
            // tsbtnPaycheck
            // 
            this.tsbtnPaycheck.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F);
            this.tsbtnPaycheck.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnPaycheck.Image")));
            this.tsbtnPaycheck.Name = "tsbtnPaycheck";
            this.tsbtnPaycheck.Size = new System.Drawing.Size(270, 50);
            this.tsbtnPaycheck.Text = "Paycheck";
            this.tsbtnPaycheck.Click += new System.EventHandler(this.tsbtnPaycheck_Click);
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
            // frmEmployeeQuiz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PwC_forms.Properties.Resources.Background;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmEmployeeQuiz";
            this.Text = "Employee Quiz";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnMainMenu;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton tsddNavigation;
        private System.Windows.Forms.ToolStripMenuItem tsbtnAddEmployees;
        private System.Windows.Forms.ToolStripMenuItem tsbtnRemoveEmployees;
        private System.Windows.Forms.ToolStripMenuItem tsbtnReports;
        private System.Windows.Forms.ToolStripMenuItem tsbtnMedicalForm;
        private System.Windows.Forms.ToolStripMenuItem tsbtnPaycheck;
        private System.Windows.Forms.ToolStripMenuItem tsbtnMainMenu;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
    }
}