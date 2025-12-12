Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As New MySqlConnection("server=localhost; user id=root; password=root; database=SELECT * FROM museum_db.artifacts_tbl;")
    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Try
            conn.Open()

            Dim query As String = "INSERT INTO museum_artifacts_tbl (name, country, year, conditions)
                               VALUES (@name, @country, @year, @conditions)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@name", TextBoxcountry.Text)
                cmd.Parameters.AddWithValue("@country", TextBoxcountry.Text)
                cmd.Parameters.AddWithValue("@year", TextBoxyear.Text)
                cmd.Parameters.AddWithValue("@conditions", ComboBoxcondition.Text)
                cmd.Parameters.AddWithValue("@delete", btndelete.Text)

                cmd.ExecuteNonQuery()
            End Using

            MsgBox("Record Saved Successfully!")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub



    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            conn.Open()
            Dim query As String = "UPDATE museum_artifacts_tbl SET name=@name, country=@country,
                                   year=@year, conditions=@conditions WHERE id=@id"

            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", TextBoxID.Text)
            cmd.Parameters.AddWithValue("@name", TextBoxcountry.Text)
            cmd.Parameters.AddWithValue("@country", TextBoxcountry.Text)
            cmd.Parameters.AddWithValue("@year", TextBoxyear.Text)
            cmd.Parameters.AddWithValue("@conditions", ComboBoxcondition.Text)

            cmd.ExecuteNonQuery()
            MsgBox("Record Updated!")
            conn.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        Try
            conn.Open()
            Dim query As String = "DELETE FROM museum_artifacts_tbl WHERE id=@id"

            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", TextBoxID.Text)
            cmd.ExecuteNonQuery()

            MsgBox("Record Deleted!")
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnload_Click(sender As Object, e As EventArgs) Handles btnload.Click
        Try
            conn.Open()
            Dim query As String = "SELECT * FROM museum_artifacts_tbl"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()

            adapter.Fill(table)
            DataGridView1.DataSource = table

            conn.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Try
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            TextBoxID.Text = row.Cells("id").Value.ToString()
            TextBoxcountry.Text = row.Cells("name").Value.ToString()
            TextBoxcountry.Text = row.Cells("country").Value.ToString()
            TextBoxyear.Text = row.Cells("year").Value.ToString()
            ComboBoxcondition.Text = row.Cells("conditions").Value.ToString()

        Catch ex As Exception

        End Try
    End Sub

End Class
