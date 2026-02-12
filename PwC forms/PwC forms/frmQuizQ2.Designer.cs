
namespace PwC_forms
{
    partial class frmQuizQ2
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
            this.components = new System.ComponentModel.Container();
            this.lblQuestionNo = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.picAnswer = new System.Windows.Forms.PictureBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblTimeLeft = new System.Windows.Forms.Label();
            this.tmrQ2TimeLeft = new System.Windows.Forms.Timer(this.components);
            this.lblAns2 = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblAns1 = new System.Windows.Forms.Label();
            this.lblAns3 = new System.Windows.Forms.Label();
            this.lblDrop1 = new System.Windows.Forms.Label();
            this.lblDrop2 = new System.Windows.Forms.Label();
            this.lblDrop3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblElab1 = new System.Windows.Forms.Label();
            this.lblElab2 = new System.Windows.Forms.Label();
            this.lblElab3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picAnswer)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQuestionNo
            // 
            this.lblQuestionNo.AutoSize = true;
            this.lblQuestionNo.BackColor = System.Drawing.SystemColors.ControlText;
            this.lblQuestionNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionNo.ForeColor = System.Drawing.SystemColors.Control;
            this.lblQuestionNo.Location = new System.Drawing.Point(480, 14);
            this.lblQuestionNo.Name = "lblQuestionNo";
            this.lblQuestionNo.Size = new System.Drawing.Size(213, 46);
            this.lblQuestionNo.TabIndex = 1;
            this.lblQuestionNo.Text = "Question 2";
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.BackColor = System.Drawing.SystemColors.ControlText;
            this.lblQuestion.Font = new System.Drawing.Font("Microsoft Uighur", 20F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion.ForeColor = System.Drawing.SystemColors.Control;
            this.lblQuestion.Location = new System.Drawing.Point(43, 104);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(404, 53);
            this.lblQuestion.TabIndex = 2;
            this.lblQuestion.Text = "What Industry does PwC work in?";
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.btnNext.Enabled = false;
            this.btnNext.Font = new System.Drawing.Font("Microsoft Uighur", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Location = new System.Drawing.Point(952, 594);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(168, 65);
            this.btnNext.TabIndex = 40;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Visible = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label7.Location = new System.Drawing.Point(16, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 46);
            this.label7.TabIndex = 41;
            this.label7.Text = "Name:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblName.Location = new System.Drawing.Point(164, 42);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(166, 46);
            this.lblName.TabIndex = 42;
            this.lblName.Text = "lblName";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(885, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 46);
            this.label4.TabIndex = 43;
            this.label4.Text = "Score:";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblScore.Location = new System.Drawing.Point(1016, 42);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(166, 46);
            this.lblScore.TabIndex = 44;
            this.lblScore.Text = "lblScore";
            // 
            // picAnswer
            // 
            this.picAnswer.BackColor = System.Drawing.Color.Transparent;
            this.picAnswer.Location = new System.Drawing.Point(952, 355);
            this.picAnswer.Name = "picAnswer";
            this.picAnswer.Size = new System.Drawing.Size(172, 137);
            this.picAnswer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picAnswer.TabIndex = 45;
            this.picAnswer.TabStop = false;
            // 
            // progressBar1
            // 
            this.progressBar1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.progressBar1.ForeColor = System.Drawing.SystemColors.Control;
            this.progressBar1.Location = new System.Drawing.Point(334, 169);
            this.progressBar1.Maximum = 15;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(544, 34);
            this.progressBar1.TabIndex = 47;
            // 
            // lblTimeLeft
            // 
            this.lblTimeLeft.AutoSize = true;
            this.lblTimeLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblTimeLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeLeft.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTimeLeft.Location = new System.Drawing.Point(12, 169);
            this.lblTimeLeft.Name = "lblTimeLeft";
            this.lblTimeLeft.Size = new System.Drawing.Size(214, 46);
            this.lblTimeLeft.TabIndex = 46;
            this.lblTimeLeft.Text = "lblTimeLeft";
            // 
            // tmrQ2TimeLeft
            // 
            this.tmrQ2TimeLeft.Interval = 1000;
            this.tmrQ2TimeLeft.Tick += new System.EventHandler(this.tmrQ2TimeLeft_Tick);
            // 
            // lblAns2
            // 
            this.lblAns2.AutoSize = true;
            this.lblAns2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.lblAns2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAns2.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAns2.Location = new System.Drawing.Point(29, 420);
            this.lblAns2.Name = "lblAns2";
            this.lblAns2.Size = new System.Drawing.Size(124, 60);
            this.lblAns2.TabIndex = 48;
            this.lblAns2.Text = "lblAns2";
            this.lblAns2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lblDraggable_MouseDown);
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.btnSubmit.Font = new System.Drawing.Font("Microsoft Uighur", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.Location = new System.Drawing.Point(952, 498);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(168, 65);
            this.btnSubmit.TabIndex = 63;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // lblAns1
            // 
            this.lblAns1.AutoSize = true;
            this.lblAns1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.lblAns1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAns1.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAns1.Location = new System.Drawing.Point(32, 297);
            this.lblAns1.Name = "lblAns1";
            this.lblAns1.Size = new System.Drawing.Size(121, 60);
            this.lblAns1.TabIndex = 64;
            this.lblAns1.Text = "lblAns1";
            this.lblAns1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lblAns1_MouseDown);
            // 
            // lblAns3
            // 
            this.lblAns3.AutoSize = true;
            this.lblAns3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(172)))), ((int)(((byte)(48)))));
            this.lblAns3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAns3.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAns3.Location = new System.Drawing.Point(31, 534);
            this.lblAns3.Name = "lblAns3";
            this.lblAns3.Size = new System.Drawing.Size(122, 60);
            this.lblAns3.TabIndex = 65;
            this.lblAns3.Text = "lblAns3";
            this.lblAns3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lblAns3_MouseDown);
            // 
            // lblDrop1
            // 
            this.lblDrop1.AllowDrop = true;
            this.lblDrop1.AutoSize = true;
            this.lblDrop1.BackColor = System.Drawing.SystemColors.Control;
            this.lblDrop1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDrop1.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrop1.Location = new System.Drawing.Point(675, 297);
            this.lblDrop1.Name = "lblDrop1";
            this.lblDrop1.Size = new System.Drawing.Size(111, 60);
            this.lblDrop1.TabIndex = 66;
            this.lblDrop1.Text = "              ";
            this.lblDrop1.DragDrop += new System.Windows.Forms.DragEventHandler(this.txtDropTarg_DragDrop);
            this.lblDrop1.DragEnter += new System.Windows.Forms.DragEventHandler(this.txtDropTarg_DragEnter);
            // 
            // lblDrop2
            // 
            this.lblDrop2.AllowDrop = true;
            this.lblDrop2.AutoSize = true;
            this.lblDrop2.BackColor = System.Drawing.SystemColors.Control;
            this.lblDrop2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDrop2.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrop2.Location = new System.Drawing.Point(675, 420);
            this.lblDrop2.Name = "lblDrop2";
            this.lblDrop2.Size = new System.Drawing.Size(111, 60);
            this.lblDrop2.TabIndex = 67;
            this.lblDrop2.Text = "              ";
            this.lblDrop2.DragDrop += new System.Windows.Forms.DragEventHandler(this.lblDrop2_DragDrop);
            this.lblDrop2.DragEnter += new System.Windows.Forms.DragEventHandler(this.lblDrop2_DragEnter);
            // 
            // lblDrop3
            // 
            this.lblDrop3.AllowDrop = true;
            this.lblDrop3.AutoSize = true;
            this.lblDrop3.BackColor = System.Drawing.SystemColors.Control;
            this.lblDrop3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDrop3.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrop3.Location = new System.Drawing.Point(675, 534);
            this.lblDrop3.Name = "lblDrop3";
            this.lblDrop3.Size = new System.Drawing.Size(111, 60);
            this.lblDrop3.TabIndex = 68;
            this.lblDrop3.Text = "              ";
            this.lblDrop3.DragDrop += new System.Windows.Forms.DragEventHandler(this.lblDrop3_DragDrop);
            this.lblDrop3.DragEnter += new System.Windows.Forms.DragEventHandler(this.lblDrop3_DragEnter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(164, 232);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(533, 46);
            this.label1.TabIndex = 69;
            this.label1.Text = "Drag and drop your answers!";
            // 
            // lblElab1
            // 
            this.lblElab1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblElab1.BackColor = System.Drawing.Color.Transparent;
            this.lblElab1.Font = new System.Drawing.Font("Microsoft Uighur", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblElab1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblElab1.Location = new System.Drawing.Point(252, 278);
            this.lblElab1.Name = "lblElab1";
            this.lblElab1.Size = new System.Drawing.Size(408, 106);
            this.lblElab1.TabIndex = 70;
            this.lblElab1.Text = "lblElaboration1";
            // 
            // lblElab2
            // 
            this.lblElab2.BackColor = System.Drawing.Color.Transparent;
            this.lblElab2.Font = new System.Drawing.Font("Microsoft Uighur", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblElab2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblElab2.Location = new System.Drawing.Point(252, 401);
            this.lblElab2.Name = "lblElab2";
            this.lblElab2.Size = new System.Drawing.Size(395, 109);
            this.lblElab2.TabIndex = 71;
            this.lblElab2.Text = "lblElaboration2";
            // 
            // lblElab3
            // 
            this.lblElab3.BackColor = System.Drawing.Color.Transparent;
            this.lblElab3.Font = new System.Drawing.Font("Microsoft Uighur", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblElab3.ForeColor = System.Drawing.SystemColors.Control;
            this.lblElab3.Location = new System.Drawing.Point(252, 534);
            this.lblElab3.Name = "lblElab3";
            this.lblElab3.Size = new System.Drawing.Size(395, 125);
            this.lblElab3.TabIndex = 72;
            this.lblElab3.Text = "lblElab3";
            // 
            // frmQuizQ2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PwC_forms.Properties.Resources.Background;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.lblElab3);
            this.Controls.Add(this.lblElab2);
            this.Controls.Add(this.lblElab1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblDrop3);
            this.Controls.Add(this.lblDrop2);
            this.Controls.Add(this.lblDrop1);
            this.Controls.Add(this.lblAns3);
            this.Controls.Add(this.lblAns1);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.lblAns2);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblTimeLeft);
            this.Controls.Add(this.picAnswer);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.lblQuestionNo);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmQuizQ2";
            this.Text = "Quiz is running. Good luck!";
            this.Load += new System.EventHandler(this.frmQuizQ2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picAnswer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblQuestionNo;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.PictureBox picAnswer;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblTimeLeft;
        private System.Windows.Forms.Timer tmrQ2TimeLeft;
        private System.Windows.Forms.Label lblAns2;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblAns1;
        private System.Windows.Forms.Label lblAns3;
        private System.Windows.Forms.Label lblDrop1;
        private System.Windows.Forms.Label lblDrop2;
        private System.Windows.Forms.Label lblDrop3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblElab1;
        private System.Windows.Forms.Label lblElab2;
        private System.Windows.Forms.Label lblElab3;
    }
}