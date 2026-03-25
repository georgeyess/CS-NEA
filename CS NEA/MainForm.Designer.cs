namespace CS_NEA
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            ShowCardsPanel = new Panel();
            levelLabel = new Label();
            previousCard = new Button();
            nextCard = new Button();
            FlipCardButton = new Button();
            label1 = new Label();
            cardText = new TextBox();
            ShowGamesPanel = new Panel();
            multipleChoiceButton = new Button();
            fillInBlanksButton = new Button();
            matchCardsButton = new Button();
            FlipThroughButton = new Button();
            showDataButton = new Button();
            chooseSets = new ComboBox();
            nameSet = new TextBox();
            createSetButton = new Button();
            CreateSetPanel = new Panel();
            qualiBox = new ComboBox();
            topicName = new TextBox();
            backOfCard = new TextBox();
            frontOfCard = new TextBox();
            finishSet = new Button();
            finishCard = new Button();
            ShowGamesButton = new Button();
            colorDialog1 = new ColorDialog();
            coloursButton = new Button();
            ClassesButton = new Button();
            leaderboardButton = new Button();
            leaderboardPanel = new Panel();
            leaderboard = new DataGridView();
            userDataPanel = new Panel();
            userDataGrid = new DataGridView();
            logOutButton = new Button();
            ShowCardsPanel.SuspendLayout();
            ShowGamesPanel.SuspendLayout();
            CreateSetPanel.SuspendLayout();
            leaderboardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)leaderboard).BeginInit();
            userDataPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userDataGrid).BeginInit();
            SuspendLayout();
            // 
            // ShowCardsPanel
            // 
            ShowCardsPanel.BackColor = Color.BlueViolet;
            ShowCardsPanel.Controls.Add(levelLabel);
            ShowCardsPanel.Controls.Add(previousCard);
            ShowCardsPanel.Controls.Add(nextCard);
            ShowCardsPanel.Controls.Add(FlipCardButton);
            ShowCardsPanel.Controls.Add(label1);
            ShowCardsPanel.Controls.Add(cardText);
            ShowCardsPanel.Location = new Point(247, 9);
            ShowCardsPanel.Margin = new Padding(3, 2, 3, 2);
            ShowCardsPanel.Name = "ShowCardsPanel";
            ShowCardsPanel.Size = new Size(443, 320);
            ShowCardsPanel.TabIndex = 0;
            // 
            // levelLabel
            // 
            levelLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            levelLabel.AutoSize = true;
            levelLabel.BackColor = Color.White;
            levelLabel.Font = new Font("Tahoma", 24F, FontStyle.Bold);
            levelLabel.Location = new Point(326, 8);
            levelLabel.Name = "levelLabel";
            levelLabel.Size = new Size(102, 39);
            levelLabel.TabIndex = 6;
            levelLabel.Text = "Level";
            // 
            // previousCard
            // 
            previousCard.Cursor = Cursors.Hand;
            previousCard.Location = new Point(13, 296);
            previousCard.Margin = new Padding(3, 2, 3, 2);
            previousCard.Name = "previousCard";
            previousCard.Size = new Size(82, 22);
            previousCard.TabIndex = 1;
            previousCard.TabStop = false;
            previousCard.Text = "Previous";
            previousCard.UseVisualStyleBackColor = true;
            previousCard.Click += previousCard_Click;
            // 
            // nextCard
            // 
            nextCard.Cursor = Cursors.Hand;
            nextCard.Location = new Point(348, 296);
            nextCard.Margin = new Padding(3, 2, 3, 2);
            nextCard.Name = "nextCard";
            nextCard.Size = new Size(82, 22);
            nextCard.TabIndex = 2;
            nextCard.TabStop = false;
            nextCard.Text = "Next";
            nextCard.UseVisualStyleBackColor = true;
            nextCard.Click += nextCard_Click;
            // 
            // FlipCardButton
            // 
            FlipCardButton.Cursor = Cursors.Hand;
            FlipCardButton.Location = new Point(185, 296);
            FlipCardButton.Margin = new Padding(3, 2, 3, 2);
            FlipCardButton.Name = "FlipCardButton";
            FlipCardButton.Size = new Size(82, 22);
            FlipCardButton.TabIndex = 3;
            FlipCardButton.TabStop = false;
            FlipCardButton.Text = "Flip card";
            FlipCardButton.UseVisualStyleBackColor = true;
            FlipCardButton.Click += FlipCardButton_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Tahoma", 24F, FontStyle.Bold);
            label1.Location = new Point(13, 8);
            label1.Name = "label1";
            label1.Size = new Size(104, 39);
            label1.TabIndex = 4;
            label1.Text = "Topic";
            // 
            // cardText
            // 
            cardText.Location = new Point(13, 52);
            cardText.Margin = new Padding(3, 2, 3, 2);
            cardText.Multiline = true;
            cardText.Name = "cardText";
            cardText.Size = new Size(418, 238);
            cardText.TabIndex = 5;
            cardText.TabStop = false;
            cardText.TextChanged += cardText_TextChanged;
            // 
            // ShowGamesPanel
            // 
            ShowGamesPanel.BackColor = Color.BlueViolet;
            ShowGamesPanel.Controls.Add(multipleChoiceButton);
            ShowGamesPanel.Controls.Add(fillInBlanksButton);
            ShowGamesPanel.Controls.Add(matchCardsButton);
            ShowGamesPanel.Controls.Add(FlipThroughButton);
            ShowGamesPanel.Location = new Point(10, 60);
            ShowGamesPanel.Name = "ShowGamesPanel";
            ShowGamesPanel.Size = new Size(231, 266);
            ShowGamesPanel.TabIndex = 9;
            ShowGamesPanel.Visible = false;
            // 
            // multipleChoiceButton
            // 
            multipleChoiceButton.Location = new Point(3, 154);
            multipleChoiceButton.Name = "multipleChoiceButton";
            multipleChoiceButton.Size = new Size(225, 44);
            multipleChoiceButton.TabIndex = 3;
            multipleChoiceButton.TabStop = false;
            multipleChoiceButton.Text = "Multiple Choice";
            multipleChoiceButton.UseVisualStyleBackColor = true;
            multipleChoiceButton.Click += multipleChoiceButton_Click;
            // 
            // fillInBlanksButton
            // 
            fillInBlanksButton.Location = new Point(3, 104);
            fillInBlanksButton.Name = "fillInBlanksButton";
            fillInBlanksButton.Size = new Size(225, 44);
            fillInBlanksButton.TabIndex = 2;
            fillInBlanksButton.TabStop = false;
            fillInBlanksButton.Text = "Fill in the blanks";
            fillInBlanksButton.UseVisualStyleBackColor = true;
            fillInBlanksButton.Click += fillInBlanksButton_Click;
            // 
            // matchCardsButton
            // 
            matchCardsButton.Location = new Point(3, 53);
            matchCardsButton.Name = "matchCardsButton";
            matchCardsButton.Size = new Size(225, 44);
            matchCardsButton.TabIndex = 1;
            matchCardsButton.TabStop = false;
            matchCardsButton.Text = "Match the cards";
            matchCardsButton.UseVisualStyleBackColor = true;
            matchCardsButton.Click += matchCardsButton_Click;
            // 
            // FlipThroughButton
            // 
            FlipThroughButton.Location = new Point(3, 3);
            FlipThroughButton.Name = "FlipThroughButton";
            FlipThroughButton.Size = new Size(225, 44);
            FlipThroughButton.TabIndex = 0;
            FlipThroughButton.TabStop = false;
            FlipThroughButton.Text = "Regular flashcards - Get the front and answer";
            FlipThroughButton.UseVisualStyleBackColor = true;
            FlipThroughButton.Click += FlipThroughButton_Click;
            // 
            // showDataButton
            // 
            showDataButton.Cursor = Cursors.Hand;
            showDataButton.Location = new Point(166, 34);
            showDataButton.Name = "showDataButton";
            showDataButton.Size = new Size(75, 22);
            showDataButton.TabIndex = 12;
            showDataButton.TabStop = false;
            showDataButton.Text = "User Data";
            showDataButton.UseVisualStyleBackColor = true;
            showDataButton.Click += showDataButton_Click;
            // 
            // chooseSets
            // 
            chooseSets.DropDownStyle = ComboBoxStyle.DropDownList;
            chooseSets.FormattingEnabled = true;
            chooseSets.Location = new Point(10, 9);
            chooseSets.Margin = new Padding(3, 2, 3, 2);
            chooseSets.Name = "chooseSets";
            chooseSets.Size = new Size(234, 23);
            chooseSets.TabIndex = 1;
            chooseSets.TabStop = false;
            chooseSets.SelectedIndexChanged += chooseSets_SelectedIndexChanged;
            // 
            // nameSet
            // 
            nameSet.Location = new Point(3, 2);
            nameSet.Margin = new Padding(3, 2, 3, 2);
            nameSet.Name = "nameSet";
            nameSet.PlaceholderText = "Name Set";
            nameSet.Size = new Size(226, 23);
            nameSet.TabIndex = 2;
            // 
            // createSetButton
            // 
            createSetButton.Cursor = Cursors.Hand;
            createSetButton.Location = new Point(10, 34);
            createSetButton.Margin = new Padding(3, 2, 3, 2);
            createSetButton.Name = "createSetButton";
            createSetButton.Size = new Size(75, 22);
            createSetButton.TabIndex = 3;
            createSetButton.TabStop = false;
            createSetButton.Text = "Create Set";
            createSetButton.UseVisualStyleBackColor = true;
            createSetButton.Click += createSetButton_Click;
            // 
            // CreateSetPanel
            // 
            CreateSetPanel.BackColor = Color.BlueViolet;
            CreateSetPanel.Controls.Add(qualiBox);
            CreateSetPanel.Controls.Add(topicName);
            CreateSetPanel.Controls.Add(backOfCard);
            CreateSetPanel.Controls.Add(frontOfCard);
            CreateSetPanel.Controls.Add(finishSet);
            CreateSetPanel.Controls.Add(finishCard);
            CreateSetPanel.Controls.Add(nameSet);
            CreateSetPanel.Location = new Point(10, 60);
            CreateSetPanel.Margin = new Padding(3, 2, 3, 2);
            CreateSetPanel.Name = "CreateSetPanel";
            CreateSetPanel.Size = new Size(231, 266);
            CreateSetPanel.TabIndex = 4;
            CreateSetPanel.Visible = false;
            CreateSetPanel.Paint += CreateSetPanel_Paint_1;
            // 
            // qualiBox
            // 
            qualiBox.Font = new Font("Segoe UI Light", 9F);
            qualiBox.FormattingEnabled = true;
            qualiBox.Items.AddRange(new object[] { "GCSE", "A-Level", "Non-Specific" });
            qualiBox.Location = new Point(3, 52);
            qualiBox.Margin = new Padding(3, 2, 3, 2);
            qualiBox.Name = "qualiBox";
            qualiBox.Size = new Size(226, 23);
            qualiBox.TabIndex = 8;
            // 
            // topicName
            // 
            topicName.Location = new Point(3, 27);
            topicName.Margin = new Padding(3, 2, 3, 2);
            topicName.Name = "topicName";
            topicName.PlaceholderText = "Topic";
            topicName.Size = new Size(226, 23);
            topicName.TabIndex = 7;
            // 
            // backOfCard
            // 
            backOfCard.Location = new Point(3, 160);
            backOfCard.Margin = new Padding(3, 2, 3, 2);
            backOfCard.Multiline = true;
            backOfCard.Name = "backOfCard";
            backOfCard.PlaceholderText = "Back of Card";
            backOfCard.Size = new Size(226, 78);
            backOfCard.TabIndex = 6;
            backOfCard.TextChanged += backOfCard_TextChanged;
            // 
            // frontOfCard
            // 
            frontOfCard.Location = new Point(3, 78);
            frontOfCard.Margin = new Padding(3, 2, 3, 2);
            frontOfCard.Multiline = true;
            frontOfCard.Name = "frontOfCard";
            frontOfCard.PlaceholderText = "Front of Card ";
            frontOfCard.Size = new Size(226, 78);
            frontOfCard.TabIndex = 5;
            frontOfCard.TextChanged += frontOfCard_TextChanged;
            // 
            // finishSet
            // 
            finishSet.Location = new Point(146, 242);
            finishSet.Margin = new Padding(3, 2, 3, 2);
            finishSet.Name = "finishSet";
            finishSet.Size = new Size(82, 22);
            finishSet.TabIndex = 4;
            finishSet.Text = "End Set";
            finishSet.UseVisualStyleBackColor = true;
            finishSet.Click += finishSet_Click;
            // 
            // finishCard
            // 
            finishCard.Location = new Point(3, 242);
            finishCard.Margin = new Padding(3, 2, 3, 2);
            finishCard.Name = "finishCard";
            finishCard.Size = new Size(83, 22);
            finishCard.TabIndex = 3;
            finishCard.Text = "Card";
            finishCard.UseVisualStyleBackColor = true;
            finishCard.Click += finishCard_Click;
            // 
            // ShowGamesButton
            // 
            ShowGamesButton.Cursor = Cursors.Hand;
            ShowGamesButton.Location = new Point(88, 34);
            ShowGamesButton.Name = "ShowGamesButton";
            ShowGamesButton.Size = new Size(75, 22);
            ShowGamesButton.TabIndex = 5;
            ShowGamesButton.TabStop = false;
            ShowGamesButton.Text = "Games";
            ShowGamesButton.UseVisualStyleBackColor = true;
            ShowGamesButton.Click += ShowGamesButton_Click;
            // 
            // coloursButton
            // 
            coloursButton.Cursor = Cursors.Hand;
            coloursButton.Location = new Point(10, 61);
            coloursButton.Name = "coloursButton";
            coloursButton.Size = new Size(75, 22);
            coloursButton.TabIndex = 10;
            coloursButton.TabStop = false;
            coloursButton.Text = "Colours";
            coloursButton.UseVisualStyleBackColor = true;
            coloursButton.Click += coloursButton_Click;
            // 
            // ClassesButton
            // 
            ClassesButton.Cursor = Cursors.Hand;
            ClassesButton.Location = new Point(88, 61);
            ClassesButton.Name = "ClassesButton";
            ClassesButton.Size = new Size(75, 22);
            ClassesButton.TabIndex = 13;
            ClassesButton.TabStop = false;
            ClassesButton.Text = "Classes";
            ClassesButton.UseVisualStyleBackColor = true;
            ClassesButton.Click += ClassesButton_Click;
            // 
            // leaderboardButton
            // 
            leaderboardButton.Cursor = Cursors.Hand;
            leaderboardButton.Location = new Point(166, 62);
            leaderboardButton.Name = "leaderboardButton";
            leaderboardButton.Size = new Size(75, 22);
            leaderboardButton.TabIndex = 14;
            leaderboardButton.TabStop = false;
            leaderboardButton.Text = "Ranking";
            leaderboardButton.UseVisualStyleBackColor = true;
            leaderboardButton.Click += leaderboardButton_Click;
            // 
            // leaderboardPanel
            // 
            leaderboardPanel.BackColor = Color.BlueViolet;
            leaderboardPanel.Controls.Add(leaderboard);
            leaderboardPanel.Location = new Point(10, 89);
            leaderboardPanel.Name = "leaderboardPanel";
            leaderboardPanel.Size = new Size(680, 240);
            leaderboardPanel.TabIndex = 12;
            leaderboardPanel.Visible = false;
            // 
            // leaderboard
            // 
            leaderboard.BackgroundColor = SystemColors.Control;
            leaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            leaderboard.Location = new Point(3, 3);
            leaderboard.Name = "leaderboard";
            leaderboard.ReadOnly = true;
            leaderboard.Size = new Size(674, 234);
            leaderboard.TabIndex = 0;
            // 
            // userDataPanel
            // 
            userDataPanel.BackColor = Color.BlueViolet;
            userDataPanel.Controls.Add(userDataGrid);
            userDataPanel.Location = new Point(10, 89);
            userDataPanel.Name = "userDataPanel";
            userDataPanel.Size = new Size(680, 240);
            userDataPanel.TabIndex = 15;
            userDataPanel.Visible = false;
            // 
            // userDataGrid
            // 
            userDataGrid.AllowUserToAddRows = false;
            userDataGrid.AllowUserToDeleteRows = false;
            userDataGrid.BackgroundColor = SystemColors.Control;
            userDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            userDataGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            userDataGrid.Location = new Point(3, 3);
            userDataGrid.Name = "userDataGrid";
            userDataGrid.ReadOnly = true;
            userDataGrid.Size = new Size(674, 234);
            userDataGrid.TabIndex = 0;
            // 
            // logOutButton
            // 
            logOutButton.Cursor = Cursors.Hand;
            logOutButton.Location = new Point(10, 332);
            logOutButton.Name = "logOutButton";
            logOutButton.Size = new Size(75, 22);
            logOutButton.TabIndex = 16;
            logOutButton.TabStop = false;
            logOutButton.Text = "Log Out";
            logOutButton.UseVisualStyleBackColor = true;
            logOutButton.Click += logOutButton_Click;
            // 
            // MainForm
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumPurple;
            ClientSize = new Size(694, 359);
            Controls.Add(logOutButton);
            Controls.Add(CreateSetPanel);
            Controls.Add(ShowGamesPanel);
            Controls.Add(userDataPanel);
            Controls.Add(leaderboardPanel);
            Controls.Add(leaderboardButton);
            Controls.Add(ClassesButton);
            Controls.Add(ShowGamesButton);
            Controls.Add(createSetButton);
            Controls.Add(chooseSets);
            Controls.Add(showDataButton);
            Controls.Add(ShowCardsPanel);
            Controls.Add(coloursButton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "Revisio";
            Load += Form2_Load;
            DragDrop += MainForm_DragDrop;
            DragEnter += MainForm_DragEnter;
            ShowCardsPanel.ResumeLayout(false);
            ShowCardsPanel.PerformLayout();
            ShowGamesPanel.ResumeLayout(false);
            CreateSetPanel.ResumeLayout(false);
            CreateSetPanel.PerformLayout();
            leaderboardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)leaderboard).EndInit();
            userDataPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)userDataGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel ShowCardsPanel;
        private Button previousCard;
        private Button nextCard;
        private Button FlipCardButton;
        private Label label1;
        private ComboBox chooseSets;
        private TextBox nameSet;
        private Button createSetButton;
        private Panel CreateSetPanel;
        private TextBox frontOfCard;
        private Button finishSet;
        private Button finishCard;
        private TextBox backOfCard;
        private TextBox topicName;
        private TextBox cardText;
        protected ComboBox qualiBox;
        private Button ShowGamesButton;
        private Panel ShowGamesPanel;
        private Button FlipThroughButton;
        private ColorDialog colorDialog1;
        private Button coloursButton;
        private Button showDataButton;
        private Button matchCardsButton;
        private Button ClassesButton;
        private Button fillInBlanksButton;
        private Button multipleChoiceButton;
        private Label levelLabel;
        private Button leaderboardButton;
        private Panel leaderboardPanel;
        private DataGridView leaderboard;
        private Panel userDataPanel;
        private DataGridView userDataGrid;
        private Button logOutButton;
    }
}