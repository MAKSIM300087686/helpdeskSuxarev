using System;
using System.Collections.Generic;
using System.Data;
using HelpDesk.Database;
using HelpDesk.Models;
using MySql.Data.MySqlClient;

namespace HelpDesk.Services
{
    /// <summary>
    /// CRUD-операции для обращений.
    /// CREATE — через хранимую процедуру sp_create_request.
    /// READ   — через VIEW v_request_full.
    /// UPDATE — через sp_change_status или прямой UPDATE для других полей.
    /// DELETE — через статус 'cancelled' (мягкое удаление, sp_change_status).
    /// </summary>
    public class RequestService
    {
        // ---------- CREATE ----------
        public int Create(int clientId, int specialistId, string title,
                          string description, string priority,
                          DateTime plannedDate, int createdBy)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand("sp_create_request", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_client_id",     clientId);
                cmd.Parameters.AddWithValue("p_specialist_id", specialistId);
                cmd.Parameters.AddWithValue("p_title",         title);
                cmd.Parameters.AddWithValue("p_description",   description);
                cmd.Parameters.AddWithValue("p_priority",      priority);
                cmd.Parameters.AddWithValue("p_planned_date",  plannedDate);
                cmd.Parameters.AddWithValue("p_created_by",    createdBy);

                var pOut = new MySqlParameter("p_request_id", MySqlDbType.Int32)
                          { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(pOut);

                conn.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToInt32(pOut.Value);
            }
        }

        // ---------- READ — все обращения через VIEW ----------
        public DataTable GetAll()
        {
            var dt = new DataTable();
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT request_id, title, status, priority, planned_date, created_at, " +
                "       client_name, employee_number, department, " +
                "       specialist_name, category_name, office_number " +
                "FROM v_request_full ORDER BY planned_date DESC", conn))
            using (var da = new MySqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        // ---------- READ — обращения текущего специалиста ----------
        public DataTable GetForSpecialist(int specialistUserId)
        {
            var dt = new DataTable();
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT r.request_id, r.title, r.status, r.priority, r.planned_date, " +
                "       c.full_name AS client_name, c.department, cat.name AS category_name " +
                "FROM requests r " +
                "JOIN clients c       ON c.client_id = r.client_id " +
                "JOIN specialists s   ON s.specialist_id = r.specialist_id " +
                "JOIN categories cat  ON cat.category_id = s.category_id " +
                "WHERE s.user_id = @uid " +
                "ORDER BY FIELD(r.priority,'critical','high','medium','low'), r.planned_date", conn))
            {
                cmd.Parameters.AddWithValue("@uid", specialistUserId);
                using (var da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // ---------- READ — одно обращение ----------
        public RequestFull GetById(int id)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT * FROM v_request_full WHERE request_id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new RequestFull
                    {
                        RequestId      = rd.GetInt32("request_id"),
                        Title          = rd.GetString("title"),
                        Status         = rd.GetString("status"),
                        Priority       = rd.GetString("priority"),
                        PlannedDate    = rd.GetDateTime("planned_date"),
                        CreatedAt      = rd.GetDateTime("created_at"),
                        ClientName     = rd.GetString("client_name"),
                        EmployeeNumber = rd.GetString("employee_number"),
                        Department     = rd.IsDBNull(rd.GetOrdinal("department"))
                                            ? "" : rd.GetString("department"),
                        SpecialistName = rd.GetString("specialist_name"),
                        CategoryName   = rd.GetString("category_name"),
                        OfficeNumber   = rd.IsDBNull(rd.GetOrdinal("office_number"))
                                            ? "" : rd.GetString("office_number")
                    };
                }
            }
        }

        // ---------- UPDATE — смена статуса через процедуру ----------
        public void ChangeStatus(int requestId, string newStatus, int userId, string note)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand("sp_change_status", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_request_id", requestId);
                cmd.Parameters.AddWithValue("p_new_status", newStatus);
                cmd.Parameters.AddWithValue("p_user_id",    userId);
                cmd.Parameters.AddWithValue("p_note",       note ?? "");

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- UPDATE — редактирование описания/приоритета ----------
        public void Update(int requestId, string title, string description, string priority)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "UPDATE requests SET title = @t, description = @d, " +
                "                    priority = @p, updated_at = NOW() " +
                "WHERE request_id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", requestId);
                cmd.Parameters.AddWithValue("@t",  title);
                cmd.Parameters.AddWithValue("@d",  description ?? "");
                cmd.Parameters.AddWithValue("@p",  priority);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- DELETE — мягкое (статус 'cancelled') ----------
        public void Cancel(int requestId, int userId, string reason)
        {
            ChangeStatus(requestId, "cancelled", userId, reason);
        }

        // ---------- Добавить решение (переводит в resolved) ----------
        public void AddSolution(int requestId, string code, string description,
                                string recommendations, int userId)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand("sp_add_solution", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_request_id",      requestId);
                cmd.Parameters.AddWithValue("p_solution_code",   code);
                cmd.Parameters.AddWithValue("p_description",     description ?? "");
                cmd.Parameters.AddWithValue("p_recommendations", recommendations ?? "");
                cmd.Parameters.AddWithValue("p_user_id",         userId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- Получить описание обращения (для редактирования) ----------
        public (string title, string description, string priority) GetEditable(int id)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT title, description, priority FROM requests WHERE request_id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return (null, null, null);
                    return (
                        rd.GetString("title"),
                        rd.IsDBNull(rd.GetOrdinal("description")) ? "" : rd.GetString("description"),
                        rd.GetString("priority")
                    );
                }
            }
        }
    }
}
