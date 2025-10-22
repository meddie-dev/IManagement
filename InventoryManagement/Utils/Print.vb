Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Reflection
Imports System.Windows.Forms

Namespace Utils
    Module PrintUtils
        Public Sub PrintList(Of T)(Data As List(Of T), Optional Title As String = "Print Document")
            If Data Is Nothing OrElse Data.Count = 0 Then
                MessageBox.Show("No data to print.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim props = GetType(T).GetProperties(BindingFlags.Public Or BindingFlags.Instance)
            If props.Length = 0 Then
                MessageBox.Show("No public properties found to print.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim pd As New PrintDocument()
            Dim printIndex As Integer = 0
            Dim rowHeight As Integer = 25
            Dim leftMargin As Integer = 50
            Dim topMargin As Integer = 50
            Dim pageNumber As Integer = 1

            Dim columnWidths(props.Length - 1) As Integer
            Using bmp As New Bitmap(1, 1)
                Using g As Graphics = Graphics.FromImage(bmp)
                    Using measureFont As New Font("Segoe UI", 10)
                        For i As Integer = 0 To props.Length - 1
                            Dim maxWidth As Integer = CInt(g.MeasureString(props(i).Name, measureFont).Width) + 10
                            For Each item In Data
                                Try
                                    Dim value = If(props(i).GetValue(item, Nothing), "")
                                    Dim valueWidth = CInt(g.MeasureString(value.ToString(), measureFont).Width) + 10
                                    maxWidth = Math.Max(maxWidth, valueWidth)
                                Catch
                                End Try
                            Next
                            columnWidths(i) = Math.Min(maxWidth, 200)
                        Next
                    End Using
                End Using
            End Using

            AddHandler pd.PrintPage, Sub(sender As Object, e As PrintPageEventArgs)
                                         Dim yPos As Integer = topMargin

                                         Using titleFont As New Font("Segoe UI", 14, FontStyle.Bold)
                                             e.Graphics.DrawString(Title, titleFont, Brushes.Black, leftMargin, yPos)
                                             yPos += 40
                                         End Using

                                         Using headerFont As New Font("Segoe UI", 10, FontStyle.Bold)
                                             For i As Integer = 0 To props.Length - 1
                                                 Dim xPos As Integer = leftMargin + columnWidths.Take(i).Sum()
                                                 e.Graphics.DrawString(props(i).Name, headerFont, Brushes.Black, xPos, yPos)
                                                 e.Graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths(i), rowHeight)
                                             Next
                                             yPos += rowHeight
                                             e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + columnWidths.Sum(), yPos)
                                             yPos += 5
                                         End Using

                                         Using dataFont As New Font("Segoe UI", 10)
                                             For rowIndex As Integer = printIndex To Data.Count - 1
                                                 For colIndex As Integer = 0 To props.Length - 1
                                                     Dim xPos As Integer = leftMargin + columnWidths.Take(colIndex).Sum()
                                                     Try
                                                         Dim value = If(props(colIndex).GetValue(Data(rowIndex), Nothing), "")
                                                         e.Graphics.DrawString(value.ToString(), dataFont, Brushes.Black, xPos, yPos)
                                                     Catch
                                                         e.Graphics.DrawString("N/A", dataFont, Brushes.Black, xPos, yPos)
                                                     End Try
                                                     e.Graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths(colIndex), rowHeight)
                                                 Next
                                                 yPos += rowHeight

                                                 If yPos > e.MarginBounds.Height - 30 Then
                                                     printIndex = rowIndex + 1
                                                     e.HasMorePages = True
                                                     Using footerFont As New Font("Segoe UI", 8)
                                                         e.Graphics.DrawString($"Page {pageNumber}", footerFont, Brushes.Black, leftMargin, e.MarginBounds.Height)
                                                     End Using
                                                     pageNumber += 1
                                                     Return
                                                 End If
                                             Next
                                         End Using

                                         Using footerFont As New Font("Segoe UI", 8)
                                             e.Graphics.DrawString($"Page {pageNumber}", footerFont, Brushes.Black, leftMargin, e.MarginBounds.Height)
                                         End Using
                                         e.HasMorePages = False
                                         pageNumber = 1
                                     End Sub

            Try
                pd.Print()
            Catch ex As Exception
                MessageBox.Show("Error printing document: " & ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Module
End Namespace
