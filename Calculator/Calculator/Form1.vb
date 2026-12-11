
Public Class Form1

    Dim FirstNumber As Double
    Dim SecondNumber As Double
    Dim operation As String
    Dim NewNumber As Boolean = True

    ' Variables


    ' Form Load
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub


    ' Number Buttons (0 - 9)
    Private Sub NumberButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click

        Dim btn As Button
        btn = DirectCast(sender, Button)

        If NewNumber = True Or txtDisplay.Text = "0" Then
            txtDisplay.Text = btn.Text
            NewNumber = False
        Else
            txtDisplay.Text = txtDisplay.Text & btn.Text
        End If


    End Sub

    Private Sub btnPlus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPlus.Click

        FirstNumber = Val(txtDisplay.Text)
        operation = "+"

        txtDisplay.Text = "0"
        NewNumber = True

    End Sub

    Private Sub btnEqual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEqual.Click

        SecondNumber = Val(txtDisplay.Text)
        If operation = "" Then Exit Sub

        If operation = "+" Then
            txtDisplay.Text = (FirstNumber + SecondNumber).ToString()

        ElseIf operation = "-" Then
            txtDisplay.Text = (FirstNumber - SecondNumber).ToString()

        ElseIf operation = "*" Then
            txtDisplay.Text = (FirstNumber * SecondNumber).ToString()

        ElseIf operation = "/" Then
            If SecondNumber <> 0 Then
                txtDisplay.Text = (FirstNumber / SecondNumber).ToString()
            Else
                txtDisplay.Text = "Error"
            End If

        End If

        NewNumber = True

    End Sub


    Private Sub btnMinus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMinus.Click
        FirstNumber = Val(txtDisplay.Text)
        operation = "-"

        txtDisplay.Text = "0"
        NewNumber = True

    End Sub

    Private Sub btnMultiply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMultiply.Click
        FirstNumber = Val(txtDisplay.Text)
        operation = "*"

        txtDisplay.Text = "0"
        NewNumber = True
    End Sub

    Private Sub btnDivide_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDivide.Click
        FirstNumber = Val(txtDisplay.Text)
        operation = "/"

        txtDisplay.Text = "0"
        NewNumber = True
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtDisplay.Text = "0"

        FirstNumber = 0
        SecondNumber = 0
        operation = ""
        NewNumber = True
    End Sub
End Class
