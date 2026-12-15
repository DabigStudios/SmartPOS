using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SmartPOS.Helpers;

public static class Db
{
    //Sesuaikan Data Source= dengan nama server SQL
    public static string ConnString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_smartpos;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;";
    //Mengambil Data tabel (SELECT) untuk DataGridView atau ComboBox
    public static DataTable GetTable(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }

        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if(parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }

        conn.Open();
        return cmd.ExecuteNonQuery();
    }
    public static object? GetScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }

        conn.Open();
        return cmd.ExecuteScalar();
    }
}