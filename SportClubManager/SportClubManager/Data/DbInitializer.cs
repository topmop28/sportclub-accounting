using System;
using System.Data.SqlClient;

namespace SportClubManager.Data
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            try
            {
                // Строка подключения к мастер-базе (без указания конкретной БД)
                string masterConnection =
                    "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True";

                using (var conn = new SqlConnection(masterConnection))
                {
                    conn.Open();

                    // 1. Убиваем все соединения с нашей БД (если она есть)
                    using (var cmd = new SqlCommand(
                        "IF DB_ID('SportClubDB') IS NOT NULL " +
                        "BEGIN " +
                        "   ALTER DATABASE SportClubDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                        "   DROP DATABASE SportClubDB; " +
                        "END", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Создаём базу заново
                    using (var cmd = new SqlCommand("CREATE DATABASE SportClubDB", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // 3. Создаём таблицы и наполняем данными
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    CreateTables(conn);
                    SeedData(conn);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Ошибка инициализации БД: " + ex.Message,
                    "Ошибка", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private static void CreateTables(SqlConnection conn)
        {
            string[] scripts = new[]
            {
                @"CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Login NVARCHAR(50) NOT NULL UNIQUE,
                    PasswordHash NVARCHAR(200) NOT NULL,
                    FullName NVARCHAR(100) NOT NULL,
                    Role NVARCHAR(30) NOT NULL,
                    IsActive BIT NOT NULL DEFAULT 1
                )",

                @"CREATE TABLE Clients (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    LastName NVARCHAR(50) NOT NULL,
                    FirstName NVARCHAR(50) NOT NULL,
                    MiddleName NVARCHAR(50) NULL,
                    BirthDate DATE NOT NULL,
                    Phone NVARCHAR(20) NOT NULL,
                    Email NVARCHAR(100) NULL,
                    RegistrationDate DATETIME NOT NULL DEFAULT GETDATE(),
                    Notes NVARCHAR(500) NULL
                )",

                @"CREATE TABLE Services (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Type NVARCHAR(50) NOT NULL,
                    Price DECIMAL(10,2) NOT NULL,
                    Duration INT NOT NULL,
                    Description NVARCHAR(500) NULL,
                    IsActive BIT NOT NULL DEFAULT 1
                )",

                @"CREATE TABLE Trainers (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    LastName NVARCHAR(50) NOT NULL,
                    FirstName NVARCHAR(50) NOT NULL,
                    MiddleName NVARCHAR(50) NULL,
                    Specialization NVARCHAR(100) NULL,
                    Phone NVARCHAR(20) NULL,
                    Salary DECIMAL(10,2) NULL
                )",

                @"CREATE TABLE Schedule (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ServiceId INT NOT NULL FOREIGN KEY REFERENCES Services(Id),
                    TrainerId INT NOT NULL FOREIGN KEY REFERENCES Trainers(Id),
                    Date DATE NOT NULL,
                    StartTime TIME NOT NULL,
                    EndTime TIME NOT NULL,
                    Hall NVARCHAR(50) NOT NULL,
                    MaxParticipants INT NOT NULL DEFAULT 15,
                    CurrentParticipants INT NOT NULL DEFAULT 0
                )",

                @"CREATE TABLE Subscriptions (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ClientId INT NOT NULL FOREIGN KEY REFERENCES Clients(Id),
                    ServiceId INT NOT NULL FOREIGN KEY REFERENCES Services(Id),
                    StartDate DATE NOT NULL,
                    EndDate DATE NOT NULL,
                    TotalVisits INT NOT NULL,
                    UsedVisits INT NOT NULL DEFAULT 0,
                    Price DECIMAL(10,2) NOT NULL,
                    Status NVARCHAR(20) NOT NULL DEFAULT 'Активен'
                )",

                @"CREATE TABLE Visits (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ClientId INT NOT NULL FOREIGN KEY REFERENCES Clients(Id),
                    ScheduleId INT NOT NULL FOREIGN KEY REFERENCES Schedule(Id),
                    VisitDate DATETIME NOT NULL DEFAULT GETDATE(),
                    Attended BIT NOT NULL DEFAULT 0,
                    Notes NVARCHAR(200) NULL
                )",

                @"CREATE TABLE AuditLog (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    UserId INT NULL,
                    ActionDate DATETIME NOT NULL DEFAULT GETDATE(),
                    Action NVARCHAR(200) NOT NULL,
                    Success BIT NOT NULL
                )"
            };

            foreach (var script in scripts)
            {
                using (var cmd = new SqlCommand(script, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        private static void SeedData(SqlConnection conn)
        {
            // Пользователи
            string[] userScripts = new[]
            {
                $"INSERT INTO Users (Login, PasswordHash, FullName, Role) VALUES ('admin', '{Utils.PasswordHasher.HashPassword("admin")}', 'Администратор Системы', 'Администратор')",
                $"INSERT INTO Users (Login, PasswordHash, FullName, Role) VALUES ('manager', '{Utils.PasswordHasher.HashPassword("manager")}', 'Иванова Мария Петровна', 'Менеджер')",
                $"INSERT INTO Users (Login, PasswordHash, FullName, Role) VALUES ('trainer', '{Utils.PasswordHasher.HashPassword("trainer")}', 'Петров Сергей Николаевич', 'Тренер')"
            };

            foreach (var s in userScripts)
                using (var cmd = new SqlCommand(s, conn))
                    cmd.ExecuteNonQuery();

            // Услуги
            string[] services = new[]
            {
                "INSERT INTO Services (Name, Type, Price, Duration, Description) VALUES (N'Тренажерный зал', N'Групповая', 2500, 60, N'Доступ к тренажерному залу')",
                "INSERT INTO Services (Name, Type, Price, Duration, Description) VALUES (N'Бассейн', N'Групповая', 3000, 45, N'Плавание в бассейне')",
                "INSERT INTO Services (Name, Type, Price, Duration, Description) VALUES (N'Йога', N'Групповая', 2000, 60, N'Групповые занятия йогой')",
                "INSERT INTO Services (Name, Type, Price, Duration, Description) VALUES (N'Персональная тренировка', N'Индивидуальная', 5000, 60, N'Индивидуальные занятия с тренером')",
                "INSERT INTO Services (Name, Type, Price, Duration, Description) VALUES (N'Кроссфит', N'Групповая', 3500, 45, N'Интенсивные групповые тренировки')"
            };

            foreach (var s in services)
                using (var cmd = new SqlCommand(s, conn))
                    cmd.ExecuteNonQuery();

            // Тренеры
            string[] trainers = new[]
            {
                "INSERT INTO Trainers (LastName, FirstName, MiddleName, Specialization, Phone, Salary) VALUES (N'Петров', N'Сергей', N'Николаевич', N'Тренажерный зал', N'+7(999)111-22-33', 50000)",
                "INSERT INTO Trainers (LastName, FirstName, MiddleName, Specialization, Phone, Salary) VALUES (N'Сидорова', N'Анна', N'Викторовна', N'Йога', N'+7(999)222-33-44', 45000)",
                "INSERT INTO Trainers (LastName, FirstName, MiddleName, Specialization, Phone, Salary) VALUES (N'Козлов', N'Дмитрий', N'Андреевич', N'Плавание', N'+7(999)333-44-55', 55000)"
            };

            foreach (var s in trainers)
                using (var cmd = new SqlCommand(s, conn))
                    cmd.ExecuteNonQuery();

            // Клиенты
            string[] clients = new[]
            {
                "INSERT INTO Clients (LastName, FirstName, MiddleName, BirthDate, Phone, Email) VALUES (N'Медведев', N'Григорий', N'Васильевич', '2004-05-15', N'+7(999)444-55-66', N'medvedev@mail.ru')",
                "INSERT INTO Clients (LastName, FirstName, MiddleName, BirthDate, Phone, Email) VALUES (N'Иванов', N'Иван', N'Иванович', '1995-03-20', N'+7(999)555-66-77', N'ivanov@mail.ru')",
                "INSERT INTO Clients (LastName, FirstName, MiddleName, BirthDate, Phone, Email) VALUES (N'Петрова', N'Елена', N'Сергеевна', '1998-07-10', N'+7(999)666-77-88', N'petrova@mail.ru')"
            };

            foreach (var s in clients)
                using (var cmd = new SqlCommand(s, conn))
                    cmd.ExecuteNonQuery();
        }
    }
}