CREATE DATABASE Home2;
GO
USE Home2;
GO

CREATE TABLE users (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(10) NOT NULL,
    age INTEGER
);
GO

CREATE TABLE roles (
    ID VARCHAR(50) PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE teachers (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(50) NOT NULL,
    COURSES_COUNT INTEGER NOT NULL
);
GO

CREATE TABLE courses (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    title VARCHAR(50) NOT NULL UNIQUE,
    Author INTEGER NOT NULL,
    FREE BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_courses_teachers FOREIGN KEY (Author) REFERENCES teachers(ID)
);
GO

CREATE TABLE user_courses (
    user_id INTEGER NOT NULL,
    course_id INTEGER NOT NULL,
    CONSTRAINT PK_user_courses PRIMARY KEY (user_id, course_id),
    CONSTRAINT FK_user_courses_users FOREIGN KEY (user_id) REFERENCES users(ID),
    CONSTRAINT FK_user_courses_courses FOREIGN KEY (course_id) REFERENCES courses(ID)
);
GO

CREATE TABLE user_roles (
    user_id INTEGER NOT NULL,
    role_id VARCHAR(50) NOT NULL,
    CONSTRAINT PK_user_roles PRIMARY KEY (user_id, role_id),
    CONSTRAINT FK_user_roles_users FOREIGN KEY (user_id) REFERENCES users(ID),
    CONSTRAINT FK_user_roles_roles FOREIGN KEY (role_id) REFERENCES roles(ID)
);
GO

--PRIMARY KEY — уникальный идентификатор строки (мы уже разобрали).
--FOREIGN KEY — связь с другой таблицей.
--UNIQUE — значения в столбце не повторяются.
--NOT NULL — столбец обязательно должен иметь значение.
--CHECK — проверка по условию (например, возраст от 0 до 120).