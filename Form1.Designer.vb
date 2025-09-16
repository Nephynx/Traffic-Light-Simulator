<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlYellow = New System.Windows.Forms.Panel()
        Me.PnlRed = New System.Windows.Forms.Panel()
        Me.PnlGreen = New System.Windows.Forms.Panel()
        Me.btnRed = New System.Windows.Forms.Button()
        Me.btnYellow = New System.Windows.Forms.Button()
        Me.btnGreen = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'pnlYellow
        '
        Me.pnlYellow.Location = New System.Drawing.Point(295, 122)
        Me.pnlYellow.Name = "pnlYellow"
        Me.pnlYellow.Size = New System.Drawing.Size(200, 100)
        Me.pnlYellow.TabIndex = 0
        '
        'PnlRed
        '
        Me.PnlRed.Location = New System.Drawing.Point(61, 122)
        Me.PnlRed.Name = "PnlRed"
        Me.PnlRed.Size = New System.Drawing.Size(200, 100)
        Me.PnlRed.TabIndex = 1
        '
        'PnlGreen
        '
        Me.PnlGreen.Location = New System.Drawing.Point(520, 122)
        Me.PnlGreen.Name = "PnlGreen"
        Me.PnlGreen.Size = New System.Drawing.Size(200, 100)
        Me.PnlGreen.TabIndex = 0
        '
        'btnRed
        '
        Me.btnRed.Location = New System.Drawing.Point(121, 228)
        Me.btnRed.Name = "btnRed"
        Me.btnRed.Size = New System.Drawing.Size(75, 23)
        Me.btnRed.TabIndex = 2
        Me.btnRed.Text = "Red"
        Me.btnRed.UseVisualStyleBackColor = True
        '
        'btnYellow
        '
        Me.btnYellow.Location = New System.Drawing.Point(360, 228)
        Me.btnYellow.Name = "btnYellow"
        Me.btnYellow.Size = New System.Drawing.Size(75, 23)
        Me.btnYellow.TabIndex = 2
        Me.btnYellow.Text = "Yellow"
        Me.btnYellow.UseVisualStyleBackColor = True
        '
        'btnGreen
        '
        Me.btnGreen.Location = New System.Drawing.Point(587, 228)
        Me.btnGreen.Name = "btnGreen"
        Me.btnGreen.Size = New System.Drawing.Size(75, 23)
        Me.btnGreen.TabIndex = 2
        Me.btnGreen.Text = "Green"
        Me.btnGreen.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnGreen)
        Me.Controls.Add(Me.btnYellow)
        Me.Controls.Add(Me.btnRed)
        Me.Controls.Add(Me.PnlRed)
        Me.Controls.Add(Me.PnlGreen)
        Me.Controls.Add(Me.pnlYellow)
        Me.Name = "Form1"
        Me.Text = "z"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlYellow As Panel
    Friend WithEvents PnlRed As Panel
    Friend WithEvents PnlGreen As Panel
    Friend WithEvents btnRed As Button
    Friend WithEvents btnYellow As Button
    Friend WithEvents btnGreen As Button
End Class
