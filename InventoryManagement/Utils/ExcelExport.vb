Imports Microsoft.Office.Interop
Imports System.Reflection

Namespace Utils
    Module ExcelExport


        Public Sub ExportToExcel(Of T)(Data As List(Of T))
            If Data Is Nothing OrElse Data.Count = 0 Then
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Try
                Dim xlApp As New Excel.Application
                Dim xlWorkBook As Excel.Workbook = xlApp.Workbooks.Add(Missing.Value)
                Dim xlWorkSheet As Excel.Worksheet = CType(xlWorkBook.Sheets(1), Excel.Worksheet)

                Dim props = GetType(T).GetProperties()

                For i As Integer = 0 To props.Length - 1
                    xlWorkSheet.Cells(1, i + 1) = props(i).Name
                    xlWorkSheet.Cells(1, i + 1).Font.Bold = True
                Next
                For rowIndex As Integer = 0 To Data.Count - 1
                    For colIndex As Integer = 0 To props.Length - 1
                        xlWorkSheet.Cells(rowIndex + 2, colIndex + 1) = props(colIndex).GetValue(Data(rowIndex), Nothing)
                    Next
                Next

                xlWorkSheet.Columns.AutoFit()

                xlApp.Visible = True

            Catch ex As Exception
                MessageBox.Show("Error exporting to Excel: " & ex.Message)
            End Try
        End Sub

    End Module
End Namespace
