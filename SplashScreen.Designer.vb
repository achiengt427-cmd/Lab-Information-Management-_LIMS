<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        lblTitle = New Label()
        lblWelcome = New Label()
        lblLoading = New Label()
        ProgressBar1 = New ProgressBar()
        picLogo = New PictureBox()
        lblStatus = New Label()
        timerSplash = New Timer(components)
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(28, 29)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(673, 58)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Laboratory Information Management System"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblWelcome.Location = New Point(163, 204)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(367, 23)
        lblWelcome.TabIndex = 1
        lblWelcome.Text = "Welcome to LIMS"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLoading
        ' 
        lblLoading.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLoading.Location = New Point(211, 238)
        lblLoading.Name = "lblLoading"
        lblLoading.Size = New Size(276, 23)
        lblLoading.TabIndex = 2
        lblLoading.Text = "Initializing System... Please wait"
        lblLoading.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(256, 275)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(182, 23)
        ProgressBar1.Style = ProgressBarStyle.Continuous
        ProgressBar1.TabIndex = 3
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.Transparent
        picLogo.Image = CType(resources.GetObject("picLogo.Image"), Image)
        picLogo.Location = New Point(290, 90)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(100, 100)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 4
        picLogo.TabStop = False
        ' 
        ' lblStatus
        ' 
        lblStatus.Location = New Point(236, 314)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(217, 23)
        lblStatus.TabIndex = 5
        lblStatus.Text = "Checking database connection..."
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' timerSplash
        ' 
        timerSplash.Interval = 1000
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(784, 411)
        Controls.Add(lblStatus)
        Controls.Add(picLogo)
        Controls.Add(ProgressBar1)
        Controls.Add(lblLoading)
        Controls.Add(lblWelcome)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LIMS - Loading"
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblLoading As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents timerSplash As Timer

End Class
