namespace SpeechApp;

partial class MainForm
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
        lblStatus = new Label();
        grpTts = new GroupBox();
        txtSpeak = new TextBox();
        lblVoice = new Label();
        cmbVoice = new ComboBox();
        lblRate = new Label();
        trackRate = new TrackBar();
        lblRateValue = new Label();
        btnSpeak = new Button();
        btnPause = new Button();
        btnStop = new Button();
        btnClearTts = new Button();
        grpStt = new GroupBox();
        btnListen = new Button();
        btnStopListen = new Button();
        lblPartial = new Label();
        txtRecognized = new TextBox();
        btnClearStt = new Button();
        lblResults = new Label();
        lstResults = new ListBox();
        btnSaveStt = new Button();
        grpTts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trackRate).BeginInit();
        grpStt.SuspendLayout();
        SuspendLayout();
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStatus.Location = new Point(12, 10);
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "● HAZIR";
        //
        // grpTts
        //
        grpTts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        grpTts.Controls.Add(txtSpeak);
        grpTts.Controls.Add(lblVoice);
        grpTts.Controls.Add(cmbVoice);
        grpTts.Controls.Add(lblRate);
        grpTts.Controls.Add(trackRate);
        grpTts.Controls.Add(lblRateValue);
        grpTts.Controls.Add(btnSpeak);
        grpTts.Controls.Add(btnPause);
        grpTts.Controls.Add(btnStop);
        grpTts.Controls.Add(btnClearTts);
        grpTts.Location = new Point(12, 40);
        grpTts.Name = "grpTts";
        grpTts.Size = new Size(430, 508);
        grpTts.TabIndex = 0;
        grpTts.TabStop = false;
        grpTts.Text = "Metni Seslendir (Text-to-Speech)";
        //
        // txtSpeak
        //
        txtSpeak.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtSpeak.Font = new Font("Segoe UI", 10.5F);
        txtSpeak.Location = new Point(12, 24);
        txtSpeak.Multiline = true;
        txtSpeak.Name = "txtSpeak";
        txtSpeak.ScrollBars = ScrollBars.Vertical;
        txtSpeak.Size = new Size(406, 316);
        txtSpeak.TabIndex = 0;
        //
        // lblVoice
        //
        lblVoice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblVoice.AutoSize = true;
        lblVoice.Location = new Point(12, 355);
        lblVoice.Name = "lblVoice";
        lblVoice.Text = "Ses:";
        //
        // cmbVoice
        //
        cmbVoice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        cmbVoice.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoice.Location = new Point(56, 352);
        cmbVoice.Name = "cmbVoice";
        cmbVoice.Size = new Size(362, 23);
        cmbVoice.TabIndex = 1;
        cmbVoice.SelectedIndexChanged += cmbVoice_SelectedIndexChanged;
        //
        // lblRate
        //
        lblRate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblRate.AutoSize = true;
        lblRate.Location = new Point(12, 397);
        lblRate.Name = "lblRate";
        lblRate.Text = "Hız:";
        //
        // trackRate
        //
        trackRate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        trackRate.LargeChange = 5;
        trackRate.Location = new Point(50, 388);
        trackRate.Maximum = 20;
        trackRate.Minimum = 5;
        trackRate.Name = "trackRate";
        trackRate.Size = new Size(300, 45);
        trackRate.TabIndex = 2;
        trackRate.TickFrequency = 5;
        trackRate.Value = 10;
        trackRate.ValueChanged += trackRate_ValueChanged;
        //
        // lblRateValue
        //
        lblRateValue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblRateValue.AutoSize = true;
        lblRateValue.Location = new Point(356, 397);
        lblRateValue.Name = "lblRateValue";
        lblRateValue.Text = "1.0x";
        //
        // btnSpeak
        //
        btnSpeak.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSpeak.Location = new Point(12, 468);
        btnSpeak.Name = "btnSpeak";
        btnSpeak.Size = new Size(96, 28);
        btnSpeak.TabIndex = 5;
        btnSpeak.Text = "Seslendir";
        btnSpeak.UseVisualStyleBackColor = true;
        btnSpeak.Click += btnSpeak_Click;
        //
        // btnPause
        //
        btnPause.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnPause.Location = new Point(114, 468);
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(96, 28);
        btnPause.TabIndex = 6;
        btnPause.Text = "Duraklat";
        btnPause.UseVisualStyleBackColor = true;
        btnPause.Click += btnPause_Click;
        //
        // btnStop
        //
        btnStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnStop.Location = new Point(216, 468);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(96, 28);
        btnStop.TabIndex = 7;
        btnStop.Text = "Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        //
        // btnClearTts
        //
        btnClearTts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnClearTts.Location = new Point(318, 468);
        btnClearTts.Name = "btnClearTts";
        btnClearTts.Size = new Size(100, 28);
        btnClearTts.TabIndex = 8;
        btnClearTts.Text = "Temizle";
        btnClearTts.UseVisualStyleBackColor = true;
        btnClearTts.Click += btnClearTts_Click;
        //
        // grpStt
        //
        grpStt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpStt.Controls.Add(btnListen);
        grpStt.Controls.Add(btnStopListen);
        grpStt.Controls.Add(lblPartial);
        grpStt.Controls.Add(txtRecognized);
        grpStt.Controls.Add(lblResults);
        grpStt.Controls.Add(lstResults);
        grpStt.Controls.Add(btnClearStt);
        grpStt.Controls.Add(btnSaveStt);
        grpStt.Location = new Point(456, 40);
        grpStt.Name = "grpStt";
        grpStt.Size = new Size(432, 508);
        grpStt.TabIndex = 1;
        grpStt.TabStop = false;
        grpStt.Text = "Konuşmayı Yazıya Çevir (Speech-to-Text)";
        //
        // btnListen
        //
        btnListen.Location = new Point(12, 24);
        btnListen.Name = "btnListen";
        btnListen.Size = new Size(130, 28);
        btnListen.TabIndex = 0;
        btnListen.Text = "Dinlemeyi Başlat";
        btnListen.UseVisualStyleBackColor = true;
        btnListen.Click += btnListen_Click;
        //
        // btnStopListen
        //
        btnStopListen.Location = new Point(148, 24);
        btnStopListen.Name = "btnStopListen";
        btnStopListen.Size = new Size(130, 28);
        btnStopListen.TabIndex = 1;
        btnStopListen.Text = "Dinlemeyi Durdur";
        btnStopListen.UseVisualStyleBackColor = true;
        btnStopListen.Click += btnStopListen_Click;
        //
        // lblPartial
        //
        lblPartial.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblPartial.AutoEllipsis = true;
        lblPartial.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblPartial.ForeColor = Color.DimGray;
        lblPartial.Location = new Point(12, 60);
        lblPartial.Name = "lblPartial";
        lblPartial.Size = new Size(408, 20);
        lblPartial.Text = "Anlık: -";
        //
        // txtRecognized
        //
        txtRecognized.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtRecognized.Font = new Font("Segoe UI", 10.5F);
        txtRecognized.Location = new Point(12, 84);
        txtRecognized.Multiline = true;
        txtRecognized.Name = "txtRecognized";
        txtRecognized.ScrollBars = ScrollBars.Vertical;
        txtRecognized.Size = new Size(408, 200);
        txtRecognized.TabIndex = 2;
        //
        // lblResults
        //
        lblResults.AutoSize = true;
        lblResults.Location = new Point(12, 294);
        lblResults.Name = "lblResults";
        lblResults.Text = "Sonuçlar (zaman damgalı):";
        //
        // lstResults
        //
        lstResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstResults.HorizontalScrollbar = true;
        lstResults.IntegralHeight = false;
        lstResults.Location = new Point(12, 314);
        lstResults.Name = "lstResults";
        lstResults.Size = new Size(408, 146);
        lstResults.TabIndex = 4;
        //
        // btnSaveStt
        //
        btnSaveStt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSaveStt.Location = new Point(118, 468);
        btnSaveStt.Name = "btnSaveStt";
        btnSaveStt.Size = new Size(130, 28);
        btnSaveStt.TabIndex = 5;
        btnSaveStt.Text = "Metni .txt Kaydet";
        btnSaveStt.UseVisualStyleBackColor = true;
        btnSaveStt.Click += btnSaveStt_Click;
        //
        // btnClearStt
        //
        btnClearStt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnClearStt.Location = new Point(12, 468);
        btnClearStt.Name = "btnClearStt";
        btnClearStt.Size = new Size(100, 28);
        btnClearStt.TabIndex = 3;
        btnClearStt.Text = "Temizle";
        btnClearStt.UseVisualStyleBackColor = true;
        btnClearStt.Click += btnClearStt_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 560);
        Controls.Add(lblStatus);
        Controls.Add(grpTts);
        Controls.Add(grpStt);
        MinimumSize = new Size(916, 480);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Konuşma Uygulaması (TTS / STT)";
        ((System.ComponentModel.ISupportInitialize)trackRate).EndInit();
        grpTts.ResumeLayout(false);
        grpTts.PerformLayout();
        grpStt.ResumeLayout(false);
        grpStt.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblStatus;
    private GroupBox grpTts;
    private TextBox txtSpeak;
    private Label lblVoice;
    private ComboBox cmbVoice;
    private Label lblRate;
    private TrackBar trackRate;
    private Label lblRateValue;
    private Button btnSpeak;
    private Button btnPause;
    private Button btnStop;
    private Button btnClearTts;
    private GroupBox grpStt;
    private Button btnListen;
    private Button btnStopListen;
    private Label lblPartial;
    private TextBox txtRecognized;
    private Button btnClearStt;
    private Label lblResults;
    private ListBox lstResults;
    private Button btnSaveStt;
}
