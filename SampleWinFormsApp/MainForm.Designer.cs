namespace SampleWinFormsApp;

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
        lblFirstName = new Label();
        txtFirstName = new TextBox();
        lblLastName = new Label();
        txtLastName = new TextBox();
        btnSubmit = new Button();
        SuspendLayout();
        // 
        // lblFirstName
        // 
        lblFirstName.AutoSize = true;
        lblFirstName.Location = new Point(30, 30);
        lblFirstName.Name = "lblFirstName";
        lblFirstName.Size = new Size(67, 15);
        lblFirstName.TabIndex = 0;
        lblFirstName.Text = "First Name";
        // 
        // txtFirstName
        // 
        txtFirstName.Location = new Point(130, 27);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new Size(200, 23);
        txtFirstName.TabIndex = 1;
        // 
        // lblLastName
        // 
        lblLastName.AutoSize = true;
        lblLastName.Location = new Point(30, 70);
        lblLastName.Name = "lblLastName";
        lblLastName.Size = new Size(66, 15);
        lblLastName.TabIndex = 2;
        lblLastName.Text = "Last Name";
        // 
        // txtLastName
        // 
        txtLastName.Location = new Point(130, 67);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new Size(200, 23);
        txtLastName.TabIndex = 3;
        // 
        // btnSubmit
        // 
        btnSubmit.Location = new Point(130, 110);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(100, 30);
        btnSubmit.TabIndex = 4;
        btnSubmit.Text = "Submit";
        btnSubmit.UseVisualStyleBackColor = true;
        btnSubmit.Click += btnSubmit_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(370, 170);
        Controls.Add(btnSubmit);
        Controls.Add(txtLastName);
        Controls.Add(lblLastName);
        Controls.Add(txtFirstName);
        Controls.Add(lblFirstName);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sample Windows Forms App";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblFirstName;
    private TextBox txtFirstName;
    private Label lblLastName;
    private TextBox txtLastName;
    private Button btnSubmit;
}
