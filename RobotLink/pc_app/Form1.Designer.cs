namespace pc_app
{
    partial class Form1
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
            this.startButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.webcamInput = new System.Windows.Forms.PictureBox();
            this.hTransOutput = new System.Windows.Forms.PictureBox();
            this.raw_label = new System.Windows.Forms.Label();
            this.transform_label = new System.Windows.Forms.Label();
            this.serialCommandsList = new System.Windows.Forms.ListBox();
            this.detectionCountLabel = new System.Windows.Forms.Label();
            this.saturationControl = new System.Windows.Forms.TrackBar();
            this.saturationControlLabel = new System.Windows.Forms.Label();
            this.comPortSelect = new System.Windows.Forms.ComboBox();
            this.connectionLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.triangleCountLabel = new System.Windows.Forms.Label();
            this.squareCountLabel = new System.Windows.Forms.Label();
            this.connectDisconnectButton = new System.Windows.Forms.Button();
            this.messageTimer = new System.Windows.Forms.Timer(this.components);
            this.sortTimer = new System.Windows.Forms.Timer(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.resetButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.sortStateLabel = new System.Windows.Forms.Label();
            this.sort_counts = new System.Windows.Forms.Label();
            this.sortCountsLabel = new System.Windows.Forms.Label();
            this.calibrate = new System.Windows.Forms.Button();
            this.x1 = new System.Windows.Forms.NumericUpDown();
            this.y1 = new System.Windows.Forms.NumericUpDown();
            this.x2 = new System.Windows.Forms.NumericUpDown();
            this.y2 = new System.Windows.Forms.NumericUpDown();
            this.x3 = new System.Windows.Forms.NumericUpDown();
            this.y3 = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.webcamInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hTransOutput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.x1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.y1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.x2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.y2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.x3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.y3)).BeginInit();
            this.SuspendLayout();
            // 
            // startButton
            // 
            this.startButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.startButton.Location = new System.Drawing.Point(1726, 545);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(174, 78);
            this.startButton.TabIndex = 0;
            this.startButton.Text = "START";
            this.startButton.UseVisualStyleBackColor = false;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // stopButton
            // 
            this.stopButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.stopButton.Location = new System.Drawing.Point(1943, 545);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(174, 78);
            this.stopButton.TabIndex = 1;
            this.stopButton.Text = "STOP";
            this.stopButton.UseVisualStyleBackColor = false;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // webcamInput
            // 
            this.webcamInput.Location = new System.Drawing.Point(45, 34);
            this.webcamInput.Name = "webcamInput";
            this.webcamInput.Size = new System.Drawing.Size(607, 434);
            this.webcamInput.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.webcamInput.TabIndex = 2;
            this.webcamInput.TabStop = false;
            this.webcamInput.Click += new System.EventHandler(this.webcamInput_Click);
            // 
            // hTransOutput
            // 
            this.hTransOutput.Location = new System.Drawing.Point(712, 29);
            this.hTransOutput.Name = "hTransOutput";
            this.hTransOutput.Size = new System.Drawing.Size(594, 434);
            this.hTransOutput.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.hTransOutput.TabIndex = 3;
            this.hTransOutput.TabStop = false;
            this.hTransOutput.Click += new System.EventHandler(this.hTransOutput_Click);
            this.hTransOutput.MouseClick += new System.Windows.Forms.MouseEventHandler(this.hTransOutput_MouseClick);
            // 
            // raw_label
            // 
            this.raw_label.AutoSize = true;
            this.raw_label.Location = new System.Drawing.Point(394, 475);
            this.raw_label.Name = "raw_label";
            this.raw_label.Size = new System.Drawing.Size(258, 32);
            this.raw_label.TabIndex = 4;
            this.raw_label.Text = "Raw Webcam Input";
            // 
            // transform_label
            // 
            this.transform_label.AutoSize = true;
            this.transform_label.Location = new System.Drawing.Point(1037, 475);
            this.transform_label.Name = "transform_label";
            this.transform_label.Size = new System.Drawing.Size(269, 32);
            this.transform_label.TabIndex = 5;
            this.transform_label.Text = "Transform w/ Labels";
            // 
            // serialCommandsList
            // 
            this.serialCommandsList.FormattingEnabled = true;
            this.serialCommandsList.ItemHeight = 31;
            this.serialCommandsList.Location = new System.Drawing.Point(1396, 123);
            this.serialCommandsList.Name = "serialCommandsList";
            this.serialCommandsList.Size = new System.Drawing.Size(791, 345);
            this.serialCommandsList.TabIndex = 6;
            this.serialCommandsList.SelectedIndexChanged += new System.EventHandler(this.serialCommandsList_SelectedIndexChanged);
            // 
            // detectionCountLabel
            // 
            this.detectionCountLabel.AutoSize = true;
            this.detectionCountLabel.Location = new System.Drawing.Point(2556, 134);
            this.detectionCountLabel.Name = "detectionCountLabel";
            this.detectionCountLabel.Size = new System.Drawing.Size(92, 32);
            this.detectionCountLabel.TabIndex = 7;
            this.detectionCountLabel.Text = "label1";
            this.detectionCountLabel.Click += new System.EventHandler(this.detectionCountLabel_Click);
            // 
            // saturationControl
            // 
            this.saturationControl.Location = new System.Drawing.Point(875, 545);
            this.saturationControl.Maximum = 255;
            this.saturationControl.Name = "saturationControl";
            this.saturationControl.Size = new System.Drawing.Size(307, 114);
            this.saturationControl.TabIndex = 8;
            this.saturationControl.Value = 9;
            this.saturationControl.Scroll += new System.EventHandler(this.saturationControl_Scroll);
            // 
            // saturationControlLabel
            // 
            this.saturationControlLabel.AutoSize = true;
            this.saturationControlLabel.Location = new System.Drawing.Point(777, 558);
            this.saturationControlLabel.Name = "saturationControlLabel";
            this.saturationControlLabel.Size = new System.Drawing.Size(41, 32);
            this.saturationControlLabel.TabIndex = 9;
            this.saturationControlLabel.Text = "S:";
            this.saturationControlLabel.Click += new System.EventHandler(this.saturationControlLabel_Click);
            // 
            // comPortSelect
            // 
            this.comPortSelect.FormattingEnabled = true;
            this.comPortSelect.Location = new System.Drawing.Point(1396, 29);
            this.comPortSelect.Name = "comPortSelect";
            this.comPortSelect.Size = new System.Drawing.Size(370, 39);
            this.comPortSelect.TabIndex = 10;
            this.comPortSelect.Text = "Select a COM Port";
            this.comPortSelect.SelectedIndexChanged += new System.EventHandler(this.comPortSelect_SelectedIndexChanged);
            // 
            // connectionLabel
            // 
            this.connectionLabel.AutoSize = true;
            this.connectionLabel.Location = new System.Drawing.Point(1937, 29);
            this.connectionLabel.Name = "connectionLabel";
            this.connectionLabel.Size = new System.Drawing.Size(92, 32);
            this.connectionLabel.TabIndex = 11;
            this.connectionLabel.Text = "label2";
            this.connectionLabel.Click += new System.EventHandler(this.connectionLabel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2210, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(211, 32);
            this.label2.TabIndex = 12;
            this.label2.Text = "Items Detected:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(2210, 263);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(275, 32);
            this.label3.TabIndex = 13;
            this.label3.Text = "Square Stack Count:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(2210, 196);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(287, 32);
            this.label4.TabIndex = 14;
            this.label4.Text = "Triangle Stack Count:";
            // 
            // triangleCountLabel
            // 
            this.triangleCountLabel.AutoSize = true;
            this.triangleCountLabel.Location = new System.Drawing.Point(2556, 196);
            this.triangleCountLabel.Name = "triangleCountLabel";
            this.triangleCountLabel.Size = new System.Drawing.Size(92, 32);
            this.triangleCountLabel.TabIndex = 15;
            this.triangleCountLabel.Text = "label5";
            this.triangleCountLabel.Click += new System.EventHandler(this.triangleCountLabel_Click);
            // 
            // squareCountLabel
            // 
            this.squareCountLabel.AutoSize = true;
            this.squareCountLabel.Location = new System.Drawing.Point(2556, 263);
            this.squareCountLabel.Name = "squareCountLabel";
            this.squareCountLabel.Size = new System.Drawing.Size(92, 32);
            this.squareCountLabel.TabIndex = 16;
            this.squareCountLabel.Text = "label6";
            this.squareCountLabel.Click += new System.EventHandler(this.squareCountLabel_Click);
            // 
            // connectDisconnectButton
            // 
            this.connectDisconnectButton.Location = new System.Drawing.Point(1787, 27);
            this.connectDisconnectButton.Name = "connectDisconnectButton";
            this.connectDisconnectButton.Size = new System.Drawing.Size(144, 40);
            this.connectDisconnectButton.TabIndex = 17;
            this.connectDisconnectButton.Text = "C/D";
            this.connectDisconnectButton.UseVisualStyleBackColor = true;
            this.connectDisconnectButton.Click += new System.EventHandler(this.connectDisconnectButton_Click);
            // 
            // messageTimer
            // 
            this.messageTimer.Tick += new System.EventHandler(this.messageTimer_Tick);
            // 
            // sortTimer
            // 
            this.sortTimer.Tick += new System.EventHandler(this.sortTimer_Tick);
            // 
            // resetButton
            // 
            this.resetButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.resetButton.Location = new System.Drawing.Point(2165, 545);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(174, 78);
            this.resetButton.TabIndex = 18;
            this.resetButton.Text = "RESET";
            this.resetButton.UseVisualStyleBackColor = false;
            this.resetButton.Click += new System.EventHandler(this.resetButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2210, 335);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 32);
            this.label1.TabIndex = 19;
            this.label1.Text = "State:";
            // 
            // sortStateLabel
            // 
            this.sortStateLabel.AutoSize = true;
            this.sortStateLabel.Location = new System.Drawing.Point(2556, 335);
            this.sortStateLabel.Name = "sortStateLabel";
            this.sortStateLabel.Size = new System.Drawing.Size(92, 32);
            this.sortStateLabel.TabIndex = 20;
            this.sortStateLabel.Text = "label6";
            this.sortStateLabel.Click += new System.EventHandler(this.sortStateLabel_Click);
            // 
            // sort_counts
            // 
            this.sort_counts.AutoSize = true;
            this.sort_counts.Location = new System.Drawing.Point(2210, 400);
            this.sort_counts.Name = "sort_counts";
            this.sort_counts.Size = new System.Drawing.Size(98, 32);
            this.sort_counts.TabIndex = 21;
            this.sort_counts.Text = "Count:";
            // 
            // sortCountsLabel
            // 
            this.sortCountsLabel.AutoSize = true;
            this.sortCountsLabel.Location = new System.Drawing.Point(2556, 400);
            this.sortCountsLabel.Name = "sortCountsLabel";
            this.sortCountsLabel.Size = new System.Drawing.Size(92, 32);
            this.sortCountsLabel.TabIndex = 22;
            this.sortCountsLabel.Text = "label6";
            this.sortCountsLabel.Click += new System.EventHandler(this.sortCountsLabel_Click);
            // 
            // calibrate
            // 
            this.calibrate.Location = new System.Drawing.Point(224, 690);
            this.calibrate.Name = "calibrate";
            this.calibrate.Size = new System.Drawing.Size(234, 64);
            this.calibrate.TabIndex = 23;
            this.calibrate.Text = "CALIBRATE";
            this.calibrate.UseVisualStyleBackColor = true;
            this.calibrate.Click += new System.EventHandler(this.calibrate_Click);
            // 
            // x1
            // 
            this.x1.DecimalPlaces = 2;
            this.x1.Location = new System.Drawing.Point(523, 673);
            this.x1.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.x1.Minimum = new decimal(new int[] {
            400,
            0,
            0,
            -2147483648});
            this.x1.Name = "x1";
            this.x1.Size = new System.Drawing.Size(120, 38);
            this.x1.TabIndex = 24;
            this.x1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // y1
            // 
            this.y1.DecimalPlaces = 2;
            this.y1.Location = new System.Drawing.Point(523, 736);
            this.y1.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.y1.Minimum = new decimal(new int[] {
            400,
            0,
            0,
            -2147483648});
            this.y1.Name = "y1";
            this.y1.Size = new System.Drawing.Size(120, 38);
            this.y1.TabIndex = 25;
            this.y1.ValueChanged += new System.EventHandler(this.numericUpDown2_ValueChanged);
            // 
            // x2
            // 
            this.x2.DecimalPlaces = 2;
            this.x2.Location = new System.Drawing.Point(712, 673);
            this.x2.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.x2.Minimum = new decimal(new int[] {
            400,
            0,
            0,
            -2147483648});
            this.x2.Name = "x2";
            this.x2.Size = new System.Drawing.Size(120, 38);
            this.x2.TabIndex = 26;
            this.x2.ValueChanged += new System.EventHandler(this.numericUpDown3_ValueChanged);
            // 
            // y2
            // 
            this.y2.DecimalPlaces = 2;
            this.y2.Location = new System.Drawing.Point(712, 736);
            this.y2.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.y2.Minimum = new decimal(new int[] {
            400,
            0,
            0,
            -2147483648});
            this.y2.Name = "y2";
            this.y2.Size = new System.Drawing.Size(120, 38);
            this.y2.TabIndex = 27;
            this.y2.ValueChanged += new System.EventHandler(this.numericUpDown4_ValueChanged);
            // 
            // x3
            // 
            this.x3.DecimalPlaces = 2;
            this.x3.Location = new System.Drawing.Point(897, 673);
            this.x3.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.x3.Minimum = new decimal(new int[] {
            400,
            0,
            0,
            -2147483648});
            this.x3.Name = "x3";
            this.x3.Size = new System.Drawing.Size(120, 38);
            this.x3.TabIndex = 28;
            this.x3.ValueChanged += new System.EventHandler(this.numericUpDown5_ValueChanged);
            // 
            // y3
            // 
            this.y3.DecimalPlaces = 2;
            this.y3.Location = new System.Drawing.Point(897, 736);
            this.y3.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.y3.Minimum = new decimal(new int[] {
            400,
            0,
            0,
            -2147483648});
            this.y3.Name = "y3";
            this.y3.Size = new System.Drawing.Size(120, 38);
            this.y3.TabIndex = 29;
            this.y3.ValueChanged += new System.EventHandler(this.numericUpDown6_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(478, 673);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 32);
            this.label5.TabIndex = 30;
            this.label5.Text = "X:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(525, 640);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 32);
            this.label6.TabIndex = 31;
            this.label6.Text = "Pt 1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(715, 638);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 32);
            this.label7.TabIndex = 32;
            this.label7.Text = "Pt 2";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(905, 638);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 32);
            this.label8.TabIndex = 33;
            this.label8.Text = "Pt 3";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(482, 738);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(41, 32);
            this.label9.TabIndex = 34;
            this.label9.Text = "Y:";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(2781, 847);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.y3);
            this.Controls.Add(this.x3);
            this.Controls.Add(this.y2);
            this.Controls.Add(this.x2);
            this.Controls.Add(this.y1);
            this.Controls.Add(this.x1);
            this.Controls.Add(this.calibrate);
            this.Controls.Add(this.sortCountsLabel);
            this.Controls.Add(this.sort_counts);
            this.Controls.Add(this.sortStateLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.resetButton);
            this.Controls.Add(this.connectDisconnectButton);
            this.Controls.Add(this.squareCountLabel);
            this.Controls.Add(this.triangleCountLabel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.connectionLabel);
            this.Controls.Add(this.comPortSelect);
            this.Controls.Add(this.saturationControlLabel);
            this.Controls.Add(this.saturationControl);
            this.Controls.Add(this.detectionCountLabel);
            this.Controls.Add(this.serialCommandsList);
            this.Controls.Add(this.transform_label);
            this.Controls.Add(this.raw_label);
            this.Controls.Add(this.hTransOutput);
            this.Controls.Add(this.webcamInput);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.startButton);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.webcamInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hTransOutput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.x1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.y1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.x2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.y2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.x3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.y3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.PictureBox webcamInput;
        private System.Windows.Forms.PictureBox hTransOutput;
        private System.Windows.Forms.Label raw_label;
        private System.Windows.Forms.Label transform_label;
        private System.Windows.Forms.ListBox serialCommandsList;
        private System.Windows.Forms.Label detectionCountLabel;
        private System.Windows.Forms.TrackBar saturationControl;
        private System.Windows.Forms.Label saturationControlLabel;
        private System.Windows.Forms.ComboBox comPortSelect;
        private System.Windows.Forms.Label connectionLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label triangleCountLabel;
        private System.Windows.Forms.Label squareCountLabel;
        private System.Windows.Forms.Button connectDisconnectButton;
        private System.Windows.Forms.Timer messageTimer;
        private System.Windows.Forms.Timer sortTimer;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label sortStateLabel;
        private System.Windows.Forms.Label sort_counts;
        private System.Windows.Forms.Label sortCountsLabel;
        private System.Windows.Forms.Button calibrate;
        private System.Windows.Forms.NumericUpDown x1;
        private System.Windows.Forms.NumericUpDown y1;
        private System.Windows.Forms.NumericUpDown x2;
        private System.Windows.Forms.NumericUpDown y2;
        private System.Windows.Forms.NumericUpDown x3;
        private System.Windows.Forms.NumericUpDown y3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
    }
}

