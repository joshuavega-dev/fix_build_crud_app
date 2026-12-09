CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Course    NVARCHAR(20)  NOT NULL,
    YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 4)
);

INSERT INTO Students (FullName, Course, YearLevel) VALUES
(N'Juan Dela Cruz', N'BSIT', 3),
(N'Maria Santos', N'BSED', 3);

CREATE TABLE Users (
    UserId   INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50)  NOT NULL UNIQUE,
    Salt     VARBINARY(16) NOT NULL,
    Hash     VARBINARY(32) NOT NULL
);