namespace CS_NEA
{
    partial class FillInBlanksForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FillInBlanksForm));
            questionTextBox = new TextBox();
            answerTextBox = new TextBox();
            exitButton = new Button();
            submitAnswerButton = new Button();
            dontKnowButton = new Button();
            SuspendLayout();
            // 
            // questionTextBox
            // 
            questionTextBox.BackColor = SystemColors.Control;
            questionTextBox.Enabled = false;
            questionTextBox.Location = new Point(10, 10);
            questionTextBox.Multiline = true;
            questionTextBox.Name = "questionTextBox";
            questionTextBox.ReadOnly = true;
            questionTextBox.Size = new Size(776, 192);
            questionTextBox.TabIndex = 1;
            questionTextBox.TabStop = false;
            questionTextBox.TextChanged += questionTextBox_TextChanged;
            // 
            // answerTextBox
            // 
            answerTextBox.BackColor = SystemColors.Control;
            answerTextBox.Location = new Point(10, 207);
            answerTextBox.Multiline = true;
            answerTextBox.Name = "answerTextBox";
            answerTextBox.Size = new Size(776, 192);
            answerTextBox.TabIndex = 2;
            answerTextBox.TabStop = false;
            // 
            // exitButton
            // 
            exitButton.Cursor = Cursors.Hand;
            exitButton.Location = new Point(200, 404);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(89, 30);
            exitButton.TabIndex = 7;
            exitButton.TabStop = false;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // submitAnswerButton
            // 
            submitAnswerButton.Cursor = Cursors.Hand;
            submitAnswerButton.Location = new Point(105, 404);
            submitAnswerButton.Name = "submitAnswerButton";
            submitAnswerButton.Size = new Size(89, 30);
            submitAnswerButton.TabIndex = 6;
            submitAnswerButton.TabStop = false;
            submitAnswerButton.Text = "Submit";
            submitAnswerButton.UseVisualStyleBackColor = true;
            submitAnswerButton.Click += submitAnswerButton_Click;
            // 
            // dontKnowButton
            // 
            dontKnowButton.Cursor = Cursors.Hand;
            dontKnowButton.Location = new Point(10, 404);
            dontKnowButton.Name = "dontKnowButton";
            dontKnowButton.Size = new Size(89, 30);
            dontKnowButton.TabIndex = 5;
            dontKnowButton.TabStop = false;
            dontKnowButton.Text = "Don't  Know";
            dontKnowButton.UseVisualStyleBackColor = true;
            dontKnowButton.Click += dontKnowButton_Click;
            // 
            // FillInBlanksForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(submitAnswerButton);
            Controls.Add(dontKnowButton);
            Controls.Add(answerTextBox);
            Controls.Add(questionTextBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "FillInBlanksForm";
            Text = "FillInBlanksForm";
            Load += FillInBlanksForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox questionTextBox;
        private TextBox answerTextBox;
        private Button exitButton;
        private Button submitAnswerButton;
        private Button dontKnowButton;
    }
}