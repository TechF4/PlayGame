namespace Play_Game_
{
    partial class formOne
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            startButton = new Button();
            countdownLabel = new Label();
            instructionsButton = new Button();
            SuspendLayout();
            // 
            // startButton
            // 
            startButton.Font = new Font("High Tower Text", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            startButton.Location = new Point(323, 244);
            startButton.Name = "startButton";
            startButton.Size = new Size(231, 87);
            startButton.TabIndex = 0;
            startButton.Text = "Play Game";
            startButton.UseVisualStyleBackColor = true;
            startButton.Click += button1_Click;
            // 
            // countdownLabel
            // 
            countdownLabel.BackColor = SystemColors.ButtonHighlight;
            countdownLabel.Font = new Font("High Tower Text", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            countdownLabel.ForeColor = SystemColors.ActiveCaptionText;
            countdownLabel.Location = new Point(245, 59);
            countdownLabel.Name = "countdownLabel";
            countdownLabel.Size = new Size(396, 143);
            countdownLabel.TabIndex = 1;
            countdownLabel.Text = "Hello!";
            countdownLabel.TextAlign = ContentAlignment.MiddleCenter;
            countdownLabel.Visible = false;
            countdownLabel.Click += countdownLabel_Click;
            // 
            // instructionsButton
            // 
            instructionsButton.Font = new Font("High Tower Text", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            instructionsButton.Location = new Point(323, 373);
            instructionsButton.Name = "instructionsButton";
            instructionsButton.Size = new Size(231, 87);
            instructionsButton.TabIndex = 2;
            instructionsButton.Text = "Instructions";
            instructionsButton.UseVisualStyleBackColor = true;
            instructionsButton.Click += instructionsButton_Click;
            // 
            // formOne
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(905, 506);
            Controls.Add(instructionsButton);
            Controls.Add(countdownLabel);
            Controls.Add(startButton);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "formOne";
            Text = "Hello";
            ResumeLayout(false);
        }

        #endregion

        private Button startButton;
        private Label countdownLabel;
        private Button instructionsButton;
    }
}
