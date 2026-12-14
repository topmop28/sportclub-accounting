using System;
using System.Collections.Generic;
using System.Configuration;   // ← обязательно для ConfigurationManager
using System.Data;
using System.Data.SqlClient;
using SportClubManager.Models;

namespace SportClubManager.Data
{
    public static class DatabaseHelper
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["SportClubDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // ==================== АУТЕНТИФИКАЦИЯ ====================

        public static User Authenticate(string login, string password)
        {
            string hash = Utils.PasswordHasher.HashPassword(password);
            using (var conn = GetConnection())
            {
                conn.Open();
                // Используем параметры с явным указанием типа NVarChar (Unicode)
                var cmd = new SqlCommand(
                    "SELECT Id, Login, PasswordHash, FullName, Role, IsActive " +
                    "FROM Users WHERE Login = @login AND PasswordHash = @hash AND IsActive = 1", conn);

                cmd.Parameters.Add("@login", System.Data.SqlDbType.NVarChar).Value = login;
                cmd.Parameters.Add("@hash", System.Data.SqlDbType.NVarChar).Value = hash;

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = (int)reader["Id"],
                            Login = reader["Login"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            // Читаем как массив байт и принудительно декодируем в UTF-8
                            FullName = Convert.ToString(reader["FullName"]).Trim(),
                            Role = Convert.ToString(reader["Role"]).Trim(),
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }
            return null;
        }
        public static void LogAction(int userId, string action, bool success)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO AuditLog (UserId, ActionDate, Action, Success) " +
                    "VALUES (@userId, GETDATE(), @action, @success)", conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@action", action);
                cmd.Parameters.AddWithValue("@success", success);
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== КЛИЕНТЫ ====================

        public static List<Client> GetClients(string searchText = "")
        {
            var list = new List<Client>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Clients";
                if (!string.IsNullOrWhiteSpace(searchText))
                    query += " WHERE LastName LIKE @search OR FirstName LIKE @search OR Phone LIKE @search";
                query += " ORDER BY LastName, FirstName";

                var cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrWhiteSpace(searchText))
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Client
                        {
                            Id = (int)reader["Id"],
                            LastName = reader["LastName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            MiddleName = reader["MiddleName"]?.ToString(),
                            BirthDate = (DateTime)reader["BirthDate"],
                            Phone = reader["Phone"].ToString(),
                            Email = reader["Email"]?.ToString(),
                            RegistrationDate = (DateTime)reader["RegistrationDate"],
                            Notes = reader["Notes"]?.ToString()
                        });
                    }
                }
            }
            return list;
        }

        public static void SaveClient(Client client)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd;
                if (client.Id == 0)
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Clients (LastName, FirstName, MiddleName, BirthDate, Phone, Email, RegistrationDate, Notes) " +
                        "VALUES (@ln, @fn, @mn, @bd, @phone, @email, GETDATE(), @notes); SELECT SCOPE_IDENTITY();", conn);
                }
                else
                {
                    cmd = new SqlCommand(
                        "UPDATE Clients SET LastName=@ln, FirstName=@fn, MiddleName=@mn, BirthDate=@bd, " +
                        "Phone=@phone, Email=@email, Notes=@notes WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", client.Id);
                }

                cmd.Parameters.AddWithValue("@ln", client.LastName);
                cmd.Parameters.AddWithValue("@fn", client.FirstName);
                cmd.Parameters.AddWithValue("@mn", (object)client.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bd", client.BirthDate);
                cmd.Parameters.AddWithValue("@phone", client.Phone);
                cmd.Parameters.AddWithValue("@email", (object)client.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@notes", (object)client.Notes ?? DBNull.Value);

                if (client.Id == 0)
                    client.Id = Convert.ToInt32(cmd.ExecuteScalar());
                else
                    cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteClient(int clientId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Clients WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", clientId);
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== УСЛУГИ ====================

        public static List<Service> GetServices()
        {
            var list = new List<Service>();
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Services WHERE IsActive = 1 ORDER BY Name", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Service
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString(),
                            Type = reader["Type"].ToString(),
                            Price = (decimal)reader["Price"],
                            Duration = (int)reader["Duration"],
                            Description = reader["Description"]?.ToString(),
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }
            return list;
        }

        public static void SaveService(Service service)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd;
                if (service.Id == 0)
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Services (Name, Type, Price, Duration, Description, IsActive) " +
                        "VALUES (@name, @type, @price, @dur, @desc, @active); SELECT SCOPE_IDENTITY();", conn);
                }
                else
                {
                    cmd = new SqlCommand(
                        "UPDATE Services SET Name=@name, Type=@type, Price=@price, Duration=@dur, " +
                        "Description=@desc, IsActive=@active WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", service.Id);
                }

                cmd.Parameters.AddWithValue("@name", service.Name);
                cmd.Parameters.AddWithValue("@type", service.Type);
                cmd.Parameters.AddWithValue("@price", service.Price);
                cmd.Parameters.AddWithValue("@dur", service.Duration);
                cmd.Parameters.AddWithValue("@desc", (object)service.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@active", service.IsActive);

                if (service.Id == 0)
                    service.Id = Convert.ToInt32(cmd.ExecuteScalar());
                else
                    cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteService(int serviceId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Services SET IsActive = 0 WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", serviceId);
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== ТРЕНЕРЫ ====================

        public static List<Trainer> GetTrainers()
        {
            var list = new List<Trainer>();
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Trainers ORDER BY LastName", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Trainer
                        {
                            Id = (int)reader["Id"],
                            LastName = reader["LastName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            MiddleName = reader["MiddleName"]?.ToString(),
                            Specialization = reader["Specialization"]?.ToString(),
                            Phone = reader["Phone"]?.ToString(),
                            Salary = reader["Salary"] != DBNull.Value ? (decimal)reader["Salary"] : 0
                        });
                    }
                }
            }
            return list;
        }

        public static void SaveTrainer(Trainer trainer)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd;
                if (trainer.Id == 0)
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Trainers (LastName, FirstName, MiddleName, Specialization, Phone, Salary) " +
                        "VALUES (@ln, @fn, @mn, @spec, @phone, @salary); SELECT SCOPE_IDENTITY();", conn);
                }
                else
                {
                    cmd = new SqlCommand(
                        "UPDATE Trainers SET LastName=@ln, FirstName=@fn, MiddleName=@mn, " +
                        "Specialization=@spec, Phone=@phone, Salary=@salary WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", trainer.Id);
                }

                cmd.Parameters.AddWithValue("@ln", trainer.LastName);
                cmd.Parameters.AddWithValue("@fn", trainer.FirstName);
                cmd.Parameters.AddWithValue("@mn", (object)trainer.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@spec", (object)trainer.Specialization ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@phone", (object)trainer.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@salary", trainer.Salary);

                if (trainer.Id == 0)
                    trainer.Id = Convert.ToInt32(cmd.ExecuteScalar());
                else
                    cmd.ExecuteNonQuery();
            }
        }

        // ==================== РАСПИСАНИЕ ====================

        public static List<Schedule> GetSchedule(DateTime date)
        {
            var list = new List<Schedule>();
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT s.*, sv.Name AS ServiceName, t.LastName + ' ' + t.FirstName AS TrainerName " +
                    "FROM Schedule s " +
                    "JOIN Services sv ON s.ServiceId = sv.Id " +
                    "JOIN Trainers t ON s.TrainerId = t.Id " +
                    "WHERE s.Date = @date ORDER BY s.StartTime", conn);
                cmd.Parameters.AddWithValue("@date", date.Date);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Schedule
                        {
                            Id = (int)reader["Id"],
                            ServiceId = (int)reader["ServiceId"],
                            TrainerId = (int)reader["TrainerId"],
                            Date = (DateTime)reader["Date"],
                            StartTime = (TimeSpan)reader["StartTime"],
                            EndTime = (TimeSpan)reader["EndTime"],
                            Hall = reader["Hall"].ToString(),
                            MaxParticipants = (int)reader["MaxParticipants"],
                            CurrentParticipants = (int)reader["CurrentParticipants"],
                            ServiceName = reader["ServiceName"].ToString(),
                            TrainerName = reader["TrainerName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public static void SaveSchedule(Schedule schedule)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd;
                if (schedule.Id == 0)
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Schedule (ServiceId, TrainerId, Date, StartTime, EndTime, Hall, MaxParticipants, CurrentParticipants) " +
                        "VALUES (@sid, @tid, @date, @start, @end, @hall, @max, 0); SELECT SCOPE_IDENTITY();", conn);
                }
                else
                {
                    cmd = new SqlCommand(
                        "UPDATE Schedule SET ServiceId=@sid, TrainerId=@tid, Date=@date, StartTime=@start, " +
                        "EndTime=@end, Hall=@hall, MaxParticipants=@max WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", schedule.Id);
                }

                cmd.Parameters.AddWithValue("@sid", schedule.ServiceId);
                cmd.Parameters.AddWithValue("@tid", schedule.TrainerId);
                cmd.Parameters.AddWithValue("@date", schedule.Date.Date);
                cmd.Parameters.AddWithValue("@start", schedule.StartTime);
                cmd.Parameters.AddWithValue("@end", schedule.EndTime);
                cmd.Parameters.AddWithValue("@hall", schedule.Hall);
                cmd.Parameters.AddWithValue("@max", schedule.MaxParticipants);

                if (schedule.Id == 0)
                    schedule.Id = Convert.ToInt32(cmd.ExecuteScalar());
                else
                    cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteSchedule(int scheduleId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Schedule WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", scheduleId);
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== АБОНЕМЕНТЫ ====================

        public static List<Subscription> GetSubscriptions()
        {
            var list = new List<Subscription>();
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT s.*, c.LastName + ' ' + c.FirstName AS ClientName, sv.Name AS ServiceName " +
                    "FROM Subscriptions s " +
                    "JOIN Clients c ON s.ClientId = c.Id " +
                    "JOIN Services sv ON s.ServiceId = sv.Id " +
                    "ORDER BY s.StartDate DESC", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Subscription
                        {
                            Id = (int)reader["Id"],
                            ClientId = (int)reader["ClientId"],
                            ServiceId = (int)reader["ServiceId"],
                            StartDate = (DateTime)reader["StartDate"],
                            EndDate = (DateTime)reader["EndDate"],
                            TotalVisits = (int)reader["TotalVisits"],
                            UsedVisits = (int)reader["UsedVisits"],
                            Price = (decimal)reader["Price"],
                            Status = reader["Status"].ToString(),
                            ClientName = reader["ClientName"].ToString(),
                            ServiceName = reader["ServiceName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public static void SaveSubscription(Subscription sub)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd;
                if (sub.Id == 0)
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Subscriptions (ClientId, ServiceId, StartDate, EndDate, TotalVisits, UsedVisits, Price, Status) " +
                        "VALUES (@cid, @sid, @start, @end, @total, 0, @price, @status); SELECT SCOPE_IDENTITY();", conn);
                }
                else
                {
                    cmd = new SqlCommand(
                        "UPDATE Subscriptions SET ClientId=@cid, ServiceId=@sid, StartDate=@start, EndDate=@end, " +
                        "TotalVisits=@total, UsedVisits=@used, Price=@price, Status=@status WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", sub.Id);
                    cmd.Parameters.AddWithValue("@used", sub.UsedVisits);
                }

                cmd.Parameters.AddWithValue("@cid", sub.ClientId);
                cmd.Parameters.AddWithValue("@sid", sub.ServiceId);
                cmd.Parameters.AddWithValue("@start", sub.StartDate);
                cmd.Parameters.AddWithValue("@end", sub.EndDate);
                cmd.Parameters.AddWithValue("@total", sub.TotalVisits);
                cmd.Parameters.AddWithValue("@price", sub.Price);
                cmd.Parameters.AddWithValue("@status", sub.Status);

                if (sub.Id == 0)
                    sub.Id = Convert.ToInt32(cmd.ExecuteScalar());
                else
                    cmd.ExecuteNonQuery();
            }
        }

        public static bool HasActiveSubscription(int clientId, int serviceId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Subscriptions WHERE ClientId=@cid AND ServiceId=@sid " +
                    "AND Status='Активен' AND EndDate >= GETDATE() AND UsedVisits < TotalVisits", conn);
                cmd.Parameters.AddWithValue("@cid", clientId);
                cmd.Parameters.AddWithValue("@sid", serviceId);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static void UseVisit(int clientId, int serviceId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Subscriptions SET UsedVisits = UsedVisits + 1 " +
                    "WHERE Id = (SELECT TOP 1 Id FROM Subscriptions " +
                    "WHERE ClientId=@cid AND ServiceId=@sid AND Status='Активен' " +
                    "AND UsedVisits < TotalVisits ORDER BY EndDate)", conn);
                cmd.Parameters.AddWithValue("@cid", clientId);
                cmd.Parameters.AddWithValue("@sid", serviceId);
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== ЗАПИСЬ НА ЗАНЯТИЕ ====================

        public static bool EnrollClient(int clientId, int scheduleId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Проверка свободных мест
                        var checkCmd = new SqlCommand(
                            "SELECT CurrentParticipants, MaxParticipants, ServiceId FROM Schedule WHERE Id=@id", conn, transaction);
                        checkCmd.Parameters.AddWithValue("@id", scheduleId);

                        int current, max, serviceId;
                        using (var reader = checkCmd.ExecuteReader())
                        {
                            if (!reader.Read()) return false;
                            current = (int)reader["CurrentParticipants"];
                            max = (int)reader["MaxParticipants"];
                            serviceId = (int)reader["ServiceId"];
                        }

                        if (current >= max) return false;

                        // Проверка активного абонемента
                        var subCmd = new SqlCommand(
                            "SELECT COUNT(*) FROM Subscriptions WHERE ClientId=@cid AND ServiceId=@sid " +
                            "AND Status='Активен' AND EndDate >= GETDATE() AND UsedVisits < TotalVisits", conn, transaction);
                        subCmd.Parameters.AddWithValue("@cid", clientId);
                        subCmd.Parameters.AddWithValue("@sid", serviceId);
                        if ((int)subCmd.ExecuteScalar() == 0) return false;

                        // Проверка дублирующей записи
                        var dupCmd = new SqlCommand(
                            "SELECT COUNT(*) FROM Visits WHERE ClientId=@cid AND ScheduleId=@schid", conn, transaction);
                        dupCmd.Parameters.AddWithValue("@cid", clientId);
                        dupCmd.Parameters.AddWithValue("@schid", scheduleId);
                        if ((int)dupCmd.ExecuteScalar() > 0) return false;

                        // Запись
                        var insertCmd = new SqlCommand(
                            "INSERT INTO Visits (ClientId, ScheduleId, VisitDate, Attended) " +
                            "VALUES (@cid, @schid, GETDATE(), 0)", conn, transaction);
                        insertCmd.Parameters.AddWithValue("@cid", clientId);
                        insertCmd.Parameters.AddWithValue("@schid", scheduleId);
                        insertCmd.ExecuteNonQuery();

                        // Обновление количества участников
                        var updateCmd = new SqlCommand(
                            "UPDATE Schedule SET CurrentParticipants = CurrentParticipants + 1 WHERE Id=@id", conn, transaction);
                        updateCmd.Parameters.AddWithValue("@id", scheduleId);
                        updateCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        // ==================== ОТЧЕТЫ ====================

        public static DataTable GetAttendanceReport(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT c.LastName + ' ' + c.FirstName AS [Клиент], " +
                    "sv.Name AS [Услуга], s.Date AS [Дата], " +
                    "s.StartTime AS [Время], t.LastName + ' ' + t.FirstName AS [Тренер] " +
                    "FROM Visits v " +
                    "JOIN Clients c ON v.ClientId = c.Id " +
                    "JOIN Schedule s ON v.ScheduleId = s.Id " +
                    "JOIN Services sv ON s.ServiceId = sv.Id " +
                    "JOIN Trainers t ON s.TrainerId = t.Id " +
                    "WHERE s.Date BETWEEN @from AND @to " +
                    "ORDER BY s.Date, s.StartTime", conn);
                cmd.Parameters.AddWithValue("@from", from.Date);
                cmd.Parameters.AddWithValue("@to", to.Date);

                var dt = new DataTable();
                using (var adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetRevenueReport(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT sv.Name AS [Услуга], COUNT(s.Id) AS [Кол-во продаж], " +
                    "SUM(s.Price) AS [Сумма] " +
                    "FROM Subscriptions s " +
                    "JOIN Services sv ON s.ServiceId = sv.Id " +
                    "WHERE s.StartDate BETWEEN @from AND @to " +
                    "GROUP BY sv.Name ORDER BY SUM(s.Price) DESC", conn);
                cmd.Parameters.AddWithValue("@from", from.Date);
                cmd.Parameters.AddWithValue("@to", to.Date);

                var dt = new DataTable();
                using (var adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetPopularServicesReport()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT sv.Name AS [Услуга], COUNT(s.Id) AS [Кол-во абонементов] " +
                    "FROM Subscriptions s " +
                    "JOIN Services sv ON s.ServiceId = sv.Id " +
                    "GROUP BY sv.Name ORDER BY COUNT(s.Id) DESC", conn);

                var dt = new DataTable();
                using (var adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(dt);
                return dt;
            }
        }

        // ==================== ПОЛЬЗОВАТЕЛИ ====================

        public static List<User> GetUsers()
        {
            var list = new List<User>();
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Login, FullName, Role, IsActive FROM Users ORDER BY Login", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new User
                        {
                            Id = (int)reader["Id"],
                            Login = reader["Login"].ToString(),
                            FullName = reader["FullName"].ToString(),
                            Role = reader["Role"].ToString(),
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }
            return list;
        }

        public static void SaveUser(User user, string password = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd;
                if (user.Id == 0)
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Users (Login, PasswordHash, FullName, Role, IsActive) " +
                        "VALUES (@login, @hash, @fio, @role, @active); SELECT SCOPE_IDENTITY();", conn);
                    cmd.Parameters.AddWithValue("@hash", Utils.PasswordHasher.HashPassword(password));
                }
                else
                {
                    string query = "UPDATE Users SET Login=@login, FullName=@fio, Role=@role, IsActive=@active";
                    if (!string.IsNullOrEmpty(password))
                        query += ", PasswordHash=@hash";
                    query += " WHERE Id=@id";

                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", user.Id);
                    if (!string.IsNullOrEmpty(password))
                        cmd.Parameters.AddWithValue("@hash", Utils.PasswordHasher.HashPassword(password));
                }

                cmd.Parameters.AddWithValue("@login", user.Login);
                cmd.Parameters.AddWithValue("@fio", user.FullName);
                cmd.Parameters.AddWithValue("@role", user.Role);
                cmd.Parameters.AddWithValue("@active", user.IsActive);

                if (user.Id == 0)
                    user.Id = Convert.ToInt32(cmd.ExecuteScalar());
                else
                    cmd.ExecuteNonQuery();
            }
        }
    }
}