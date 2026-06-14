<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.picBook = New System.Windows.Forms.PictureBox()
        Me.btnPassenger = New System.Windows.Forms.Label()
        Me.lblFirst = New System.Windows.Forms.Label()
        Me.lblLast = New System.Windows.Forms.Label()
        Me.lblBirth = New System.Windows.Forms.Label()
        Me.lblNationality = New System.Windows.Forms.Label()
        Me.lblPassportNumber = New System.Windows.Forms.Label()
        Me.txtFirst = New System.Windows.Forms.TextBox()
        Me.txtLast = New System.Windows.Forms.TextBox()
        Me.txtBirth = New System.Windows.Forms.TextBox()
        Me.txtNationality = New System.Windows.Forms.TextBox()
        Me.txtPassportNumber = New System.Windows.Forms.TextBox()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.picBook, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picBook
        '
        Me.picBook.Image = Global.BOOK_FLIGHT_PAGE.My.Resources.Resources.Screenshot__518_
        Me.picBook.Location = New System.Drawing.Point(3, -3)
        Me.picBook.Name = "picBook"
        Me.picBook.Size = New System.Drawing.Size(762, 702)
        Me.picBook.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picBook.TabIndex = 0
        Me.picBook.TabStop = False
        '
        'btnPassenger
        '
        Me.btnPassenger.AutoSize = True
        Me.btnPassenger.Location = New System.Drawing.Point(466, 131)
        Me.btnPassenger.Name = "btnPassenger"
        Me.btnPassenger.Size = New System.Drawing.Size(147, 20)
        Me.btnPassenger.TabIndex = 1
        Me.btnPassenger.Text = "PASSENGER DETAILS"
        '
        'lblFirst
        '
        Me.lblFirst.AutoSize = True
        Me.lblFirst.Location = New System.Drawing.Point(409, 177)
        Me.lblFirst.Name = "lblFirst"
        Me.lblFirst.Size = New System.Drawing.Size(94, 20)
        Me.lblFirst.TabIndex = 2
        Me.lblFirst.Text = "FIRST NAME:"
        '
        'lblLast
        '
        Me.lblLast.AutoSize = True
        Me.lblLast.Location = New System.Drawing.Point(409, 227)
        Me.lblLast.Name = "lblLast"
        Me.lblLast.Size = New System.Drawing.Size(91, 20)
        Me.lblLast.TabIndex = 3
        Me.lblLast.Text = "LAST NAME:"
        '
        'lblBirth
        '
        Me.lblBirth.AutoSize = True
        Me.lblBirth.Location = New System.Drawing.Point(409, 289)
        Me.lblBirth.Name = "lblBirth"
        Me.lblBirth.Size = New System.Drawing.Size(114, 20)
        Me.lblBirth.TabIndex = 4
        Me.lblBirth.Text = "DATE OF BIRTH:"
        '
        'lblNationality
        '
        Me.lblNationality.AutoSize = True
        Me.lblNationality.Location = New System.Drawing.Point(409, 347)
        Me.lblNationality.Name = "lblNationality"
        Me.lblNationality.Size = New System.Drawing.Size(103, 20)
        Me.lblNationality.TabIndex = 5
        Me.lblNationality.Text = "NATIONALITY:"
        '
        'lblPassportNumber
        '
        Me.lblPassportNumber.AutoSize = True
        Me.lblPassportNumber.Location = New System.Drawing.Point(409, 399)
        Me.lblPassportNumber.Name = "lblPassportNumber"
        Me.lblPassportNumber.Size = New System.Drawing.Size(144, 20)
        Me.lblPassportNumber.TabIndex = 6
        Me.lblPassportNumber.Text = "PASSPORT NUMBER:"
        '
        'txtFirst
        '
        Me.txtFirst.Location = New System.Drawing.Point(506, 174)
        Me.txtFirst.Name = "txtFirst"
        Me.txtFirst.Size = New System.Drawing.Size(155, 27)
        Me.txtFirst.TabIndex = 7
        '
        'txtLast
        '
        Me.txtLast.Location = New System.Drawing.Point(506, 224)
        Me.txtLast.Name = "txtLast"
        Me.txtLast.Size = New System.Drawing.Size(155, 27)
        Me.txtLast.TabIndex = 8
        '
        'txtBirth
        '
        Me.txtBirth.Location = New System.Drawing.Point(520, 289)
        Me.txtBirth.Name = "txtBirth"
        Me.txtBirth.Size = New System.Drawing.Size(141, 27)
        Me.txtBirth.TabIndex = 9
        '
        'txtNationality
        '
        Me.txtNationality.Location = New System.Drawing.Point(509, 340)
        Me.txtNationality.Name = "txtNationality"
        Me.txtNationality.Size = New System.Drawing.Size(155, 27)
        Me.txtNationality.TabIndex = 10
        '
        'txtPassportNumber
        '
        Me.txtPassportNumber.Location = New System.Drawing.Point(549, 396)
        Me.txtPassportNumber.Name = "txtPassportNumber"
        Me.txtPassportNumber.Size = New System.Drawing.Size(115, 27)
        Me.txtPassportNumber.TabIndex = 11
        '
        'btnNext
        '
        Me.btnNext.Location = New System.Drawing.Point(455, 513)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(197, 56)
        Me.btnNext.TabIndex = 12
        Me.btnNext.Text = "NEXT"
        Me.btnNext.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Image = Global.BOOK_FLIGHT_PAGE.My.Resources.Resources.Blue_Minimalist_Traveling_Logo_
        Me.PictureBox1.Location = New System.Drawing.Point(650, 29)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(98, 64)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 13
        Me.PictureBox1.TabStop = False
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(766, 691)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnNext)
        Me.Controls.Add(Me.txtPassportNumber)
        Me.Controls.Add(Me.txtNationality)
        Me.Controls.Add(Me.txtBirth)
        Me.Controls.Add(Me.txtLast)
        Me.Controls.Add(Me.txtFirst)
        Me.Controls.Add(Me.lblPassportNumber)
        Me.Controls.Add(Me.lblNationality)
        Me.Controls.Add(Me.lblBirth)
        Me.Controls.Add(Me.lblLast)
        Me.Controls.Add(Me.lblFirst)
        Me.Controls.Add(Me.btnPassenger)
        Me.Controls.Add(Me.picBook)
        Me.Name = "Form2"
        Me.Text = "Form2"
        CType(Me.picBook, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picBook As PictureBox
    Friend WithEvents btnPassenger As Label
    Friend WithEvents lblFirst As Label
    Friend WithEvents lblLast As Label
    Friend WithEvents lblBirth As Label
    Friend WithEvents lblNationality As Label
    Friend WithEvents lblPassportNumber As Label
    Friend WithEvents txtFirst As TextBox
    Friend WithEvents txtLast As TextBox
    Friend WithEvents txtBirth As TextBox
    Friend WithEvents txtNationality As TextBox
    Friend WithEvents txtPassportNumber As TextBox
    Friend WithEvents btnNext As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
