using System;
using System.Collections.Generic;
using System.Data;
using HelpDesk.Database;
using HelpDesk.Models;
using MySql.Data.MySqlClient;

namespace HelpDesk.Services
{
    public class ClientService
    {
        public List<ClientModel> GetAll()
        {
            var list = new List<ClientModel>();
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT client_id, full_name, birth_date, phone, " +
                "       employee_number, department, created_at " +
                "FROM clients ORDER BY full_name", conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new ClientModel
                        {
                            ClientId       = rd.GetInt32("client_id"),
                            FullName       = rd.GetString("full_name"),
                            BirthDate      = rd.GetDateTime("birth_date"),
                            Phone          = rd.IsDBNull(rd.GetOrdinal("phone"))
                                                ? "" : rd.GetString("phone"),
                            EmployeeNumber = rd.GetString("employee_number"),
                            Department     = rd.IsDBNull(rd.GetOrdinal("department"))
                                                ? "" : rd.GetString("department"),
                            CreatedAt      = rd.GetDateTime("created_at")
                        });
                    }
                }
            }
            return list;
        }

        public DataTable GetAllAsTable()
        {
            var dt = new DataTable();
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT client_id AS 'ID', full_name AS 'ФИО', " +
                "       birth_date AS 'Дата рождения', phone AS 'Телефон', " +
                "       employee_number AS 'Табельный №', department AS 'Подразделение' " +
                "FROM clients ORDER BY full_name", conn))
            using (var da = new MySqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public int Create(string fullName, DateTime birthDate, string phone,
                          string employeeNumber, string department)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "INSERT INTO clients (full_name, birth_date, phone, employee_number, " +
                "                     department, created_at) " +
                "VALUES (@fn, @bd, @ph, @en, @dep, NOW())", conn))
            {
                cmd.Parameters.AddWithValue("@fn",  fullName);
                cmd.Parameters.AddWithValue("@bd",  birthDate);
                cmd.Parameters.AddWithValue("@ph",  phone ?? "");
                cmd.Parameters.AddWithValue("@en",  employeeNumber);
                cmd.Parameters.AddWithValue("@dep", department ?? "");

                conn.Open();
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        public void Update(int id, string fullName, DateTime birthDate,
                           string phone, string employeeNumber, string department)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "UPDATE clients SET full_name = @fn, birth_date = @bd, " +
                "                   phone = @ph, employee_number = @en, " +
                "                   department = @dep " +
                "WHERE client_id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id",  id);
                cmd.Parameters.AddWithValue("@fn",  fullName);
                cmd.Parameters.AddWithValue("@bd",  birthDate);
                cmd.Parameters.AddWithValue("@ph",  phone ?? "");
                cmd.Parameters.AddWithValue("@en",  employeeNumber);
                cmd.Parameters.AddWithValue("@dep", department ?? "");

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "DELETE FROM clients WHERE client_id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
