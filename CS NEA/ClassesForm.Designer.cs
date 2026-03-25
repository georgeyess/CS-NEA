namespace CS_NEA
{
    partial class ClassesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClassesForm));
            panel1 = new Panel();
            joinButton = new Button();
            classCodeTextBox = new TextBox();
            topLabel = new Label();
            swapButton = new Button();
            panel2 = new Panel();
            createButton = new Button();
            createClassTextBox = new TextBox();
            createClassLabel = new Label();
            classesPanel = new Panel();
            leaveClassButton = new Button();
            classInfoTextBox = new TextBox();
            chooseClass = new ComboBox();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            classesPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Controls.Add(joinButton);
            panel1.Controls.Add(classCodeTextBox);
            panel1.Controls.Add(topLabel);
            panel1.Location = new Point(7, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(240, 240);
            panel1.TabIndex = 0;
            // 
            // joinButton
            // 
            joinButton.Location = new Point(162, 46);
            joinButton.Name = "joinButton";
            joinButton.Size = new Size(75, 23);
            joinButton.TabIndex = 2;
            joinButton.Text = "Join";
            joinButton.UseVisualStyleBackColor = true;
            joinButton.Click += joinButton_Click;
            // 
            // classCodeTextBox
            // 
            classCodeTextBox.Location = new Point(15, 47);
            classCodeTextBox.Name = "classCodeTextBox";
            classCodeTextBox.PlaceholderText = "Class code";
            classCodeTextBox.Size = new Size(100, 23);
            classCodeTextBox.TabIndex = 2;
            // 
            // topLabel
            // 
            topLabel.AutoSize = true;
            topLabel.BackColor = SystemColors.Control;
            topLabel.Font = new Font("Tahoma", 24F, FontStyle.Bold);
            topLabel.Location = new Point(15, 5);
            topLabel.Name = "topLabel";
            topLabel.Size = new Size(213, 39);
            topLabel.TabIndex = 0;
            topLabel.Text = "Join a Class!";
            // 
            // swapButton
            // 
            swapButton.Location = new Point(7, 250);
            swapButton.Name = "swapButton";
            swapButton.Size = new Size(80, 23);
            swapButton.TabIndex = 3;
            swapButton.Text = "Join Class";
            swapButton.UseVisualStyleBackColor = true;
            swapButton.Click += swapButton_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDarkDark;
            panel2.Controls.Add(createButton);
            panel2.Controls.Add(createClassTextBox);
            panel2.Controls.Add(createClassLabel);
            panel2.Location = new Point(7, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(240, 240);
            panel2.TabIndex = 4;
            // 
            // createButton
            // 
            createButton.Location = new Point(153, 46);
            createButton.Name = "createButton";
            createButton.Size = new Size(75, 23);
            createButton.TabIndex = 2;
            createButton.Text = "Create";
            createButton.UseVisualStyleBackColor = true;
            createButton.Click += createButton_Click;
            // 
            // createClassTextBox
            // 
            createClassTextBox.Location = new Point(15, 47);
            createClassTextBox.Name = "createClassTextBox";
            createClassTextBox.PlaceholderText = "Class Name";
            createClassTextBox.Size = new Size(100, 23);
            createClassTextBox.TabIndex = 2;
            // 
            // createClassLabel
            // 
            createClassLabel.AutoSize = true;
            createClassLabel.BackColor = SystemColors.Control;
            createClassLabel.Font = new Font("Tahoma", 24F, FontStyle.Bold);
            createClassLabel.Location = new Point(15, 5);
            createClassLabel.Name = "createClassLabel";
            createClassLabel.Size = new Size(213, 39);
            createClassLabel.TabIndex = 0;
            createClassLabel.Text = "Create Class";
            // 
            // classesPanel
            // 
            classesPanel.BackColor = SystemColors.ControlDarkDark;
            classesPanel.Controls.Add(leaveClassButton);
            classesPanel.Controls.Add(classInfoTextBox);
            classesPanel.Controls.Add(chooseClass);
            classesPanel.Controls.Add(label1);
            classesPanel.Location = new Point(253, 4);
            classesPanel.Name = "classesPanel";
            classesPanel.Size = new Size(417, 240);
            classesPanel.TabIndex = 5;
            // 
            // leaveClassButton
            // 
            leaveClassButton.Location = new Point(339, 5);
            leaveClassButton.Name = "leaveClassButton";
            leaveClassButton.Size = new Size(75, 23);
            leaveClassButton.TabIndex = 3;
            leaveClassButton.Text = "Leave Class";
            leaveClassButton.UseVisualStyleBackColor = true;
            leaveClassButton.Click += leaveClassButton_Click;
            // 
            // classInfoTextBox
            // 
            classInfoTextBox.Enabled = false;
            classInfoTextBox.Location = new Point(3, 76);
            classInfoTextBox.Multiline = true;
            classInfoTextBox.Name = "classInfoTextBox";
            classInfoTextBox.ScrollBars = ScrollBars.Vertical;
            classInfoTextBox.Size = new Size(411, 161);
            classInfoTextBox.TabIndex = 2;
            // 
            // chooseClass
            // 
            chooseClass.FormattingEnabled = true;
            chooseClass.Location = new Point(3, 47);
            chooseClass.Name = "chooseClass";
            chooseClass.Size = new Size(121, 23);
            chooseClass.TabIndex = 1;
            chooseClass.Text = "Choose Class";
            chooseClass.SelectedIndexChanged += chooseClass_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Tahoma", 24F, FontStyle.Bold);
            label1.Location = new Point(3, 5);
            label1.Name = "label1";
            label1.Size = new Size(222, 39);
            label1.TabIndex = 0;
            label1.Text = "View Classes";
            // 
            // ClassesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 277);
            Controls.Add(classesPanel);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(swapButton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ClassesForm";
            Text = "ClassesForm";
            FormClosed += ClassesForm_FormClosed;
            Load += ClassesForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            classesPanel.ResumeLayout(false);
            classesPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label topLabel;
        private TextBox classCodeTextBox;
        private Button joinButton;
        private Button swapButton;
        private Panel panel2;
        private Button createButton;
        private TextBox createClassTextBox;
        private Label createClassLabel;
        private Panel classesPanel;
        private Label label1;
        private ComboBox chooseClass;
        private TextBox classInfoTextBox;
        private Button leaveClassButton;
    }
}