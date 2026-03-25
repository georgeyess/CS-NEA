namespace CS_NEA
{
    partial class FlipThroughForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlipThroughForm));
            questionTextBox = new TextBox();
            answerTextBox = new TextBox();
            dontKnowButton = new Button();
            submitAnswerButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // questionTextBox
            // 
            questionTextBox.Location = new Point(12, 12);
            questionTextBox.Multiline = true;
            questionTextBox.Name = "questionTextBox";
            questionTextBox.ReadOnly = true;
            questionTextBox.Size = new Size(776, 192);
            questionTextBox.TabIndex = 0;
            questionTextBox.TabStop = false;
            questionTextBox.TextChanged += questionTextBox_TextChanged;
            // 
            // answerTextBox
            // 
            answerTextBox.Location = new Point(12, 210);
            answerTextBox.Multiline = true;
            answerTextBox.Name = "answerTextBox";
            answerTextBox.Size = new Size(776, 192);
            answerTextBox.TabIndex = 1;
            answerTextBox.TabStop = false;
            answerTextBox.TextChanged += answerTextBox_TextChanged;
            // 
            // dontKnowButton
            // 
            dontKnowButton.Cursor = Cursors.Hand;
            dontKnowButton.Location = new Point(12, 408);
            dontKnowButton.Name = "dontKnowButton";
            dontKnowButton.Size = new Size(89, 30);
            dontKnowButton.TabIndex = 2;
            dontKnowButton.TabStop = false;
            dontKnowButton.Text = "Don't  Know";
            dontKnowButton.UseVisualStyleBackColor = true;
            // 
            // submitAnswerButton
            // 
            submitAnswerButton.Cursor = Cursors.Hand;
            submitAnswerButton.Location = new Point(107, 408);
            submitAnswerButton.Name = "submitAnswerButton";
            submitAnswerButton.Size = new Size(89, 30);
            submitAnswerButton.TabIndex = 3;
            submitAnswerButton.TabStop = false;
            submitAnswerButton.Text = "Submit";
            submitAnswerButton.UseVisualStyleBackColor = true;
            submitAnswerButton.Click += submitAnswerButton_Click;
            // 
            // exitButton
            // 
            exitButton.Cursor = Cursors.Hand;
            exitButton.Location = new Point(201, 407);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(89, 30);
            exitButton.TabIndex = 4;
            exitButton.TabStop = false;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // FlipThroughForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumPurple;
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(submitAnswerButton);
            Controls.Add(dontKnowButton);
            Controls.Add(answerTextBox);
            Controls.Add(questionTextBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FlipThroughForm";
            Text = "FlipThroughForm";
            FormClosed += FlipThroughForm_FormClosed;
            Load += FlipThroughForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox questionTextBox;
        private TextBox answerTextBox;
        private Button dontKnowButton;
        private Button submitAnswerButton;
        private Button exitButton;
    }
}